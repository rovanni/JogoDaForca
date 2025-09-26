namespace JogoDaForca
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
            txtLetra = new TextBox();
            btnTentar = new Button();
            lblLetrasTentadas = new Label();
            btnNovoJogo = new Button();
            textPalavra = new TextBox();
            label1 = new Label();
            textBoxTentativas = new TextBox();
            textBoxLetrasTentadas = new TextBox();
            label2 = new Label();
            pictureBoxForca = new PictureBox();
            groupBox1 = new GroupBox();
            groupBox2 = new GroupBox();
            lblMensagem = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBoxForca).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // txtLetra
            // 
            txtLetra.Location = new Point(12, 176);
            txtLetra.Margin = new Padding(3, 2, 3, 2);
            txtLetra.Name = "txtLetra";
            txtLetra.Size = new Size(110, 25);
            txtLetra.TabIndex = 1;
            // 
            // btnTentar
            // 
            btnTentar.Cursor = Cursors.Hand;
            btnTentar.FlatStyle = FlatStyle.Flat;
            btnTentar.ForeColor = Color.White;
            btnTentar.Location = new Point(12, 218);
            btnTentar.Margin = new Padding(3, 2, 3, 2);
            btnTentar.Name = "btnTentar";
            btnTentar.Size = new Size(82, 26);
            btnTentar.TabIndex = 2;
            btnTentar.Text = "Tentar";
            btnTentar.UseVisualStyleBackColor = true;
            btnTentar.Click += btnTentar_Click_1;
            // 
            // lblLetrasTentadas
            // 
            lblLetrasTentadas.AutoSize = true;
            lblLetrasTentadas.Location = new Point(8, 33);
            lblLetrasTentadas.Name = "lblLetrasTentadas";
            lblLetrasTentadas.Size = new Size(98, 17);
            lblLetrasTentadas.TabIndex = 4;
            lblLetrasTentadas.Text = "Qtd. Tentadas:";
            // 
            // btnNovoJogo
            // 
            btnNovoJogo.Cursor = Cursors.Hand;
            btnNovoJogo.FlatStyle = FlatStyle.Flat;
            btnNovoJogo.ForeColor = Color.White;
            btnNovoJogo.Location = new Point(12, 257);
            btnNovoJogo.Margin = new Padding(3, 2, 3, 2);
            btnNovoJogo.Name = "btnNovoJogo";
            btnNovoJogo.Size = new Size(82, 26);
            btnNovoJogo.TabIndex = 5;
            btnNovoJogo.Text = "Novo Jogo";
            btnNovoJogo.UseVisualStyleBackColor = true;
            btnNovoJogo.Click += btnNovoJogo_Click_1;
            // 
            // textPalavra
            // 
            textPalavra.BackColor = Color.WhiteSmoke;
            textPalavra.BorderStyle = BorderStyle.None;
            textPalavra.Enabled = false;
            textPalavra.Font = new Font("Segoe UI", 27.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textPalavra.Location = new Point(12, 420);
            textPalavra.Margin = new Padding(3, 2, 3, 2);
            textPalavra.Name = "textPalavra";
            textPalavra.Size = new Size(589, 50);
            textPalavra.TabIndex = 6;
            textPalavra.TextAlign = HorizontalAlignment.Center;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 387);
            label1.Name = "label1";
            label1.Size = new Size(57, 17);
            label1.TabIndex = 7;
            label1.Text = "Palavra:";
            // 
            // textBoxTentativas
            // 
            textBoxTentativas.Enabled = false;
            textBoxTentativas.Location = new Point(8, 52);
            textBoxTentativas.Margin = new Padding(3, 2, 3, 2);
            textBoxTentativas.Name = "textBoxTentativas";
            textBoxTentativas.Size = new Size(279, 25);
            textBoxTentativas.TabIndex = 8;
            // 
            // textBoxLetrasTentadas
            // 
            textBoxLetrasTentadas.Enabled = false;
            textBoxLetrasTentadas.Location = new Point(8, 118);
            textBoxLetrasTentadas.Margin = new Padding(3, 2, 3, 2);
            textBoxLetrasTentadas.Name = "textBoxLetrasTentadas";
            textBoxLetrasTentadas.Size = new Size(279, 25);
            textBoxLetrasTentadas.TabIndex = 10;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(8, 99);
            label2.Name = "label2";
            label2.Size = new Size(108, 17);
            label2.TabIndex = 9;
            label2.Text = "Letras Tentadas:";
            // 
            // pictureBoxForca
            // 
            pictureBoxForca.BackColor = Color.Transparent;
            pictureBoxForca.Location = new Point(330, 37);
            pictureBoxForca.Name = "pictureBoxForca";
            pictureBoxForca.Size = new Size(255, 321);
            pictureBoxForca.TabIndex = 11;
            pictureBoxForca.TabStop = false;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnTentar);
            groupBox1.Controls.Add(textBoxTentativas);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(textBoxLetrasTentadas);
            groupBox1.Controls.Add(btnNovoJogo);
            groupBox1.Controls.Add(lblLetrasTentadas);
            groupBox1.Controls.Add(txtLetra);
            groupBox1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(12, 13);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(297, 358);
            groupBox1.TabIndex = 12;
            groupBox1.TabStop = false;
            groupBox1.Text = "Status do Jogo";
            // 
            // groupBox2
            // 
            groupBox2.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox2.Location = new Point(315, 13);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(286, 358);
            groupBox2.TabIndex = 13;
            groupBox2.TabStop = false;
            groupBox2.Text = "Forca";
            // 
            // lblMensagem
            // 
            lblMensagem.AutoSize = true;
            lblMensagem.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMensagem.ForeColor = Color.Green;
            lblMensagem.Location = new Point(175, 376);
            lblMensagem.Name = "lblMensagem";
            lblMensagem.Size = new Size(0, 37);
            lblMensagem.TabIndex = 14;
            lblMensagem.TextAlign = ContentAlignment.MiddleCenter;
            lblMensagem.Visible = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.AliceBlue;
            ClientSize = new Size(613, 494);
            Controls.Add(lblMensagem);
            Controls.Add(pictureBoxForca);
            Controls.Add(label1);
            Controls.Add(textPalavra);
            Controls.Add(groupBox1);
            Controls.Add(groupBox2);
            Margin = new Padding(3, 2, 3, 2);
            Name = "Form1";
            Text = "Jogo Da Forca Palavras";
            ((System.ComponentModel.ISupportInitialize)pictureBoxForca).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox txtLetra;
        private Button btnTentar;
        private Label lblLetrasTentadas;
        private Button btnNovoJogo;
        private TextBox textPalavra;
        private Label label1;
        private TextBox textBoxTentativas;
        private TextBox textBoxLetrasTentadas;
        private Label label2;
        private PictureBox pictureBoxForca;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private Label lblMensagem;
        private System.Windows.Forms.Timer timerMensagem;
    }
}
