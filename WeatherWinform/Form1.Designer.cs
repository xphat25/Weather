namespace WeatherWinform
{
    partial class FrmWeatherClient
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
            if (disposing && (components != null))
            {
                components.Dispose();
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmWeatherClient));
            panelHeader = new Panel();
            lblCurrentDateTime = new Label();
            btnSearchWeather = new Button();
            txtCitySearch = new TextBox();
            panelCurrentWeather = new Panel();
            lblTempLow = new Label();
            label1 = new Label();
            lblWeatherDescription = new Label();
            lblCurrentTemp = new Label();
            picCurrentWeatherIcon = new PictureBox();
            lblCityName = new Label();
            panel1 = new Panel();
            lblVisibility = new Label();
            lblHumidity = new Label();
            lblPressure = new Label();
            lblWind = new Label();
            lblMoonset = new Label();
            lblMoonrise = new Label();
            lblSunset = new Label();
            lblSunrise = new Label();
            picVisibility = new PictureBox();
            picHumidity = new PictureBox();
            picPressure = new PictureBox();
            picWind = new PictureBox();
            picMoonset = new PictureBox();
            picMoonrise = new PictureBox();
            picSunset = new PictureBox();
            picSunrise = new PictureBox();
            panelHourly = new Panel();
            flowHourly = new FlowLayoutPanel();
            lblHourlyTitle = new Label();
            panelHeader.SuspendLayout();
            panelCurrentWeather.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picCurrentWeatherIcon).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picVisibility).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picHumidity).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picPressure).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picWind).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picMoonset).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picMoonrise).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picSunset).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picSunrise).BeginInit();
            panelHourly.SuspendLayout();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.Transparent;
            panelHeader.Controls.Add(lblCurrentDateTime);
            panelHeader.Controls.Add(btnSearchWeather);
            panelHeader.Controls.Add(txtCitySearch);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1338, 70);
            panelHeader.TabIndex = 0;
            // 
            // lblCurrentDateTime
            // 
            lblCurrentDateTime.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblCurrentDateTime.AutoSize = true;
            lblCurrentDateTime.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 163);
            lblCurrentDateTime.ForeColor = Color.Red;
            lblCurrentDateTime.Location = new Point(1031, 18);
            lblCurrentDateTime.Name = "lblCurrentDateTime";
            lblCurrentDateTime.Size = new Size(205, 23);
            lblCurrentDateTime.TabIndex = 2;
            lblCurrentDateTime.Text = "November 22, 12:35 PM";
            // 
            // btnSearchWeather
            // 
            btnSearchWeather.Location = new Point(754, 16);
            btnSearchWeather.Name = "btnSearchWeather";
            btnSearchWeather.Size = new Size(90, 34);
            btnSearchWeather.TabIndex = 1;
            btnSearchWeather.Text = "Search";
            btnSearchWeather.UseVisualStyleBackColor = true;
            btnSearchWeather.Click += btnSearchWeather_Click;
            // 
            // txtCitySearch
            // 
            txtCitySearch.Font = new Font("Segoe UI", 10F);
            txtCitySearch.Location = new Point(473, 20);
            txtCitySearch.Name = "txtCitySearch";
            txtCitySearch.Size = new Size(250, 30);
            txtCitySearch.TabIndex = 0;
            txtCitySearch.Text = "Search City";
            // 
            // panelCurrentWeather
            // 
            panelCurrentWeather.BackColor = Color.Transparent;
            panelCurrentWeather.Controls.Add(lblTempLow);
            panelCurrentWeather.Controls.Add(label1);
            panelCurrentWeather.Controls.Add(lblWeatherDescription);
            panelCurrentWeather.Controls.Add(lblCurrentTemp);
            panelCurrentWeather.Controls.Add(picCurrentWeatherIcon);
            panelCurrentWeather.Controls.Add(lblCityName);
            panelCurrentWeather.Location = new Point(108, 76);
            panelCurrentWeather.Name = "panelCurrentWeather";
            panelCurrentWeather.Size = new Size(1082, 146);
            panelCurrentWeather.TabIndex = 1;
            // 
            // lblTempLow
            // 
            lblTempLow.AutoSize = true;
            lblTempLow.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 163);
            lblTempLow.Location = new Point(293, 110);
            lblTempLow.Name = "lblTempLow";
            lblTempLow.Size = new Size(96, 28);
            lblTempLow.TabIndex = 5;
            lblTempLow.Text = "Low: --°C";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 163);
            label1.Location = new Point(170, 110);
            label1.Name = "label1";
            label1.Size = new Size(103, 28);
            label1.TabIndex = 4;
            label1.Text = "High: --°C";
            // 
            // lblWeatherDescription
            // 
            lblWeatherDescription.AutoSize = true;
            lblWeatherDescription.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 163);
            lblWeatherDescription.Location = new Point(382, 46);
            lblWeatherDescription.Name = "lblWeatherDescription";
            lblWeatherDescription.Size = new Size(422, 38);
            lblWeatherDescription.TabIndex = 3;
            lblWeatherDescription.Text = "Feels like 11.6°C, overcast clouds";
            // 
            // lblCurrentTemp
            // 
            lblCurrentTemp.AutoSize = true;
            lblCurrentTemp.Font = new Font("Segoe UI", 30F, FontStyle.Bold, GraphicsUnit.Point, 163);
            lblCurrentTemp.Location = new Point(220, 39);
            lblCurrentTemp.Name = "lblCurrentTemp";
            lblCurrentTemp.Size = new Size(137, 67);
            lblCurrentTemp.TabIndex = 2;
            lblCurrentTemp.Text = "12°C";
            // 
            // picCurrentWeatherIcon
            // 
            picCurrentWeatherIcon.Image = (Image)resources.GetObject("picCurrentWeatherIcon.Image");
            picCurrentWeatherIcon.Location = new Point(154, 39);
            picCurrentWeatherIcon.Name = "picCurrentWeatherIcon";
            picCurrentWeatherIcon.Size = new Size(60, 60);
            picCurrentWeatherIcon.SizeMode = PictureBoxSizeMode.Zoom;
            picCurrentWeatherIcon.TabIndex = 1;
            picCurrentWeatherIcon.TabStop = false;
            // 
            // lblCityName
            // 
            lblCityName.AutoSize = true;
            lblCityName.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 163);
            lblCityName.Location = new Point(154, -10);
            lblCityName.Name = "lblCityName";
            lblCityName.Size = new Size(193, 46);
            lblCityName.TabIndex = 0;
            lblCityName.Text = "Athlone, IE";
            // 
            // panel1
            // 
            panel1.BackColor = Color.Transparent;
            panel1.Controls.Add(lblVisibility);
            panel1.Controls.Add(lblHumidity);
            panel1.Controls.Add(lblPressure);
            panel1.Controls.Add(lblWind);
            panel1.Controls.Add(lblMoonset);
            panel1.Controls.Add(lblMoonrise);
            panel1.Controls.Add(lblSunset);
            panel1.Controls.Add(lblSunrise);
            panel1.Controls.Add(picVisibility);
            panel1.Controls.Add(picHumidity);
            panel1.Controls.Add(picPressure);
            panel1.Controls.Add(picWind);
            panel1.Controls.Add(picMoonset);
            panel1.Controls.Add(picMoonrise);
            panel1.Controls.Add(picSunset);
            panel1.Controls.Add(picSunrise);
            panel1.Location = new Point(213, 228);
            panel1.Name = "panel1";
            panel1.Size = new Size(894, 185);
            panel1.TabIndex = 2;
            panel1.Paint += panel1_Paint;
            // 
            // lblVisibility
            // 
            lblVisibility.AutoSize = true;
            lblVisibility.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 163);
            lblVisibility.Location = new Point(761, 120);
            lblVisibility.Name = "lblVisibility";
            lblVisibility.Size = new Size(68, 20);
            lblVisibility.TabIndex = 15;
            lblVisibility.Text = "10.00 km";
            // 
            // lblHumidity
            // 
            lblHumidity.AutoSize = true;
            lblHumidity.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 163);
            lblHumidity.Location = new Point(570, 120);
            lblHumidity.Name = "lblHumidity";
            lblHumidity.Size = new Size(38, 20);
            lblHumidity.TabIndex = 14;
            lblHumidity.Text = "88%";
            // 
            // lblPressure
            // 
            lblPressure.AutoSize = true;
            lblPressure.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 163);
            lblPressure.Location = new Point(369, 125);
            lblPressure.Name = "lblPressure";
            lblPressure.Size = new Size(69, 20);
            lblPressure.TabIndex = 13;
            lblPressure.Text = "1029 hPa";
            // 
            // lblWind
            // 
            lblWind.AutoSize = true;
            lblWind.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 163);
            lblWind.Location = new Point(157, 125);
            lblWind.Name = "lblWind";
            lblWind.Size = new Size(106, 20);
            lblWind.TabIndex = 12;
            lblWind.Text = "6.07 m/s WSW";
            // 
            // lblMoonset
            // 
            lblMoonset.AutoSize = true;
            lblMoonset.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 163);
            lblMoonset.Location = new Point(761, 40);
            lblMoonset.Name = "lblMoonset";
            lblMoonset.Size = new Size(72, 20);
            lblMoonset.TabIndex = 11;
            lblMoonset.Text = "04:46 am";
            // 
            // lblMoonrise
            // 
            lblMoonrise.AutoSize = true;
            lblMoonrise.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 163);
            lblMoonrise.Location = new Point(560, 40);
            lblMoonrise.Name = "lblMoonrise";
            lblMoonrise.Size = new Size(71, 20);
            lblMoonrise.TabIndex = 10;
            lblMoonrise.Text = "07:33 pm";
            // 
            // lblSunset
            // 
            lblSunset.AutoSize = true;
            lblSunset.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 163);
            lblSunset.Location = new Point(369, 40);
            lblSunset.Name = "lblSunset";
            lblSunset.Size = new Size(73, 20);
            lblSunset.TabIndex = 9;
            lblSunset.Text = "04:26 PM";
            // 
            // lblSunrise
            // 
            lblSunrise.AutoSize = true;
            lblSunrise.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 163);
            lblSunrise.Location = new Point(174, 40);
            lblSunrise.Name = "lblSunrise";
            lblSunrise.Size = new Size(73, 20);
            lblSunrise.TabIndex = 8;
            lblSunrise.Text = "08:09 AM";
            lblSunrise.Click += lblSunrise_Click;
            // 
            // picVisibility
            // 
            picVisibility.Image = (Image)resources.GetObject("picVisibility.Image");
            picVisibility.Location = new Point(652, 107);
            picVisibility.Name = "picVisibility";
            picVisibility.Size = new Size(72, 54);
            picVisibility.SizeMode = PictureBoxSizeMode.Zoom;
            picVisibility.TabIndex = 7;
            picVisibility.TabStop = false;
            // 
            // picHumidity
            // 
            picHumidity.Image = (Image)resources.GetObject("picHumidity.Image");
            picHumidity.Location = new Point(464, 107);
            picHumidity.Name = "picHumidity";
            picHumidity.Size = new Size(72, 54);
            picHumidity.SizeMode = PictureBoxSizeMode.Zoom;
            picHumidity.TabIndex = 6;
            picHumidity.TabStop = false;
            // 
            // picPressure
            // 
            picPressure.Image = (Image)resources.GetObject("picPressure.Image");
            picPressure.Location = new Point(270, 107);
            picPressure.Name = "picPressure";
            picPressure.Size = new Size(72, 54);
            picPressure.SizeMode = PictureBoxSizeMode.Zoom;
            picPressure.TabIndex = 5;
            picPressure.TabStop = false;
            // 
            // picWind
            // 
            picWind.Image = (Image)resources.GetObject("picWind.Image");
            picWind.Location = new Point(74, 107);
            picWind.Name = "picWind";
            picWind.Size = new Size(72, 54);
            picWind.SizeMode = PictureBoxSizeMode.Zoom;
            picWind.TabIndex = 4;
            picWind.TabStop = false;
            // 
            // picMoonset
            // 
            picMoonset.Image = (Image)resources.GetObject("picMoonset.Image");
            picMoonset.Location = new Point(652, 21);
            picMoonset.Name = "picMoonset";
            picMoonset.Size = new Size(72, 54);
            picMoonset.SizeMode = PictureBoxSizeMode.Zoom;
            picMoonset.TabIndex = 3;
            picMoonset.TabStop = false;
            // 
            // picMoonrise
            // 
            picMoonrise.Image = (Image)resources.GetObject("picMoonrise.Image");
            picMoonrise.Location = new Point(464, 21);
            picMoonrise.Name = "picMoonrise";
            picMoonrise.Size = new Size(72, 54);
            picMoonrise.SizeMode = PictureBoxSizeMode.Zoom;
            picMoonrise.TabIndex = 2;
            picMoonrise.TabStop = false;
            // 
            // picSunset
            // 
            picSunset.Image = (Image)resources.GetObject("picSunset.Image");
            picSunset.Location = new Point(270, 21);
            picSunset.Name = "picSunset";
            picSunset.Size = new Size(72, 54);
            picSunset.SizeMode = PictureBoxSizeMode.Zoom;
            picSunset.TabIndex = 1;
            picSunset.TabStop = false;
            // 
            // picSunrise
            // 
            picSunrise.BackColor = Color.Transparent;
            picSunrise.Image = (Image)resources.GetObject("picSunrise.Image");
            picSunrise.Location = new Point(74, 21);
            picSunrise.Name = "picSunrise";
            picSunrise.Size = new Size(72, 54);
            picSunrise.SizeMode = PictureBoxSizeMode.Zoom;
            picSunrise.TabIndex = 0;
            picSunrise.TabStop = false;
            // 
            // panelHourly
            // 
            panelHourly.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panelHourly.BackColor = Color.Transparent;
            panelHourly.BorderStyle = BorderStyle.FixedSingle;
            panelHourly.Controls.Add(flowHourly);
            panelHourly.Location = new Point(158, 433);
            panelHourly.Name = "panelHourly";
            panelHourly.Padding = new Padding(20, 25, 20, 15);
            panelHourly.Size = new Size(987, 181);
            panelHourly.TabIndex = 3;
            // 
            // flowHourly
            // 
            flowHourly.AutoScroll = true;
            flowHourly.Dock = DockStyle.Fill;
            flowHourly.Location = new Point(20, 25);
            flowHourly.Margin = new Padding(0);
            flowHourly.Name = "flowHourly";
            flowHourly.Size = new Size(945, 139);
            flowHourly.TabIndex = 0;
            flowHourly.WrapContents = false;
            // 
            // lblHourlyTitle
            // 
            lblHourlyTitle.AutoSize = true;
            lblHourlyTitle.BackColor = Color.Transparent;
            lblHourlyTitle.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 163);
            lblHourlyTitle.Location = new Point(172, 420);
            lblHourlyTitle.Name = "lblHourlyTitle";
            lblHourlyTitle.Size = new Size(135, 23);
            lblHourlyTitle.TabIndex = 4;
            lblHourlyTitle.Text = "Hourly Forecast";
            // 
            // FrmWeatherClient
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1338, 633);
            Controls.Add(lblHourlyTitle);
            Controls.Add(panelHourly);
            Controls.Add(panel1);
            Controls.Add(panelCurrentWeather);
            Controls.Add(panelHeader);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "FrmWeatherClient";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Weather Forecast";
            Load += Form1_Load;
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            panelCurrentWeather.ResumeLayout(false);
            panelCurrentWeather.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picCurrentWeatherIcon).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picVisibility).EndInit();
            ((System.ComponentModel.ISupportInitialize)picHumidity).EndInit();
            ((System.ComponentModel.ISupportInitialize)picPressure).EndInit();
            ((System.ComponentModel.ISupportInitialize)picWind).EndInit();
            ((System.ComponentModel.ISupportInitialize)picMoonset).EndInit();
            ((System.ComponentModel.ISupportInitialize)picMoonrise).EndInit();
            ((System.ComponentModel.ISupportInitialize)picSunset).EndInit();
            ((System.ComponentModel.ISupportInitialize)picSunrise).EndInit();
            panelHourly.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panelHeader;
        private TextBox txtCitySearch;
        private Button btnSearchWeather;
        private Label lblCurrentDateTime;
        private Panel panelCurrentWeather;
        private Label lblCityName;
        private PictureBox picCurrentWeatherIcon;
        private Label lblCurrentTemp;
        private Label lblWeatherDescription;
        private Label label1;
        private Label lblTempLow;
        private Panel panel1;
        private PictureBox picSunrise;
        private PictureBox picMoonset;
        private PictureBox picMoonrise;
        private PictureBox picSunset;
        private PictureBox picVisibility;
        private PictureBox picHumidity;
        private PictureBox picPressure;
        private PictureBox picWind;
        private Label lblVisibility;
        private Label lblHumidity;
        private Label lblPressure;
        private Label lblWind;
        private Label lblMoonset;
        private Label lblMoonrise;
        private Label lblSunset;
        private Label lblSunrise;
        private Panel panelHourly;
        private Label lblHourlyTitle;
        private FlowLayoutPanel flowHourly;
    }
}
