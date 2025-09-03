using System;
using System.Windows.Forms;

namespace form_donasi_online
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            // Tambahin metode pembayaran ke ComboBox
            comboBoxMetode.Items.Add("Dana");
            comboBoxMetode.Items.Add("OVO");
            comboBoxMetode.Items.Add("GoPay");
            comboBoxMetode.Items.Add("Bank Transfer");
            comboBoxMetode.Items.Add("ShopeePay");
        }

        private void buttonDonate_Click(object sender, EventArgs e)
        {
            string nama = textBoxNama.Text;
            string nominal = textBoxNominal.Text;
            string metode = comboBoxMetode.SelectedItem != null ? comboBoxMetode.SelectedItem.ToString() : "Belum dipilih";
            string word = textBoxWord.Text;

            string output = "=== DONASI BERHASIL ===\n" +
                            $"Nama: {nama}\n" +
                            $"Nominal: Rp {nominal}\n" +
                            $"Bayar via: {metode}\n" +
                            $"Catatan: {word}\n" +
                            "Terima kasih atas donasi Anda 🙏";

            richTextBoxOutput.Text = output;
        }
    }
}
