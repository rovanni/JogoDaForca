using System;
using System.Drawing;
using System.Windows.Forms;

namespace JogoDaForca
{
    public partial class Form1 : Form
    {
        private JogoDaForca jogo = null!;// Instância do jogo
        private int contadorPiscar = 0;//   Contador para controlar o efeito de piscar

        // Construtor do formulário principal.
        public Form1()
        {
            // Inicializa os componentes visuais que foram desenhados no designer.
            InitializeComponent();

            // Configura o timer que fará a Label de mensagem piscar.
            timerMensagem = new System.Windows.Forms.Timer();
            timerMensagem.Interval = 400; // A mensagem piscará a cada 400 milissegundos.
            timerMensagem.Tick += timerMensagem_Tick;

            // Garante que a label de mensagem exista e esteja oculta ao iniciar.
            var lbl = GetOrCreateMessageLabel();
            lbl.Visible = false;

            // Inicia um novo jogo automaticamente.
            IniciarNovoJogo();

            // Configurações visuais adicionais que você personalizou.
            textPalavra.Font = new Font("Consolas", 28, FontStyle.Bold);
            textPalavra.ForeColor = Color.DarkBlue;
            this.BackColor = Color.AliceBlue;
            btnNovoJogo.BackColor = Color.LightGreen;
            btnNovoJogo.FlatStyle = FlatStyle.Flat;
            btnTentar.BackColor = Color.LightSkyBlue;
            btnTentar.FlatStyle = FlatStyle.Flat;
        }

        // Prepara e inicia uma nova rodada do jogo.
        private void IniciarNovoJogo()
        {
            try
            {
                jogo = new JogoDaForca();
                jogo.SortearPalavra();

                // Habilita os controles para o jogador interagir.
                txtLetra.Enabled = true;
                btnTentar.Enabled = true;

                AtualizarInterface();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar palavra: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Atualiza todos os componentes visuais com o estado atual do jogo.
        private void AtualizarInterface()
        {
            textPalavra.Text = jogo.PalavraEscondida;
            textPalavra.TextAlign = HorizontalAlignment.Center;
            textBoxTentativas.Text = $"Tentativas restantes: {jogo.TentativasRestantes}";
            textBoxLetrasTentadas.Text = "Letras tentadas: " + string.Join(", ", jogo.LetrasTentadas);
            txtLetra.Clear();
            txtLetra.Focus();

            // Calcula o número de erros e desenha a forca correspondente.
            int erros = 6 - jogo.TentativasRestantes;
            DesenharForca(erros);

            // Define a cor do texto da palavra (preto por padrão).
            textPalavra.ForeColor = Color.Black;
        }

        // Evento acionado quando o usuário clica no botão "Tentar".
        private void btnTentar_Click_1(object sender, EventArgs e)
        {
            string input = txtLetra.Text.Trim();

            if (string.IsNullOrEmpty(input) || input.Length != 1 || !char.IsLetter(input[0]))
            {
                MessageBox.Show("Digite uma única letra!", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtLetra.Clear();
                txtLetra.Focus();
                return;
            }

            char letra = input[0];
            jogo.TentarLetra(letra);
            AtualizarInterface();

            if (jogo.VerificarVitoria())
            {
                textPalavra.ForeColor = Color.Green; // Pinta a palavra de verde
                MostrarMensagemVitoria(); // Inicia a animação de vitória
            }
            else if (jogo.VerificarDerrota())
            {
                textPalavra.ForeColor = Color.Red; // Pinta a palavra de vermelho
                textPalavra.Text = jogo.PalavraSorteada.Texto; // Mostra a palavra correta
                MostrarMensagemDerrota(); // Inicia a animação de derrota
            }
        }

        // Evento acionado quando o usuário clica no botão "Novo Jogo".
        private void btnNovoJogo_Click_1(object sender, EventArgs e)
        {
            // Garante que a animação pare se um novo jogo for iniciado manualmente.
            timerMensagem.Stop();
            GetOrCreateMessageLabel().Visible = false;
            IniciarNovoJogo();
        }

        // Inicia a animação de vitória.
        private void MostrarMensagemVitoria()
        {
            txtLetra.Enabled = false; // Desabilita controles durante a animação.
            btnTentar.Enabled = false;

            var lbl = GetOrCreateMessageLabel();
            lbl.Text = "🎉 Você venceu!";
            lbl.ForeColor = Color.Green;
            lbl.Visible = true;
            contadorPiscar = 0;
            timerMensagem.Start();
        }

        // Inicia a animação de derrota.
        private void MostrarMensagemDerrota()
        {
            txtLetra.Enabled = false;
            btnTentar.Enabled = false;

            var lbl = GetOrCreateMessageLabel();
            lbl.Text = "Você perdeu!";
            lbl.ForeColor = Color.Red;
            lbl.Visible = true;
            contadorPiscar = 0;
            timerMensagem.Start();
        }

        // Evento do timer que controla o efeito de piscar da mensagem.
        private void timerMensagem_Tick(object? sender, EventArgs e)
        {
            var lbl = GetOrCreateMessageLabel();
            lbl.Visible = !lbl.Visible; // Alterna a visibilidade para criar o efeito.
            contadorPiscar++;

            // Após 8 "piscadas" (4 segundos), para a animação e reinicia o jogo.
           // if (contadorPiscar >= 8)
            //{
              //  timerMensagem.Stop();
                //lbl.Visible = false;
                //IniciarNovoJogo();
            //}
        }

        // Desenha a forca e o boneco conforme o número de erros.
        private void DesenharForca(int erros)
        {
            Bitmap bmp = new Bitmap(pictureBoxForca.Width, pictureBoxForca.Height);
            using (Graphics g = Graphics.FromImage(bmp))
            using (Pen pen = new Pen(Color.DarkBlue, 3))
            {
                g.Clear(this.BackColor); // Limpa o fundo com a cor do formulário
                // Estrutura da forca
                g.DrawLine(pen, 20, 250, 150, 250); // Base
                g.DrawLine(pen, 85, 250, 85, 50);   // Poste
                g.DrawLine(pen, 85, 50, 200, 50);   // Topo
                g.DrawLine(pen, 200, 50, 200, 80);  // Corda

                // Partes do corpo conforme erros
                if (erros >= 1) g.DrawEllipse(pen, 175, 80, 50, 50);    // Cabeça
                if (erros >= 2) g.DrawLine(pen, 200, 130, 200, 200);   // Tronco
                if (erros >= 3) g.DrawLine(pen, 200, 150, 170, 180);   // Braço esquerdo
                if (erros >= 4) g.DrawLine(pen, 200, 150, 230, 180);   // Braço direito
                if (erros >= 5) g.DrawLine(pen, 200, 200, 170, 240);   // Perna esquerda
                if (erros >= 6) g.DrawLine(pen, 200, 200, 230, 240);   // Perna direita
            }
            pictureBoxForca.Image = bmp;
        }

        // Valida a entrada do usuário para permitir apenas letras.
        private void txtLetra_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        // Procura pela Label de mensagem ou a cria dinamicamente se não existir.
        private Label GetOrCreateMessageLabel()
        {
            // Tenta encontrar a Label pelo nome.
            var encontrados = this.Controls.Find("lblMensagem", true);
            if (encontrados.Length > 0 && encontrados[0] is Label lab) return lab;

            // Se não encontrou, cria uma nova Label programaticamente.
            Label novo = new Label
            {
                Name = "lblMensagem",
                AutoSize = false,
                Width = this.ClientSize.Width - 40,
                Height = 60,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                Visible = false,
                Left = 20,
                Top = this.ClientSize.Height - 90,
                Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom
            };
            this.Controls.Add(novo);
            novo.BringToFront();
            return novo;
        }
    }
}