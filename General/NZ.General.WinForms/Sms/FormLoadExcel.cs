using EasyHttp.Infrastructure;
using MS_Control.MainForms;
using ShareLib.Models;
using ShareLib.Models.Report;
using ShareLib.Utils;
using Stimulsoft.Database;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NZ.General.WinForms.Sms
{
	public partial class FormLoadExcel : Form_Mother_IRANSans
	{
		#region Logging
		private static readonly log4net.ILog log =
			log4net
				.LogManager
				.GetLogger
					(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
		#endregion

		private readonly string _filePath;
		private List<PeopleMobile> _people = new List<PeopleMobile>();

		public IEnumerable<PeopleMobile> People { get; set; }


		public FormLoadExcel(string FilePath)
		{
			_filePath = FilePath;
			InitializeComponent();
		}

		private async Task LoadContacts()
		{
			var reader = new ContactFileReader();
			_people = await reader.ReadAsync(_filePath);
			_people = ContactFileReader.RemoveDuplicateMobiles(_people);
			mS_GridX1.DataSource = _people.ToList();
			NsLableCounter.Text = mS_GridX1.RowCount + @" / " + mS_GridX1.GetCheckedRows().Count();
		}

		private async void FormLoadExcel_Load(object sender, EventArgs e)
		{
			await LoadContacts();
		}

		private void ms_Save_Click(object sender, EventArgs e)
		{
			People = mS_GridX1.GetCheckedRows().Select(x => x.DataRow as PeopleMobile);
			this.DialogResult = DialogResult.OK;
		}

		private void mS_GridX1_RowCheckStateChanged(object sender, Janus.Windows.GridEX.RowCheckStateChangeEventArgs e)
		{
			NsLableCounter.Text = mS_GridX1.RowCount + @" / " + mS_GridX1.GetCheckedRows().Count();
		}
	}
}
