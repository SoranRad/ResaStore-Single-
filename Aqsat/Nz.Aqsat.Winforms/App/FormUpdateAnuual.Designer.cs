namespace Nz.Aqsat.Winforms.App
{
	partial class FormUpdateAnuual
	{
		/// <summary>
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Windows Form Designer generated code

		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			this.Tab_Control_Main = new Janus.Windows.UI.Tab.UITab();
			this.uiTabPage12 = new Janus.Windows.UI.Tab.UITabPage();
			this.uiGroupBox1 = new Janus.Windows.EditControls.UIGroupBox();
			this.Panel_Foother = new MS_Control.Controls.MS_Panel();
			this.ms_Save = new MS_Control.Controls.MS_Button_GridX();
			this.ms_Exit = new MS_Control.Controls.MS_Button_GridX();
			this.NsAnnualDayAlarm = new MS_Control.Controls.MS_NumericTextBox();
			this.NzAnnualAlarm = new MS_Control.Controls.MS_CheckBox();
			((System.ComponentModel.ISupportInitialize)(this.Tab_Control_Main)).BeginInit();
			this.Tab_Control_Main.SuspendLayout();
			this.uiTabPage12.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.uiGroupBox1)).BeginInit();
			this.uiGroupBox1.SuspendLayout();
			this.Panel_Foother.SuspendLayout();
			this.SuspendLayout();
			// 
			// Tab_Control_Main
			// 
			this.Tab_Control_Main.BackColor = System.Drawing.Color.Transparent;
			this.Tab_Control_Main.Dock = System.Windows.Forms.DockStyle.Fill;
			this.Tab_Control_Main.Font = new System.Drawing.Font("IRANSans(Small) Medium", 12F);
			this.Tab_Control_Main.Location = new System.Drawing.Point(0, 0);
			this.Tab_Control_Main.MultiLine = true;
			this.Tab_Control_Main.Name = "Tab_Control_Main";
			this.Tab_Control_Main.Office2007CustomColor = System.Drawing.Color.Transparent;
			this.Tab_Control_Main.ShowFocusRectangle = false;
			this.Tab_Control_Main.Size = new System.Drawing.Size(564, 111);
			this.Tab_Control_Main.TabIndex = 2;
			this.Tab_Control_Main.TabPages.AddRange(new Janus.Windows.UI.Tab.UITabPage[] {
            this.uiTabPage12});
			this.Tab_Control_Main.TabsStateStyles.DisabledFormatStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
			this.Tab_Control_Main.TabsStateStyles.DisabledFormatStyle.BackColorGradient = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
			this.Tab_Control_Main.TabsStateStyles.FormatStyle.BackColor = System.Drawing.Color.PowderBlue;
			this.Tab_Control_Main.TabsStateStyles.SelectedFormatStyle.BackColor = System.Drawing.Color.Gold;
			this.Tab_Control_Main.TabsStateStyles.SelectedFormatStyle.Font = new System.Drawing.Font("IRANSans(Small) Medium", 13F);
			this.Tab_Control_Main.TabStripAlignment = Janus.Windows.UI.Tab.TabStripAlignment.Right;
			this.Tab_Control_Main.TextOrientation = Janus.Windows.UI.Tab.TextOrientation.Vertical;
			this.Tab_Control_Main.UseThemes = false;
			this.Tab_Control_Main.VisualStyle = Janus.Windows.UI.Tab.TabVisualStyle.Office2003;
			// 
			// uiTabPage12
			// 
			this.uiTabPage12.Controls.Add(this.uiGroupBox1);
			this.uiTabPage12.Location = new System.Drawing.Point(1, 1);
			this.uiTabPage12.Name = "uiTabPage12";
			this.uiTabPage12.PanelFormatStyle.Alpha = 70;
			this.uiTabPage12.PanelFormatStyle.BackColor = System.Drawing.Color.SkyBlue;
			this.uiTabPage12.PanelFormatStyle.BackColorAlphaMode = Janus.Windows.UI.AlphaMode.UseAlpha;
			this.uiTabPage12.PanelFormatStyle.BackgroundGradientMode = Janus.Windows.UI.BackgroundGradientMode.Vertical;
			this.uiTabPage12.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.uiTabPage12.Size = new System.Drawing.Size(532, 109);
			this.uiTabPage12.TabStop = true;
			this.uiTabPage12.Text = "اطلاعات";
			// 
			// uiGroupBox1
			// 
			this.uiGroupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
			this.uiGroupBox1.BackColor = System.Drawing.Color.Transparent;
			this.uiGroupBox1.BorderColor = System.Drawing.Color.LightBlue;
			this.uiGroupBox1.Controls.Add(this.NsAnnualDayAlarm);
			this.uiGroupBox1.Controls.Add(this.NzAnnualAlarm);
			this.uiGroupBox1.Location = new System.Drawing.Point(11, 10);
			this.uiGroupBox1.Margin = new System.Windows.Forms.Padding(2);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new System.Drawing.Size(511, 88);
			this.uiGroupBox1.TabIndex = 0;
			// 
			// Panel_Foother
			// 
			this.Panel_Foother.Controls.Add(this.ms_Save);
			this.Panel_Foother.Controls.Add(this.ms_Exit);
			this.Panel_Foother.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.Panel_Foother.Location = new System.Drawing.Point(0, 111);
			this.Panel_Foother.MS_BorderColor = System.Drawing.Color.DarkGray;
			this.Panel_Foother.MS_BorderStyle = System.Windows.Forms.ButtonBorderStyle.Solid;
			this.Panel_Foother.MS_Color_End = System.Drawing.Color.Gainsboro;
			this.Panel_Foother.MS_Color_Start = System.Drawing.Color.WhiteSmoke;
			this.Panel_Foother.Name = "Panel_Foother";
			this.Panel_Foother.Size = new System.Drawing.Size(564, 47);
			this.Panel_Foother.TabIndex = 3;
			// 
			// ms_Save
			// 
			this.ms_Save.Cursor = System.Windows.Forms.Cursors.Hand;
			this.ms_Save.FlatBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
			this.ms_Save.Font = new System.Drawing.Font("IRANSans(Small)", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
			this.ms_Save.Image = global::MS_Resource.GlobalResources._ms_Save;
			this.ms_Save.ImageHorizontalAlignment = Janus.Windows.EditControls.ImageHorizontalAlignment.Far;
			this.ms_Save.Location = new System.Drawing.Point(6, 8);
			this.ms_Save.MS_BorderColor = System.Drawing.Color.SteelBlue;
			this.ms_Save.MS_BorderStyle = System.Windows.Forms.ButtonBorderStyle.Solid;
			this.ms_Save.MS_Change_Border_Color_On_Enter = false;
			this.ms_Save.MS_Change_Color_On_Enter = false;
			this.ms_Save.MS_Enter_Border_Color = System.Drawing.Color.Empty;
			this.ms_Save.MS_Enter_Color = System.Drawing.Color.Empty;
			this.ms_Save.Name = "ms_Save";
			this.ms_Save.Office2007ColorScheme = Janus.Windows.UI.Office2007ColorScheme.Custom;
			this.ms_Save.Office2007CustomColor = System.Drawing.Color.DodgerBlue;
			this.ms_Save.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.ms_Save.ShowFocusRectangle = false;
			this.ms_Save.Size = new System.Drawing.Size(103, 30);
			this.ms_Save.TabIndex = 0;
			this.ms_Save.Text = "ثـبــت   [F2]";
			this.ms_Save.TextHorizontalAlignment = Janus.Windows.EditControls.TextAlignment.Near;
			this.ms_Save.UseThemes = false;
			this.ms_Save.VisualStyle = Janus.Windows.UI.VisualStyle.Office2007;
			this.ms_Save.WordWrap = false;
			this.ms_Save.Click += new System.EventHandler(this.ms_Save_Click);
			// 
			// ms_Exit
			// 
			this.ms_Exit.Cursor = System.Windows.Forms.Cursors.Hand;
			this.ms_Exit.FlatBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
			this.ms_Exit.Font = new System.Drawing.Font("IRANSans(Small)", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
			this.ms_Exit.Image = global::MS_Resource.GlobalResources._ms_Back;
			this.ms_Exit.ImageHorizontalAlignment = Janus.Windows.EditControls.ImageHorizontalAlignment.Far;
			this.ms_Exit.Location = new System.Drawing.Point(119, 8);
			this.ms_Exit.MS_BorderColor = System.Drawing.Color.SteelBlue;
			this.ms_Exit.MS_BorderStyle = System.Windows.Forms.ButtonBorderStyle.Solid;
			this.ms_Exit.MS_Change_Border_Color_On_Enter = false;
			this.ms_Exit.MS_Change_Color_On_Enter = false;
			this.ms_Exit.MS_Enter_Border_Color = System.Drawing.Color.Empty;
			this.ms_Exit.MS_Enter_Color = System.Drawing.Color.Empty;
			this.ms_Exit.Name = "ms_Exit";
			this.ms_Exit.Office2007ColorScheme = Janus.Windows.UI.Office2007ColorScheme.Custom;
			this.ms_Exit.Office2007CustomColor = System.Drawing.Color.DodgerBlue;
			this.ms_Exit.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.ms_Exit.ShowFocusRectangle = false;
			this.ms_Exit.Size = new System.Drawing.Size(129, 30);
			this.ms_Exit.TabIndex = 1;
			this.ms_Exit.Text = "انــصــراف   [Esc]";
			this.ms_Exit.TextHorizontalAlignment = Janus.Windows.EditControls.TextAlignment.Near;
			this.ms_Exit.UseThemes = false;
			this.ms_Exit.VisualStyle = Janus.Windows.UI.VisualStyle.Office2007;
			this.ms_Exit.WordWrap = false;
			this.ms_Exit.Click += new System.EventHandler(this.ms_Exit_Click);
			// 
			// NsAnnualDayAlarm
			// 
			this.NsAnnualDayAlarm.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
			this.NsAnnualDayAlarm.ButtonFont = new System.Drawing.Font("IRANSans(Small)", 13F, System.Drawing.FontStyle.Bold);
			this.NsAnnualDayAlarm.DigitGroup = false;
			this.NsAnnualDayAlarm.Enabled = false;
			this.NsAnnualDayAlarm.Font = new System.Drawing.Font("IRANSans(Small)", 13F);
			this.NsAnnualDayAlarm.Location = new System.Drawing.Point(221, 30);
			this.NsAnnualDayAlarm.MaxLength = 2;
			this.NsAnnualDayAlarm.Mode = MS_Control.Controls.MS_NumericTextBox.TextBoxMode.IntNumber;
			this.NsAnnualDayAlarm.MS_BorderColor = System.Drawing.Color.SteelBlue;
			this.NsAnnualDayAlarm.MS_BorderStyle = System.Windows.Forms.ButtonBorderStyle.Solid;
			this.NsAnnualDayAlarm.MS_Change_Border_Color_On_Enter = true;
			this.NsAnnualDayAlarm.MS_Change_Color_On_Enter = true;
			this.NsAnnualDayAlarm.MS_Enter_Border_Color = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
			this.NsAnnualDayAlarm.MS_Enter_Color = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
			this.NsAnnualDayAlarm.MS_Exit_By_Down = true;
			this.NsAnnualDayAlarm.MS_Exit_By_Enter = true;
			this.NsAnnualDayAlarm.MS_Exit_By_Up = true;
			this.NsAnnualDayAlarm.MS_Is_Negative = false;
			this.NsAnnualDayAlarm.MS_Last_Control = null;
			this.NsAnnualDayAlarm.MS_Next_Control = null;
			this.NsAnnualDayAlarm.Name = "NsAnnualDayAlarm";
			this.NsAnnualDayAlarm.Size = new System.Drawing.Size(32, 29);
			this.NsAnnualDayAlarm.TabIndex = 19;
			this.NsAnnualDayAlarm.Text = "0";
			this.NsAnnualDayAlarm.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center;
			// 
			// NzAnnualAlarm
			// 
			this.NzAnnualAlarm.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
			this.NzAnnualAlarm.BackColor = System.Drawing.Color.Transparent;
			this.NzAnnualAlarm.Cursor = System.Windows.Forms.Cursors.Hand;
			this.NzAnnualAlarm.Font = new System.Drawing.Font("IRANSans(Small)", 13F);
			this.NzAnnualAlarm.FormatStyle.Font = new System.Drawing.Font("IRANSans(Small)", 13F);
			this.NzAnnualAlarm.Location = new System.Drawing.Point(23, 30);
			this.NzAnnualAlarm.Margin = new System.Windows.Forms.Padding(7, 21, 7, 21);
			this.NzAnnualAlarm.MS_BorderColor = System.Drawing.Color.RoyalBlue;
			this.NzAnnualAlarm.MS_BorderStyle = System.Windows.Forms.ButtonBorderStyle.Solid;
			this.NzAnnualAlarm.MS_Change_Border_Color_On_Enter = true;
			this.NzAnnualAlarm.MS_Change_Color_On_Checked = true;
			this.NzAnnualAlarm.MS_Change_Color_On_Enter = true;
			this.NzAnnualAlarm.MS_Checked_Color = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
			this.NzAnnualAlarm.MS_Enter_Border_Color = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
			this.NzAnnualAlarm.MS_Enter_Color = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
			this.NzAnnualAlarm.MS_Exit_By_Down = true;
			this.NzAnnualAlarm.MS_Exit_By_Enter = true;
			this.NzAnnualAlarm.MS_Exit_By_Up = true;
			this.NzAnnualAlarm.MS_Last_Control = null;
			this.NzAnnualAlarm.MS_Next_Control = null;
			this.NzAnnualAlarm.MS_UnChecked_Color = System.Drawing.Color.Transparent;
			this.NzAnnualAlarm.Name = "NzAnnualAlarm";
			this.NzAnnualAlarm.ShowFocusRectangle = false;
			this.NzAnnualAlarm.Size = new System.Drawing.Size(451, 29);
			this.NzAnnualAlarm.TabIndex = 18;
			this.NzAnnualAlarm.TabStop = false;
			this.NzAnnualAlarm.Text = "  اقساط را برای سال آینده  یادآوری کن           روز قبل از سررسید هشدار صادر شود." +
    "";
			this.NzAnnualAlarm.ToolTipText = "تولید خودکار شماره سریال";
			this.NzAnnualAlarm.VisualStyle = Janus.Windows.UI.VisualStyle.Office2003;
			this.NzAnnualAlarm.CheckedChanged += new System.EventHandler(this.NzAnnualAlarm_CheckedChanged);
			// 
			// FormUpdateAnuual
			// 
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			this.ClientSize = new System.Drawing.Size(564, 158);
			this.Controls.Add(this.Tab_Control_Main);
			this.Controls.Add(this.Panel_Foother);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "FormUpdateAnuual";
			this.Text = "بروز رسانی دسته ای سالانه اقساط";
			((System.ComponentModel.ISupportInitialize)(this.Tab_Control_Main)).EndInit();
			this.Tab_Control_Main.ResumeLayout(false);
			this.uiTabPage12.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.uiGroupBox1)).EndInit();
			this.uiGroupBox1.ResumeLayout(false);
			this.uiGroupBox1.PerformLayout();
			this.Panel_Foother.ResumeLayout(false);
			this.ResumeLayout(false);

		}

		#endregion

		private Janus.Windows.UI.Tab.UITab Tab_Control_Main;
		private Janus.Windows.UI.Tab.UITabPage uiTabPage12;
		private Janus.Windows.EditControls.UIGroupBox uiGroupBox1;
		private MS_Control.Controls.MS_Panel Panel_Foother;
		private MS_Control.Controls.MS_Button_GridX ms_Save;
		private MS_Control.Controls.MS_Button_GridX ms_Exit;
		private MS_Control.Controls.MS_NumericTextBox NsAnnualDayAlarm;
		private MS_Control.Controls.MS_CheckBox NzAnnualAlarm;
	}
}