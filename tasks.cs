using System;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;

namespace cyber_chatbot_gui
{
    public class tasks
    {
        //global connection string with variable declaration
        string connection = @"Data source=(localdb)\task;Database=tasks";

        public void test_connection()
        {//start of test connection method

            /*
             * SQLConnection - used to make connection with database
             * SQLCommand - used to run queries, all of them
             * SQLDataReader - used to read what is collected by 
             *                 the SQLCommand, and show the user data
            */

            //connect to the database
            SqlConnection connect = new SqlConnection(connection);

            try
            {
                //open and close the connection
                connect.Open();
                //put database queries and run it
                MessageBox.Show("connected...");
                // then close it
                connect.Close();

            }
            catch (Exception error)
            {
                //show error message
                MessageBox.Show(error.Message);
            }

        }// end of test

        public void add_task(string name, string description, string due_date, string status)
        {// start of add_task

            //create connection instance

            try
            {//start of try
                using (SqlConnection connect = new SqlConnection(connection))
                {//start of using

                    //open and close the connection
                    connect.Open();
                    //then put database queries and run it
                    string query = $"insert into tasks values('{name}', '{description}', '{due_date}', '{status}');";

                    //then use SqlCommand to run query
                    SqlCommand run_query = new SqlCommand(query, connect);
                    run_query.ExecuteNonQuery();

                    // then close it
                    connect.Close();
                }//end of using
            }
            catch (Exception error)
            {
                MessageBox.Show(error.Message);
            }
        }

        public void load_tasks(ListView task_chats)
        {//start of load_task
            using (SqlConnection connect = new SqlConnection(connection))
            {
                try
                {
                    //open connection
                    connect.Open();

                    //run query
                    string query = $"select * from tasks;";
                    SqlCommand run_query = new SqlCommand(query, connect);

                    //reading output from query
                    SqlDataReader data_collected = run_query.ExecuteReader();

                    //check if data is found
                    bool data_found = false;


                    //use while loop to get all columns
                    while (data_collected.Read())
                    {//start of while loop

                        //data found must be true
                        data_found = true;

                        //getting all column
                        string task_id = data_collected["task_id"].ToString();
                        string task_name = data_collected["task_name"].ToString();
                        string task_description = data_collected["task_description"].ToString();
                        string task_due_date = data_collected["task_due_date"].ToString();
                        string task_status = data_collected["task_status"].ToString();
                        task_chats.Items.Add($"{task_id} - {task_name} / {task_description} / {task_due_date} / {task_status}");

                    }//end of while loop

                    connect.Close();
                }
                catch(Exception error)
                {
                    MessageBox.Show(error.Message);
                }
            }

            
        }

    }// end of class
}// end of name space