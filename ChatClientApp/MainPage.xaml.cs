using System.Net.Http.Json;

namespace ChatClientApp
{
    public partial class MainPage : ContentPage
    {

        IDispatcherTimer timer;
        public MainPage()
        {
            InitializeComponent();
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
            //resetuję entry
            ChatEntry.Text = string.Empty;
            //placeholder - lokalne demo
            Label messageLabel = new Label();
            messageLabel.Text = userName + ": " + message;
            ChatHistory.Children.Add(messageLabel);
        }
        private void GetHistory()
        {
            //blok using żeby automatycznie zamknąć klienta po zakończeniu
            using (HttpClient client = new HttpClient())
            {
                //ustawienie adresu bazowego
                client.BaseAddress = new Uri("https://localhost:7191/");
                //wykonanie żądania GET do endpointu /chat
                HttpResponseMessage response = client.GetAsync("chat").Result;
                //parsuj odpowiedź jako listę obiektów typu ChatMessage
                List<ChatMessage> messages = response.Content.ReadFromJsonAsync<List<ChatMessage>>().Result
                                                                ?? new List<ChatMessage>();
                //dopisujemy je do historii czatu
                foreach (ChatMessage message in messages)
                {
                    Label messageLabel = new Label();
                    messageLabel.Text = message.Author + ": " + message.Content;
                    ChatHistory.Children.Add(messageLabel);
                }
            }
            ChatScrollView.ScrollToAsync(ChatHistory, ScrollToPosition.End, true);
        }
    }
}
