using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prjIce4
{
    public class EventManager
    {
        private HashSet<string> attendees = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        public void addAttendee(string name)
        {
            try
            {
                if (attendees.Add(name))
                {
                    Console.WriteLine($"{name} has been registered successfully");
                } else
                {
                    Console.WriteLine($"Attendee {name} already registered");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Something went wrong {ex.Message}");
            }
        }

        public void removeAttendee(string name)
        {
            if (attendees.Contains(name))
            {
                try
                {
                    attendees.Remove(name);
                    Console.WriteLine($"{name} has been removed");
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Something went wrong");
                }
            } else {
                Console.WriteLine($"{name} was not found in the registration list");
            }
        }

        public void displayAllAttendees()
        {
            Console.WriteLine("---Registered Attendees---");
            if (attendees.Count > 0)
            {
                foreach (string name in attendees)
                {
                    Console.WriteLine($"\n{name}");
                }
            }
            else
            {
                Console.WriteLine("No one is registered yet.");
            }
        }
    }
}
