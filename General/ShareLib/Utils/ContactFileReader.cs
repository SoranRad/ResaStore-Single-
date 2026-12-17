using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using ExcelDataReader;
using ShareLib.Models;
using ShareLib.Models.Report;

namespace ShareLib.Utils
{
    /// <summary>
    /// خواندن فایل اکسل (xlsx/xlsm/xls) یا CSV شامل نام و شماره موبایل و تبدیل آن به لیست <see cref="People"/>.
    ///
    /// قابلیت‌ها:
    /// - تشخیص خودکار فرمت فایل از روی محتوای آن (نه فقط پسوند)
    /// - تشخیص خودکار سطر عنوان و جای ستون نام و موبایل
    /// - نرمال‌سازی شماره‌ها به شکل 09XXXXXXXXX
    /// - حذف خودکار ردیف‌های با شماره نامعتبر
    /// - حذف خودکار شماره‌های تکراری (اولین ردیف حفظ می‌شود)
    /// - نام خالی مجاز است و فقط موبایل برگردانده می‌شود
    ///
    /// این کلاس برای هر فایل حالت (State) دارد؛ برای هر فایل یک نمونه تازه بسازید
    /// و از آن به‌صورت هم‌زمان (Concurrent) استفاده نکنید.
    /// </summary>
    public sealed class ContactFileReader
    {
        private const int DetectionSampleRows = 200;

        private static readonly string[] MobileHeaderKeywords =
        {
            "موبایل", "همراه", "شماره", "تلفن",
            "mobile", "phone", "cell", "tel", "number"
        };

        private static readonly string[] NameHeaderKeywords =
        {
            "نام", "خانوادگی", "عنوان", "مشتری",
            "name", "full name", "fullname", "customer"
        };

        public ContactFileReader()
        {
            CsvFallbackEncoding = Encoding.GetEncoding(1256);
        }

        /// <summary>
        /// کدپیجی که برای CSV بدون BOM و غیر UTF-8 استفاده می‌شود. پیش‌فرض Windows-1256 (فارسی).
        /// </summary>
        public Encoding CsvFallbackEncoding { get; set; }

        /// <summary>تعداد ردیف‌های داده‌ای که در آخرین خواندن بررسی شد (بدون سطر عنوان و ردیف‌های خالی).</summary>
        public int TotalDataRows { get; private set; }

        /// <summary>تعداد ردیف‌هایی که در آخرین خواندن به‌خاطر شماره نامعتبر حذف شدند.</summary>
        public int InvalidMobileRows { get; private set; }

        /// <summary>تعداد ردیف‌هایی که در آخرین خواندن به‌خاطر شماره تکراری حذف شدند.</summary>
        public int DuplicateMobileRows { get; private set; }

        /// <summary>
        /// خواندن فایل و برگرداندن لیست افراد با نام (title) و موبایل نرمال‌شده (mobile).
        /// </summary>
        public List<PeopleMobile> Read(string filePath)
        {
            return ReadCore(filePath, CancellationToken.None);
        }

        /// <summary>
        /// نسخه غیرهم‌زمان <see cref="Read"/>؛ خواندن روی ترد ThreadPool انجام می‌شود
        /// تا رابط کاربری قفل نشود و در صورت نیاز قابل لغو باشد.
        /// </summary>
        public Task<List<PeopleMobile>> ReadAsync(string filePath, CancellationToken cancellationToken = default(CancellationToken))
        {
            if (filePath == null)
                throw new ArgumentNullException(nameof(filePath));

            return Task.Run(() => ReadCore(filePath, cancellationToken), cancellationToken);
        }

        /// <summary>
        /// حذف شماره‌های تکراری از یک لیست؛ برای هر شماره، اولین مورد حفظ و بقیه حذف می‌شوند.
        /// مقایسه بر اساس شماره نرمال‌شده انجام می‌شود، بنابراین ۰۹۱۴…، +98 914… و 0914… یکسان‌اند.
        /// برای شماره‌های نامعتبر، متن خام مقایسه می‌شود و ردیف‌های بدون شماره حذف نمی‌شوند.
        /// </summary>
        /// <param name="people">لیست افراد؛ می‌تواند null باشد.</param>
        /// <returns>لیست جدید بدون شماره‌های تکراری، با حفظ ترتیب اصلی.</returns>
        public static List<PeopleMobile> RemoveDuplicateMobiles(IEnumerable<PeopleMobile> people)
        {
            var result = new List<PeopleMobile>();

            if (people == null)
                return result;

            var seen = new HashSet<string>(StringComparer.Ordinal);

            foreach (PeopleMobile person in people)
            {
                if (person == null)
                    continue;

                string key = MobileNumberNormalizer.Normalize(person.Mobile);

                if (key == null)
                {
                    string raw = (person.Mobile ?? string.Empty).Trim();

                    // ردیف بدون شماره، شماره تکراری ندارد و حفظ می‌شود.
                    if (raw.Length == 0)
                    {
                        result.Add(person);
                        continue;
                    }

                    key = raw;
                }

                if (seen.Add(key))
                    result.Add(person);
            }

            return result;
        }

        private List<PeopleMobile> ReadCore(string filePath, CancellationToken cancellationToken)
        {
            ResetCounters();

            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("مسیر فایل مشخص نشده است.", nameof(filePath));

            if (!File.Exists(filePath))
                throw new FileNotFoundException("فایل انتخاب‌شده پیدا نشد: " + filePath, filePath);

            byte[] content;
            try
            {
                content = File.ReadAllBytes(filePath);
            }
            catch (Exception ex) when (!(ex is OutOfMemoryException))
            {
                throw new IOException("خواندن فایل ناموفق بود. ممکن است فایل در اکسل باز باشد یا دسترسی به آن وجود نداشته باشد.", ex);
            }

            if (content.Length == 0)
                return new List<PeopleMobile>();

            List<string[]> rows;
            try
            {
                rows = ReadRawRows(content, cancellationToken);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new InvalidDataException(
                    "ساختار فایل قابل خواندن نیست. فقط فایل‌های xlsx/xlsm، xls و csv پشتیبانی می‌شوند " +
                    "و فایل نباید رمزدار یا خراب باشد.", ex);
            }

            return BuildPeople(rows, cancellationToken);
        }

        private List<string[]> ReadRawRows(byte[] content, CancellationToken cancellationToken)
        {
            using (var stream = new MemoryStream(content, false))
            {
                IExcelDataReader reader;

                if (IsZipArchive(content))
                    reader = ExcelReaderFactory.CreateOpenXmlReader(stream);
                else if (IsOleCompoundFile(content))
                    reader = ExcelReaderFactory.CreateBinaryReader(stream);
                else
                    reader = ExcelReaderFactory.CreateCsvReader(stream, CreateCsvConfiguration(content));

                using (reader)
                {
                    var rows = new List<string[]>();

                    // فقط شیت اول خوانده می‌شود.
                    while (reader.Read())
                    {
                        cancellationToken.ThrowIfCancellationRequested();

                        int fieldCount = reader.FieldCount;
                        var cells = new string[fieldCount];

                        for (int i = 0; i < fieldCount; i++)
                            cells[i] = ToCellText(reader.GetValue(i));

                        rows.Add(cells);
                    }

                    return rows;
                }
            }
        }

        private ExcelReaderConfiguration CreateCsvConfiguration(byte[] content)
        {
            return new ExcelReaderConfiguration
            {
                FallbackEncoding      = DetectCsvEncoding(content),
                AutodetectSeparators  = new[] { ',', ';', '\t', '|' },
                AnalyzeInitialCsvRows = 100,
                LeaveOpen             = false
            };
        }

        private Encoding DetectCsvEncoding(byte[] content)
        {
            if (content.Length >= 3 && content[0] == 0xEF && content[1] == 0xBB && content[2] == 0xBF)
                return new UTF8Encoding(false);

            if (content.Length >= 2 && content[0] == 0xFF && content[1] == 0xFE)
                return Encoding.Unicode;

            if (content.Length >= 2 && content[0] == 0xFE && content[1] == 0xFF)
                return Encoding.BigEndianUnicode;

            if (IsValidUtf8(content))
                return new UTF8Encoding(false);

            return CsvFallbackEncoding ?? Encoding.GetEncoding(1256);
        }

        private static bool IsValidUtf8(byte[] content)
        {
            try
            {
                new UTF8Encoding(false, true).GetString(content);
                return true;
            }
            catch (DecoderFallbackException)
            {
                return false;
            }
        }

        private static bool IsZipArchive(byte[] content)
        {
            return content.Length >= 2 && content[0] == 0x50 && content[1] == 0x4B;
        }

        private static bool IsOleCompoundFile(byte[] content)
        {
            return content.Length >= 8 &&
                   content[0] == 0xD0 && content[1] == 0xCF &&
                   content[2] == 0x11 && content[3] == 0xE0 &&
                   content[4] == 0xA1 && content[5] == 0xB1 &&
                   content[6] == 0x1A && content[7] == 0xE1;
        }

        private static string ToCellText(object value)
        {
            if (value == null || value == DBNull.Value)
                return string.Empty;

            string text = value as string;
            if (text != null)
                return text.Trim();

            if (value is double)
                return ((double)value).ToString("G15", CultureInfo.InvariantCulture).Trim();

            if (value is float)
                return ((float)value).ToString("G9", CultureInfo.InvariantCulture).Trim();

            if (value is DateTime)
                return ((DateTime)value).ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);

            if (value is bool)
                return ((bool)value) ? "true" : "false";

            return (Convert.ToString(value, CultureInfo.InvariantCulture) ?? string.Empty).Trim();
        }

        private List<PeopleMobile> BuildPeople(List<string[]> rows, CancellationToken cancellationToken)
        {
            // ردیف‌های کاملاً خالی حذف می‌شوند.
            var nonEmptyRows = rows
                .Where(row => row != null && row.Any(cell => !string.IsNullOrWhiteSpace(cell)))
                .ToList();

            if (nonEmptyRows.Count == 0)
                return new List<PeopleMobile>();

            int headerRowIndex;
            int mobileColumnIndex;
            int nameColumnIndex;

            DetectColumns(nonEmptyRows, out headerRowIndex, out mobileColumnIndex, out nameColumnIndex);

            int firstDataRow = headerRowIndex >= 0 ? headerRowIndex + 1 : 0;

            var result  = new List<PeopleMobile>();
            var seen    = new Dictionary<string, PeopleMobile>(StringComparer.Ordinal);

            for (int rowIndex = firstDataRow; rowIndex < nonEmptyRows.Count; rowIndex++)
            {
                cancellationToken.ThrowIfCancellationRequested();

                string[] cells = nonEmptyRows[rowIndex];
                TotalDataRows++;

                string rawMobile = GetCell(cells, mobileColumnIndex);
                string mobile    = MobileNumberNormalizer.Normalize(rawMobile);

                if (mobile == null)
                {
                    InvalidMobileRows++;
                    continue;
                }

                string name = CleanName(GetCell(cells, nameColumnIndex));

                PeopleMobile existing;
                if (seen.TryGetValue(mobile, out existing))
                {
                    DuplicateMobileRows++;

                    // اگر ردیف اول نام نداشت و ردیف تکراری نام داشت، نام از دست نرود.
                    if (string.IsNullOrEmpty(existing.Title) && name.Length > 0)
                        existing.Title = name;

                    continue;
                }

                var person = new PeopleMobile
{
                    Title  = name,
                    Mobile = mobile
                };

                seen[mobile] = person;
                result.Add(person);
            }

            return result;
        }

        private static void DetectColumns(
            List<string[]> rows,
            out int headerRowIndex,
            out int mobileColumnIndex,
            out int nameColumnIndex)
        {
            headerRowIndex    = -1;
            mobileColumnIndex = -1;
            nameColumnIndex   = -1;

            int maxColumns = rows.Max(row => row.Length);

            int hintMobile = FindColumnByKeywords(rows[0], MobileHeaderKeywords);
            int hintName   = FindColumnByKeywords(rows[0], NameHeaderKeywords);

            // سطر اول فقط وقتی عنوان است که یا کلمه موبایل داشته باشد،
            // یا کلمه نام داشته باشد و هیچ شماره معتبری در آن نباشد.
            bool headerDetected = hintMobile >= 0 || (hintName >= 0 && !RowHasValidMobile(rows[0]));

            if (headerDetected)
                headerRowIndex = 0;

            int dataStart = headerRowIndex + 1;

            if (hintMobile >= 0)
                mobileColumnIndex = hintMobile;
            else
                mobileColumnIndex = DetectMobileColumn(rows, dataStart, maxColumns);

            // اگر ستون پیشنهادی هدر هیچ شماره معتبری نداشت، از روی داده‌ها دوباره تشخیص بده.
            if (mobileColumnIndex >= 0 && CountValidMobiles(rows, dataStart, mobileColumnIndex) == 0)
            {
                int fallback = DetectMobileColumn(rows, dataStart, maxColumns);
                if (fallback >= 0)
                    mobileColumnIndex = fallback;
            }

            if (hintName >= 0 && hintName != mobileColumnIndex)
                nameColumnIndex = hintName;
            else
                nameColumnIndex = DetectNameColumn(rows, dataStart, maxColumns, mobileColumnIndex);
        }

        private static bool RowHasValidMobile(string[] row)
        {
            if (row == null)
                return false;

            for (int i = 0; i < row.Length; i++)
            {
                if (MobileNumberNormalizer.Normalize(row[i]) != null)
                    return true;
            }

            return false;
        }

        private static int DetectMobileColumn(List<string[]> rows, int dataStart, int maxColumns)
        {
            int bestColumn = -1;
            int bestCount  = 0;

            for (int column = 0; column < maxColumns; column++)
            {
                int validCount = CountValidMobiles(rows, dataStart, column);
                if (validCount > bestCount)
                {
                    bestCount  = validCount;
                    bestColumn = column;
                }
            }

            return bestCount > 0 ? bestColumn : -1;
        }

        private static int CountValidMobiles(List<string[]> rows, int dataStart, int column)
        {
            int count = 0;
            int limit = Math.Min(rows.Count, dataStart + DetectionSampleRows);

            for (int i = dataStart; i < limit; i++)
            {
                string[] cells = rows[i];
                if (column >= 0 && column < cells.Length &&
                    MobileNumberNormalizer.Normalize(cells[column]) != null)
                {
                    count++;
                }
            }

            return count;
        }

        private static int DetectNameColumn(
            List<string[]> rows,
            int dataStart,
            int maxColumns,
            int mobileColumn)
        {
            int bestColumn = -1;
            int bestScore  = 0;

            for (int column = 0; column < maxColumns; column++)
            {
                if (column == mobileColumn)
                    continue;

                int score = 0;
                int limit = Math.Min(rows.Count, dataStart + DetectionSampleRows);

                for (int i = dataStart; i < limit; i++)
                {
                    string[] cells = rows[i];
                    if (column >= cells.Length)
                        continue;

                    string value = CleanName(cells[column]);

                    if (value.Length == 0)
                        continue;

                    if (MobileNumberNormalizer.Normalize(value) != null)
                        continue;

                    if (IsNumericOnly(value))
                        continue;

                    score++;
                }

                if (score > bestScore)
                {
                    bestScore  = score;
                    bestColumn = column;
                }
            }

            return bestColumn;
        }

        private static int FindColumnByKeywords(string[] headerCells, string[] keywords)
        {
            if (headerCells == null)
                return -1;

            // اول تطابق کامل، بعد تطابق جزئی (مثلاً «شماره موبایل» با کلیدواژه «موبایل»).
            for (int i = 0; i < headerCells.Length; i++)
            {
                string cell = NormalizeHeaderCell(headerCells[i]);
                if (cell.Length == 0)
                    continue;

                for (int k = 0; k < keywords.Length; k++)
                {
                    if (string.Equals(cell, keywords[k], StringComparison.OrdinalIgnoreCase))
                        return i;
                }
            }

            for (int i = 0; i < headerCells.Length; i++)
            {
                string cell = NormalizeHeaderCell(headerCells[i]);
                if (cell.Length == 0)
                    continue;

                for (int k = 0; k < keywords.Length; k++)
                {
                    if (cell.IndexOf(keywords[k], StringComparison.OrdinalIgnoreCase) >= 0)
                        return i;
                }
            }

            return -1;
        }

        private static string NormalizeHeaderCell(string value)
        {
            return CleanName(value);
        }

        private static string CleanName(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return string.Empty;

            var builder = new StringBuilder(value.Length);
            bool previousWasSpace = false;

            for (int i = 0; i < value.Length; i++)
            {
                char c = value[i];

                // یکسان‌سازی حروف عربی با معادل فارسی (فایل‌های CSV با کدپیج 1256
                // حرف ی/ک را به شکل عربی برمی‌گردانند).
                if (c == '\u064A' || c == '\u0649')      // ي و ى -> ی
                    c = '\u06CC';
                else if (c == '\u0643')                  // ك -> ک
                    c = '\u06A9';

                if (char.IsWhiteSpace(c) || c == '\u200B')
                {
                    if (!previousWasSpace && builder.Length > 0)
                    {
                        builder.Append(' ');
                        previousWasSpace = true;
                    }

                    continue;
                }

                builder.Append(c);
                previousWasSpace = false;
            }

            return builder.ToString().Trim();
        }

        private static bool IsNumericOnly(string value)
        {
            bool hasDigit = false;

            for (int i = 0; i < value.Length; i++)
            {
                char c = value[i];

                if (c >= '0' && c <= '9')
                {
                    hasDigit = true;
                    continue;
                }

                if (char.IsWhiteSpace(c) || c == '+' || c == '-' || c == '(' || c == ')' ||
                    c == '.' || c == '/' || c == '\\')
                    continue;

                return false;
            }

            return hasDigit;
        }

        private static string GetCell(string[] cells, int index)
        {
            if (cells == null || index < 0 || index >= cells.Length)
                return string.Empty;

            return cells[index] ?? string.Empty;
        }

        private void ResetCounters()
        {
            TotalDataRows       = 0;
            InvalidMobileRows   = 0;
            DuplicateMobileRows = 0;
        }
    }
}
