using System.Net.Http.Json;
using System.Web;

namespace ChatClientApp
{
    public partial class MainPage : ContentPage
    {
        DateTime lastChatRefresh;
        IDispatcherTimer timer;
        public MainPage()
        {
            InitializeComponent();
            //zainicjuj zmienną lastChatRefresh jakąś bardzo starą datą
            lastChatRefresh = DateTime.UnixEpoch;
            //swtorzenie timera do odświeżania historii
            timer = Application.Current.Dispatcher.CreateTimer();
            //ustawienie interwału na 1 sekundę
            timer.Interval = TimeSpan.FromSeconds(1);
            //dodanie zdarzenia Tick
            timer.Tick += (s, e) =>
            {
                GetHistory();
            };
            //uruchomienie timera
            timer.Start();
        }

        private void Send(object sender, EventArgs e)
        {
            //pobierz nazwę użytkownika
            string userName = UsernameEntry.Text;
            //wyciągam wiadomość z entry
            string message = ChatEntry.Text;
            //jeśli wiadomość jest pusta, to nic nie rób
            if (string.IsNullOrWhiteSpace(message))
            {
                DisplayAlert("Błąd", "Nie mogę wysłać pustej wiadomości", "OK");
                return;
            }
                

            //resetuję entry
            ChatEntry.Text = string.Empty;
            //placeholder - lokalne demo
            //Label messageLabel = new Label();
            //messageLabel.Text = userName + ": " + message;
            //ChatHistory.Children.Add(messageLabel);
            using(HttpClient client = new HttpClient())
            {
                //ustawienie adresu bazowego
                client.BaseAddress = new Uri("http://192.168.6.25:5000/");
                //dodaj nagłówek Authorization z jakąś wartością (np. tokenem)
                client.DefaultRequestHeaders.Add("Authorization", "Bearer superTajnyToken");
                //stwórz obiekt ChatMessage
                ChatMessage chatMessage = new ChatMessage
                {
                    Author = userName,
                    Content = message,
                    Timestamp = DateTime.Now
                };
                //wyślij wiadomość jako JSON do endpointu /chat
                HttpResponseMessage response = client.PostAsJsonAsync("chat", chatMessage).Result;
                if(!response.IsSuccessStatusCode)
                {
                    DisplayAlert("Error", "Failed to send message", "OK");
                }
            }
        }
        private void GetHistory()
        {
            //wygeneruj timestamp w formacie bezpiecznym dla URL
            string timestamp = lastChatRefresh.ToString("o");
            //"pozbywamy się" znaków specjalnych (+)
            timestamp = HttpUtility.UrlEncode(timestamp);
            //blok using żeby automatycznie zamknąć klienta po zakończeniu
            using (HttpClient client = new HttpClient())
            {
                //ustawienie adresu bazowego
                client.BaseAddress = new Uri("http://192.168.6.25:5000/");
                //dodaj nagłówek Authorization z jakąś wartością (np. tokenem)
                client.DefaultRequestHeaders.Add("Authorization", "Bearer superTajnyToken");
                //wykonanie żądania GET do endpointu /chat
                HttpResponseMessage response = client.GetAsync("chat?timestamp="+timestamp).Result;
                //parsuj odpowiedź jako listę obiektów typu ChatMessage
                List<ChatMessage> messages = response.Content.ReadFromJsonAsync<List<ChatMessage>>().Result
                                                                ?? new List<ChatMessage>();
                //dopisujemy je do historii czatu
                foreach (ChatMessage message in messages)
                {
                    Label messageLabel = new Label();
                    messageLabel.Text = message.Timestamp.ToString() + " " + message.Author + ": " + message.Content;
                    ChatHistory.Children.Add(messageLabel);
                }
            }
            ChatScrollView.ScrollToAsync(ChatHistory, ScrollToPosition.End, true);
            //aktualizujemy lastChatRefresh na aktualny czas
            lastChatRefresh = DateTime.Now;
        }
    }
}
