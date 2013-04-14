using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.Net;
using System.Collections.Specialized;
using System.Threading;

namespace UpImagens
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private const int MAX_CONECTIONS = 5;

        private void button1_Click_1(object sender, EventArgs e)
        {
            if (folderBrowserDialog1.ShowDialog() == DialogResult.OK)
            {
                txDir.Text = folderBrowserDialog1.SelectedPath;
                txNome.Text = string.Empty;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            button2.Enabled = false;
            lbStatus.Text = "Enviando...";
            IniciarMais(MAX_CONECTIONS, upUC.Status.NaoIniciado);
        }

        private bool IniciarMais(int Count, upUC.Status status)
        {
            int i = 0;
            bool teve = false;
            foreach (upUC up in flowLayoutPanel1.Controls)
            {
                try
                {
                    if (up.StatusAtual == status)
                    {
                        i++;

                        up.OnComplete += new upUC.finalizouHandler(up_OnComplete);

                        // Prepare thread      
                        Thread superThread = new Thread(new ThreadStart(up.Enviar));

                        //up.Enviar();

                        // And start it
                        superThread.Start();

                        teve = true;

                        Application.DoEvents();
                    }

                    if (i >= Count) break;
                }
                catch (Exception ex)
                {
                    lbStatus.Text = "Erro: " + ex.Message;
                    Application.DoEvents();
                }
            }
            return teve;
        }

        void up_OnComplete(upUC.Status status)
        {
            if (!InvokeRequired)
            {
                if (!IniciarMais(1, upUC.Status.NaoIniciado))
                {
                    button2.Enabled = true;
                    lbStatus.Text = "Completo!";
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {

            if (!Directory.Exists(txDir.Text))
            {
                lbStatus.Text = "Insira diretório válido";
                return;
            }

            if (txNome.Text.Trim() == "")
            {
                lbStatus.Text = "Insira primeiro o nome";
                return;
            }

            string[] files = Directory.GetFiles(txDir.Text, "*.jp*g");

            foreach (string file in files)
            {
                upUC up = new upUC(file, checkBox1.Checked, txNome.Text.Trim());

                flowLayoutPanel1.Controls.Add(up);
                up.Width = flowLayoutPanel1.ClientSize.Width;
            }

            button2.Enabled = true;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            flowLayoutPanel1.Controls.Clear();
        }

        private void flowLayoutPanel1_Resize(object sender, EventArgs e)
        {
            foreach (upUC up in flowLayoutPanel1.Controls)
            {
                try
                {
                    up.Width = flowLayoutPanel1.ClientSize.Width;
                }
                catch { }   
            }
        }

    }
}