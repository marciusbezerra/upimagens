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
            foreach (upUC up in flowLayoutPanel1.Controls)
            {
                try
                {

                    // Prepare thread      
                    Thread superThread = new Thread(new ThreadStart(up.Enviar));

                    //up.Enviar();

                    // And start it
                    superThread.Start();

                    Application.DoEvents();
                }
                catch (Exception ex)
                {
                    lbStatus.Text = "Erro: " + ex.Message;
                    Application.DoEvents();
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
                //up.Dock = DockStyle.Top;
            }

            button2.Enabled = true;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            flowLayoutPanel1.Controls.Clear();
        }

    }
}