using cyber_security_awareness_chatbot;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace cyber_chatbot_gui
{
   
    public partial class MainWindow : Window
    {
        bool waiting_for_reminder = false;
        string username;
        //instance of audio_player called greeting
        audio_player greeting = new audio_player();
        //chatbot instance called bot
        chatbot bot = new chatbot();
        //tasks instance called manage_tasks
        tasks tasks = new tasks();

        //global variables to hold task details
        string task_name, task_description, task_due_date, task_status = string.Empty;

        public MainWindow()
        {
            InitializeComponent();
            //call testing method for the connection
           // tasks.test_connection();
            greeting.Greeting();
            chat.Items.Add("Cyber: Welcome to your cybersecurity awareness chatbot. \nPlease enter your name");
        }


        //add task method
        private void add_task(string message)
        {
            if (waiting_for_reminder) 
            { 
                if (message.ToLower().StartsWith("yes remind me in"))
                {//start of if for reminder

                    //replace the yes remind me in 
                    string reminder = message.Replace("yes remind me in", "");

                    //then get the number inside reminder variable
                    string days_number = Regex.Replace(reminder, @"[^0-9]", "");

                    //cast the days_number to int
                    int days = int.Parse(days_number);

                    //add days the user chose to do to the task to current date
                    DateTime user_reminder = DateTime.Now.AddDays(days);

                    //format the date to how it should be
                    string format_date = user_reminder.ToString("MMMM dd yyyy");

                    //assign format date with task_due_date and status
                    task_due_date = format_date;
                    task_status = "pending";

                    //call the add_task method to add new task
                    task_chats.Items.Add($"Good, I will remind you in {days}, on {format_date}");
                    waiting_for_reminder = false;

                    tasks.add_task(task_name, task_description, task_due_date, task_status);
                }
            }
        }
       
        private void send_message(object sender, RoutedEventArgs e)
        {

            //Get user input 
            string message = user_input.Text.Trim();

            //check if user is adding task
            if (message.ToLower().StartsWith("add task"))
            {//start of if
             //set task_manager to visible
                if (task_manager.Visibility == Visibility.Hidden)
                {
                    task_manager.Visibility = Visibility.Visible;
                    back_button.Content = "Chat";
                    conversation_manager.Visibility = Visibility.Hidden;
                }
                //add task to listview as part of chats
                task_chats.Items.Add("Great your task has been added would you like a reminder?");

                //then filter to get task
                task_name = message.ToLower().Replace("add task", "");

                task_description = "assign bot response to description. Like the answer of a users question when asking bot";
            }//end of if


            if (message.ToLower().StartsWith("yes remind me in"))
            {//start of if for reminder

                //replace the yes remind me in 
                string reminder = message.Replace("yes remind me in", "");

                //then get the number inside reminder variable
                string days_number = Regex.Replace(reminder, @"[^0-9]", "");

                //cast the days_number to int
                int days = int.Parse(days_number);

                //add days the user chose to do to the task to current date

                DateTime user_reminder = DateTime.Now.AddDays(days);

                //format the date to how it should be
                //Like 06-07-2026 or Jun 15 2026
                string format_date = user_reminder.ToString("MMMM dd yyyy");

                //assign format date with task_due_date and status
                task_due_date = format_date;
                task_status = "pending";

                //call the add_task method to add new task
                task_chats.Items.Add($"Good, I will remind you in {days} days, on {format_date}");

                tasks.add_task(task_name, task_description, task_due_date, task_status);


            }//end of reminder
            else
            {
                // Get chatbot response
                string reply = bot.GetResponse(message);

                // Update username after it has been stored by the chatbot
                username = bot.GetUsername();

                // Display user's message
                chat.Items.Add($"{username}: " + message);


                // Display chatbot response
                chat.Items.Add("Cyber: " + reply);
            }
            user_input.Clear();
        
        }

        //switching between windows
        private void manage_tasks(object sender, RoutedEventArgs e)
        {
            //set task_manager to visible
            if (task_manager.Visibility == Visibility.Hidden)
            {
                task_manager.Visibility = Visibility.Visible;
                autoload_tasks();
                back_button.Content = "Chat";
                conversation_manager.Visibility = Visibility.Hidden;
            }

            else
            {
                task_manager.Visibility = Visibility.Hidden;
                back_button.Content = "Tasks";
                conversation_manager.Visibility = Visibility.Visible;
                task_chats.Items.Clear();
            }
        }

        //task_management event listerner
        private void task_management(object sender, MouseButtonEventArgs e)
        {//start of task_management
            autoload_tasks();
        }//end of task_management

        //method to auto load tasks of a user
        private void autoload_tasks()
        {//start of autoload_tasks

            //use object name tasks
            tasks.load_tasks(task_chats);

        }

    }
}
