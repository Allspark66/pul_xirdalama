namespace Tapsiriq_9
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            int amount = Convert.ToInt32(mebleg.Text);
            int[] notes =  { 500, 200, 100, 50, 20, 10, 5, 1 };
            string result = "Pul burada qaytarılacaq:\n\n";

            foreach (int note in notes)
            {
                int count = amount / note;
                if (count > 0)
                {
                    result += $"{note} AZN - {count} ədəd\n";
                    amount -= count * note;
                }
            }

            if (amount > 0)
                result += "\n Bu məbləği qaytarmaq olmur ";
            else
                result += "\n Zəhmət olmasa pulunuzu götürün.";

            MessageBox.Show(result, "ATM Nəticəsi");

        }

    }
    
}
