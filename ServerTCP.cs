using System.Net;
using System.Net.Sockets;
using System.Text;

namespace Server
{
    class Server
    {
        static void Main(string[] args)
        {
            #region TCP
            const string ip = "127.0.0.1";
            const int port = 8080;

            var tcpEndPoint = new IPEndPoint(IPAddress.Parse(ip), port);

            var tcpSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            tcpSocket.Bind(tcpEndPoint);
            tcpSocket.Listen(5);

            while (true)
            {
                var listener = tcpSocket.Accept();
                ClientHalderAsync(listener);
            }
            #endregion

            #region UDP
            //const string ip = "127.0.0.1";
            //const int port = 8081;

            //var udpEndPoint = new IPEndPoint(IPAddress.Parse(ip), port);

            //var udpSocket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
            //udpSocket.Bind(udpEndPoint);

            //while (true)
            //{
            //    var buffer = new byte[256];
            //    var size = 0;
            //    var data = new StringBuilder();
            //    EndPoint SenderEndPoint = new IPEndPoint(IPAddress.Parse(ip), 0);
            //    do
            //    {
            //        size = udpSocket.ReceiveFrom(buffer, ref SenderEndPoint);
            //        data.Append(Encoding.UTF8.GetString(buffer, 0, size));
            //    }
            //    while (udpSocket.Available > 0);

            //    udpSocket.SendTo(Encoding.UTF8.GetBytes("Сообщение получено!"), SenderEndPoint);

            //    Console.WriteLine(data);
            //}
            #endregion
        }

        static async Task ClientHalderAsync(Socket listener)
        {
            await Task.Run(() => ClientHalder(listener));
        }

        static void ClientHalder(Socket listener) 
        {
            int result = 0;

            var buffer = new byte[256];
            var size = 0;
            var data = new StringBuilder();
            do
            {
                size = listener.Receive(buffer);
                data.Append(Encoding.UTF8.GetString(buffer, 0, size));
            } while (listener.Available > 0);

            Console.WriteLine($"В этом файле был текст: {data}");

            for (int i = 0; i < data.Length; i++)
            {
                if (data[i] == 'а' || data[i] == 'о' || data[i] == 'е' || data[i] == 'и' || data[i] == 'у' || data[i] == 'ы')
                    result++;
            }

            listener.Send(Encoding.UTF8.GetBytes($"Гласных букв: {result}"));
            listener.Shutdown(SocketShutdown.Both);
            listener.Close();
        }
    }
}