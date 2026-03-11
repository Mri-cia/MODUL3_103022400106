namespace MODUL3_103022400106
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int nilaiInput = 0;
            double hasil = 0;
            var satuanPertama = comboBox1.SelectedItem;
            var satuanKedua = comboBox2.SelectedItem;

            if (satuanPertama == null || satuanKedua == null)
            {
                MessageBox.Show("Pilih satuan terlebih dahulu");
                return;
            }

            try
            {
                nilaiInput = int.Parse(textBox1.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Masukan angka valid");
                return;
            }


            if (satuanPertama.Equals("Celcius"))
            {
                if (satuanKedua.Equals("Fahrenheit"))
                {
                    hasil = nilaiInput * (9 / 5) + 32;
                }
                if (satuanKedua.Equals("Kelvin"))
                {
                    hasil = (double)nilaiInput + 273.15;
                }
                if (satuanKedua.Equals("Reamur"))
                {
                    hasil = nilaiInput * 4 / 5;
                }
            }
            if (satuanPertama.Equals("Fahrenheit"))
            {
                if (satuanKedua.Equals("Celcius"))
                {
                    hasil = (nilaiInput - 32) * (5 / 9);
                }
            }
            if (satuanPertama.Equals("Kelvin"))
            {
                if (satuanKedua.Equals("Celcius"))
                {
                    hasil = (double)nilaiInput - 273.15 ;
                }
            }
            if (satuanPertama.Equals("Reamur"))
            {
                if (satuanKedua.Equals("Celcius"))
                {
                    hasil = nilaiInput * 5 / 4;
                }
            }


            hasilLabel.Text = hasil.ToString();
        }
    }
}
