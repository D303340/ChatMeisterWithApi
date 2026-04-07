using ChatSharedData;
using System.Net;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;

namespace ChatServerApi
{
    internal class Program
    {
        private static AppDbContext db;

        static void Main(string[] args)
        {
            db = new AppDbContext();
            db.Database.EnsureCreated();

            HttpListener listener = new HttpListener();
            listener.Prefixes.Add("http://localhost:8080/");
            listener.Start();
            Console.WriteLine("Listening...");

            bool keepListening = true;

            while (keepListening)
            {
                HttpListenerContext context = listener.GetContext();
                HttpListenerRequest request = context.Request;
                HttpListenerResponse response = context.Response;

                var path = request.Url.AbsolutePath;
                int statusCode = 200;
                string responseString;

                List<Chat> chats = db.Chats.Include(c => c.Messages).ToList();

                if (path == "/send-message")
                {
                    if (int.TryParse(request.QueryString["room"], out int roomId))
                    {
                        string message = request.QueryString["message"];
                        string author = request.QueryString["author"];

                        responseString = SendMessage(roomId, message, author);
                    } 
                    else
                    {
                        responseString = "Invalid room ID";
                        statusCode = 400; // Bad request
                    }
                }
                else if (path == "/get-messages")
                {
                    // TODO: Haal hier de 'room' parameter op uit de query parameter
                    // TODO: Toon van de Chat met die id (zie chatRooms field) de berichten
                    // TODO: Toon de berichten als JSON, zodat de client het kan deserialiseren
                    // TODO: Haal dit weg en zorg dat `responseString` de JSON van berichten bevat:

                    int chatroom = int.Parse(request.QueryString["room"]);

                    string serializedChat = JsonSerializer.Serialize(chats[chatroom].Messages);
                    Console.WriteLine(serializedChat);

                    responseString = serializedChat;
                }
                else if (path == "/get-rooms")
                {
                    // Only select the id's, we'll let the client ask for the messages of rooms by using /get-messages
                    responseString = JsonSerializer.Serialize(chats.Select(c => c.Id));
                }
                else
                {
                    responseString = "Unknown route";
                    statusCode = 404;
                }

                byte[] buffer = System.Text.Encoding.UTF8.GetBytes(responseString);
                response.ContentLength64 = buffer.Length;
                response.StatusCode = statusCode;

                Stream output = response.OutputStream;
                output.Write(buffer, 0, buffer.Length);
                output.Close();
            }

            Console.WriteLine("Shutting down...");
            db.Dispose();
        }

        // This method adds a message to the chat room.
        private static string SendMessage(int roomId, string message, string author)
        {
            var chat = db.Chats.FirstOrDefault(c => c.Id == roomId);
            if (chat == null)
            {
                chat = CreateChat(roomId);
            }
            chat.Messages.Add(new Message { Author = author, Text = message });
            db.SaveChanges();
            return "Message sent";
        }

        // This method creates a new chat room.
        private static Chat CreateChat(int roomId)
        {
            var chat = new Chat { Id = roomId };
            db.Chats.Add(chat);
            return chat;
        }
    }
}
