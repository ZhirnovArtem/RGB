namespace RGB
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            trackBar1.Minimum = 0;
            trackBar1.Maximum = 255;
            trackBar1.Value = 0;
            trackBar2.Minimum = 0;
            trackBar2.Maximum = 255;
            trackBar2.Value = 0;
            trackBar3.Minimum = 0;
            trackBar3.Maximum = 255;
            trackBar3.Value = 0;
            trackBar1.Scroll += TrackBar_Scroll;
            trackBar2.Scroll += TrackBar_Scroll;
            trackBar3.Scroll += TrackBar_Scroll;


        }

        private void TrackBar_Scroll(object sender, EventArgs e)
        {
            UpdateColor();
        }

        private void UpdateColor()
        {
            int red = trackBar1.Value;
            int green = trackBar2.Value;
            int blue = trackBar3.Value;
            Color color = Color.FromArgb(red, green, blue);
            panel1.BackColor = color;
            string hexcolor = $"#{red:X2}{green:X2}{blue:X2}";
            label5.Text = hexcolor;
        }
    }
}
