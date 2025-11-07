// TlsClient.cs
using System;
using System.Net.Sockets;
using System.Net.Security;
using System.Text;
using System.Threading.Tasks;

class TlsClient
{
    private const int Port = 5001;

    public static async Task Main()
    {
        try
        {
            using var client = new TcpClient();
            Console.WriteLine("Connecting...");
            await client.ConnectAsync("127.0.0.1", Port); // может выбросить SocketException
            Console.WriteLine("Connected");
        
            using var ssl = new SslStream(client.GetStream(), leaveInnerStreamOpen: false,
                userCertificateValidationCallback: (sender, cert, chain, errors) =>
                {
                    // ТОЛЬКО ДЛЯ ТЕСТА: принимаем все сертификаты (либо сравниваем thumbprint)
                    Console.WriteLine($"Server cert: {cert?.Subject}, errors={errors}");
                    return true;
                });
        
            await ssl.AuthenticateAsClientAsync("localhost");
            string msg = "Hello secure world!";
            byte[] bytesToSend = Encoding.UTF8.GetBytes(msg);
            await ssl.WriteAsync(bytesToSend);
        
            byte[] buffer = new byte[4096];
            int bytes = await ssl.ReadAsync(buffer);
            Console.WriteLine($"📥 Response: {Encoding.UTF8.GetString(buffer, 0, bytes)}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Client error: " + ex);
        }
    }
}
