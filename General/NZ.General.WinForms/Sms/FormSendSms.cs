using MS_Control.Controls;
using MS_Control.MainForms;
using ShareLib.Models.Report;
using ShareLib.Utils;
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
using MS_Control;

namespace NZ.General.WinForms.Sms
{
	public partial class FormSendSms : Form_Mother_IRANSans
	{
		private List<PeopleMobile> _people = new List<PeopleMobile>();
		private Messaging msg = new Messaging();
		public FormSendSms()
		{
			InitializeComponent();
		}

		private void RefreshGrid()
		{
			_people						= ContactFileReader.RemoveDuplicateMobiles(_people);
			NsGridPeople.DataSource		= _people.ToList();
			NsLableCounter.Text			= _people.Count.ToString();
		}

		private bool IsOK()
		{
			if (NsMessage.TextLength == 0 || string.IsNullOrWhiteSpace(NsMessage.Text))
			{
				MS_Message.Show("متن پیامک را وارد کنید.");
				NsMessage.Focus();
				mS_Notify1.Show(NsMessage);
				return false;
			}

			if (!NsGridPeople.GetCheckedRows().Any())
			{
				MS_Message.Show("یک یا چند پیامک را وارد کنید..");

				NsGridPeople.Focus();
				mS_Notify1.Show(NsGridPeople);
				return false;
			}
			return true;
		}


		private void NsPeopleMobile_Click(object sender, EventArgs e)
		{
			var frm  = new FormPeopleMobile();
			var r = frm.ShowDialog(this);

			if (r == DialogResult.OK && frm.People?.Any() == true)
			{
				_people.AddRange(frm.People);
				RefreshGrid();
			}
		}

		private void NsExcel_Click(object sender, EventArgs e)
		{
			var r = openFileDialog1.ShowDialog(this);
			if(r!=DialogResult.OK)
				return;

			var frm = new FormLoadExcel(openFileDialog1.FileName);

			r = frm.ShowDialog(this);
			if (r == DialogResult.OK)
			{
				_people.AddRange(frm.People);
				RefreshGrid();
			}
		}

		private void NsGridPeople_RowCheckStateChanged(object sender, Janus.Windows.GridEX.RowCheckStateChangeEventArgs e)
		{
			NsLableCounter.Text = NsGridPeople.RowCount + @" / " + NsGridPeople.GetCheckedRows().Count();

		}
		private void ButtonVariables_Click(object sender, EventArgs e)
		{
			var btn = sender as MS_Button_GridX;
			NsMessage.SelectedText = "#" + btn.Tag.ToString() + "#";
		}

		private async void ms_Save_Click(object sender, EventArgs e)
		{
			if (!IsOK())
				return;
			ms_Save.SafeSetProperty(nameof(ms_Save.Enabled), false);
			NsLoading.SafeSetProperty(nameof(NsLoading.Visible), true);


			NsLoading.SafeSetProperty(nameof(NsLoading.Visible), false);
			ms_Save.SafeSetProperty(nameof(ms_Save.Enabled), true);

		}
	}
}
