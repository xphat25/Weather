using System.Net.Sockets;
using System.Text;
using System.Text.Json;


namespace WeatherWinform
{
    public partial class FrmWeatherClient : Form
    {
        public FrmWeatherClient()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadHourlyForecast();
        }


        private void lblTempHighLow_Click(object sender, EventArgs e)
        {

        }

        private void lblSunrise_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel4_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void panel5_Paint(object sender, PaintEventArgs e)
        {

        }
        private Panel CreateHourlyCard(
        string time,
        Image icon,
        string temp,
        string description)
        {
            Panel card = new Panel
            {
                Width = 120,
                Height = 155,
                Margin = new Padding(10),
                BackColor = Color.FromArgb(220, Color.White)
            };

            // Header giờ (màu xanh)
            Label lblTime = new Label
            {
                Text = time,
                Dock = DockStyle.Top,
                Height = 28,
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.FromArgb(120, 180, 230),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };

            PictureBox picIcon = new PictureBox
            {
                Image = icon,
                SizeMode = PictureBoxSizeMode.Zoom,
                Height = 45,
                Dock = DockStyle.Top,
                Margin = new Padding(0, 8, 0, 4)
            };

            Label lblTemp = new Label
            {
                Text = temp,
                Dock = DockStyle.Top,
                Height = 25,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };

            Label lblDesc = new Label
            {
                Text = description,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.TopCenter,
                Font = new Font("Segoe UI", 8),
                Padding = new Padding(5)
            };

            card.Controls.Add(lblDesc);
            card.Controls.Add(lblTemp);
            card.Controls.Add(picIcon);
            card.Controls.Add(lblTime);

            return card;
        }
        private void LoadHourlyForecast()
        {
            flowHourly.Controls.Clear();

            flowHourly.Controls.Add(
                CreateHourlyCard(
                    "3:00 PM",
                    Properties.Resources.cloud,
                    "12°C",
                    "Broken Clouds"));

            flowHourly.Controls.Add(
                CreateHourlyCard(
                    "6:00 PM",
                    Properties.Resources.cloud,
                    "12°C",
                    "Overcast"));

            flowHourly.Controls.Add(
                CreateHourlyCard(
                    "9:00 PM",
                    Properties.Resources.cloud,
                    "12°C",
                    "Overcast"));

            flowHourly.Controls.Add(
                CreateHourlyCard(
                    "12:00 AM",
                    Properties.Resources.cloud,
                    "12°C",
                    "Overcast"));

            flowHourly.Controls.Add(
                CreateHourlyCard(
                    "3:00 AM",
                    Properties.Resources.cloud,
                    "11°C",
                    "Scattered"));

            flowHourly.Controls.Add(
                CreateHourlyCard(
                    "6:00 AM",
                    Properties.Resources.cloud,
                    "11°C",
                    "Broken"));
        }

        private void btnSearchWeather_Click(object sender, EventArgs e)
        {
            string city = txtCity.Text.Trim();
            if (string.IsNullOrEmpty(city)) return;

            string json = RequestWeatherFromServer(city);

            if (json != null)
            {
                MessageBox.Show(json); // TEST: thấy JSON là OK
            }
        }
    }
}
