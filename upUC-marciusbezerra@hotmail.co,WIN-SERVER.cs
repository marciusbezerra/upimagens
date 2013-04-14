using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.Collections.Specialized;
using System.Net;
using System.Reflection;

namespace UpImagens
{
    public partial class upUC : UserControl
    {

        public delegate void delegateUpdateScreen(string status, int progresso);
        public delegate void finalizouHandler(Status status);
        public event delegateUpdateScreen OnUpdateScreen;
        public event finalizouHandler OnComplete;

        private string _file;
        private bool _first;
        private string _nome;

        public enum Status
        {
            Suscesso,
            Falha,
            Enviando,
            NaoIniciado
        }

        private Status _statusAtual;

        public Status StatusAtual
        {
            get { return _statusAtual; }
        }

        public upUC()
        {
            InitializeComponent();
        }

        public upUC(string file, bool first, string nome)
        {
            InitializeComponent();
            _file = file;
            _first = first;
            _nome = nome;
            lbArquivo.Text = Path.GetFileName(file);
            lbStatus.Text = "Pronto";
            _statusAtual = Status.NaoIniciado;
        }


        private void Execute()
        {
            OnUpdateScreen += new delegateUpdateScreen(upUC_OnUpdateScreen);
            if (OnUpdateScreen != null) OnUpdateScreen("Iniciando...", 0);
            NameValueCollection pars = new NameValueCollection();
            pars["tipo"] = "on";
            pars["public"] = "on";
            if (_first) pars["first"] = "on";
            pars["url"] = "";
            pars["name"] = _nome; // + Path.GetFileNameWithoutExtension(file);

            string retorno = UploadFileEx(_file,
    "http://images.sirety.com/upload.php", "image", "image/jpeg", pars, null);

            if (OnUpdateScreen != null) OnUpdateScreen("Erro", 100);
            if (retorno.IndexOf("The link for your image is") > 0)
            {
                if (OnUpdateScreen != null) OnUpdateScreen("Ok", -1);
            }
        }

        void upUC_OnUpdateScreen(string status, int progresso)
        {

            if (this.InvokeRequired)
            {
                this.BeginInvoke(OnUpdateScreen, new object[] { status, progresso });
            }
            else
            {
                lbStatus.Text = status;
                if (progresso != -1) pb.Value = progresso;
            }
        }



        public void Enviar()
        {
            _statusAtual = Status.Enviando;
            OnComplete += new finalizouHandler(upUC_OnComplete);
            try
            {
                Execute();
                _statusAtual = Status.Suscesso;
                if (OnComplete != null) OnComplete(_statusAtual);
            }
            catch (Exception erro)
            {
                if (OnUpdateScreen != null) OnUpdateScreen(erro.Message, 100);
                _statusAtual = Status.Falha;
                if (OnComplete != null) OnComplete(_statusAtual);
            }
        }

        void upUC_OnComplete(upUC.Status status)
        {
            if (this.InvokeRequired)
            {
                this.BeginInvoke(OnComplete, new object[] { status });
            }
            else
            {
                if (status == Status.Falha)
                {
                    pb.Visible = false;
                    lkReenviar.Visible = true;
                }
            }
        }

        private string UploadFileEx(string uploadfile, string url,
    string fileFormName, string contenttype, NameValueCollection querystring,
    CookieContainer cookies)
        {
            if (OnUpdateScreen != null) OnUpdateScreen("Enviando...", 0);

            if ((fileFormName == null) ||
                (fileFormName.Length == 0))
            {
                fileFormName = "file";
            }

            if ((contenttype == null) ||
                (contenttype.Length == 0))
            {
                contenttype = "application/octet-stream";
            }


            string postdata;
            postdata = "?";
            if (querystring != null)
            {
                foreach (string key in querystring.Keys)
                {
                    postdata += key + "=" + querystring.Get(key) + "&";
                }
            }
            Uri uri = new Uri(url/* + postdata */);


            string boundary = "----------" + DateTime.Now.Ticks.ToString("x");
            HttpWebRequest webrequest = (HttpWebRequest)WebRequest.Create(uri);
            webrequest.CookieContainer = cookies;
            webrequest.ContentType = "multipart/form-data; boundary=" + boundary;
            webrequest.Method = "POST";

            if (OnUpdateScreen != null) OnUpdateScreen("Criando Cabeçalho...", 25);

            StringBuilder sb = new StringBuilder();
            foreach (string key in querystring.Keys)
            {
                sb.Append("--");
                sb.Append(boundary);
                sb.Append("\r\n");
                sb.Append("Content-Disposition: form-data; name=\"");
                sb.Append(key);
                sb.Append("\r\n");
                sb.Append("\r\n");
                sb.Append(querystring.Get(key));
                sb.Append("\r\n");
            }
            sb.Append("--");
            sb.Append(boundary);
            sb.Append("\r\n");
            sb.Append("Content-Disposition: form-data; name=\"");
            sb.Append(fileFormName);
            sb.Append("\"; filename=\"");
            sb.Append(Path.GetFileName(uploadfile));
            sb.Append("\"");
            sb.Append("\r\n");
            sb.Append("Content-Type: ");
            sb.Append(contenttype);
            sb.Append("\r\n");
            sb.Append("\r\n");

            string postHeader = sb.ToString();
            byte[] postHeaderBytes = Encoding.UTF8.GetBytes(postHeader);

            if (OnUpdateScreen != null) OnUpdateScreen("Enviando...", 55);

            byte[] boundaryBytes =
                   Encoding.ASCII.GetBytes("\r\n--" + boundary + "\r\n");

            FileStream fileStream = new FileStream(uploadfile,
                                        FileMode.Open, FileAccess.Read);
            long length = postHeaderBytes.Length + fileStream.Length +
                                                   boundaryBytes.Length;
            webrequest.ContentLength = length;

            Stream requestStream = webrequest.GetRequestStream();
            requestStream.ReadTimeout = 1000;


            if (OnUpdateScreen != null) OnUpdateScreen("Enviando...", 70);

            requestStream.Write(postHeaderBytes, 0, postHeaderBytes.Length);

            if (OnUpdateScreen != null) OnUpdateScreen("Enviando...", 80);

            byte[] buffer = new Byte[checked((uint)Math.Min(4096,
                                     (int)fileStream.Length))];
            int bytesRead = 0;
            while ((bytesRead = fileStream.Read(buffer, 0, buffer.Length)) != 0)
                requestStream.Write(buffer, 0, bytesRead);

            requestStream.Write(boundaryBytes, 0, boundaryBytes.Length);
            WebResponse responce = webrequest.GetResponse();
            Stream s = responce.GetResponseStream();
            StreamReader sr = new StreamReader(s);

            if (OnUpdateScreen != null) OnUpdateScreen("Enviando...", 90);

            return sr.ReadToEnd();
        }

        private void lkReenviar_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            pb.Visible = true;
            lkReenviar.Visible = false;
            Enviar();
        }

    }
}
