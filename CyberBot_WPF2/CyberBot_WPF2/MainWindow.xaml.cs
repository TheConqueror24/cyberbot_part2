using System;
using System.Collections.ObjectModel;
using System.Speech.Synthesis;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace CyberBot_POE
{
    public partial class MainWindow : Window
    {
        private CyberBot cyberBot;
        private ObservableCollection<ChatMessage> chatMessages;
        private SpeechSynthesizer speechSynthesizer;
        private bool waitingForName = true;
        private string userName = "";

        public MainWindow()
        {
            InitializeComponent();
            InitializeSpeech();
            InitializeCyberBot();
            InitializeChat();
            LoadProfileImage();
        }

        private void InitializeSpeech()
        {
            try
            {
                speechSynthesizer = new SpeechSynthesizer();
                speechSynthesizer.SetOutputToDefaultAudioDevice();
                speechSynthesizer.Rate = 1;
                speechSynthesizer.Volume = 100;
            }
            catch (Exception ex)
            {
                StatusText.Text = $"Speech unavailable: {ex.Message}";
            }
        }

        private void InitializeCyberBot()
        {
            cyberBot = new CyberBot("CyberBot");
            chatMessages = new ObservableCollection<ChatMessage>();
            ChatListBox.ItemsSource = chatMessages; 
        }

        private void LoadProfileImage()
        {
            try
            {
                string imagePath = @"C:\Users\Student\source\repos\CyberBot_WPF2\CyberBot_WPF2\WhatsApp Image 2026-05-26 at 15.18.39.jpeg";

                if (System.IO.File.Exists(imagePath))
                {
                    BitmapImage bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.UriSource = new Uri(imagePath);
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.EndInit();
                    ProfileImage.Source = bitmap;
                    StatusText.Text = "Profile picture loaded successfully!";
                }
                else
                {
                    StatusText.Text = "Image not found. Please update the path";
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading image: {ex.Message}");
            }
        }

        private void InitializeChat()
        {
            AddBotMessage("Welcome to CyberBot - Your Cybersecurity Awareness Assistant!");
            AddBotMessage("I'm here to help you stay safe online.");
            AddBotMessage("");
            AddBotMessage("What is your name?");
        }

        private void SendButton_Click(object sender, RoutedEventArgs e)
        {
            ProcessUserInput();
        }

        private void InputTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                ProcessUserInput();
                e.Handled = true;
            }
        }

        private void ProcessUserInput()
        {
            string userInput = InputTextBox.Text.Trim();

            if (string.IsNullOrEmpty(userInput))
            {
                AddBotMessage("Please enter a message. I'm here to help with cybersecurity!");
                SpeakResponse("Please enter a message.");
                return;
            }

            if (userInput.ToLower() == "exit" || userInput.ToLower() == "goodbye" || userInput.ToLower() == "bye")
            {
                AddUserMessage(userInput);
                string goodbyeMessage = $"Goodbye {userName}! Stay safe online and remember to protect your digital world! 🔒";
                AddBotMessage(goodbyeMessage);
                SpeakResponse(goodbyeMessage);

                var timer = new System.Timers.Timer(3000);
                timer.Elapsed += (s, args) =>
                {
                    Dispatcher.Invoke(() => Application.Current.Shutdown());
                };
                timer.AutoReset = false;
                timer.Start();
                InputTextBox.Clear();
                return;
            }

            if (waitingForName)
            {
                userName = userInput;
                waitingForName = false;
                AddUserMessage(userInput);
                string welcomeMessage = $"Nice to meet you, {userName}! I'm CyberBot, your Cybersecurity Awareness Assistant!\n\nI can help you with:\n• Password Safety\n• Phishing Protection\n• Malware & Virus Prevention\n• Safe Browsing Tips\n\nWhat would you like to know about?";
                AddBotMessage(welcomeMessage);
                SpeakResponse(welcomeMessage);
                InputTextBox.Clear();
                ScrollToBottom();
                return;
            }

            AddUserMessage(userInput);
            InputTextBox.Clear();

            string response = cyberBot.ProcessInput(userInput, userName);
            AddBotMessage(response);
            SpeakResponse(response);

            ScrollToBottom();
            StatusText.Text = $"Last response at {DateTime.Now:HH:mm:ss}";
        }

        private void SpeakResponse(string message)
        {
            try
            {
                if (speechSynthesizer != null)
                {
                    speechSynthesizer.SpeakAsyncCancelAll();
                    speechSynthesizer.SpeakAsync(message);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Speech error: {ex.Message}");
            }
        }

        private void AddUserMessage(string message)
        {
            chatMessages.Add(new ChatMessage
            {
                Text = message,
                Sender = "You",
                SenderColor = new SolidColorBrush(Color.FromRgb(52, 152, 219)),
                TextColor = new SolidColorBrush(Color.FromRgb(255, 255, 255)),
                Alignment = HorizontalAlignment.Right,
                Time = DateTime.Now.ToString("HH:mm")
            });
        }

        private void AddBotMessage(string message)
        {
            Dispatcher.Invoke(() =>
            {
                chatMessages.Add(new ChatMessage
                {
                    Text = message,
                    Sender = "CyberBot",
                    SenderColor = new SolidColorBrush(Color.FromRgb(0, 255, 204)),
                    TextColor = new SolidColorBrush(Color.FromRgb(0, 255, 204)),
                    Alignment = HorizontalAlignment.Left,
                    Time = DateTime.Now.ToString("HH:mm")
                });
                ScrollToBottom();
            });
        }

        private void ScrollToBottom()
        {
            if (ChatScrollViewer != null)
            {
                ChatScrollViewer.ScrollToBottom();
            }
        }

        protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
        {
            if (speechSynthesizer != null)
            {
                speechSynthesizer.SpeakAsyncCancelAll();
                speechSynthesizer.Dispose();
            }
            base.OnClosing(e);
        }
    }

    public class ChatMessage
    {
        public string Text { get; set; }
        public string Sender { get; set; }
        public Brush SenderColor { get; set; }
        public Brush TextColor { get; set; }
        public HorizontalAlignment Alignment { get; set; }
        public string Time { get; set; }
    }
}