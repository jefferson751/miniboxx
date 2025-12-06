using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace miniboxx
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form1 form = new Form1();
            form.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            const string connStr = "Server=localhost;Database=miniboxx;Uid=root;Pwd=123456";
            const string sql = "INSERT INTO cliente (cpf,nome) VALUES (@cpf,@nome)";

            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {

                    // Corrigir nome do parâmetro para @campo
                    cmd.Parameters.AddWithValue("@cpf", cpf.Text);
                    cmd.Parameters.AddWithValue("@nome", nome.Text);


                    try
                    {
                        conn.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();
                        MessageBox.Show(rowsAffected > 0 ? "Registro inserido com sucesso!" : "Nenhuma linha foi inserida.");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Erro: {ex.Message}");
                    }
                }
            }
        }
    }
}
