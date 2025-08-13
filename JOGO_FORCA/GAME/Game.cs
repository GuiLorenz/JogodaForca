using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GAME
{
    public partial class Game : Form
    {
        public Game()
        {
            InitializeComponent();
        }


        private void DesenharLetra(string letra)
        {
            string palavra = jogo.Palavras[jogo.Pos];
            bool achou = false;
            for (int i = 0; i < palavra.Length; i++)
            {
                if(palavra.Substring(i, 1) == letra)
                {
                    letras[i].Text=letra;
                    achou = true;
                }
            }
            if(achou == false)
            {
                DesenharBoneco();
            }
            if (tentativas == 6)
            {
                Derrota();
            }
        }

        private void Derrota()
        {
            MessageBox.Show($"Você perdeu!. A palavra era {jogo.Palavras[jogo.Pos]}");
            NovoJogo();
        }

        private void DesenharBoneco()
        {
            tentativas++;
            string arquivo = $"forca{tentativas}.png";
            if(tentativas < 7)
            pbBoneco.Image = Image.FromFile( arquivo );
        }
        int tentativas = 0;

        Forca jogo;

        private void Game_Load(object sender, EventArgs e)
        {
            NovoJogo();
        }
        List<string> Palavras=new List<string>() {
            "ROMA", "JIBOIA", "ENDOSCOPIA", "ESTOCOMO", "VARIOLA", "RADIO", "BARITONO", "JARARACA", "HELSINQUE", 
            "CACIQUE", "PROSOPOPEIA", "GUARANI", "PERIPETETICO", "SOCRATES", "LONDRES"
        };

        List<string> Dicas = new List<string>()
        {
            "Capital da Italia", "Tipo de cobra", "exame médico", "capital da Noruega", "Doença infeciosa", 
            "Meio de comunicação", "naipe vocal","especie de cobra", "capital da Finlandia", "chefe indigena",
            "figura de linguagem", "moeda do Paraguai", "que ensina adando","filósofo grego", "capital do Reino Unido"
        };

        Label[] letras;

        private void NovoJogo()
        {
            jogo = new Forca(Palavras, Dicas);
            jogo.Sortear();
            lbDica.Text = $"Dica:{jogo.Dicas[jogo.Pos]}";
            DesenharPalavra();
            tentativas = 0;
            pbBoneco.Image = null;
        }

        private void DesenharPalavra()
        {
            string palavra = jogo.Palavras[jogo.Pos];
            letras = new Label[palavra.Length];
            pnPalavra.Controls.Clear();
            int x=10;
            int y=10;

            for(int i = 0; i < palavra.Length; i++)
            {
                letras[i] = new Label();
                letras[i].Text = "?";
                letras[i].AutoSize = false;
                letras[i].Height = 50;
                letras[i].Width = 50;
                letras[i].ForeColor = Color.Orange;
                letras[i].BackColor = Color.White;
                letras[i].TextAlign=ContentAlignment.MiddleCenter;
                letras[i].BorderStyle = BorderStyle.FixedSingle;
                if (i % 10 == 0&&i!=0)
                {
                    y += 60;
                    x = 10;
                }
                letras[i].Left = x;
                letras[i].Top = y;
                x += 60;
                pnPalavra.Controls.Add( letras[i] );
            }
        }

        private void btnJogar_Click(object sender, EventArgs e)
        {
            string letra = txtLetra.Text.ToUpper();
            DesenharLetra(letra);
            txtLetra.Clear();
            txtLetra.Focus();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            
        }
    }
}
