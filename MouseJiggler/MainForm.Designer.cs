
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
            grpHotkeys = new System.Windows.Forms.GroupBox();
            cbTrayHotkeyEnabled = new System.Windows.Forms.CheckBox();
            lbHotkeyTrayDesc = new System.Windows.Forms.Label();
            cbHotkeyHideEnabled = new System.Windows.Forms.CheckBox();
            cbHotkeyTopmostEnabled = new System.Windows.Forms.CheckBox();
            cbHotkeyResizeBiggerEnabled = new System.Windows.Forms.CheckBox();
            cbHotkeyResizeSmallerEnabled = new System.Windows.Forms.CheckBox();
            lbHotkeyTray = new System.Windows.Forms.Label();
            btnSetHotkeyTray = new System.Windows.Forms.Button();
            lbHotkeyHideDesc = new System.Windows.Forms.Label();
            lbHotkeyHide = new System.Windows.Forms.Label();
            btnSetHotkeyHide = new System.Windows.Forms.Button();
            lbHotkeyTopmostDesc = new System.Windows.Forms.Label();
            lbHotkeyTopmost = new System.Windows.Forms.Label();
            btnSetHotkeyTopmost = new System.Windows.Forms.Button();
            lbHotkeyResizeBiggerDesc = new System.Windows.Forms.Label();
            lbHotkeyResizeBigger = new System.Windows.Forms.Label();
            btnSetHotkeyResizeBigger = new System.Windows.Forms.Button();
            lbHotkeyResizeSmallerDesc = new System.Windows.Forms.Label();
            lbHotkeyResizeSmaller = new System.Windows.Forms.Label();
            btnSetHotkeyResizeSmaller = new System.Windows.Forms.Button();
            grpWindow = new System.Windows.Forms.GroupBox();
            grpKeyboard = new System.Windows.Forms.GroupBox();
            grpMouse = new System.Windows.Forms.GroupBox();
            lbLastKeyboard = new System.Windows.Forms.Label();
            nudKeyboardPeriod = new System.Windows.Forms.NumericUpDown();
            lbKeyboardPeriod = new System.Windows.Forms.Label();
            tbKeyboardPeriod = new System.Windows.Forms.TrackBar();
            cbKeyboard = new System.Windows.Forms.CheckBox();
            cbKeyboardPredefinedText = new System.Windows.Forms.CheckBox();
            txtKeyboardPredefinedText = new System.Windows.Forms.TextBox();
            txtKeyboardSink = new System.Windows.Forms.TextBox();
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
            flpLayout.Size = new System.Drawing.Size(417, 323);
            flpLayout.TabIndex = 2;
            // 
            // panelBase
            // 
            panelBase.Controls.Add(cbJiggling);
            panelBase.Controls.Add(cmdAbout);
            panelBase.Controls.Add(cmdTrayify);
            panelBase.Location = new System.Drawing.Point(9, 11);
            panelBase.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            panelBase.Name = "panelBase";
            panelBase.Size = new System.Drawing.Size(400, 37);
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
            panelSettings.Controls.Add(grpHotkeys);
            panelSettings.Controls.Add(grpWindow);
            panelSettings.Controls.Add(grpKeyboard);
            panelSettings.Controls.Add(grpMouse);
            panelSettings.Location = new System.Drawing.Point(9, 56);
            panelSettings.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            panelSettings.Name = "panelSettings";
            panelSettings.Size = new System.Drawing.Size(408, 555);
            panelSettings.TabIndex = 2;
            panelSettings.Visible = true;
            //
            // grpMouse
            //
            grpMouse.Controls.Add(cbZen);
            grpMouse.Controls.Add(tbPeriod);
            grpMouse.Controls.Add(nudJigglePeriod);
            grpMouse.Controls.Add(lbPeriod);
            grpMouse.Location = new System.Drawing.Point(0, 0);
            grpMouse.Name = "grpMouse";
            grpMouse.Padding = new System.Windows.Forms.Padding(6, 4, 6, 4);
            grpMouse.Size = new System.Drawing.Size(400, 100);
            grpMouse.TabIndex = 0;
            grpMouse.TabStop = false;
            grpMouse.Text = "Mouse";
            //
            // cbJiggling (hoisted to top bar; controls both mouse and keyboard)
            //
            cbJiggling.AutoSize = true;
            cbJiggling.Location = new System.Drawing.Point(3, 6);
            cbJiggling.Name = "cbJiggling";
            cbJiggling.Size = new System.Drawing.Size(135, 24);
            cbJiggling.TabIndex = 0;
            cbJiggling.Text = "Simulate activity?";
            cbJiggling.UseVisualStyleBackColor = true;
            cbJiggling.CheckedChanged += cbJiggling_CheckedChanged;
            //
            // cbZen
            //
            cbZen.AutoSize = true;
            cbZen.Location = new System.Drawing.Point(9, 22);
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
            tbPeriod.Size = new System.Drawing.Size(300, 56);
            tbPeriod.TabIndex = 2;
            tbPeriod.TickFrequency = 2;
            tbPeriod.Value = 1;
            tbPeriod.ValueChanged += tbPeriod_ValueChanged;
            //
            // nudJigglePeriod
            //
            nudJigglePeriod.Location = new System.Drawing.Point(318, 54);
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
            lbPeriod.Location = new System.Drawing.Point(382, 57);
            lbPeriod.Name = "lbPeriod";
            lbPeriod.Size = new System.Drawing.Size(18, 20);
            lbPeriod.TabIndex = 4;
            lbPeriod.Text = "s";
            //
            // grpKeyboard
            //
            grpKeyboard.Controls.Add(cbKeyboard);
            grpKeyboard.Controls.Add(cbKeyboardPredefinedText);
            grpKeyboard.Controls.Add(tbKeyboardPeriod);
            grpKeyboard.Controls.Add(nudKeyboardPeriod);
            grpKeyboard.Controls.Add(lbKeyboardPeriod);
            grpKeyboard.Controls.Add(txtKeyboardPredefinedText);
            grpKeyboard.Controls.Add(lbLastKeyboard);
            grpKeyboard.Location = new System.Drawing.Point(0, 106);
            grpKeyboard.Name = "grpKeyboard";
            grpKeyboard.Padding = new System.Windows.Forms.Padding(6, 4, 6, 4);
            grpKeyboard.Size = new System.Drawing.Size(400, 228);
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
            // cbKeyboardPredefinedText
            //
            cbKeyboardPredefinedText.AutoSize = true;
            cbKeyboardPredefinedText.Location = new System.Drawing.Point(9, 46);
            cbKeyboardPredefinedText.Name = "cbKeyboardPredefinedText";
            cbKeyboardPredefinedText.Size = new System.Drawing.Size(165, 24);
            cbKeyboardPredefinedText.TabIndex = 1;
            cbKeyboardPredefinedText.Text = "Type predefined text?";
            cbKeyboardPredefinedText.UseVisualStyleBackColor = true;
            cbKeyboardPredefinedText.CheckedChanged += CbKeyboardPredefinedText_CheckedChanged;
            //
            // tbKeyboardPeriod
            //
            tbKeyboardPeriod.Location = new System.Drawing.Point(9, 74);
            tbKeyboardPeriod.Maximum = 300;
            tbKeyboardPeriod.Minimum = 3;
            tbKeyboardPeriod.Name = "tbKeyboardPeriod";
            tbKeyboardPeriod.Size = new System.Drawing.Size(300, 56);
            tbKeyboardPeriod.TabIndex = 2;
            tbKeyboardPeriod.TickFrequency = 15;
            tbKeyboardPeriod.Value = 45;
            tbKeyboardPeriod.ValueChanged += tbKeyboardPeriod_ValueChanged;
            //
            // nudKeyboardPeriod
            //
            nudKeyboardPeriod.Location = new System.Drawing.Point(318, 76);
            nudKeyboardPeriod.Maximum = 300;
            nudKeyboardPeriod.Minimum = 3;
            nudKeyboardPeriod.Name = "nudKeyboardPeriod";
            nudKeyboardPeriod.Size = new System.Drawing.Size(60, 27);
            nudKeyboardPeriod.TabIndex = 3;
            nudKeyboardPeriod.Value = 45;
            nudKeyboardPeriod.ValueChanged += nudKeyboardPeriod_ValueChanged;
            //
            // lbKeyboardPeriod
            //
            lbKeyboardPeriod.AutoSize = true;
            lbKeyboardPeriod.Location = new System.Drawing.Point(382, 79);
            lbKeyboardPeriod.Name = "lbKeyboardPeriod";
            lbKeyboardPeriod.Size = new System.Drawing.Size(18, 20);
            lbKeyboardPeriod.TabIndex = 6;
            lbKeyboardPeriod.Text = "s";
            //
            // txtKeyboardPredefinedText
            //
            txtKeyboardPredefinedText.Location = new System.Drawing.Point(9, 134);
            txtKeyboardPredefinedText.Multiline = true;
            txtKeyboardPredefinedText.Name = "txtKeyboardPredefinedText";
            txtKeyboardPredefinedText.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            txtKeyboardPredefinedText.Size = new System.Drawing.Size(382, 56);
            txtKeyboardPredefinedText.TabIndex = 4;
            txtKeyboardPredefinedText.TextChanged += TxtKeyboardPredefinedText_TextChanged;
            //
            // lbLastKeyboard
            //
            lbLastKeyboard.AutoSize = true;
            lbLastKeyboard.Location = new System.Drawing.Point(9, 196);
            lbLastKeyboard.Name = "lbLastKeyboard";
            lbLastKeyboard.Size = new System.Drawing.Size(200, 20);
            lbLastKeyboard.TabIndex = 5;
            lbLastKeyboard.Text = "Last: -- at --:--:--";
            //
            // txtKeyboardSink (hidden; receives simulated key events so they don't go to other windows)
            //
            txtKeyboardSink.Location = new System.Drawing.Point(-200, -200);
            txtKeyboardSink.Name = "txtKeyboardSink";
            txtKeyboardSink.Size = new System.Drawing.Size(1, 1);
            txtKeyboardSink.TabIndex = 0;
            txtKeyboardSink.TabStop = true;
            txtKeyboardSink.Visible = false;
            //
            // grpWindow
            //
            grpWindow.Controls.Add(cbMinimize);
            grpWindow.Controls.Add(cbExcludeFromCapture);
            grpWindow.Location = new System.Drawing.Point(0, 340);
            grpWindow.Name = "grpWindow";
            grpWindow.Padding = new System.Windows.Forms.Padding(6, 4, 6, 4);
            grpWindow.Size = new System.Drawing.Size(400, 73);
            grpWindow.TabIndex = 2;
            grpWindow.TabStop = false;
            grpWindow.Text = "Window";
            //
            // grpHotkeys
            //
            grpHotkeys.Controls.Add(cbTrayHotkeyEnabled);
            grpHotkeys.Controls.Add(lbHotkeyTrayDesc);
            grpHotkeys.Controls.Add(lbHotkeyTray);
            grpHotkeys.Controls.Add(btnSetHotkeyTray);
            grpHotkeys.Controls.Add(cbHotkeyHideEnabled);
            grpHotkeys.Controls.Add(lbHotkeyHideDesc);
            grpHotkeys.Controls.Add(lbHotkeyHide);
            grpHotkeys.Controls.Add(btnSetHotkeyHide);
            grpHotkeys.Controls.Add(cbHotkeyTopmostEnabled);
            grpHotkeys.Controls.Add(lbHotkeyTopmostDesc);
            grpHotkeys.Controls.Add(lbHotkeyTopmost);
            grpHotkeys.Controls.Add(btnSetHotkeyTopmost);
            grpHotkeys.Controls.Add(cbHotkeyResizeBiggerEnabled);
            grpHotkeys.Controls.Add(lbHotkeyResizeBiggerDesc);
            grpHotkeys.Controls.Add(lbHotkeyResizeBigger);
            grpHotkeys.Controls.Add(btnSetHotkeyResizeBigger);
            grpHotkeys.Controls.Add(cbHotkeyResizeSmallerEnabled);
            grpHotkeys.Controls.Add(lbHotkeyResizeSmallerDesc);
            grpHotkeys.Controls.Add(lbHotkeyResizeSmaller);
            grpHotkeys.Controls.Add(btnSetHotkeyResizeSmaller);
            grpHotkeys.Location = new System.Drawing.Point(0, 419);
            grpHotkeys.Name = "grpHotkeys";
            grpHotkeys.Padding = new System.Windows.Forms.Padding(6, 4, 6, 4);
            grpHotkeys.Size = new System.Drawing.Size(400, 160);
            grpHotkeys.TabIndex = 3;
            grpHotkeys.TabStop = false;
            grpHotkeys.Text = "Hotkeys";
            //
            // cbTrayHotkeyEnabled
            //
            cbTrayHotkeyEnabled.AutoSize = true;
            cbTrayHotkeyEnabled.Location = new System.Drawing.Point(9, 22);
            cbTrayHotkeyEnabled.Name = "cbTrayHotkeyEnabled";
            cbTrayHotkeyEnabled.Size = new System.Drawing.Size(55, 24);
            cbTrayHotkeyEnabled.TabIndex = 0;
            cbTrayHotkeyEnabled.Text = "Use";
            cbTrayHotkeyEnabled.UseVisualStyleBackColor = true;
            cbTrayHotkeyEnabled.CheckedChanged += CbTrayHotkeyEnabled_CheckedChanged;
            //
            // lbHotkeyTrayDesc
            //
            lbHotkeyTrayDesc.AutoSize = true;
            lbHotkeyTrayDesc.Location = new System.Drawing.Point(68, 23);
            lbHotkeyTrayDesc.Name = "lbHotkeyTrayDesc";
            lbHotkeyTrayDesc.Size = new System.Drawing.Size(115, 20);
            lbHotkeyTrayDesc.TabIndex = 1;
            lbHotkeyTrayDesc.Text = "Minimize to tray:";
            //
            // lbHotkeyTray
            //
            lbHotkeyTray.AutoSize = true;
            lbHotkeyTray.Location = new System.Drawing.Point(185, 23);
            lbHotkeyTray.Name = "lbHotkeyTray";
            lbHotkeyTray.Size = new System.Drawing.Size(100, 20);
            lbHotkeyTray.TabIndex = 2;
            lbHotkeyTray.Text = "Ctrl+Shift+T";
            //
            // btnSetHotkeyTray
            //
            btnSetHotkeyTray.Location = new System.Drawing.Point(318, 18);
            btnSetHotkeyTray.Name = "btnSetHotkeyTray";
            btnSetHotkeyTray.Size = new System.Drawing.Size(70, 28);
            btnSetHotkeyTray.TabIndex = 3;
            btnSetHotkeyTray.Text = "Set";
            btnSetHotkeyTray.UseVisualStyleBackColor = true;
            btnSetHotkeyTray.Click += BtnSetHotkeyTray_Click;
            //
            // cbHotkeyHideEnabled
            //
            cbHotkeyHideEnabled.AutoSize = true;
            cbHotkeyHideEnabled.Location = new System.Drawing.Point(9, 50);
            cbHotkeyHideEnabled.Name = "cbHotkeyHideEnabled";
            cbHotkeyHideEnabled.Size = new System.Drawing.Size(55, 24);
            cbHotkeyHideEnabled.TabIndex = 4;
            cbHotkeyHideEnabled.Text = "Use";
            cbHotkeyHideEnabled.UseVisualStyleBackColor = true;
            cbHotkeyHideEnabled.CheckedChanged += CbHotkeyHideEnabled_CheckedChanged;
            //
            // lbHotkeyHideDesc
            //
            lbHotkeyHideDesc.AutoSize = true;
            lbHotkeyHideDesc.Location = new System.Drawing.Point(68, 51);
            lbHotkeyHideDesc.Name = "lbHotkeyHideDesc";
            lbHotkeyHideDesc.Size = new System.Drawing.Size(95, 20);
            lbHotkeyHideDesc.TabIndex = 5;
            lbHotkeyHideDesc.Text = "Hide window:";
            //
            // lbHotkeyHide
            //
            lbHotkeyHide.AutoSize = true;
            lbHotkeyHide.Location = new System.Drawing.Point(185, 51);
            lbHotkeyHide.Name = "lbHotkeyHide";
            lbHotkeyHide.Size = new System.Drawing.Size(100, 20);
            lbHotkeyHide.TabIndex = 5;
            lbHotkeyHide.Text = "Ctrl+Shift+H";
            //
            // btnSetHotkeyHide
            //
            btnSetHotkeyHide.Location = new System.Drawing.Point(318, 46);
            btnSetHotkeyHide.Name = "btnSetHotkeyHide";
            btnSetHotkeyHide.Size = new System.Drawing.Size(70, 28);
            btnSetHotkeyHide.TabIndex = 2;
            btnSetHotkeyHide.Text = "Set";
            btnSetHotkeyHide.UseVisualStyleBackColor = true;
            btnSetHotkeyHide.Click += BtnSetHotkeyHide_Click;
            //
            // cbHotkeyTopmostEnabled
            //
            cbHotkeyTopmostEnabled.AutoSize = true;
            cbHotkeyTopmostEnabled.Location = new System.Drawing.Point(9, 78);
            cbHotkeyTopmostEnabled.Name = "cbHotkeyTopmostEnabled";
            cbHotkeyTopmostEnabled.Size = new System.Drawing.Size(55, 24);
            cbHotkeyTopmostEnabled.TabIndex = 6;
            cbHotkeyTopmostEnabled.Text = "Use";
            cbHotkeyTopmostEnabled.UseVisualStyleBackColor = true;
            cbHotkeyTopmostEnabled.CheckedChanged += CbHotkeyTopmostEnabled_CheckedChanged;
            //
            // lbHotkeyTopmostDesc
            //
            lbHotkeyTopmostDesc.AutoSize = true;
            lbHotkeyTopmostDesc.Location = new System.Drawing.Point(68, 79);
            lbHotkeyTopmostDesc.Name = "lbHotkeyTopmostDesc";
            lbHotkeyTopmostDesc.Size = new System.Drawing.Size(98, 20);
            lbHotkeyTopmostDesc.TabIndex = 7;
            lbHotkeyTopmostDesc.Text = "Always top:";
            //
            // lbHotkeyTopmost
            //
            lbHotkeyTopmost.AutoSize = true;
            lbHotkeyTopmost.Location = new System.Drawing.Point(185, 79);
            lbHotkeyTopmost.Name = "lbHotkeyTopmost";
            lbHotkeyTopmost.Size = new System.Drawing.Size(100, 20);
            lbHotkeyTopmost.TabIndex = 4;
            lbHotkeyTopmost.Text = "Ctrl+Shift+O";
            //
            // btnSetHotkeyTopmost
            //
            btnSetHotkeyTopmost.Location = new System.Drawing.Point(318, 74);
            btnSetHotkeyTopmost.Name = "btnSetHotkeyTopmost";
            btnSetHotkeyTopmost.Size = new System.Drawing.Size(70, 28);
            btnSetHotkeyTopmost.TabIndex = 5;
            btnSetHotkeyTopmost.Text = "Set";
            btnSetHotkeyTopmost.UseVisualStyleBackColor = true;
            btnSetHotkeyTopmost.Click += BtnSetHotkeyTopmost_Click;
            //
            // cbHotkeyResizeBiggerEnabled
            //
            cbHotkeyResizeBiggerEnabled.AutoSize = true;
            cbHotkeyResizeBiggerEnabled.Location = new System.Drawing.Point(9, 106);
            cbHotkeyResizeBiggerEnabled.Name = "cbHotkeyResizeBiggerEnabled";
            cbHotkeyResizeBiggerEnabled.Size = new System.Drawing.Size(55, 24);
            cbHotkeyResizeBiggerEnabled.TabIndex = 8;
            cbHotkeyResizeBiggerEnabled.Text = "Use";
            cbHotkeyResizeBiggerEnabled.UseVisualStyleBackColor = true;
            cbHotkeyResizeBiggerEnabled.CheckedChanged += CbHotkeyResizeBiggerEnabled_CheckedChanged;
            //
            // lbHotkeyResizeBiggerDesc
            //
            lbHotkeyResizeBiggerDesc.AutoSize = true;
            lbHotkeyResizeBiggerDesc.Location = new System.Drawing.Point(68, 107);
            lbHotkeyResizeBiggerDesc.Name = "lbHotkeyResizeBiggerDesc";
            lbHotkeyResizeBiggerDesc.Size = new System.Drawing.Size(95, 20);
            lbHotkeyResizeBiggerDesc.TabIndex = 9;
            lbHotkeyResizeBiggerDesc.Text = "Resize bigger:";
            //
            // lbHotkeyResizeBigger
            //
            lbHotkeyResizeBigger.AutoSize = true;
            lbHotkeyResizeBigger.Location = new System.Drawing.Point(185, 107);
            lbHotkeyResizeBigger.Name = "lbHotkeyResizeBigger";
            lbHotkeyResizeBigger.Size = new System.Drawing.Size(98, 20);
            lbHotkeyResizeBigger.TabIndex = 7;
            lbHotkeyResizeBigger.Text = "Ctrl+Shift+B";
            //
            // btnSetHotkeyResizeBigger
            //
            btnSetHotkeyResizeBigger.Location = new System.Drawing.Point(318, 102);
            btnSetHotkeyResizeBigger.Name = "btnSetHotkeyResizeBigger";
            btnSetHotkeyResizeBigger.Size = new System.Drawing.Size(70, 28);
            btnSetHotkeyResizeBigger.TabIndex = 8;
            btnSetHotkeyResizeBigger.Text = "Set";
            btnSetHotkeyResizeBigger.UseVisualStyleBackColor = true;
            btnSetHotkeyResizeBigger.Click += BtnSetHotkeyResizeBigger_Click;
            //
            // cbHotkeyResizeSmallerEnabled
            //
            cbHotkeyResizeSmallerEnabled.AutoSize = true;
            cbHotkeyResizeSmallerEnabled.Location = new System.Drawing.Point(9, 134);
            cbHotkeyResizeSmallerEnabled.Name = "cbHotkeyResizeSmallerEnabled";
            cbHotkeyResizeSmallerEnabled.Size = new System.Drawing.Size(55, 24);
            cbHotkeyResizeSmallerEnabled.TabIndex = 10;
            cbHotkeyResizeSmallerEnabled.Text = "Use";
            cbHotkeyResizeSmallerEnabled.UseVisualStyleBackColor = true;
            cbHotkeyResizeSmallerEnabled.CheckedChanged += CbHotkeyResizeSmallerEnabled_CheckedChanged;
            //
            // lbHotkeyResizeSmallerDesc
            //
            lbHotkeyResizeSmallerDesc.AutoSize = true;
            lbHotkeyResizeSmallerDesc.Location = new System.Drawing.Point(68, 135);
            lbHotkeyResizeSmallerDesc.Name = "lbHotkeyResizeSmallerDesc";
            lbHotkeyResizeSmallerDesc.Size = new System.Drawing.Size(102, 20);
            lbHotkeyResizeSmallerDesc.TabIndex = 11;
            lbHotkeyResizeSmallerDesc.Text = "Resize smaller:";
            //
            // lbHotkeyResizeSmaller
            //
            lbHotkeyResizeSmaller.AutoSize = true;
            lbHotkeyResizeSmaller.Location = new System.Drawing.Point(185, 135);
            lbHotkeyResizeSmaller.Name = "lbHotkeyResizeSmaller";
            lbHotkeyResizeSmaller.Size = new System.Drawing.Size(98, 20);
            lbHotkeyResizeSmaller.TabIndex = 10;
            lbHotkeyResizeSmaller.Text = "Ctrl+Shift+S";
            //
            // btnSetHotkeyResizeSmaller
            //
            btnSetHotkeyResizeSmaller.Location = new System.Drawing.Point(318, 130);
            btnSetHotkeyResizeSmaller.Name = "btnSetHotkeyResizeSmaller";
            btnSetHotkeyResizeSmaller.Size = new System.Drawing.Size(70, 28);
            btnSetHotkeyResizeSmaller.TabIndex = 11;
            btnSetHotkeyResizeSmaller.Text = "Set";
            btnSetHotkeyResizeSmaller.UseVisualStyleBackColor = true;
            btnSetHotkeyResizeSmaller.Click += BtnSetHotkeyResizeSmaller_Click;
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
            trayMenu.Items.Add("Start activity", null, this.trayMenu_ClickStartJuggling);
            trayMenu.Items.Add("Stop activity", null, this.trayMenu_ClickStopJuggling);
            trayMenu.Items.Add("Exit", null, this.trayMenu_ClickExit);
            // 
            // niTray
            // 
            niTray.ContextMenuStrip = this.trayMenu;
            niTray.Icon = (System.Drawing.Icon)resources.GetObject("niTray.Icon");
            niTray.Text = "Activity Simulator";
            niTray.DoubleClick += niTray_DoubleClick;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            AutoSize = true;
            AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            ClientSize = new System.Drawing.Size(417, 323);
            Controls.Add(txtKeyboardSink);
            Controls.Add(flpLayout);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
            Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            MaximizeBox = false;
            MinimizeBox = true;
            Name = "MainForm";
            Text = "Activity Simulator";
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
        private System.Windows.Forms.CheckBox cbKeyboardPredefinedText;
        private System.Windows.Forms.TextBox txtKeyboardPredefinedText;
        private System.Windows.Forms.TextBox txtKeyboardSink;
        private System.Windows.Forms.TrackBar tbKeyboardPeriod;
        private System.Windows.Forms.NumericUpDown nudKeyboardPeriod;
        private System.Windows.Forms.Label lbKeyboardPeriod;
        private System.Windows.Forms.Label lbLastKeyboard;
        private System.Windows.Forms.GroupBox grpMouse;
        private System.Windows.Forms.GroupBox grpKeyboard;
        private System.Windows.Forms.GroupBox grpWindow;
        private System.Windows.Forms.GroupBox grpHotkeys;
        private System.Windows.Forms.CheckBox cbTrayHotkeyEnabled;
        private System.Windows.Forms.Label lbHotkeyTrayDesc;
        private System.Windows.Forms.Label lbHotkeyTray;
        private System.Windows.Forms.Button btnSetHotkeyTray;
        private System.Windows.Forms.CheckBox cbHotkeyHideEnabled;
        private System.Windows.Forms.Label lbHotkeyHideDesc;
        private System.Windows.Forms.Label lbHotkeyHide;
        private System.Windows.Forms.Button btnSetHotkeyHide;
        private System.Windows.Forms.CheckBox cbHotkeyTopmostEnabled;
        private System.Windows.Forms.Label lbHotkeyTopmostDesc;
        private System.Windows.Forms.Label lbHotkeyTopmost;
        private System.Windows.Forms.Button btnSetHotkeyTopmost;
        private System.Windows.Forms.CheckBox cbHotkeyResizeBiggerEnabled;
        private System.Windows.Forms.Label lbHotkeyResizeBiggerDesc;
        private System.Windows.Forms.Label lbHotkeyResizeBigger;
        private System.Windows.Forms.Button btnSetHotkeyResizeBigger;
        private System.Windows.Forms.CheckBox cbHotkeyResizeSmallerEnabled;
        private System.Windows.Forms.Label lbHotkeyResizeSmallerDesc;
        private System.Windows.Forms.Label lbHotkeyResizeSmaller;
        private System.Windows.Forms.Button btnSetHotkeyResizeSmaller;
    }
}

