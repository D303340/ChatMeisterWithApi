using ChatSharedData;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text.Json;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Windows.Networking.Vpn;


namespace ChatMeisterClient
{
    public sealed partial class ChatDetailPage : Page
    {
        public Chat CurrentChat { get; private set; }

        public ChatDetailPage()
        {
            this.InitializeComponent();
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            CurrentChat = e.Parameter as Chat;

            LoadChatMessages();
        }

        // Load the messages of the chat from the API
        private async void LoadChatMessages()
        {
            // TODO: Haal met een HttpClient hier de berichten op voor de chat.
            // TODO: Stuur de Chat id mee via de 'room' query parameter

            var currentChatId = CurrentChat.Id;
            var client = new HttpClient();
            var response = await client.GetAsync($"http://localhost:8080/get-messages?room={CurrentChat.Id}");

            if (response.IsSuccessStatusCode)
            {
                // TODO: Zet de JSON-array van berichten om naar een lijst van Message.
                // TODO: Zet die lijst in chatMessagesListView.ItemsSource

                var json = await response.Content.ReadAsStringAsync();
                var messages = JsonSerializer.Deserialize<List<Message>>(json);
                chatMessagesListView.ItemsSource = messages;
            }
        }

        // Sends a message to the API
        private async void SendMessageButton_Click(object sender, RoutedEventArgs e)
        {
            var author = authorTextBox.Text;
            var message = messageTextBox.Text;
            var roomId = CurrentChat.Id;

            var url = $"http://localhost:8080/send-message?room={roomId}&author={author}&message={message}";
            
            var client = new HttpClient();
            var response = await client.GetAsync(url);

            if (response.StatusCode == System.Net.HttpStatusCode.OK)
            {
                messageTextBox.Text = "";

                LoadChatMessages();
            }
            else
            {
                throw new NotImplementedException("Error sending message - TODO: Nice error message");
            }
        }

        private void GoBackButton_Click(object sender, RoutedEventArgs e)
        {
            Frame.GoBack();
        }
    }
}
