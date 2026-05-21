using TokoApp.Controllers;

namespace TokoApp.Views
{
    public partial class Form1 : Form
    {
        private ProdukController _controller = new ProdukController();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = _controller.GetAll();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string nama = txtNama.Text;
            decimal harga = decimal.Parse(txtHarga.Text);
            int stok = int.Parse(txtStok.Text);

            _controller.TambahStoredProcedure(nama, harga, stok);

            // Refresh grid setelah tambah
            dataGridView1.DataSource = _controller.GetAll();

            // Kosongkan textbox
            txtNama.Text = "";
            txtHarga.Text = "";
            txtStok.Text = "";

            MessageBox.Show("Produk berhasil ditambahkan!");
        }
    }
}
