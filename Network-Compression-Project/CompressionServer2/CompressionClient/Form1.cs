using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Net.Sockets;
using System.Windows.Forms;

namespace CompressionClient
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFile = new OpenFileDialog();

            if (openFile.ShowDialog() == DialogResult.OK)
            {
                string filePath = openFile.FileName;

                try
                {
                    TcpClient client = new TcpClient("127.0.0.1", 8888);

                    NetworkStream stream = client.GetStream();

                    byte[] fileBytes = File.ReadAllBytes(filePath);

                    byte[] fileSize = BitConverter.GetBytes((long)fileBytes.Length);
                    stream.Write(fileSize, 0, fileSize.Length);

                    stream.Write(fileBytes, 0, fileBytes.Length);

                    byte[] compressedSizeBuffer = new byte[8];
                    stream.Read(compressedSizeBuffer, 0, 8);

                    long compressedSize = BitConverter.ToInt64(compressedSizeBuffer, 0);

                    byte[] compressedBytes = new byte[compressedSize];

                    int totalRead = 0;

                    while (totalRead < compressedSize)
                    {
                        int read = stream.Read(
                            compressedBytes,
                            totalRead,
                            (int)(compressedSize - totalRead));

                        if (read == 0)
                            break;

                        totalRead += read;
                    }

                    SaveFileDialog saveFile = new SaveFileDialog();
                    saveFile.Filter = "GZip File|*.gz";
                    saveFile.FileName = Path.GetFileName(filePath) + ".gz";

                    if (saveFile.ShowDialog() == DialogResult.OK)
                    {
                        File.WriteAllBytes(saveFile.FileName, compressedBytes);

                        MessageBox.Show("Compressed file saved successfully!");
                    }

                    stream.Close();
                    client.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }
    }
}
