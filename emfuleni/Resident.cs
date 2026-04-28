using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace emfuleni
{
    internal class Resident
    {
        // Properties to store resident information
        // Id is a unique identifier for each resident
        //get and set accessors allow us to read and modify these properties
        public int Id { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string AccountNumber { get; set; }
        public double MonthlyUsage { get; set; }
    }
}
