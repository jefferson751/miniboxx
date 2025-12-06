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
using System.Xml.Linq;

namespace miniboxx
{
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form1 form = new Form1();
            form.Show();
            this.Hide();
        }

        private void lista_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            const string connStr = "server=localhost;Database=miniboxx;Uid=root;Pwd=123456";
            const string sql = "select c.nome as nomecliente, p.nome  as nomeproduto,p.valor from produto p  INNER JOIN cliente c ON c.cpf= p.cpf  where p.cpf = @elemento";
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@elemento", elemento.Text);

                    lista.Clear();
                    conn.Open();
                    var r = cmd.ExecuteReader();
                    decimal vl = 0;
                    while (r.Read())
                    {
                        lista.Text += "\r\n" + r["nomecliente"] + " " + r["nomeproduto"] + " " + r["valor"];
                        vl = r.GetDecimal("valor") + vl;




                    }
                    vlr.Text = vl.ToString();




                }
            }
        }
    }
}
