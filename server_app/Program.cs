using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

namespace server_app
{
    public class TcpServer
    {
        private TcpListener listener;

        public TcpServer(string ip, int port)
        {
            listener = new TcpListener(IPAddress.Parse(ip), port);
        }

        public void Start()
        {
            listener.Start();
            Console.WriteLine("Server started");

            while (true)
            {
                TcpClient client = listener.AcceptTcpClient();

                Console.WriteLine("Client connected");

                new Thread(() =>
                {
                    HandleClient(client);
                }).Start();
            }
        }

        private void HandleClient(TcpClient client)
        {
            NetworkStream stream = client.GetStream();

            try
            {
                byte[] headerBuffer = new byte[5];
                stream.Read(headerBuffer, 0, headerBuffer.Length);

                string header = Encoding.UTF8.GetString(headerBuffer);

                if (header.StartsWith("MSG|"))
                {
                    GetMessage(stream, headerBuffer);
                }
                else if (header.StartsWith("FILE|"))
                {
                    ReceiveFile(stream);
                }
            }
            catch
            {
                Console.WriteLine("Client disconnected");
            }

            client.Close();
        }

        private void GetMessage(NetworkStream stream, byte[] headerBuffer)
        {
            byte[] buffer = new byte[1024];
            int bytesRead = stream.Read(buffer, 0, buffer.Length);

            string message = Encoding.UTF8.GetString(buffer, 0, bytesRead);

            Console.WriteLine("Message: " + message);

            byte[] response = Encoding.UTF8.GetBytes("Message received");
            stream.Write(response, 0, response.Length);
        }

        private void ReceiveFile(NetworkStream stream)
        {
            byte[] nameLengthBuffer = new byte[4];
            stream.Read(nameLengthBuffer, 0, 4);

            int nameLength = BitConverter.ToInt32(nameLengthBuffer, 0);

            byte[] nameBuffer = new byte[nameLength];
            stream.Read(nameBuffer, 0, nameLength);

            string fileName = Encoding.UTF8.GetString(nameBuffer);

            byte[] sizeBuffer = new byte[8];
            stream.Read(sizeBuffer, 0, 8);

            long fileSize = BitConverter.ToInt64(sizeBuffer, 0);

            Console.WriteLine($"Receiving {fileName} ({fileSize} bytes)");

            byte[] fileBuffer = new byte[(int)fileSize];

            int totalRead = 0;

            while (totalRead < fileSize)
            {
                int read = stream.Read(fileBuffer, totalRead, (int)fileSize - totalRead);

                if (read == 0)
                    break;

                totalRead += read;
            }

            string folder = "ServerFiles";

            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            string path = Path.Combine(folder, fileName);

            File.WriteAllBytes(path, fileBuffer);

            Console.WriteLine("Saved: " + path);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            TcpServer server = new TcpServer("127.0.0.1", 12345);

            server.Start();
        }
    }
}