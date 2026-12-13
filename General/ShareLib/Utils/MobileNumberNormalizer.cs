using System;
using System.Text;

namespace ShareLib.Utils
{
    /// <summary>
    /// نرمال‌سازی و اعتبارسنجی شماره موبایل ایرانی.
    /// خروجی معتبر همیشه به شکل 09XXXXXXXXX است.
    /// </summary>
    public static class MobileNumberNormalizer
    {
        public const int    NormalizedLength  = 11;
        public const string NormalizedPrefix  = "09";

        /// <summary>
        /// شماره را به شکل استاندارد 09XXXXXXXXX برمی‌گرداند و اگر شماره معتبر نباشد null می‌دهد.
        /// ارقام فارسی/عربی، فاصله، خط تیره، پرانتز و پیشوندهای +98 / 0098 / 98 / 098 پذیرفته می‌شوند.
        /// </summary>
        public static string Normalize(string raw)
        {
            if (string.IsNullOrEmpty(raw))
                return null;

            string digits = ExtractDigits(raw);
            if (digits.Length == 0)
                return null;

            // 0098 914 870 2984  /  0098 0914 870 2984
            if (digits.StartsWith("0098", StringComparison.Ordinal))
                digits = digits.Substring(4);
            // 98 914 870 2984  /  98 0914 870 2984
            else if (digits.StartsWith("98", StringComparison.Ordinal) &&
                     (digits.Length == 12 || digits.Length == 13))
                digits = digits.Substring(2);

            // 098 914 870 2984
            if (digits.Length == 13 && digits.StartsWith("098", StringComparison.Ordinal))
                digits = "0" + digits.Substring(3);

            // 914 870 2984
            if (digits.Length == 10 && digits[0] == '9')
                digits = "0" + digits;

            if (digits.Length != NormalizedLength)
                return null;

            if (!digits.StartsWith(NormalizedPrefix, StringComparison.Ordinal))
                return null;

            for (int i = 0; i < digits.Length; i++)
            {
                if (digits[i] < '0' || digits[i] > '9')
                    return null;
            }

            return digits;
        }

        /// <summary>
        /// آیا شماره (در هر شکلی) یک موبایل ایرانی معتبر است؟
        /// </summary>
        public static bool IsValid(string raw)
        {
            return Normalize(raw) != null;
        }

        /// <summary>
        /// فقط ارقام را جدا می‌کند و ارقام فارسی و عربی را هم به انگلیسی تبدیل می‌کند.
        /// </summary>
        private static string ExtractDigits(string raw)
        {
            var builder = new StringBuilder(raw.Length);
            for (int i = 0; i < raw.Length; i++)
            {
                char c = raw[i];

                if (c >= '0' && c <= '9')
                    builder.Append(c);
                else if (c >= '\u06F0' && c <= '\u06F9')      // ۰ تا ۹
                    builder.Append((char)('0' + (c - '\u06F0')));
                else if (c >= '\u0660' && c <= '\u0669')      // ٠ تا ٩
                    builder.Append((char)('0' + (c - '\u0660')));
            }

            return builder.ToString();
        }
    }
}
