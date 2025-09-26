using SocketLessonServer.Objects;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;


namespace SocketLessonServer
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //First Task
            ///*
            //IPAddress ip = IPAddress.Loopback; // it has to be 127.0.0.1 
            //IPEndPoint ep = new IPEndPoint(ip, 5000);

            using Socket serverSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);

            serverSocket.Bind(new IPEndPoint(IPAddress.Loopback, 5000));
            serverSocket.Listen(20);
            Console.WriteLine("Server started , waiting for connecting.");

            while (true)
            {

                Socket clientSocket = serverSocket.Accept();
                Console.WriteLine("Client connected!");

                int counter = 0;

                /*while (true)
                {
                    byte[] buffer = new byte[1024];
                    int recieved = clientSocket.Receive(buffer);
                    string request = Encoding.UTF8.GetString(buffer, 0, recieved);
                   
                    if (request == "INC")
                    {
                        counter++;
                        byte[] respond = Encoding.UTF8.GetBytes(counter.ToString());
                        Console.WriteLine($"Request for append. New : {counter}");
                        clientSocket.Send( respond );
                    }
                    
                    else
                    {
                        clientSocket.Close();
                        break;
                    }
                    
                }*/

                AppDbContext ap = new AppDbContext();
                List<Client> clients = new List<Client>();

                while (true)
                {
                    byte[] buffer = new byte[1024];
                    int recieved = clientSocket.Receive(buffer);
                    string request = Encoding.UTF8.GetString(buffer, 0, recieved);

                    string[] parts = request.Split('|');
                        try
                        {
                            string UserName = parts[0];
                            string Password = parts[2];
                            string path = parts[3];

                            Console.WriteLine($"Text: {UserName} , {Password}");
                            Console.WriteLine($"Path: {path}");

                            Client newClient = new Client
                            {
                                userName = UserName,
                                password = Password,
                                
                            };

                            clients.Add(newClient);
                            ap.SaveChanges();
                            //string fileName = Path.GetFileName(path);
                            //string finalPath = Path.Combine(Directory.GetDirectoryRoot(path), "File.txt");

                            using (FileStream fileStream = new FileStream(path, FileMode.OpenOrCreate, FileAccess.ReadWrite))
                            using (StreamWriter writer = new StreamWriter(fileStream, Encoding.UTF8))
                            {
                                writer.Write($"{ UserName} + { Password}");
                                writer.Flush();
                                
                            }

                            buffer = Encoding.UTF8.GetBytes("File written successfully");
                            clientSocket.Send(buffer);

                        }
                        catch (Exception ex)
                        {
                            buffer = Encoding.UTF8.GetBytes("Failed writen to file");
                            clientSocket.Send(buffer);
                        }
                }
                serverSocket.Close();

            }
        }
    }
}
