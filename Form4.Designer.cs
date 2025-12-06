namespace miniboxx
{
    partial class Form4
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
            button1 = new Button();
            button2 = new Button();
            label1 = new Label();
            label2 = new Label();
            elemento = new TextBox();
            lista = new TextBox();
            vlr = new Label();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(205, 315);
            button1.Name = "button1";
            button1.Size = new Size(108, 36);
            button1.TabIndex = 0;
            button1.Text = "VOLTAR";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(384, 315);
            button2.Name = "button2";
            button2.Size = new Size(108, 36);
            button2.TabIndex = 1;
            button2.Text = "VERIFICAR";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(341, 32);
            label1.Name = "label1";
            label1.Size = new Size(28, 15);
            label1.TabIndex = 2;
            label1.Text = "CPF";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(286, 85);
            label2.Name = "label2";
            label2.Size = new Size(142, 15);
            label2.TabIndex = 2;
            label2.Text = "PRODUTOS COMPRADOS";
            // 
            // elemento
            // 
            elemento.Location = new Point(286, 50);
            elemento.Name = "elemento";
            elemento.Size = new Size(142, 23);
            elemento.TabIndex = 3;
            // 
            // lista
            // 
            lista.Location = new Point(219, 122);
            lista.Multiline = true;
            lista.Name = "lista";
            lista.Size = new Size(273, 124);
            lista.TabIndex = 4;
            lista.TextChanged += lista_TextChanged;
            // 
            // vlr
            // 
            vlr.AutoSize = true;
            vlr.Location = new Point(220, 271);
            vlr.Name = "vlr";
            vlr.Size = new Size(33, 15);
            vlr.TabIndex = 5;
            vlr.Text = "valor";
            // 
            // Form4
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(723, 450);
            Controls.Add(vlr);
            Controls.Add(lista);
            Controls.Add(elemento);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(button2);
            Controls.Add(button1);
            Name = "Form4";
            Text = "Form4";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Button button2;
        private Label label1;
        private Label label2;
        private TextBox elemento;
        private TextBox lista;
        private Label vlr;
    }
}