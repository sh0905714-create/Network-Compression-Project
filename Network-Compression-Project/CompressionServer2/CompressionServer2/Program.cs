using System;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Net.Sockets;
using System.Threading;

class Program
{
    static void Main()
    {
        TcpListener server = new TcpListener(IPAddress.Any, 8888);
        server.Start();

        Console.WriteLine("Compression Server is running on port 8888...");

        while (true)
        {
            TcpClient client = server.AcceptTcpClient();

            Thread thread = new Thread(() => HandleClient(client));
            thread.Start();
        }
    }

    static void HandleClient(TcpClient client)
    {
        try
        {
            Console.WriteLine("Client connected.");

            NetworkStream stream = client.GetStream();

            byte[] sizeBuffer = new byte[8];
            stream.Read(sizeBuffer, 0, 8);
            long fileSize = BitConverter.ToInt64(sizeBuffer, 0);

            Console.WriteLine($"Receiving file size: {fileSize} bytes");

            byte[] fileBytes = new byte[fileSize];
            int totalRead = 0;

            while (totalRead < fileSize)
            {
                int read = stream.Read(fileBytes, totalRead, (int)(fileSize - totalRead));
                if (read == 0)
                    break;

                totalRead += read;
            }

            Console.WriteLine("File received.");

            byte[] compressedBytes;

            using (MemoryStream output = new MemoryStream())
            {
                using (GZipStream gzip = new GZipStream(output, CompressionMode.Compress))
                {
                    gzip.Write(fileBytes, 0, fileBytes.Length);
                }

                compressedBytes = output.ToArray();
            }

            Console.WriteLine($"Compressed size: {compressedBytes.Length} bytes");

            byte[] compressedSize = BitConverter.GetBytes((long)compressedBytes.Length);
            stream.Write(compressedSize, 0, compressedSize.Length);

            stream.Write(compressedBytes, 0, compressedBytes.Length);

            Console.WriteLine("Compressed file sent to client.");

            stream.Close();
            client.Close();
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}
