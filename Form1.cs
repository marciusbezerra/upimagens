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

namespace UpImagens
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //            // Create a request using a URL that can receive a post. 
            //WebRequest request = WebRequest.Create ("http://www.contoso.com/PostAccepter.aspx ");
            //// Set the Method property of the request to POST.
            //request.Method = "POST";
            //// Create POST data and convert it to a byte array.
            //string postData = "This is a test that posts this string to a Web server.";
            //byte[] byteArray = Encoding.UTF8.GetBytes (postData);
            //// Set the ContentType property of the WebRequest.
            //request.ContentType = "application/x-www-form-urlencoded";
            //// Set the ContentLength property of the WebRequest.
            //request.ContentLength = byteArray.Length;
            //// Get the request stream.
            //Stream dataStream = request.GetRequestStream ();
            //// Write the data to the request stream.
            //dataStream.Write (byteArray, 0, byteArray.Length);
            //// Close the Stream object.
            //dataStream.Close ();
            //// Get the response.
            //WebResponse response = request.GetResponse ();
            //// Display the status.
            //Console.WriteLine (((HttpWebResponse)response).StatusDescription);
            //// Get the stream containing content returned by the server.
            //dataStream = response.GetResponseStream ();
            //// Open the stream using a StreamReader for easy access.
            //StreamReader reader = new StreamReader (dataStream);
            //// Read the content.
            //string responseFromServer = reader.ReadToEnd ();
            //// Display the content.
            //Console.WriteLine (responseFromServer);
            //// Clean up the streams.
            //reader.Close ();
            //dataStream.Close ();
            //response.Close ();
        }

        private bool UpFile(string file)
        {
            NameValueCollection pars = new NameValueCollection();
            pars["tipo"] = "on";
            pars["public"] = "on";
            if (checkBox1.Checked) pars["first"] = "on";
            pars["url"] = "";
            pars["name"] = textBox1.Text; // + Path.GetFileNameWithoutExtension(file);
            //pars[""] = "Enviar Imagem";
            string retorno = UploadFileEx(file,
    "http://images.sirety.com/upload.php", "image", "image/jpeg", pars, null);
            return (retorno.IndexOf("The link for your image is") > 0);
        }

        public static string UploadFileEx(string uploadfile, string url,
            string fileFormName, string contenttype, NameValueCollection querystring,
            CookieContainer cookies)
        {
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

            // Build up the post message header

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

            // Build the trailing boundary string as a byte array

            // ensuring the boundary appears on a line by itself

            byte[] boundaryBytes =
                   Encoding.ASCII.GetBytes("\r\n--" + boundary + "\r\n");

            FileStream fileStream = new FileStream(uploadfile,
                                        FileMode.Open, FileAccess.Read);
            long length = postHeaderBytes.Length + fileStream.Length +
                                                   boundaryBytes.Length;
            webrequest.ContentLength = length;

            Stream requestStream = webrequest.GetRequestStream();

            // Write out our post header

            requestStream.Write(postHeaderBytes, 0, postHeaderBytes.Length);

            // Write out the file contents

            byte[] buffer = new Byte[checked((uint)Math.Min(4096,
                                     (int)fileStream.Length))];
            int bytesRead = 0;
            while ((bytesRead = fileStream.Read(buffer, 0, buffer.Length)) != 0)
                requestStream.Write(buffer, 0, bytesRead);

            // Write out the trailing boundary

            requestStream.Write(boundaryBytes, 0, boundaryBytes.Length);
            WebResponse responce = webrequest.GetResponse();
            Stream s = responce.GetResponseStream();
            StreamReader sr = new StreamReader(s);

            return sr.ReadToEnd();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            if (folderBrowserDialog1.ShowDialog() == DialogResult.OK)
            {
                lbDir.Text = folderBrowserDialog1.SelectedPath;
                button2.Enabled = true;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {

            listBox1.Items.Clear();

            string[] files = Directory.GetFiles(lbDir.Text, "*.jp*g");

            foreach (string file in files)
            {
                try
                {
                    lbStatus.Text = "Enviando arquivo... " + Path.GetFileName(file) + "...";
                    if (UpFile(file))
                        listBox1.Items.Add(Path.GetFileName(file) + " - Ok");
                    else
                        listBox1.Items.Add(Path.GetFileName(file) + " - Falhou");
                    Application.DoEvents();
                }
                catch (Exception ex)
                {
                    listBox1.Items.Add(Path.GetFileName(file) + " - Erro: " + ex.Message);
                    Application.DoEvents();
                }
            }


        }

    }
}