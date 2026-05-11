using System;
using System.Collections.Generic;
using System.Drawing;
using System.Media;
using System.Numerics;
using System.Windows.Forms;

namespace EsDanceDanceRevolution
{
    public partial class Form2 : Form
    {
        bool statoSu = false;
        bool statoGiu = false;
        bool statoSx = false;
        bool statoDx = false;
        bool statoRiposo = false;
        int punteggio = 0;
        List<int> prossimi = new List<int>();
        Random rand = new Random();
        SoundPlayer player = new SoundPlayer();

        public Form2()
        {
            InitializeComponent();
            
        }

        private async void Form2_Load(object sender, EventArgs e)
        {
            player.SoundLocation = "musica.wav.wav";
            player.PlayLooping();

            prossimi.Add(rand.Next(1, 6));
            prossimi.Add(rand.Next(1, 6));
            prossimi.Add(rand.Next(1, 6));

            await Task.Delay(2000);
            GeneraNumero();
        }
        private void GeneraNumero()
        {
            btnSu.BackColor = Color.LightGray;
            btnGiu.BackColor = Color.LightGray;
            btnSx.BackColor = Color.LightGray;
            btnDx.BackColor = Color.LightGray;
            btnRiposo.BackColor = Color.LightGray;

            statoSu = false;
            statoGiu = false;
            statoSx = false;
            statoDx = false;
            statoRiposo = false;

            int numero = prossimi[0];
            prossimi.RemoveAt(0);
            prossimi.Add(rand.Next(1, 6));

            lblPunteggio.Text = "Punteggio: " + punteggio;

            string testo = "Prossimi:\n";
            foreach (int n in prossimi)
            {
                switch (n)
                {
                    case 1: testo += "-> Su\n"; break;
                    case 2: testo += "-> Sx\n"; break;
                    case 3: testo += "-> Dx\n"; break;
                    case 4: testo += "-> Giu\n"; break;
                    case 5: testo += "-> Riposo\n"; break;
                }
            }
            lblAnteprima.Text = testo;

            switch (numero)
            {
                case 1:
                    btnSu.BackColor = Color.LimeGreen;
                    statoSu = true;
                    return;
                case 2:
                    btnSx.BackColor = Color.Blue;
                    statoSx = true;
                    return;
                case 3:
                    btnDx.BackColor = Color.Yellow;
                    statoDx = true;
                    return;
                case 4:
                    btnGiu.BackColor = Color.Red;
                    statoGiu = true;
                    return;
                case 5:
                    btnRiposo.BackColor = Color.DarkGray;
                    statoRiposo = true;
                    return;
            }
        }

        private void btnSx_Click(object sender, EventArgs e)
        {
            if (statoSx)
            {
                punteggio++;
                btnSx.BackColor = Color.Azure;
                statoSx = false;
                GeneraNumero();
            }
            else
            {
                punteggio--;
                lblPunteggio.Text = "Punteggio: " + punteggio;
            }
        }

        private void btnSu_Click(object sender, EventArgs e)
        {
            if (statoSu)
            {
                punteggio++;
                btnSu.BackColor = Color.LightGreen;
                statoSu = false;
                GeneraNumero();
            }
            else
            {
                punteggio--;
                lblPunteggio.Text = "Punteggio: " + punteggio;
            }
        }

        private void btnDx_Click(object sender, EventArgs e)
        {
            if (statoDx)
            {
                punteggio++;
                btnDx.BackColor = Color.LemonChiffon;
                statoDx = false;
                GeneraNumero();
            }
            else
            {
                punteggio--;
                lblPunteggio.Text = "Punteggio: " + punteggio;
            }
        }

        private void btnGiu_Click(object sender, EventArgs e)
        {
            if (statoGiu)
            {
                punteggio++;
                btnGiu.BackColor = Color.LightCoral;
                statoGiu = false;
                GeneraNumero();
            }
            else
            {
                punteggio--;
                lblPunteggio.Text = "Punteggio: " + punteggio;
            }
        }

        private void btnRiposo_Click(object sender, EventArgs e)
        {
            if (statoRiposo)
            {
                punteggio++;
                btnRiposo.BackColor = Color.Silver;
                statoRiposo = false;
                GeneraNumero();
            }
            else
            {
                punteggio--;
                lblPunteggio.Text = "Punteggio: " + punteggio;
            }
        }

        
    }
}