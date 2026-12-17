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
			Janus.Windows.GridEX.GridEXLayout NsGridPeople_DesignTimeLayout = new Janus.Windows.GridEX.GridEXLayout();
			this.NsGridPeople = new MS_Control.Controls.MS_GridX();
			this.NsGroupBoxSmsInfo = new Janus.Windows.EditControls.UIGroupBox();
			this.NsPeopleMobile = new MS_Control.Controls.MS_Button_GridX();
			this.NsExcel = new MS_Control.Controls.MS_Button_GridX();
			this.uiGroupBox1 = new Janus.Windows.EditControls.UIGroupBox();
			this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
			this.NsMobile = new MS_Control.Controls.MS_Button_GridX();
			this.NsName = new MS_Control.Controls.MS_Button_GridX();
			this.mS_Lable_Ex1 = new MS_Control.Controls.MS_Lable_Ex();
			this.mS_Lable_Ex2 = new MS_Control.Controls.MS_Lable_Ex();
			this.NsMessage = new System.Windows.Forms.RichTextBox();
			this.uiGroupBox2 = new Janus.Windows.EditControls.UIGroupBox();
			this.ms_Save = new MS_Control.Controls.MS_Button_GridX();
			this.NsLableCounter = new MS_Control.Controls.MS_Lable_Ex();
			this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
			this.mS_Notify1 = new MS_Control.Controls.MS_Notify();
			this.NsLoading = new System.Windows.Forms.PictureBox();
			((System.ComponentModel.ISupportInitialize)(this.NsGridPeople)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.NsGroupBoxSmsInfo)).BeginInit();
			this.NsGroupBoxSmsInfo.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.uiGroupBox1)).BeginInit();
			this.uiGroupBox1.SuspendLayout();
			this.flowLayoutPanel1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.uiGroupBox2)).BeginInit();
			this.uiGroupBox2.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.NsLoading)).BeginInit();
			this.SuspendLayout();
			// 
			// NsGridPeople
			// 
			this.NsGridPeople.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
			this.NsGridPeople.AllowRemoveColumns = Janus.Windows.GridEX.InheritableBoolean.True;
			this.NsGridPeople.AlternatingColors = true;
			this.NsGridPeople.AlternatingRowFormatStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
			this.NsGridPeople.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
			this.NsGridPeople.BackColor = System.Drawing.Color.WhiteSmoke;
			this.NsGridPeople.BorderStyle = Janus.Windows.GridEX.BorderStyle.RaisedLight3D;
			this.NsGridPeople.BuiltInTextsData = resources.GetString("NsGridPeople.BuiltInTextsData");
			this.NsGridPeople.ColumnAutoResize = true;
			this.NsGridPeople.ColumnSetNavigation = Janus.Windows.GridEX.ColumnSetNavigation.ColumnSet;
			this.NsGridPeople.Cursor = System.Windows.Forms.Cursors.Arrow;
			this.NsGridPeople.DefaultFilterRowComparison = Janus.Windows.GridEX.FilterConditionOperator.Contains;
			NsGridPeople_DesignTimeLayout.LayoutString = resources.GetString("NsGridPeople_DesignTimeLayout.LayoutString");
			this.NsGridPeople.DesignTimeLayout = NsGridPeople_DesignTimeLayout;
			this.NsGridPeople.DynamicFiltering = true;
			this.NsGridPeople.EnterKeyBehavior = Janus.Windows.GridEX.EnterKeyBehavior.None;
			this.NsGridPeople.FilterMode = Janus.Windows.GridEX.FilterMode.Automatic;
			this.NsGridPeople.FilterRowButtonStyle = Janus.Windows.GridEX.FilterRowButtonStyle.ConditionOperatorDropDown;
			this.NsGridPeople.FilterRowFormatStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
			this.NsGridPeople.FilterRowUpdateMode = Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
			this.NsGridPeople.FocusCellDisplayMode = Janus.Windows.GridEX.FocusCellDisplayMode.UseSelectedFormatStyle;
			this.NsGridPeople.FocusStyle = Janus.Windows.GridEX.FocusStyle.Solid;
			this.NsGridPeople.Font = new System.Drawing.Font("IRANSans(Small)", 13F);
			this.NsGridPeople.FrozenColumns = 2;
			this.NsGridPeople.GridLineColor = System.Drawing.Color.Black;
			this.NsGridPeople.GridLines = Janus.Windows.GridEX.GridLines.Vertical;
			this.NsGridPeople.GridLineStyle = Janus.Windows.GridEX.GridLineStyle.Solid;
			this.NsGridPeople.GroupByBoxVisible = false;
			this.NsGridPeople.HeaderFormatStyle.BackColorGradient = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
			this.NsGridPeople.HeaderFormatStyle.ForeColor = System.Drawing.Color.Black;
			this.NsGridPeople.HideSelection = Janus.Windows.GridEX.HideSelection.HighlightInactive;
			this.NsGridPeople.Location = new System.Drawing.Point(495, 1);
			this.NsGridPeople.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.NsGridPeople.Name = "NsGridPeople";
			this.NsGridPeople.Office2007ColorScheme = Janus.Windows.GridEX.Office2007ColorScheme.Custom;
			this.NsGridPeople.Office2007CustomColor = System.Drawing.SystemColors.HotTrack;
			this.NsGridPeople.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.NsGridPeople.RowHeaderContent = Janus.Windows.GridEX.RowHeaderContent.RowIndex;
			this.NsGridPeople.SelectedFormatStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
			this.NsGridPeople.SelectedFormatStyle.ForeColor = System.Drawing.Color.Black;
			this.NsGridPeople.SelectedInactiveFormatStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
			this.NsGridPeople.SelectionMode = Janus.Windows.GridEX.SelectionMode.MultipleSelectionSameTable;
			this.NsGridPeople.SelectOnExpand = false;
			this.NsGridPeople.Size = new System.Drawing.Size(328, 523);
			this.NsGridPeople.TabIndex = 720;
			this.NsGridPeople.TotalRowFormatStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
			this.NsGridPeople.TotalRowPosition = Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
			this.NsGridPeople.TreeLineColor = System.Drawing.Color.Black;
			this.NsGridPeople.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2007;
			this.NsGridPeople.RowCheckStateChanged += new Janus.Windows.GridEX.RowCheckStateChangeEventHandler(this.NsGridPeople_RowCheckStateChanged);
			// 
			// NsGroupBoxSmsInfo
			// 
			this.NsGroupBoxSmsInfo.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
			this.NsGroupBoxSmsInfo.BackColor = System.Drawing.Color.Transparent;
			this.NsGroupBoxSmsInfo.BorderColor = System.Drawing.Color.LightBlue;
			this.NsGroupBoxSmsInfo.Controls.Add(this.NsPeopleMobile);
			this.NsGroupBoxSmsInfo.Controls.Add(this.NsExcel);
			this.NsGroupBoxSmsInfo.Location = new System.Drawing.Point(2, 1);
			this.NsGroupBoxSmsInfo.Margin = new System.Windows.Forms.Padding(2);
			this.NsGroupBoxSmsInfo.Name = "NsGroupBoxSmsInfo";
			this.NsGroupBoxSmsInfo.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.NsGroupBoxSmsInfo.Size = new System.Drawing.Size(488, 69);
			this.NsGroupBoxSmsInfo.TabIndex = 817;
			// 
			// NsPeopleMobile
			// 
			this.NsPeopleMobile.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
			this.NsPeopleMobile.Cursor = System.Windows.Forms.Cursors.Hand;
			this.NsPeopleMobile.FlatBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
			this.NsPeopleMobile.Font = new System.Drawing.Font("IRANSans(Small)", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
			this.NsPeopleMobile.Image = global::MS_Resource.GlobalResources.Negin__1_1;
			this.NsPeopleMobile.ImageHorizontalAlignment = Janus.Windows.EditControls.ImageHorizontalAlignment.Far;
			this.NsPeopleMobile.Location = new System.Drawing.Point(9, 21);
			this.NsPeopleMobile.MS_BorderColor = System.Drawing.Color.SteelBlue;
			this.NsPeopleMobile.MS_BorderStyle = System.Windows.Forms.ButtonBorderStyle.Solid;
			this.NsPeopleMobile.MS_Change_Border_Color_On_Enter = false;
			this.NsPeopleMobile.MS_Change_Color_On_Enter = false;
			this.NsPeopleMobile.MS_Enter_Border_Color = System.Drawing.Color.Empty;
			this.NsPeopleMobile.MS_Enter_Color = System.Drawing.Color.Empty;
			this.NsPeopleMobile.Name = "NsPeopleMobile";
			this.NsPeopleMobile.Office2007ColorScheme = Janus.Windows.UI.Office2007ColorScheme.Custom;
			this.NsPeopleMobile.Office2007CustomColor = System.Drawing.Color.DodgerBlue;
			this.NsPeopleMobile.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.NsPeopleMobile.ShowFocusRectangle = false;
			this.NsPeopleMobile.Size = new System.Drawing.Size(170, 35);
			this.NsPeopleMobile.TabIndex = 2;
			this.NsPeopleMobile.Text = " دریافت لیست مشتریان ";
			this.NsPeopleMobile.TextHorizontalAlignment = Janus.Windows.EditControls.TextAlignment.Near;
			this.NsPeopleMobile.UseThemes = false;
			this.NsPeopleMobile.VisualStyle = Janus.Windows.UI.VisualStyle.Office2007;
			this.NsPeopleMobile.WordWrap = false;
			this.NsPeopleMobile.Click += new System.EventHandler(this.NsPeopleMobile_Click);
			// 
			// NsExcel
			// 
			this.NsExcel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
			this.NsExcel.Cursor = System.Windows.Forms.Cursors.Hand;
			this.NsExcel.FlatBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
			this.NsExcel.Font = new System.Drawing.Font("IRANSans(Small)", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
			this.NsExcel.Image = global::MS_Resource.GlobalResources.excel;
			this.NsExcel.ImageHorizontalAlignment = Janus.Windows.EditControls.ImageHorizontalAlignment.Far;
			this.NsExcel.Location = new System.Drawing.Point(251, 21);
			this.NsExcel.MS_BorderColor = System.Drawing.Color.SteelBlue;
			this.NsExcel.MS_BorderStyle = System.Windows.Forms.ButtonBorderStyle.Solid;
			this.NsExcel.MS_Change_Border_Color_On_Enter = false;
			this.NsExcel.MS_Change_Color_On_Enter = false;
			this.NsExcel.MS_Enter_Border_Color = System.Drawing.Color.Empty;
			this.NsExcel.MS_Enter_Color = System.Drawing.Color.Empty;
			this.NsExcel.Name = "NsExcel";
			this.NsExcel.Office2007ColorScheme = Janus.Windows.UI.Office2007ColorScheme.Custom;
			this.NsExcel.Office2007CustomColor = System.Drawing.Color.CadetBlue;
			this.NsExcel.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
			this.NsExcel.ShowFocusRectangle = false;
			this.NsExcel.Size = new System.Drawing.Size(230, 35);
			this.NsExcel.TabIndex = 2;
			this.NsExcel.Text = "دریافت از فایل اکسل یا فایل CSV";
			this.NsExcel.TextHorizontalAlignment = Janus.Windows.EditControls.TextAlignment.Near;
			this.NsExcel.UseThemes = false;
			this.NsExcel.VisualStyle = Janus.Windows.UI.VisualStyle.Office2007;
			this.NsExcel.WordWrap = false;
			this.NsExcel.Click += new System.EventHandler(this.NsExcel_Click);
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
			this.flowLayoutPanel1.Location = new System.Drawing.Point(8, 324);
			this.flowLayoutPanel1.Margin = new System.Windows.Forms.Padding(10);
			this.flowLayoutPanel1.Name = "flowLayoutPanel1";
			this.flowLayoutPanel1.Padding = new System.Windows.Forms.Padding(5);
			this.flowLayoutPanel1.Size = new System.Drawing.Size(476, 46);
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
			this.NsMobile.Click += new System.EventHandler(this.ButtonVariables_Click);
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
			this.NsName.Click += new System.EventHandler(this.ButtonVariables_Click);
			// 
			// mS_Lable_Ex1
			// 
			this.mS_Lable_Ex1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
			this.mS_Lable_Ex1.AutoSize = true;
			this.mS_Lable_Ex1.BackColor = System.Drawing.Color.Transparent;
			this.mS_Lable_Ex1.Font = new System.Drawing.Font("IRANSans(Small)", 13F);
			this.mS_Lable_Ex1.Location = new System.Drawing.Point(194, 297);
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
			this.mS_Lable_Ex2.Location = new System.Drawing.Point(288, 15);
			this.mS_Lable_Ex2.MS_BorderColor = System.Drawing.Color.Tan;
			this.mS_Lable_Ex2.MS_BorderStyle = System.Windows.Forms.ButtonBorderStyle.None;
			this.mS_Lable_Ex2.MS_Color_End = System.Drawing.Color.Empty;
			this.mS_Lable_Ex2.MS_Color_Start = System.Drawing.Color.Empty;
			this.mS_Lable_Ex2.Name = "mS_Lable_Ex2";
			this.mS_Lable_Ex2.Size = new System.Drawing.Size(197, 23);
			this.mS_Lable_Ex2.TabIndex = 827;
			this.mS_Lable_Ex2.Text = "قالب پیامک برای ارسال به اشخاص :";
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
			this.uiGroupBox2.Controls.Add(this.NsLoading);
			this.uiGroupBox2.Controls.Add(this.ms_Save);
			this.uiGroupBox2.Controls.Add(this.NsLableCounter);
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
			this.ms_Save.Click += new System.EventHandler(this.ms_Save_Click);
			// 
			// NsLableCounter
			// 
			this.NsLableCounter.BackColor = System.Drawing.Color.Transparent;
			this.NsLableCounter.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.NsLableCounter.Font = new System.Drawing.Font("IRANSans(Small)", 14F);
			this.NsLableCounter.ForeColor = System.Drawing.Color.DarkGreen;
			this.NsLableCounter.Location = new System.Drawing.Point(3, 8);
			this.NsLableCounter.MS_BorderColor = System.Drawing.Color.Tan;
			this.NsLableCounter.MS_BorderStyle = System.Windows.Forms.ButtonBorderStyle.None;
			this.NsLableCounter.MS_Color_End = System.Drawing.Color.Empty;
			this.NsLableCounter.MS_Color_Start = System.Drawing.Color.Empty;
			this.NsLableCounter.Name = "NsLableCounter";
			this.NsLableCounter.Size = new System.Drawing.Size(481, 58);
			this.NsLableCounter.TabIndex = 831;
			this.NsLableCounter.Text = "0/0";
			this.NsLableCounter.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			// 
			// openFileDialog1
			// 
			this.openFileDialog1.Filter = "Excel Files|*.xls;*.csv;*.xlsx;";
			this.openFileDialog1.Title = "انتخاب فایل اکسل";
			// 
			// NsLoading
			// 
			this.NsLoading.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
			this.NsLoading.Image = ((System.Drawing.Image)(resources.GetObject("NsLoading.Image")));
			this.NsLoading.Location = new System.Drawing.Point(147, 22);
			this.NsLoading.Name = "NsLoading";
			this.NsLoading.Size = new System.Drawing.Size(31, 30);
			this.NsLoading.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
			this.NsLoading.TabIndex = 832;
			this.NsLoading.TabStop = false;
			this.NsLoading.Visible = false;
			// 
			// FormSendSms
			// 
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			this.ClientSize = new System.Drawing.Size(824, 525);
			this.Controls.Add(this.uiGroupBox2);
			this.Controls.Add(this.uiGroupBox1);
			this.Controls.Add(this.NsGroupBoxSmsInfo);
			this.Controls.Add(this.NsGridPeople);
			this.Font = new System.Drawing.Font("IRANSans(Small) Medium", 13F);
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "FormSendSms";
			this.Text = "ارسال پیامک";
			((System.ComponentModel.ISupportInitialize)(this.NsGridPeople)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.NsGroupBoxSmsInfo)).EndInit();
			this.NsGroupBoxSmsInfo.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.uiGroupBox1)).EndInit();
			this.uiGroupBox1.ResumeLayout(false);
			this.uiGroupBox1.PerformLayout();
			this.flowLayoutPanel1.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.uiGroupBox2)).EndInit();
			this.uiGroupBox2.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.NsLoading)).EndInit();
			this.ResumeLayout(false);

		}

		#endregion

		private MS_Control.Controls.MS_GridX NsGridPeople;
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
		private MS_Control.Controls.MS_Button_GridX NsExcel;
		private MS_Control.Controls.MS_Button_GridX NsPeopleMobile;
		private System.Windows.Forms.OpenFileDialog openFileDialog1;
		private MS_Control.Controls.MS_Lable_Ex NsLableCounter;
		private System.Windows.Forms.PictureBox NsLoading;
		private MS_Control.Controls.MS_Notify mS_Notify1;
	}
}