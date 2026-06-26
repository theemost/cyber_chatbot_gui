using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;

namespace cyber_security_awareness_chatbot
{
    public class chatbot
    {
        //Users name
        private string username = string.Empty;
        private bool waiting_for_name = true;
   
        private Random rand = new Random();
        private responses response = new responses(); 


        //get users name
        public void SetUsername(string name)
        {
            username = name;
            waiting_for_name = false;
        }

        public string GetUsername()
        {
            return username;
        }

        // Check whether the bot is still waiting for the user's name
        public bool WaitingForName()
        {
            return waiting_for_name;
        }
        public string GetResponse(string user_input)
        {

            if (waiting_for_name)
            {
                username = user_input.Trim();
                waiting_for_name = false;
                return $"Nice to meet you {username}, how can I assist you today?\n";
            }
            user_input = user_input.ToLower();
            
            if (user_input.Contains("how are you"))
            {
                return $"{response.get_response(user_input)}, {username}?\n";
            }

            return response.get_response(user_input);
        }

    }
}