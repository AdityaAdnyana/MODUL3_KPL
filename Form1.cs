namespace project1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btSubmit_Click(object sender, EventArgs e)
        {
            
            if (tbInputName.Text != "")
            {
                labelOutputName.Text = "Halo " + tbInputName.Text;
            }
            else
            {
                labelOutputName.Text = "Tolong isi nama";

            }

        }
    }
}
