namespace miniboxx
{
    partial class Form3
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            nome = new TextBox();
            cpf = new TextBox();
            codigo_produto = new TextBox();
            valor = new TextBox();
            button1 = new Button();
            button2 = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(318, 29);
            label1.Name = "label1";
            label1.Size = new Size(129, 15);
            label1.TabIndex = 0;
            label1.Text = "CADASTRAR PRODUTO";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(364, 63);
            label2.Name = "label2";
            label2.Size = new Size(42, 15);
            label2.TabIndex = 0;
            label2.Text = "NOME";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(371, 132);
            label3.Name = "label3";
            label3.Size = new Size(28, 15);
            label3.TabIndex = 0;
            label3.Text = "CPF";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(319, 189);
            label4.Name = "label4";
            label4.Size = new Size(128, 15);
            label4.TabIndex = 0;
            label4.Text = "CÓDIGO DO PRODUTO";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(364, 258);
            label5.Name = "label5";
            label5.Size = new Size(43, 15);
            label5.TabIndex = 0;
            label5.Text = "VALOR";
            // 
            // nome
            // 
            nome.Location = new Point(336, 81);
            nome.Name = "nome";
            nome.Size = new Size(100, 23);
            nome.TabIndex = 1;
            // 
            // cpf
            // 
            cpf.Location = new Point(336, 150);
            cpf.Name = "cpf";
            cpf.Size = new Size(100, 23);
            cpf.TabIndex = 2;
            // 
            // codigo_produto
            // 
            codigo_produto.Location = new Point(336, 218);
            codigo_produto.Name = "codigo_produto";
            codigo_produto.Size = new Size(100, 23);
            codigo_produto.TabIndex = 3;
            // 
            // valor
            // 
            valor.Location = new Point(336, 276);
            valor.Name = "valor";
            valor.Size = new Size(100, 23);
            valor.TabIndex = 4;
            // 
            // button1
            // 
            button1.Location = new Point(242, 324);
            button1.Name = "button1";
            button1.Size = new Size(82, 34);
            button1.TabIndex = 5;
            button1.Text = "CADASTRAR";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(451, 324);
            button2.Name = "button2";
            button2.Size = new Size(96, 34);
            button2.TabIndex = 6;
            button2.Text = "VOLTAR";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // Form3
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(valor);
            Controls.Add(codigo_produto);
            Controls.Add(cpf);
            Controls.Add(nome);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form3";
            Text = "Form3";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox nome;
        private TextBox cpf;
        private TextBox codigo_produto;
        private TextBox valor;
        private Button button1;
        private Button button2;
    }
}