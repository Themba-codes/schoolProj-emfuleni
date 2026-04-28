using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace emfuleni
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Welcome to Emfuleni Municipality Service Desk ===");

            // Lists (collections) to contain residents and service requests objects
            List<Resident> residents = new List<Resident>();
            List<ServiceRequest> requests = new List<ServiceRequest>();
            List<ServiceRequest> completed = new List<ServiceRequest>(); // Stores processed requests for final summary

            UtilitiesManager UtilityManager = new UtilitiesManager();


            //CAPTURING RESIDENTS

            //Limit the user to 10 residents
            int residentCount = ReadInt("How many residents do you want to register? ", 1, 10);

            for (int i = 0; i < residentCount; i++)
            {
                Console.WriteLine($"\n-- Resident {i + 1} --");

                Resident resident = new Resident();
                resident.Id = i + 1;

                resident.Name = ReadString("Name: ");
                resident.Address = ReadString("Address: ");
                resident.AccountNumber = ReadString("Account Number: ");
                resident.MonthlyUsage = ReadDouble("Monthly Utility Usage: ", 0, double.MaxValue);

                residents.Add(resident);
            }

            //CAPTURE REQUESTS

            int requestCount = ReadInt("\nHow many service requests do you want to log? ", 1, int.MaxValue);

            for (int i = 0; i < requestCount; i++)
            {
                Console.WriteLine($"\n-- Service Request {i + 1} --");

                ServiceRequest req = new ServiceRequest();
                req.Id = i + 1;

                // Select resident
                DisplayResidents(residents);
                int resChoice = ReadInt($"Select resident (1–{residents.Count}): ", 1, residents.Count);
                req.Resident = residents[resChoice - 1];

                req.ServiceType = ReadString("\nRequest Type (e.g., Water Outage, Burst Pipe): ");
                req.PriorityLevel = ReadInt("Priority Level (1–5): ", 1, 5);
                req.SeverityLevel = ReadInt("Severity Level (1–10): ", 1, 10);
                req.EstimatedHours = ReadInt("Estimated Resolution Hours: ", 1, int.MaxValue);

                requests.Add(req);
            }


            //BUILD PRIORITY QUEUE

            // Sort requests by urgency score (which is calculated using the UtilitiesManager) and store results in a new list
            var queue = requests
                .OrderByDescending(request => UtilityManager.CalculateUrgency(request))
                .ToList();

            //PROCESS REQUESTS

            while (queue.Count > 0)
            {
                Console.WriteLine("\n==== Pending Requests ====");
                for (int i = 0; i < queue.Count; i++)
                {
                    var request = queue[i];
                    Console.WriteLine($"{i + 1}. {request.ServiceType} | {request.Resident.Name} | Urgency: {UtilityManager.CalculateUrgency(request)}");
                }

                int choice = ReadInt("Select request to process: ", 1, queue.Count); //max is the number of requests in the queue
                var selected = queue[choice - 1]; //selects the request object in the queue based on the user's choice

                UtilityManager.GenerateReport(selected); //generate a report of the selected request

                completed.Add(selected); // Add processed request to completed list for final summary
                queue.RemoveAt(choice - 1); // Remove object from queue after processing
            }

            //FINAL SUMMARY

            Console.WriteLine("\n==== FINAL MUNICIPAL SUMMARY ====");

            // Sort completed requests by urgency score to identify the highest priority issue
            var highest = completed
                .OrderByDescending(r => UtilityManager.CalculateUrgency(r))
                .First();

            // Display details of the highest priority issue
            Console.WriteLine(
                $"\nHighest priority issue:" +
                $"\nResident: {highest.Resident.Name}" +
                $"\nService Type: {highest.ServiceType}" +
                $"\nUrgency Score: {UtilityManager.CalculateUrgency(highest)}" +
                $"\nAdjusted Resolution: {UtilityManager.CalculateAdjustedResolution(highest)} hours" +
                $"\nHousehold Impact Score: {UtilityManager.CalculateImpactScore(highest):F2}");

            // Display details of the rest of the processed requests in order of urgency
            Console.WriteLine("\n----- All requests -----");

            for (int i = 0; i < completed.Count; i++)
            {
                var request = completed[i];
                Console.WriteLine(
                    $"\nRequest {i + 1}:" +
                    $"\nResident: {request.Resident.Name}" +
                    $"\nService Type: {request.ServiceType}" +
                    $"\nUrgency Score: {UtilityManager.CalculateUrgency(request)}" +
                    $"\nAdjusted Resolution: {UtilityManager.CalculateAdjustedResolution(request)} hours" +
                    $"\nHousehold Impact Score: {UtilityManager.CalculateImpactScore(request):F2}");
            }
           
            Console.WriteLine("\nThank you for using the Emfuleni Municipality Service Desk.");
        }

        // Reusable methods for reading and validating user input


        static int ReadInt(string message, int min, int max)
        {
            int value;

            //Loop until the user enters a valid integer within the specified range
            while (true)
            {
                Console.Write(message);
                // Try to parse the input as an integer and check if it's within the min and max range
                //TryParse returns true if the parsing was successful (parsing console input), and the parsed value is stored in the 'value' variable
                if (int.TryParse(Console.ReadLine(), out value) && value >= min && value <= max)
                    return value;

                Console.WriteLine($"Invalid input. Enter a number between {min} and {max}.");
            }
        }

        static double ReadDouble(string message, double min, double max)
        {
            double value;
            // Loop until the user enters a valid double within the specified range
            while (true)
            {
                Console.Write(message);
                if (double.TryParse(Console.ReadLine(), out value) && value >= min && value <= max)
                    return value;

                Console.WriteLine($"Invalid input. Enter a valid number >= {min}.");
            }
        }

        static string ReadString(string message)
        {
            string input;
            while (true)
            {
                Console.Write(message);
                input = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(input))
                    return input;

                Console.WriteLine("Input cannot be empty.");
            }
        }

        static void DisplayResidents(List<Resident> residents)
        {
            Console.WriteLine("\nRegistered Residents:");
            foreach (var r in residents)
            {
                Console.WriteLine($"{r.Id}. {r.Name} ({r.Address})");
            }
        }
    }
}
