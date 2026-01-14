using System.Net.Sockets;
using System.Text;

namespace Client
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            string host = "127.0.0.1";
            try
            {
                TcpClient client = new TcpClient();
                await client.ConnectAsync(host, 5000);

                Console.WriteLine("успішно підключено до сервака, чекаєм другого плеєра...\n");
                NetworkStream stream = client.GetStream();

                Task receiveTask = Task.Run(async () =>
                {
                    byte[] buffer = new byte[4096];
                    while (true)
                    {
                        int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
                        if (bytesRead == 0)
                        {
                            break;
                        }

                        string message = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                        Console.Write(message);
                    }
                });

                while (true)
                {
                    string input = Console.ReadLine();
                    if (input == null || input.Length == 0)
                    {
                        continue;
                    }

                    byte[] data = Encoding.UTF8.GetBytes(input + "\n");
                    await stream.WriteAsync(data, 0, data.Length);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"помилочка: {ex.Message}");
            }

            Console.WriteLine("\nклацніть там шось шоб лівнути...");
            Console.ReadKey(true);
        }
    }

}
