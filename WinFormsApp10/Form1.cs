namespace WinFormsApp10
{
    public partial class Form1 : Form
    {
        private HttpClient client = new HttpClient();

        public Form1()
        {
            InitializeComponent();
        }

        private async void btnSend_Click(object sender, EventArgs e)
        {
            try
            {
                string url = txtUrl.Text;

                if (string.IsNullOrWhiteSpace(url))
                    throw new Exception("¬ведите URL");

                var response = await client.GetAsync(url);
                response.EnsureSuccessStatusCode();

                string result = await response.Content.ReadAsStringAsync();

                txtResult.Text = result;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "ќшибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}
