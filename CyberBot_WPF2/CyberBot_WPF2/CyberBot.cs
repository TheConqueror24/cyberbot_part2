using System;

namespace CyberBot_POE
{
    public class CyberBot
    {
        public string BotName { get; set; }

        public CyberBot(string botName)
        {
            BotName = botName;
        }

        public string ProcessInput(string input, string userName)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                return "I didn't hear you clearly. Please type a security question.";
            }

            string check = input.ToLower();

            if (check.Contains("password"))
            {
                return "Use 12+ characters with symbols. Avoid common words like 'password123' to prevent potential hackers from seeing your password.";
            }
            else if (check.Contains("phishing"))
            {
                return "Phishing is a scam used to steal your login info. Always check the sender's email address and details for safety.";
            }
            else if (check.Contains("malware") || check.Contains("virus"))
            {
                return "Malware is malicious software. Keep your antivirus updated and avoid suspicious downloads to prevent dangerous viruses from accessing your computer.";
            }
            else if (check.Contains("browsing") || check.Contains("safe"))
            {
                return "For safe browsing, always use HTTPS websites, avoid public Wi-Fi for sensitive transactions, and keep your browser updated.";
            }
            else if (check.Contains("hello") || check.Contains("hi") || check.Contains("hey"))
            {
                return $"Hello {userName}! I'm {BotName}, your cybersecurity assistant. How can I help you today?";
            }
            else if (check.Contains("help"))
            {
                return "I can help you with topics like: passwords, phishing, malware, viruses, and safe browsing. What would you like to know about?";
            }
            else if (check.Contains("what is your name") || check.Contains("who are you"))
            {
                return $"My name is {BotName}. I'm your personal cybersecurity awareness assistant!";
            }
            else if (check.Contains("thank"))
            {
                return $"You're very welcome, {userName}! Stay safe online!";
            }
            else
            {
                return "I'm not sure about that yet. Please ask me about 'passwords', 'phishing', 'malware', 'viruses', or 'safe browsing'.";
            }
        }
    }
}