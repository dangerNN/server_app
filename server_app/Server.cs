//using System;
//using System.Collections.Generic;
//using System.Net;
//using System.Net.Sockets;
//using System.Text;

//namespace server_app
//{
//    public class Server
//    {
//        public int Port { get; set; }
//        public Server(int port)
//        {
//            Port = port;
//        }
//        public void Start()
//        {
//            using (UdpClient server = new UdpClient(Port))
//            {
//                IPEndPoint remoteEndPoint = new IPEndPoint(IPAddress.Any, Port);
//                Console.WriteLine($"Waiting messages on port: {Port}");
//                while (true)
//                {
//                    try
//                    {
//                        //Get message
//                        byte[] buffer = server.Receive(ref remoteEndPoint);
//                        string message = Encoding.UTF8.GetString(buffer);
//                        Console.WriteLine(message);
//                        //Send message
//                        Console.WriteLine($"Enter message:");
//                        byte[] buffer_for_response = Encoding.UTF8.GetBytes(Console.ReadLine());
//                        server.Send(buffer_for_response, buffer_for_response.Length, remoteEndPoint);
//                    }
//                    catch (Exception ex)
//                    {
//                        Console.WriteLine(ex.Message);
//                    }
//                }
//            }
//        }
//    }
//}
