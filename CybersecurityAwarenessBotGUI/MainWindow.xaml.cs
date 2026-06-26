using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;

namespace CybersecurityAwarenessBotGUI
{
    public partial class MainWindow : Window
    {
        private string userName = "";
        private string favouriteTopic = "";
        private ChatbotResponder responder;

        private TaskManager taskManager = new TaskManager();
        private QuizManager quizManager = new QuizManager();
        private NLPProcessor nlpProcessor = new NLPProcessor();

        public MainWindow()
        {
            InitializeComponent();
            responder = new ChatbotResponder();
        }
  
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            CybersecurityChatbotGUI.AudioPlayer.PlayVoiceGreeting();

            DisplayAsciiArt();

            InputDialog inputDialog = new InputDialog();
            if (inputDialog.ShowDialog() == true)
                userName = inputDialog.UserName;

            if (string.IsNullOrWhiteSpace(userName))
                userName = "User";

            AppendMessage("Bot",
                $"Hello {userName}! I am here to help you stay safe online.",
                Brushes.Cyan);
            AppendMessage("Bot",
                "Ask me about: passwords, phishing, malware, VPN, 2FA and more!",
                Brushes.Cyan);
            AppendMessage("Bot",
                "You can also say 'add task', 'start quiz', or 'show activity log'.",
                Brushes.Cyan);
            AppendMessage("Bot",
                "Type 'list' to see all topics.",
                Brushes.Cyan);
        }

        private void DisplayAsciiArt()
        {
            Paragraph para = new Paragraph();
            para.Foreground = Brushes.Cyan;
            para.FontFamily = new FontFamily("Courier New");
            para.FontSize = 11;
            para.Inlines.Add(new Run(@"
  ██████╗██╗   ██╗██████╗ ███████╗██████╗ 
 ██╔════╝╚██╗ ██╔╝██╔══██╗██╔════╝██╔══██╗
 ██║      ╚████╔╝ ██████╔╝█████╗  ██████╔╝
 ██║       ╚██╔╝  ██╔══██╗██╔══╝  ██╔══██╗
 ╚██████╗   ██║   ██████╔╝███████╗██║  ██║
  ╚═════╝   ╚═╝   ╚═════╝ ╚══════╝╚═╝  ╚═╝
       Cybersecurity Awareness Bot 
"));
            rtbChat.Document.Blocks.Add(para);
        }

        private void AppendMessage(string sender, string message, Brush color)
        {
            Paragraph para = new Paragraph();
            para.Foreground = color;
            para.FontFamily = new FontFamily("Courier New");
            para.FontSize = 13;

            if (sender == "Bot")
                para.Inlines.Add(new Run($"Bot: {message}"));
            else
                para.Inlines.Add(new Run($"{userName}: {message}"));

            rtbChat.Document.Blocks.Add(para);
            scrollViewer.ScrollToBottom();
        }

        private void btnSend_Click(object sender, RoutedEventArgs e)
        {
            SendMessage();
        }

        private void txtInput_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
                SendMessage();
        }

        private void SendMessage()
        {
            string userInput = txtInput.Text.Trim();

            if (string.IsNullOrWhiteSpace(userInput))
            {
                AppendMessage("Bot",
                    "I did not catch that. Could you rephrase?",
                    Brushes.Red);
                return;
            }

            AppendMessage(userName, userInput, Brushes.Yellow);
            txtInput.Clear();

            string inputLower = userInput.ToLower();

            if (inputLower == "exit" || inputLower == "bye" ||
                inputLower == "quit" || inputLower == "goodbye" ||
                inputLower == "stop")
            {
                AppendMessage("Bot",
                    $"Goodbye {userName}! Stay safe online!",
                    Brushes.Green);
                ActivityLog.Log("User ended the chat session");
                return;
            }

            if (inputLower == "list")
            {
                AppendMessage("Bot",
                    responder.GetTopicList(),
                    Brushes.Magenta);
                return;
            }

            if (inputLower.StartsWith("delete task"))
            {
                string[] parts = inputLower.Split(' ');
                if (parts.Length >= 3 && int.TryParse(parts[2], out int deletedId))
                {
                    if (taskManager.DeleteTask(deletedId))
                        AppendMessage("Bot", $"Task {deletedId} deleted!", Brushes.Cyan);
                    else
                        AppendMessage("Bot", $"Task {deletedId} not found.", Brushes.Red);
                }
                else
                {
                    AppendMessage("Bot",
                        "Please specify a task number. Example: 'delete task 1'",
                        Brushes.Red);
                }
                return;
            }

            if (inputLower.StartsWith("complete task"))
            {
                string[] parts = inputLower.Split(' ');
                if (parts.Length >= 3 && int.TryParse(parts[2], out int completedId))
                {
                    if (taskManager.CompleteTask(completedId))
                        AppendMessage("Bot", $"Task {completedId} marked as completed!", Brushes.Cyan);
                    else
                        AppendMessage("Bot", $"Task {completedId} not found.", Brushes.Red);
                }
                else
                {
                    AppendMessage("Bot",
                        "Please specify a task number. Example: 'complete task 1'",
                        Brushes.Red);
                }
                return;
            }

            string response = responder.GetResponseWithContext(
                userInput, userName, ref favouriteTopic,
                taskManager, quizManager, nlpProcessor);

            AppendMessage("Bot", response, Brushes.Cyan);
        }
    }
}