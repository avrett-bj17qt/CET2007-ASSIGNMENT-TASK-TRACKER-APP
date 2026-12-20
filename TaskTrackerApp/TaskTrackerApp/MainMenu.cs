using System;
using System.Linq.Expressions;
using System.Text.RegularExpressions; // library for reg. ex.

namespace TaskTrackerApp
{
    // class containing everything related to the main menu of the app
	public class MainMenu
	{
        private static string sMenuInput; // menu class string attribute: to save user input

        public static void ShowMainAppMenu() // user interface, displays the main menu of the app 
        {
            Console.WriteLine("-- MENU --\n");
                              // actions for the user to choose from
            Console.WriteLine("1. Create New Task\n" + 
                              "2. Update Task Status\n" +
                              "3. Search Tasks\n" +
                              "4. Sort Tasks\n" +
                              "5. Export Report (Overdue/Upcoming)\n" +
                              "6. Access Logs\n" +
                              "7. Exit App");
            HandleMenuInput(); // calls the input function so the user can interact & choose
        }

        public static void HandleMenuInput() // handles user menu choices
        {
            Console.WriteLine("\nType in a number (1-7), then press enter:");
            sMenuInput = Console.ReadLine().Trim(); // reads input, error handling: trims spaces
                                                    // that could potentially crash the app

            // more menu input error handling:
            if (!Regex.IsMatch(sMenuInput,"^[1-7]$")) // using regular expression: if input is NOT 1-7
            {
                Console.WriteLine("\nYou can only enter numbers 1 to 7");
                HandleMenuInput(); // get the user to choose once again
                return; 
            } 

            switch (sMenuInput) // switch block:
            {   
                
                case "1": 
                    // code to be added
                    break;
                case "2":
                    // code to be added
                    break;
                case "3":
                    // code to be added
                    break;
                case "4":
                    // code to be added
                    break;
                case "5":
                    // code to be added
                    break;
                case "6":
                    // code to be added
                    break;
                case "7":
                    ExitApp(); // calls exit function
                    break;
                
            }

        }

        public static void ExitApp() // exit function
        {
            Console.WriteLine("\nExiting TaskTrackerApp... Goodbye !");
            Environment.Exit(0); // terminate app, exit with 0
        }
    }
}
