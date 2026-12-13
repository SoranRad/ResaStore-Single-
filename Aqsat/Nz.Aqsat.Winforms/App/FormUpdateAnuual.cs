using MS_Control;
using MS_Control.MainForms;
using Nz.Aqsat.Business;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Nz.Aqsat.Model.Report;

namespace Nz.Aqsat.Winforms.App
{
	public partial class FormUpdateAnuual : Form_Mother_IRANSans
	{
		#region Logging
		private static readonly log4net.ILog log =
			log4net
				.LogManager
				.GetLogger
					(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

		#endregion
		private readonly IEnumerable<long> _ids;

		public FormUpdateAnuual(IEnumerable<long> Ids)
		{
			_ids = Ids;
			InitializeComponent();
		}

		private void ms_Exit_Click(object sender, EventArgs e)
		{
			this.DialogResult = DialogResult.Cancel;
		}

		private void ms_Save_Click(object sender, EventArgs e)
		{
			try
			{
				var mgr = new ReportManager();
				var whereClause = string.Join(" , ", _ids);
				mgr.GetItem<AnnualReportUpdate>(new { AnnualRemember = NzAnnualAlarm.Checked , AnnualRememberDay = (byte)NsAnnualDayAlarm.MS_Decimal}, " ( " +whereClause+ ")");
				new Form_Notify("ذخـیـره سـازی", "اطـلاعـات بـا مـوفـقـیـت ثـبـت شـــد.",
						Form_Notify.FarsiMessageBoxIcon.اضافه)
					.Popup(Form_Notify.Direction_Show.Right_To_Left, 1000);
				this.DialogResult = DialogResult.OK;
			}
			catch (Exception ex)
			{
				log.Error(ex);
				MS_Message.Show("خطا در برنامه", "", ex.Message, MessageBoxButtons.OK);
			}
		}

		private void NzAnnualAlarm_CheckedChanged(object sender, EventArgs e)
		{
			NsAnnualDayAlarm.Enabled = NzAnnualAlarm.Checked;
		}
	}
}
