using System.Collections.Generic;

namespace prjIce4
{
    internal class Program
    {
        static void Main(string[] args)
        { 
            EventManager manager = new EventManager(); //instance

            string response = "";

            while (response != "4")
            {
                Console.WriteLine("Event Attendee Manager");
                Console.WriteLine("1. Add Attendee");
                Console.WriteLine("2. Remove Attendee");
                Console.WriteLine("3. Display All Attendees");
                Console.WriteLine("4. Exit");
                Console.Write("Please enter your choice: ");
                response = Console.ReadLine();

                switch (response)
                {
                    case "1":
                        Console.Write("Please enter your regName to register: ");
                        string regName = Console.ReadLine();

                        if (regName != "")
                        {
                            manager.addAttendee(regName); //add new person
                        }
                        break;
                    case "2":
                        Console.Write("Enter your regName to remove yourself: ");
                        string delName = Console.ReadLine();

                        if (delName != "")
                        {
                            manager.removeAttendee(delName); //remove existing person
                        }
                        break;
                    case "3":
                        Console.WriteLine(""); //skip a line
                        manager.displayAllAttendees();
                        break;
                    case "4":
                        Environment.Exit(0);
                        break;
                    default:
                        Console.WriteLine("Please enter a response between 1 and 4");
                        break;
                }
                Console.WriteLine("");
            }
        }
    }
}
