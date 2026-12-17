using MS_Control;
using MS_Control.MainForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using NZ.General.Business;
using ShareLib.Models.Report;
using ShareLib.Utils;

namespace NZ.General.WinForms.Sms
{
	public partial class FormPeopleMobile : Form_Mother_IRANSans
	{
		#region Logging
		private static readonly log4net.ILog log =
			log4net
				.LogManager
				.GetLogger
					(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
		#endregion

		public FormPeopleMobile()
		{
			InitializeComponent();
			RefreshGrid();
		}

		public IEnumerable<PeopleMobile> People { get; set; }

		private void RefreshGrid()
		{
			try
			{
				var mgr = new ReportManager();
				var list = mgr.GetReport<PeopleMobile>(null,null);

				list = list.Where(x => MobileNumberNormalizer.IsValid(x.Mobile))
					.Select(x => new PeopleMobile
					{
						GroupTitle = x.GroupTitle, 
						Title = x.Title, 
						Mobile = MobileNumberNormalizer.Normalize(x.Mobile)
					}).ToList();

				mS_GridX1.DataSource = list.ToList();
				NsLableCounter.Text = mS_GridX1.RowCount + @" / " + mS_GridX1.GetCheckedRows().Count();
			}
			catch (Exception ex)
			{
				MS_Message.Show("سیستم قادر به ثبت اطلاعات نیست",
					"خطا در ثبت", ex.Message, MessageBoxButtons.OK);
				log.Error(ex);
			}
		}

		private void mS_GridX1_RowCheckStateChanged(object sender, Janus.Windows.GridEX.RowCheckStateChangeEventArgs e)
		{
			NsLableCounter.Text = mS_GridX1.RowCount + @" / " + mS_GridX1.GetCheckedRows().Count();
		}

		private void ms_Save_Click(object sender, EventArgs e)
		{
			People = mS_GridX1.GetCheckedRows().Select(x => x.DataRow as PeopleMobile);
			this.DialogResult = DialogResult.OK;
		}
	}
}
