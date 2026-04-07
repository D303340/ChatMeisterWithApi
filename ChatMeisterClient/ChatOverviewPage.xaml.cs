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
using System.Net.Http;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text.Json;
using Windows.Foundation;
using Windows.Foundation.Collections;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace ChatMeisterClient
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class ChatOverviewPage : Page
    {
        public ChatOverviewPage()
        {
            this.InitializeComponent();

            LoadChats();
        }

        // Load the chats from the API
        private async void LoadChats()
        {
            var client = new HttpClient();
            var response = await client.GetAsync("http://localhost:8080/get-rooms");
            var content = await response.Content.ReadAsStringAsync();

            // The answer is a JSON array of integers, e.g: [0,1,2,3]
            var chatIds = JsonSerializer.Deserialize<List<int>>(content);
            var chats = new List<Chat>();

            foreach (var chatId in chatIds)
            {
                chats.Add(new Chat
                {
                    Id = chatId,
                });
            }

            chatsListView.ItemsSource = chats;
        }

        private void ChatsListView_ItemClick(object sender, ItemClickEventArgs e)
        {
            var chat = e.ClickedItem as Chat;

            if (chat != null)
            {
                Frame.Navigate(typeof(ChatDetailPage), chat);
            }
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            LoadChats();
        }
    }
}
