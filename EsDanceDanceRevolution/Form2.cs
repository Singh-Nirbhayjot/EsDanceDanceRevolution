using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.DirectoryServices.ActiveDirectory;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace EsDanceDanceRevolution
{
    public partial class Form2 : Form
    {
        bool statosu = false;
        bool statogiu = false;
        bool statoSx = false;
        bool statoDx = false;
        bool statoRiposo = false;
        int punteggio = 0;
        public Form2()
        {
            InitializeComponent();
        }

        private async void Form2_Load(object sender, EventArgs e)
        {
            await Task.Delay(2000);

            GeneraNumero();
        }

        private void GeneraNumero()
        {
            Random rand = new Random();
            int numero = rand.Next(1, 6);
            switch (numero)
            {
                case 1:
                    btnSu.BackColor = Color.LimeGreen;
                    statosu = true;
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
                    statogiu = true;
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
        }

        private void btnSu_Click(object sender, EventArgs e)
        {
            if (statosu)
            {
                punteggio++;
                btnSu.BackColor = Color.LightGreen;
                statosu = false;
                GeneraNumero();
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
        }

        private void btnGiu_Click(object sender, EventArgs e)
        {
            if (statogiu)
            {
                punteggio++;
                btnDx.BackColor = Color.LemonChiffon;
                statogiu = false;
                GeneraNumero();
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {

        }
    }
}
