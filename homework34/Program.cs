using System.Net;
using System.Net.Sockets;
using System.Text;

namespace Server
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            TcpListener server = new TcpListener(IPAddress.Any, 5000);
            server.Start();

            Console.WriteLine("сервак вроді не лежить, чекаєм плеєрів...");
            while (true)
            {
                TcpClient playerX = await server.AcceptTcpClientAsync();
                Console.WriteLine("плеєр X зловив конект");

                TcpClient playerO = await server.AcceptTcpClientAsync();
                Console.WriteLine("плеєр O зловив конект");

                _ = Task.Run(() => PlayGame(playerX, playerO));
            }
        }

        static async Task PlayGame(TcpClient playerX, TcpClient playerO)
        {
            char currentPlayer = 'X';
            char[,] board = new char[3, 3]
            {
                { ' ', ' ', ' ' },
                { ' ', ' ', ' ' },
                { ' ', ' ', ' ' }
            };

            TcpClient currentClient = playerX;
            TcpClient otherClient = playerO;

            await SendMessage(playerX, "гейм стартед\nви — X, ваш хід перший\n");
            await SendMessage(playerO, "гейм стартед\nви — O, чекаєм ходу іншого плеєра\n");

            await SendBoard(playerX, board, "ваш хід (X):", false);
            await SendBoard(playerO, board, "чекаєм ходу X...", false);

            while (true)
            {
                string moveString = await ReceiveMessage(currentClient);
                if (moveString == null || moveString.Length == 0)
                {
                    break;
                }

                int move;
                try
                {
                    move = int.Parse(moveString);
                }
                catch
                {
                    await SendMessage(currentClient, "хтось грає не по правилам, введіть число (1-9)\n");
                    continue;
                }

                if (move < 1 || move > 9)
                {
                    await SendMessage(currentClient, "хтось грає не по правилам, введіть число (1-9)\n");
                    continue;
                }

                int row = (move - 1) / 3;
                int column = (move - 1) % 3;

                if (board[row, column] != ' ')
                {
                    await SendMessage(currentClient, "ця клітинка вже зайнята\n");
                    continue;
                }

                board[row, column] = currentPlayer;

                await SendBoard(playerX, board, currentPlayer == 'X' ? "чекаєм ходу O" : "ваш хід (X):", false);
                await SendBoard(playerO, board, currentPlayer == 'O' ? "чекаєм ходу X" : "ваш хід (O):", false);

                string result = null;
                if (CheckWin(board, currentPlayer))
                {
                    result = $"\n——––—— переміг {currentPlayer} ——––——\n";
                }
                else if (IsBoardFull(board))
                {
                    result = "\n——––—— нічия ——––——\n";
                }

                if (result != null)
                {
                    await SendBoard(playerX, board, result, true);
                    await SendBoard(playerO, board, result, true);
                    break;
                }

                if (currentPlayer == 'X')
                {
                    currentPlayer = 'O';
                    currentClient = playerO;
                    otherClient = playerX;
                }
                else
                {
                    currentPlayer = 'X';
                    currentClient = playerX;
                    otherClient = playerO;
                }
            }

            playerX.Close();
            playerO.Close();

            Console.WriteLine("гейм овер, плеєри кікнуті");
        }

        static async Task SendMessage(TcpClient client, string message)
        {
            byte[] data = Encoding.UTF8.GetBytes(message);
            await client.GetStream().WriteAsync(data, 0, data.Length);
        }

        static async Task<string> ReceiveMessage(TcpClient client)
        {
            byte[] buffer = new byte[1024];
            int bytesRead = await client.GetStream().ReadAsync(buffer, 0, buffer.Length);
            if (bytesRead == 0)
            {
                return null;
            }

            return Encoding.UTF8.GetString(buffer, 0, bytesRead).Trim();
        }

        static async Task SendBoard(TcpClient client, char[,] board, string prompt, bool isFinal = false)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("\n");

            for (int i = 0; i < 3; i++)
            {
                sb.Append(" ");
                for (int j = 0; j < 3; j++)
                {
                    char c = board[i, j];
                    sb.Append(c == ' ' ? " " : c.ToString());
                    if (j < 2)
                    {
                        sb.Append(" | ");
                    }
                }

                sb.AppendLine();
                if (i < 2)
                {
                    sb.AppendLine(" ---------");
                }
            }

            sb.AppendLine("\n" + prompt);

            if (!isFinal)
            {
                sb.AppendLine("введіть число (1-9): ");
            }

            await SendMessage(client, sb.ToString());
        }

        static bool CheckWin(char[,] board, char player)
        {
            for (int i = 0; i < 3; i++)
            {
                if (board[i, 0] == player && board[i, 1] == player && board[i, 2] == player)
                {
                    return true;
                }
                if (board[0, i] == player && board[1, i] == player && board[2, i] == player)
                {
                    return true;
                }
            }

            if (board[0, 0] == player && board[1, 1] == player && board[2, 2] == player)
            {
                return true;
            }
            if (board[0, 2] == player && board[1, 1] == player && board[2, 0] == player)
            {
                return true;
            }

            return false;
        }

        static bool IsBoardFull(char[,] board)
        {
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    if (board[i, j] == ' ')
                    {
                        return false;
                    }
                }
            }

            return true;
        }
    }

}
