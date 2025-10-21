using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Collections.Generic;

namespace np_sync_sockets
{
    class Program
    {
        static string address = "127.0.0.1";
        static int port = 8080;

        static void Main(string[] args)
        {
            IPEndPoint ipPoint = new IPEndPoint(IPAddress.Parse(address), port);
            IPEndPoint remoteEndPoint = new IPEndPoint(IPAddress.Any, 0);

            UdpClient listener = new UdpClient(ipPoint);

            try
            {
                Console.WriteLine("Server started! Waiting for messages...");

                while (true)
                {
                    byte[] data = listener.Receive(ref remoteEndPoint);
                    string msg = Encoding.Unicode.GetString(data);

                    Console.WriteLine($"{DateTime.Now.ToShortTimeString()}: {msg} from {remoteEndPoint}");

                    Dictionary<string, string> map = new Dictionary<string, string>();
                    map.Add("Hello", "Hi");
                    map.Add("Hi", "Hello");
                    map.Add("How are you?", "I'm fine, thanks!");
                    map.Add("Bye", "Goodbye!");

                    string message = $"[{DateTime.Now.ToShortTimeString()}] Message received!";

                    if (map.ContainsKey(msg))
                    {
                        message = map[msg];
                        Console.WriteLine($"Server reply: {message}");
                    }

                    data = Encoding.Unicode.GetBytes(message);
                    listener.Send(data, data.Length, remoteEndPoint);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                listener.Close();
            }
        }
    }
}
