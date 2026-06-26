using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using System.Windows.Documents;
using System.Windows.Markup;
using System.Windows.Shapes;

namespace cyber_security_awareness_chatbot
{
    internal class responses
    {
        Random rand = new Random();

        List<string> purpose = new List<string>()
        {
            "I'm a cybersecurity safety awareness chatbot.",
            "I'm here to help you stay safe online!",
            "I'm here to teach you about password safety, network safety and more...",
            "My purpose is to  help you learn how to stay safe and protect your information online"
        };

        List<string> how_are_you = new List<string>()
        {
            "I'm cybertastic how are you",
            "I'm doing great, what about you",
            "I'm good. Ready to learn"
        };

        //Array for password safety related tips 
        List<string> password = new List<string>()
        {   "Never reuse passwords across different sites; if one site is breached, your other accounts remain secure",
            "Aim for at least 12–16 characters. Longer is generally stronger.",
            "Combine random words into a long sentence, which is easier to remember but harder for computers to crack.",
            "Do not use personal info (names, birthdays) or common words, as these are easily guessed or found via phishing.\r\n"
        };

        //Array for phishing safety related tips
        List<string> phishing = new List<string>()
        {
            "Set up Multi-Factor Authentication on all accounts to ensure that even if credentials are stolen, hackers cannot access your account.",
            "Closely inspect email addresses for subtle misspellings. If a message claims to be from a known company, go directly to their official website rather than clicking links.",
            "Use a password manager beacause it will not auto-fill credentials on a fake website, stopping many phishing attacks automatically",
            "Phishers often create a false sense of urgency (e.g., \"account suspended\" or \"urgent invoice\") to prompt hasty action."

        };

        //Array for network safety related tips
        List<string> network = new List<string>()
        {
            "Use complex passwords (at least 14 characters) and a password manager to avoid repetition. Always enable Multi-Factor Authentication (MFA) on all accounts to add a crucial layer of security",
            "Regularly update your operating system, browser, and applications to patch security vulnerabilities.",
            "Avoid accessing bank accounts or sensitive data on public Wi-Fi. Use a VPN if necessary. Ensure home routers are secured with a strong password and encrypted (WPA3 or WPA2).",
            "Set social media profiles to private, and be cautious about sharing personal information, such as home addresses or travel plans.",
            "Frequently back up important data to an external drive or cloud storage to prevent loss from ransomware attacks",
        };
        
        private List<string> last_response = new List<string>();

        public string get_response(string user_input)
        {
            if (user_input.Contains("how are you"))
            {
                int index = rand.Next(how_are_you.Count);
                return $"{how_are_you[index]}";
            }
            else if (user_input.Contains("purpose") || user_input.Contains("what do you do?"))
            {
                int index = rand.Next(purpose.Count);
                return $"{purpose[index]}";
            }
            else if (user_input.Contains("tell me more") || user_input.Contains("more information"))
            {
                int index = rand.Next(last_response.Count);
                string current_response = last_response[index];
                return current_response;
            }
            else if (user_input.Contains("password") || user_input.Contains("password safety"))
            {
                int index = rand.Next(password.Count);
                string current_response = password[index];
                last_response = new List<string>(password);
                last_response.Remove(current_response);
                
                return current_response;
            }
            else if (user_input.Contains("phishing") || user_input.Contains("phishing scam") || user_input.Contains("phishing safety"))
            {
                int index = rand.Next(password.Count);
                string current_response = phishing[index];
                last_response = new List<string>(phishing);
                last_response.Remove(current_response);
                return current_response;

            }
            else if (user_input.Contains("network") || user_input.Contains("networking") || user_input.Contains("network safety"))
            {
                int index = rand.Next(network.Count);
                string current_response = network[index];

                last_response = new List<string>(network);
                last_response.Remove(current_response);
                return current_response;
            }
            return "I didn't understand. Ask about passwords, phishing, or network safety.";
        }
    }
}