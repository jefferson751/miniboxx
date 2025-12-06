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
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form1 form = new Form1();
            form.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            const string connStr = "Server=localhost;Database=miniboxx;Uid=root;Pwd=123456";
            const string sql = "INSERT INTO produto (cpf,codigo_produto,nome,valor) VALUES (@cpf,@codigo_produto,@nome,@valor)";

            using (MySql.Data.MySqlClient.MySqlConnection conn = new MySqlConnection(connStr))
            {
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {

                    // Corrigir nome do parâmetro para @campo
                    cmd.Parameters.AddWithValue("@cpf", cpf.Text);
                    cmd.Parameters.AddWithValue("@codigo_produto", Int64.Parse(codigo_produto.Text));
                    cmd.Parameters.AddWithValue("@nome", nome.Text);
                    cmd.Parameters.AddWithValue("@valor", float.Parse(valor.Text));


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
