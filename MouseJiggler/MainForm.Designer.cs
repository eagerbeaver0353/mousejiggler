
namespace ArkaneSystems.MouseJiggler
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (this.components != null))
            {
                this.components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            jiggleTimer = new System.Windows.Forms.Timer(components);
            keyboardTimer = new System.Windows.Forms.Timer(components);
            flpLayout = new System.Windows.Forms.FlowLayoutPanel();
            panelBase = new System.Windows.Forms.Panel();
            cmdAbout = new System.Windows.Forms.Button();
            cmdTrayify = new System.Windows.Forms.Button();
            cbJiggling = new System.Windows.Forms.CheckBox();
            panelSettings = new System.Windows.Forms.Panel();
            grpWindow = new System.Windows.Forms.GroupBox();
            grpKeyboard = new System.Windows.Forms.GroupBox();
            grpMouse = new System.Windows.Forms.GroupBox();
            lbLastKeyboard = new System.Windows.Forms.Label();
            nudKeyboardPeriod = new System.Windows.Forms.NumericUpDown();
            lbKeyboardPeriod = new System.Windows.Forms.Label();
            tbKeyboardPeriod = new System.Windows.Forms.TrackBar();
            cbKeyboard = new System.Windows.Forms.CheckBox();
            nudJigglePeriod = new System.Windows.Forms.NumericUpDown();
            lbPeriod = new System.Windows.Forms.Label();
            tbPeriod = new System.Windows.Forms.TrackBar();
            cbMinimize = new System.Windows.Forms.CheckBox();
            cbExcludeFromCapture = new System.Windows.Forms.CheckBox();
            cbZen = new System.Windows.Forms.CheckBox();
            trayMenu = new System.Windows.Forms.ContextMenuStrip();
            niTray = new System.Windows.Forms.NotifyIcon(components);
            flpLayout.SuspendLayout();
            panelBase.SuspendLayout();
            panelSettings.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)tbPeriod).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudJigglePeriod).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudKeyboardPeriod).BeginInit();
            ((System.ComponentModel.ISupportInitialize)tbKeyboardPeriod).BeginInit();
            SuspendLayout();
            // 
            // jiggleTimer
            // 
            jiggleTimer.Interval = 1000;
            jiggleTimer.Tick += jiggleTimer_Tick;
            // 
            // flpLayout
            // 
            flpLayout.AutoSize = true;
            flpLayout.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            flpLayout.Controls.Add(panelBase);
            flpLayout.Controls.Add(panelSettings);
            flpLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            flpLayout.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            flpLayout.Location = new System.Drawing.Point(0, 0);
            flpLayout.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            flpLayout.Name = "flpLayout";
            flpLayout.Padding = new System.Windows.Forms.Padding(6, 7, 6, 7);
            flpLayout.Size = new System.Drawing.Size(347, 213);
            flpLayout.TabIndex = 2;
            // 
            // panelBase
            // 
            panelBase.Controls.Add(cmdAbout);
            panelBase.Controls.Add(cmdTrayify);
            panelBase.Location = new System.Drawing.Point(9, 11);
            panelBase.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            panelBase.Name = "panelBase";
            panelBase.Size = new System.Drawing.Size(330, 37);
            panelBase.TabIndex = 3;
            // 
            // cmdAbout
            // 
            cmdAbout.Location = new System.Drawing.Point(226, 3);
            cmdAbout.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            cmdAbout.Name = "cmdAbout";
            cmdAbout.Size = new System.Drawing.Size(46, 31);
            cmdAbout.TabIndex = 2;
            cmdAbout.Text = "?";
            cmdAbout.UseVisualStyleBackColor = true;
            cmdAbout.Click += cmdAbout_Click;
            // 
            // cmdTrayify
            // 
            cmdTrayify.Location = new System.Drawing.Point(279, 3);
            cmdTrayify.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            cmdTrayify.Name = "cmdTrayify";
            cmdTrayify.Size = new System.Drawing.Size(46, 31);
            cmdTrayify.TabIndex = 3;
            cmdTrayify.Text = "🔽";
            cmdTrayify.UseVisualStyleBackColor = true;
            cmdTrayify.Click += cmdTrayify_Click;
            // 
            // panelSettings
            // 
            panelSettings.AutoSize = true;
            panelSettings.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            panelSettings.Controls.Add(grpWindow);
            panelSettings.Controls.Add(grpKeyboard);
            panelSettings.Controls.Add(grpMouse);
            panelSettings.Location = new System.Drawing.Point(9, 56);
            panelSettings.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            panelSettings.Name = "panelSettings";
            panelSettings.Size = new System.Drawing.Size(338, 309);
            panelSettings.TabIndex = 2;
            panelSettings.Visible = true;
            //
            // grpMouse
            //
            grpMouse.Controls.Add(cbJiggling);
            grpMouse.Controls.Add(cbZen);
            grpMouse.Controls.Add(tbPeriod);
            grpMouse.Controls.Add(nudJigglePeriod);
            grpMouse.Controls.Add(lbPeriod);
            grpMouse.Location = new System.Drawing.Point(0, 0);
            grpMouse.Name = "grpMouse";
            grpMouse.Padding = new System.Windows.Forms.Padding(6, 4, 6, 4);
            grpMouse.Size = new System.Drawing.Size(330, 100);
            grpMouse.TabIndex = 0;
            grpMouse.TabStop = false;
            grpMouse.Text = "Mouse";
            //
            // cbJiggling
            //
            cbJiggling.AutoSize = true;
            cbJiggling.Location = new System.Drawing.Point(9, 22);
            cbJiggling.Name = "cbJiggling";
            cbJiggling.Size = new System.Drawing.Size(90, 24);
            cbJiggling.TabIndex = 0;
            cbJiggling.Text = "Jiggling?";
            cbJiggling.UseVisualStyleBackColor = true;
            cbJiggling.CheckedChanged += cbJiggling_CheckedChanged;
            //
            // cbZen
            //
            cbZen.AutoSize = true;
            cbZen.Location = new System.Drawing.Point(105, 22);
            cbZen.Name = "cbZen";
            cbZen.Size = new System.Drawing.Size(105, 24);
            cbZen.TabIndex = 1;
            cbZen.Text = "Zen jiggle?";
            cbZen.UseVisualStyleBackColor = true;
            cbZen.CheckedChanged += cbZen_CheckedChanged;
            //
            // tbPeriod
            //
            tbPeriod.Location = new System.Drawing.Point(9, 52);
            tbPeriod.Maximum = 10800;
            tbPeriod.Minimum = 1;
            tbPeriod.Name = "tbPeriod";
            tbPeriod.Size = new System.Drawing.Size(230, 56);
            tbPeriod.TabIndex = 2;
            tbPeriod.TickFrequency = 2;
            tbPeriod.Value = 1;
            tbPeriod.ValueChanged += tbPeriod_ValueChanged;
            //
            // nudJigglePeriod
            //
            nudJigglePeriod.Location = new System.Drawing.Point(248, 54);
            nudJigglePeriod.Maximum = 10800;
            nudJigglePeriod.Minimum = 1;
            nudJigglePeriod.Name = "nudJigglePeriod";
            nudJigglePeriod.Size = new System.Drawing.Size(60, 27);
            nudJigglePeriod.TabIndex = 3;
            nudJigglePeriod.Value = 60;
            nudJigglePeriod.ValueChanged += nudJigglePeriod_ValueChanged;
            //
            // lbPeriod
            //
            lbPeriod.AutoSize = true;
            lbPeriod.Location = new System.Drawing.Point(312, 57);
            lbPeriod.Name = "lbPeriod";
            lbPeriod.Size = new System.Drawing.Size(18, 20);
            lbPeriod.TabIndex = 4;
            lbPeriod.Text = "s";
            //
            // grpKeyboard
            //
            grpKeyboard.Controls.Add(cbKeyboard);
            grpKeyboard.Controls.Add(tbKeyboardPeriod);
            grpKeyboard.Controls.Add(nudKeyboardPeriod);
            grpKeyboard.Controls.Add(lbKeyboardPeriod);
            grpKeyboard.Controls.Add(lbLastKeyboard);
            grpKeyboard.Location = new System.Drawing.Point(0, 106);
            grpKeyboard.Name = "grpKeyboard";
            grpKeyboard.Padding = new System.Windows.Forms.Padding(6, 4, 6, 4);
            grpKeyboard.Size = new System.Drawing.Size(330, 118);
            grpKeyboard.TabIndex = 1;
            grpKeyboard.TabStop = false;
            grpKeyboard.Text = "Keyboard";
            //
            // cbKeyboard
            //
            cbKeyboard.AutoSize = true;
            cbKeyboard.Location = new System.Drawing.Point(9, 22);
            cbKeyboard.Name = "cbKeyboard";
            cbKeyboard.Size = new System.Drawing.Size(175, 24);
            cbKeyboard.TabIndex = 0;
            cbKeyboard.Text = "Simulate keyboard?";
            cbKeyboard.UseVisualStyleBackColor = true;
            cbKeyboard.CheckedChanged += cbKeyboard_CheckedChanged;
            //
            // tbKeyboardPeriod
            //
            tbKeyboardPeriod.Location = new System.Drawing.Point(9, 52);
            tbKeyboardPeriod.Maximum = 300;
            tbKeyboardPeriod.Minimum = 15;
            tbKeyboardPeriod.Name = "tbKeyboardPeriod";
            tbKeyboardPeriod.Size = new System.Drawing.Size(230, 56);
            tbKeyboardPeriod.TabIndex = 1;
            tbKeyboardPeriod.TickFrequency = 15;
            tbKeyboardPeriod.Value = 45;
            tbKeyboardPeriod.ValueChanged += tbKeyboardPeriod_ValueChanged;
            //
            // nudKeyboardPeriod
            //
            nudKeyboardPeriod.Location = new System.Drawing.Point(248, 54);
            nudKeyboardPeriod.Maximum = 300;
            nudKeyboardPeriod.Minimum = 15;
            nudKeyboardPeriod.Name = "nudKeyboardPeriod";
            nudKeyboardPeriod.Size = new System.Drawing.Size(60, 27);
            nudKeyboardPeriod.TabIndex = 2;
            nudKeyboardPeriod.Value = 45;
            nudKeyboardPeriod.ValueChanged += nudKeyboardPeriod_ValueChanged;
            //
            // lbKeyboardPeriod
            //
            lbKeyboardPeriod.AutoSize = true;
            lbKeyboardPeriod.Location = new System.Drawing.Point(312, 57);
            lbKeyboardPeriod.Name = "lbKeyboardPeriod";
            lbKeyboardPeriod.Size = new System.Drawing.Size(18, 20);
            lbKeyboardPeriod.TabIndex = 3;
            lbKeyboardPeriod.Text = "s";
            //
            // lbLastKeyboard
            //
            lbLastKeyboard.AutoSize = true;
            lbLastKeyboard.Location = new System.Drawing.Point(9, 88);
            lbLastKeyboard.Name = "lbLastKeyboard";
            lbLastKeyboard.Size = new System.Drawing.Size(85, 20);
            lbLastKeyboard.TabIndex = 4;
            lbLastKeyboard.Text = "Last key: --";
            //
            // grpWindow
            //
            grpWindow.Controls.Add(cbMinimize);
            grpWindow.Controls.Add(cbExcludeFromCapture);
            grpWindow.Location = new System.Drawing.Point(0, 230);
            grpWindow.Name = "grpWindow";
            grpWindow.Padding = new System.Windows.Forms.Padding(6, 4, 6, 4);
            grpWindow.Size = new System.Drawing.Size(330, 73);
            grpWindow.TabIndex = 2;
            grpWindow.TabStop = false;
            grpWindow.Text = "Window";
            //
            // cbMinimize
            //
            cbMinimize.AutoSize = true;
            cbMinimize.Location = new System.Drawing.Point(9, 22);
            cbMinimize.Name = "cbMinimize";
            cbMinimize.Size = new System.Drawing.Size(153, 24);
            cbMinimize.TabIndex = 0;
            cbMinimize.Text = "Minimize on start?";
            cbMinimize.UseVisualStyleBackColor = true;
            cbMinimize.CheckedChanged += cbMinimize_CheckedChanged;
            //
            // cbExcludeFromCapture
            //
            cbExcludeFromCapture.AutoSize = true;
            cbExcludeFromCapture.Location = new System.Drawing.Point(9, 46);
            cbExcludeFromCapture.Name = "cbExcludeFromCapture";
            cbExcludeFromCapture.Size = new System.Drawing.Size(260, 24);
            cbExcludeFromCapture.TabIndex = 1;
            cbExcludeFromCapture.Text = "Hide from screen capture / share?";
            cbExcludeFromCapture.UseVisualStyleBackColor = true;
            cbExcludeFromCapture.CheckedChanged += cbExcludeFromCapture_CheckedChanged;
            //
            // keyboardTimer
            //
            keyboardTimer.Tick += keyboardTimer_Tick;
            //
            // trayMenu
            //
            trayMenu.Items.Add("Open", null, this.niTray_DoubleClick);
            trayMenu.Items.Add("Start Jiggling", null, this.trayMenu_ClickStartJuggling);
            trayMenu.Items.Add("Stop Jiggling", null, this.trayMenu_ClickStopJuggling);
            trayMenu.Items.Add("Exit", null, this.trayMenu_ClickExit);
            // 
            // niTray
            // 
            niTray.ContextMenuStrip = this.trayMenu;
            niTray.Icon = (System.Drawing.Icon)resources.GetObject("niTray.Icon");
            niTray.Text = "Mouse Jiggler";
            niTray.DoubleClick += niTray_DoubleClick;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            AutoSize = true;
            AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            ClientSize = new System.Drawing.Size(347, 213);
            Controls.Add(flpLayout);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
            Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            MaximizeBox = false;
            MinimizeBox = true;
            Name = "MainForm";
            Text = "Mouse Jiggler";
            Load += MainForm_Load;
            Shown += MainForm_Shown;
            flpLayout.ResumeLayout(false);
            flpLayout.PerformLayout();
            panelBase.ResumeLayout(false);
            panelBase.PerformLayout();
            panelSettings.ResumeLayout(false);
            panelSettings.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)tbPeriod).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudJigglePeriod).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudKeyboardPeriod).EndInit();
            ((System.ComponentModel.ISupportInitialize)tbKeyboardPeriod).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Timer jiggleTimer;
        private System.Windows.Forms.FlowLayoutPanel flpLayout;
        private System.Windows.Forms.Panel panelSettings;
        private System.Windows.Forms.TrackBar tbPeriod;
        private System.Windows.Forms.CheckBox cbMinimize;
        private System.Windows.Forms.CheckBox cbExcludeFromCapture;
        private System.Windows.Forms.CheckBox cbZen;
        private System.Windows.Forms.Panel panelBase;
        private System.Windows.Forms.CheckBox cbJiggling;
        private System.Windows.Forms.NumericUpDown nudJigglePeriod;
        private System.Windows.Forms.Label lbPeriod;
        private System.Windows.Forms.Button cmdAbout;
        private System.Windows.Forms.NotifyIcon niTray;
        private System.Windows.Forms.Button cmdTrayify;
        private System.Windows.Forms.ContextMenuStrip trayMenu;
        private System.Windows.Forms.Timer keyboardTimer;
        private System.Windows.Forms.CheckBox cbKeyboard;
        private System.Windows.Forms.TrackBar tbKeyboardPeriod;
        private System.Windows.Forms.NumericUpDown nudKeyboardPeriod;
        private System.Windows.Forms.Label lbKeyboardPeriod;
        private System.Windows.Forms.Label lbLastKeyboard;
        private System.Windows.Forms.GroupBox grpMouse;
        private System.Windows.Forms.GroupBox grpKeyboard;
        private System.Windows.Forms.GroupBox grpWindow;
    }
}

