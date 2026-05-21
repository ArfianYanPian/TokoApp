namespace TokoApp.Views
{
    partial class Form1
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
            dataGridView1 = new DataGridView();
            label1 = new Label();
            Label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtNama = new TextBox();
            txtHarga = new TextBox();
            txtStok = new TextBox();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(25, 42);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.Size = new Size(752, 225);
            dataGridView1.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(326, 9);
            label1.Name = "label1";
            label1.Size = new Size(123, 25);
            label1.TabIndex = 1;
            label1.Text = "Daftar Produk";
            // 
            // Label2
            // 
            Label2.AutoSize = true;
            Label2.Location = new Point(25, 279);
            Label2.Name = "Label2";
            Label2.Size = new Size(59, 25);
            Label2.TabIndex = 2;
            Label2.Text = "Nama";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(205, 279);
            label3.Name = "label3";
            label3.Size = new Size(60, 25);
            label3.TabIndex = 3;
            label3.Text = "Harga";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(382, 279);
            label4.Name = "label4";
            label4.Size = new Size(47, 25);
            label4.TabIndex = 4;
            label4.Text = "Stok";
            // 
            // txtNama
            // 
            txtNama.Location = new Point(25, 300);
            txtNama.Name = "txtNama";
            txtNama.Size = new Size(150, 31);
            txtNama.TabIndex = 5;
            // 
            // txtHarga
            // 
            txtHarga.Location = new Point(205, 300);
            txtHarga.Name = "txtHarga";
            txtHarga.Size = new Size(150, 31);
            txtHarga.TabIndex = 6;
            // 
            // txtStok
            // 
            txtStok.Location = new Point(382, 307);
            txtStok.Name = "txtStok";
            txtStok.Size = new Size(150, 31);
            txtStok.TabIndex = 7;
            // 
            // button1
            // 
            button1.Location = new Point(490, 383);
            button1.Name = "button1";
            button1.Size = new Size(112, 34);
            button1.TabIndex = 8;
            button1.Text = "Tambah";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(button1);
            Controls.Add(txtStok);
            Controls.Add(txtHarga);
            Controls.Add(txtNama);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(Label2);
            Controls.Add(label1);
            Controls.Add(dataGridView1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private Label label1;
        private Label Label2;
        private Label label3;
        private Label label4;
        private TextBox txtNama;
        private TextBox txtHarga;
        private TextBox txtStok;
        private Button button1;
    }
}
