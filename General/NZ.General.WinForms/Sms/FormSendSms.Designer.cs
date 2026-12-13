namespace NZ.General.WinForms.Sms
{
	partial class FormSendSms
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormSendSms));
			Janus.Windows.GridEX.GridEXLayout mS_GridX1_DesignTimeLayout = new Janus.Windows.GridEX.GridEXLayout();
			this.mS_GridX1 = new MS_Control.Controls.MS_GridX();
			this.NsGroupBoxSmsInfo = new Janus.Windows.EditControls.UIGroupBox();
			this.uiGroupBox1 = new Janus.Windows.EditControls.UIGroupBox();
			this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
			this.NsMobile = new MS_Control.Controls.MS_Button_GridX();
			this.NsName = new MS_Control.Controls.MS_Button_GridX();
			this.mS_Lable_Ex1 = new MS_Control.Controls.MS_Lable_Ex();
			this.mS_Lable_Ex2 = new MS_Control.Controls.MS_Lable_Ex();
			this.NsMessage = new System.Windows.Forms.RichTextBox();
			this.uiGroupBox2 = new Janus.Windows.EditControls.UIGroupBox();
			this.ms_Save = new MS_Control.Controls.MS_Button_GridX();
			this.mS_Button_GridX1 = new MS_Control.Controls.MS_Button_GridX();
			this.mS_Button_GridX2 = new MS_Control.Controls.MS_Button_GridX();
			((System.ComponentModel.ISupportInitialize)(this.mS_GridX1)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.NsGroupBoxSmsInfo)).BeginInit();
			this.NsGroupBoxSmsInfo.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.uiGroupBox1)).BeginInit();
			this.uiGroupBox1.SuspendLayout();
			this.flowLayoutPanel1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.uiGroupBox2)).BeginInit();
			this.uiGroupBox2.SuspendLayout();
			this.SuspendLayout();
			// 
			// mS_GridX1
			// 
			this.mS_GridX1.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
			this.mS_GridX1.AllowRemoveColumns = Janus.Windows.GridEX.InheritableBoolean.True;
			this.mS_GridX1.AlternatingColors = true;
			this.mS_GridX1.AlternatingRowFormatStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
			this.mS_GridX1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
			this.mS_GridX1.BackColor = System.Drawing.Color.WhiteSmoke;
			this.mS_GridX1.BorderStyle = Janus.Windows.GridEX.BorderStyle.RaisedLight3D;
			this.mS_GridX1.BuiltInTextsData = resources.GetString("mS_GridX1.BuiltInTextsData");
			this.mS_GridX1.ColumnAutoResize = true;
			this.mS_GridX1.ColumnSetNavigation = Janus.Windows.GridEX.ColumnSetNavigation.ColumnSet;
			this.mS_GridX1.Cursor = System.Windows.Forms.Cursors.Arrow;
			this.mS_GridX1.DefaultFilterRowComparison = Janus.Windows.GridEX.FilterConditionOperator.Contains;
			mS_GridX1_DesignTimeLayout.LayoutString = resources.GetString("mS_GridX1_DesignTimeLayout.LayoutString");
			this.mS_GridX1.DesignTimeLayout = mS_GridX1_DesignTimeLayout;
			this.mS_GridX1.DynamicFiltering = true;
			this.mS_GridX1.EnterKeyBehavior = Janus.Windows.GridEX.EnterKeyBehavior.None;
			this.mS_GridX1.FilterMode = Janus.Windows.GridEX.FilterMode.Automatic;
			this.mS_GridX1.FilterRowButtonStyle = Janus.Windows.GridEX.FilterRowButtonStyle.ConditionOperatorDropDown;
			this.mS_GridX1.FilterRowFormatStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
			this.mS_GridX1.FilterRowUpdateMode = Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.mS_GridX1.FocusCellDisplayMode = Janus.Windows.GridEX.FocusCellDisplayMode.UseSelectedFormatStyle;
			this.mS_GridX1.FocusStyle = Janus.Windows.GridEX.FocusStyle.Solid;
			this.mS_GridX1.Font = new System.Drawing.Font("IRANSans(Small)", 13F);
			this.mS_GridX1.FrozenColumns = 2;
			this.mS_GridX1.GridLineColor = System.Drawing.Color.Black;
			this.mS_GridX1.GridLines = Janus.Windows.GridEX.GridLines.Vertical;
			this.mS_GridX1.GridLineStyle = Janus.Windows.GridEX.GridLineStyle.Solid;
			this.mS_GridX1.GroupByBoxVisible = false;
			this.mS_GridX1.HeaderFormatStyle.BackColorGradient = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
			this.mS_GridX1.HeaderFormatStyle.ForeColor = System.Drawing.Color.Black;
			this.mS_GridX1.HideSelection = Janus.Windows.GridEX.HideSelection.HighlightInactive;
			this.mS_GridX1.Location = new System.Drawing.Point(495, 1);
			this.mS_GridX1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.mS_GridX1.Name = "mS_GridX1";
			this.mS_GridX1.Office2007ColorScheme = Janus.Windows.GridEX.Office2007ColorScheme.Custom;
			this.mS_GridX1.Office2007CustomColor = System.Drawing.SystemColors.HotTrack;
			this.mS_GridX1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.mS_GridX1.RowHeaderContent = Janus.Windows.GridEX.RowHeaderContent.RowIndex;
			this.mS_GridX1.SelectedFormatStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
			this.mS_GridX1.SelectedFormatStyle.ForeColor = System.Drawing.Color.Black;
			this.mS_GridX1.SelectedInactiveFormatStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
			this.mS_GridX1.SelectionMode = Janus.Windows.GridEX.SelectionMode.MultipleSelectionSameTable;
			this.mS_GridX1.SelectOnExpand = false;
			this.mS_GridX1.Size = new System.Drawing.Size(328, 523);
			this.mS_GridX1.TabIndex = 720;
			this.mS_GridX1.TotalRowFormatStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
			this.mS_GridX1.TotalRowPosition = Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.mS_GridX1.TreeLineColor = System.Drawing.Color.Black;
			this.mS_GridX1.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2007;
			// 
			// NsGroupBoxSmsInfo
			// 
			this.NsGroupBoxSmsInfo.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
			this.NsGroupBoxSmsInfo.BackColor = System.Drawing.Color.Transparent;
			this.NsGroupBoxSmsInfo.BorderColor = System.Drawing.Color.LightBlue;
			this.NsGroupBoxSmsInfo.Controls.Add(this.mS_Button_GridX2);
			this.NsGroupBoxSmsInfo.Controls.Add(this.mS_Button_GridX1);
			this.NsGroupBoxSmsInfo.Location = new System.Drawing.Point(2, 1);
			this.NsGroupBoxSmsInfo.Margin = new System.Windows.Forms.Padding(2);
			this.NsGroupBoxSmsInfo.Name = "NsGroupBoxSmsInfo";
			this.NsGroupBoxSmsInfo.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.NsGroupBoxSmsInfo.Size = new System.Drawing.Size(488, 69);
			this.NsGroupBoxSmsInfo.TabIndex = 817;
			// 
			// uiGroupBox1
			// 
			this.uiGroupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
			this.uiGroupBox1.BackColor = System.Drawing.Color.Transparent;
			this.uiGroupBox1.BorderColor = System.Drawing.Color.LightBlue;
			this.uiGroupBox1.Controls.Add(this.flowLayoutPanel1);
			this.uiGroupBox1.Controls.Add(this.mS_Lable_Ex1);
			this.uiGroupBox1.Controls.Add(this.mS_Lable_Ex2);
			this.uiGroupBox1.Controls.Add(this.NsMessage);
			this.uiGroupBox1.Location = new System.Drawing.Point(2, 74);
			this.uiGroupBox1.Margin = new System.Windows.Forms.Padding(2);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.uiGroupBox1.Size = new System.Drawing.Size(488, 376);
			this.uiGroupBox1.TabIndex = 818;
			// 
			// flowLayoutPanel1
			// 
			this.flowLayoutPanel1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
			this.flowLayoutPanel1.AutoScroll = true;
			this.flowLayoutPanel1.BackColor = System.Drawing.Color.Transparent;
			this.flowLayoutPanel1.Controls.Add(this.NsMobile);
			this.flowLayoutPanel1.Controls.Add(this.NsName);
			this.flowLayoutPanel1.Location = new System.Drawing.Point(8, 317);
			this.flowLayoutPanel1.Margin = new System.Windows.Forms.Padding(10);
			this.flowLayoutPanel1.Name = "flowLayoutPanel1";
			this.flowLayoutPanel1.Padding = new System.Windows.Forms.Padding(5);
			this.flowLayoutPanel1.Size = new System.Drawing.Size(476, 51);
			this.flowLayoutPanel1.TabIndex = 829;
			// 
			// NsMobile
			// 
			this.NsMobile.Cursor = System.Windows.Forms.Cursors.Hand;
			this.NsMobile.FlatBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
			this.NsMobile.Font = new System.Drawing.Font("IRANSans(Small)", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
			this.NsMobile.ImageHorizontalAlignment = Janus.Windows.EditControls.ImageHorizontalAlignment.Far;
			this.NsMobile.Location = new System.Drawing.Point(370, 8);
			this.NsMobile.MS_BorderColor = System.Drawing.Color.SteelBlue;
			this.NsMobile.MS_BorderStyle = System.Windows.Forms.ButtonBorderStyle.Solid;
			this.NsMobile.MS_Change_Border_Color_On_Enter = false;
			this.NsMobile.MS_Change_Color_On_Enter = false;
			this.NsMobile.MS_Enter_Border_Color = System.Drawing.Color.Empty;
			this.NsMobile.MS_Enter_Color = System.Drawing.Color.Empty;
			this.NsMobile.Name = "NsMobile";
			this.NsMobile.Office2007ColorScheme = Janus.Windows.UI.Office2007ColorScheme.Silver;
			this.NsMobile.Office2007CustomColor = System.Drawing.Color.DodgerBlue;
			this.NsMobile.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.NsMobile.ShowFocusRectangle = false;
			this.NsMobile.Size = new System.Drawing.Size(93, 30);
			this.NsMobile.TabIndex = 823;
			this.NsMobile.Tag = "PhoneNumber";
			this.NsMobile.Text = "موبایل";
			this.NsMobile.UseThemes = false;
			this.NsMobile.VisualStyle = Janus.Windows.UI.VisualStyle.Office2007;
			this.NsMobile.WordWrap = false;
			// 
			// NsName
			// 
			this.NsName.Cursor = System.Windows.Forms.Cursors.Hand;
			this.NsName.FlatBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
			this.NsName.Font = new System.Drawing.Font("IRANSans(Small)", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
			this.NsName.ImageHorizontalAlignment = Janus.Windows.EditControls.ImageHorizontalAlignment.Far;
			this.NsName.Location = new System.Drawing.Point(243, 8);
			this.NsName.MS_BorderColor = System.Drawing.Color.SteelBlue;
			this.NsName.MS_BorderStyle = System.Windows.Forms.ButtonBorderStyle.Solid;
			this.NsName.MS_Change_Border_Color_On_Enter = false;
			this.NsName.MS_Change_Color_On_Enter = false;
			this.NsName.MS_Enter_Border_Color = System.Drawing.Color.Empty;
			this.NsName.MS_Enter_Color = System.Drawing.Color.Empty;
			this.NsName.Name = "NsName";
			this.NsName.Office2007ColorScheme = Janus.Windows.UI.Office2007ColorScheme.Silver;
			this.NsName.Office2007CustomColor = System.Drawing.Color.DodgerBlue;
			this.NsName.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.NsName.ShowFocusRectangle = false;
			this.NsName.Size = new System.Drawing.Size(121, 30);
			this.NsName.TabIndex = 823;
			this.NsName.Tag = "NAME";
			this.NsName.Text = "نام و نام خانوادگی";
			this.NsName.UseThemes = false;
			this.NsName.VisualStyle = Janus.Windows.UI.VisualStyle.Office2007;
			this.NsName.WordWrap = false;
			// 
			// mS_Lable_Ex1
			// 
			this.mS_Lable_Ex1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
			this.mS_Lable_Ex1.AutoSize = true;
			this.mS_Lable_Ex1.BackColor = System.Drawing.Color.Transparent;
			this.mS_Lable_Ex1.Font = new System.Drawing.Font("IRANSans(Small)", 13F);
			this.mS_Lable_Ex1.Location = new System.Drawing.Point(194, 287);
			this.mS_Lable_Ex1.MS_BorderColor = System.Drawing.Color.Tan;
			this.mS_Lable_Ex1.MS_BorderStyle = System.Windows.Forms.ButtonBorderStyle.None;
			this.mS_Lable_Ex1.MS_Color_End = System.Drawing.Color.Empty;
			this.mS_Lable_Ex1.MS_Color_Start = System.Drawing.Color.Empty;
			this.mS_Lable_Ex1.Name = "mS_Lable_Ex1";
			this.mS_Lable_Ex1.Size = new System.Drawing.Size(293, 23);
			this.mS_Lable_Ex1.TabIndex = 828;
			this.mS_Lable_Ex1.Text = "متغیرهایی که در  متن پیامک می توانید استفاده کنید :";
			this.mS_Lable_Ex1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			// 
			// mS_Lable_Ex2
			// 
			this.mS_Lable_Ex2.Anchor = System.Windows.Forms.AnchorStyles.Top;
			this.mS_Lable_Ex2.AutoSize = true;
			this.mS_Lable_Ex2.BackColor = System.Drawing.Color.Transparent;
			this.mS_Lable_Ex2.Font = new System.Drawing.Font("IRANSans(Small)", 13F);
			this.mS_Lable_Ex2.Location = new System.Drawing.Point(262, 12);
			this.mS_Lable_Ex2.MS_BorderColor = System.Drawing.Color.Tan;
			this.mS_Lable_Ex2.MS_BorderStyle = System.Windows.Forms.ButtonBorderStyle.None;
			this.mS_Lable_Ex2.MS_Color_End = System.Drawing.Color.Empty;
			this.mS_Lable_Ex2.MS_Color_Start = System.Drawing.Color.Empty;
			this.mS_Lable_Ex2.Name = "mS_Lable_Ex2";
			this.mS_Lable_Ex2.Size = new System.Drawing.Size(214, 23);
			this.mS_Lable_Ex2.TabIndex = 827;
			this.mS_Lable_Ex2.Text = "قالب پیامک برای مانده حساب شخض :";
			this.mS_Lable_Ex2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			// 
			// NsMessage
			// 
			this.NsMessage.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
			this.NsMessage.Location = new System.Drawing.Point(6, 41);
			this.NsMessage.Name = "NsMessage";
			this.NsMessage.Size = new System.Drawing.Size(475, 243);
			this.NsMessage.TabIndex = 826;
			this.NsMessage.Text = "";
			// 
			// uiGroupBox2
			// 
			this.uiGroupBox2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
			this.uiGroupBox2.BackColor = System.Drawing.Color.Transparent;
			this.uiGroupBox2.BorderColor = System.Drawing.Color.LightBlue;
			this.uiGroupBox2.Controls.Add(this.ms_Save);
			this.uiGroupBox2.Location = new System.Drawing.Point(3, 452);
			this.uiGroupBox2.Margin = new System.Windows.Forms.Padding(2);
			this.uiGroupBox2.Name = "uiGroupBox2";
			this.uiGroupBox2.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.uiGroupBox2.Size = new System.Drawing.Size(487, 69);
			this.uiGroupBox2.TabIndex = 819;
			// 
			// ms_Save
			// 
			this.ms_Save.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
			this.ms_Save.Cursor = System.Windows.Forms.Cursors.Hand;
			this.ms_Save.FlatBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
			this.ms_Save.Font = new System.Drawing.Font("IRANSans(Small)", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
			this.ms_Save.Image = ((System.Drawing.Image)(resources.GetObject("ms_Save.Image")));
			this.ms_Save.ImageHorizontalAlignment = Janus.Windows.EditControls.ImageHorizontalAlignment.Far;
			this.ms_Save.ImageSize = new System.Drawing.Size(32, 32);
			this.ms_Save.Location = new System.Drawing.Point(16, 19);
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
			this.ms_Save.Size = new System.Drawing.Size(126, 35);
			this.ms_Save.TabIndex = 1;
			this.ms_Save.Text = "ارسال پیامک";
			this.ms_Save.TextHorizontalAlignment = Janus.Windows.EditControls.TextAlignment.Near;
			this.ms_Save.UseThemes = false;
			this.ms_Save.VisualStyle = Janus.Windows.UI.VisualStyle.Office2007;
			this.ms_Save.WordWrap = false;
			// 
			// mS_Button_GridX1
			// 
			this.mS_Button_GridX1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
			this.mS_Button_GridX1.Cursor = System.Windows.Forms.Cursors.Hand;
			this.mS_Button_GridX1.FlatBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
			this.mS_Button_GridX1.Font = new System.Drawing.Font("IRANSans(Small)", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
			this.mS_Button_GridX1.Image = global::MS_Resource.GlobalResources.excel;
			this.mS_Button_GridX1.ImageHorizontalAlignment = Janus.Windows.EditControls.ImageHorizontalAlignment.Far;
			this.mS_Button_GridX1.Location = new System.Drawing.Point(251, 21);
			this.mS_Button_GridX1.MS_BorderColor = System.Drawing.Color.SteelBlue;
			this.mS_Button_GridX1.MS_BorderStyle = System.Windows.Forms.ButtonBorderStyle.Solid;
			this.mS_Button_GridX1.MS_Change_Border_Color_On_Enter = false;
			this.mS_Button_GridX1.MS_Change_Color_On_Enter = false;
			this.mS_Button_GridX1.MS_Enter_Border_Color = System.Drawing.Color.Empty;
			this.mS_Button_GridX1.MS_Enter_Color = System.Drawing.Color.Empty;
			this.mS_Button_GridX1.Name = "mS_Button_GridX1";
			this.mS_Button_GridX1.Office2007ColorScheme = Janus.Windows.UI.Office2007ColorScheme.Custom;
			this.mS_Button_GridX1.Office2007CustomColor = System.Drawing.Color.CadetBlue;
			this.mS_Button_GridX1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.mS_Button_GridX1.ShowFocusRectangle = false;
			this.mS_Button_GridX1.Size = new System.Drawing.Size(230, 35);
			this.mS_Button_GridX1.TabIndex = 2;
			this.mS_Button_GridX1.Text = "دریافت از فایل اکسل یا فایل CSV";
			this.mS_Button_GridX1.TextHorizontalAlignment = Janus.Windows.EditControls.TextAlignment.Near;
			this.mS_Button_GridX1.UseThemes = false;
			this.mS_Button_GridX1.VisualStyle = Janus.Windows.UI.VisualStyle.Office2007;
			this.mS_Button_GridX1.WordWrap = false;
			// 
			// mS_Button_GridX2
			// 
			this.mS_Button_GridX2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
			this.mS_Button_GridX2.Cursor = System.Windows.Forms.Cursors.Hand;
			this.mS_Button_GridX2.FlatBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
			this.mS_Button_GridX2.Font = new System.Drawing.Font("IRANSans(Small)", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
			this.mS_Button_GridX2.Image = global::MS_Resource.GlobalResources.Negin__1_1;
			this.mS_Button_GridX2.ImageHorizontalAlignment = Janus.Windows.EditControls.ImageHorizontalAlignment.Far;
			this.mS_Button_GridX2.Location = new System.Drawing.Point(9, 21);
			this.mS_Button_GridX2.MS_BorderColor = System.Drawing.Color.SteelBlue;
			this.mS_Button_GridX2.MS_BorderStyle = System.Windows.Forms.ButtonBorderStyle.Solid;
			this.mS_Button_GridX2.MS_Change_Border_Color_On_Enter = false;
			this.mS_Button_GridX2.MS_Change_Color_On_Enter = false;
			this.mS_Button_GridX2.MS_Enter_Border_Color = System.Drawing.Color.Empty;
			this.mS_Button_GridX2.MS_Enter_Color = System.Drawing.Color.Empty;
			this.mS_Button_GridX2.Name = "mS_Button_GridX2";
			this.mS_Button_GridX2.Office2007ColorScheme = Janus.Windows.UI.Office2007ColorScheme.Custom;
			this.mS_Button_GridX2.Office2007CustomColor = System.Drawing.Color.DodgerBlue;
			this.mS_Button_GridX2.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.mS_Button_GridX2.ShowFocusRectangle = false;
			this.mS_Button_GridX2.Size = new System.Drawing.Size(170, 35);
			this.mS_Button_GridX2.TabIndex = 2;
			this.mS_Button_GridX2.Text = " دریافت لیست مشتریان ";
			this.mS_Button_GridX2.TextHorizontalAlignment = Janus.Windows.EditControls.TextAlignment.Near;
			this.mS_Button_GridX2.UseThemes = false;
			this.mS_Button_GridX2.VisualStyle = Janus.Windows.UI.VisualStyle.Office2007;
			this.mS_Button_GridX2.WordWrap = false;
			// 
			// FormSendSms
			// 
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			this.ClientSize = new System.Drawing.Size(824, 525);
			this.Controls.Add(this.uiGroupBox2);
			this.Controls.Add(this.uiGroupBox1);
			this.Controls.Add(this.NsGroupBoxSmsInfo);
			this.Controls.Add(this.mS_GridX1);
			this.Font = new System.Drawing.Font("IRANSans(Small) Medium", 13F);
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "FormSendSms";
			this.Text = "ارسال پیامک";
			((System.ComponentModel.ISupportInitialize)(this.mS_GridX1)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.NsGroupBoxSmsInfo)).EndInit();
			this.NsGroupBoxSmsInfo.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.uiGroupBox1)).EndInit();
			this.uiGroupBox1.ResumeLayout(false);
			this.uiGroupBox1.PerformLayout();
			this.flowLayoutPanel1.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.uiGroupBox2)).EndInit();
			this.uiGroupBox2.ResumeLayout(false);
			this.ResumeLayout(false);

		}

		#endregion

		private MS_Control.Controls.MS_GridX mS_GridX1;
		private Janus.Windows.EditControls.UIGroupBox NsGroupBoxSmsInfo;
		private Janus.Windows.EditControls.UIGroupBox uiGroupBox1;
		private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
		private MS_Control.Controls.MS_Button_GridX NsMobile;
		private MS_Control.Controls.MS_Button_GridX NsName;
		private MS_Control.Controls.MS_Lable_Ex mS_Lable_Ex1;
		private MS_Control.Controls.MS_Lable_Ex mS_Lable_Ex2;
		private System.Windows.Forms.RichTextBox NsMessage;
		private Janus.Windows.EditControls.UIGroupBox uiGroupBox2;
		private MS_Control.Controls.MS_Button_GridX ms_Save;
		private MS_Control.Controls.MS_Button_GridX mS_Button_GridX1;
		private MS_Control.Controls.MS_Button_GridX mS_Button_GridX2;
	}
}