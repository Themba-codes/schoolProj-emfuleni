using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace emfuleni
{
    internal class ServiceRequest
    {
        // Properties to store service request information
        public int Id { get; set; } // Unique identifier for each service request
        public Resident Resident { get; set; } // Reference to the resident who made the request
        public string ServiceType { get; set; }
        public int PriorityLevel { get; set; } //1 to 5
        public int SeverityLevel { get; set; } //1 to 10
        public int EstimatedHours { get; set; }

        //Urgency score is calculated as the product of priority and severity level
        public int UrgencyScore => PriorityLevel * SeverityLevel * 2;
    }
}
