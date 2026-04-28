using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace emfuleni
{
    //Handles processing of service requests 
    internal class UtilitiesManager
    {
        //calculating the urgency of a service request
        public int CalculateUrgency(ServiceRequest request)
        {
            return request.PriorityLevel * request.SeverityLevel * 2; //calculates urgency based on priority (lower priority and serverity levels mean higher urgency)
        }

        //calculating the estimated time it will take to resolve the issue
        public int CalculateAdjustedResolution(ServiceRequest request) { 
            return (request.EstimatedHours + (CalculateUrgency(request)) /10); 
        }

        public double CalculateImpactScore(ServiceRequest request)
        {
            return request.Resident.MonthlyUsage * CalculateUrgency(request);
        }

        //printing pending service requests
        public void GenerateReport(ServiceRequest request) {
            Console.WriteLine($"\n----- Service Report -----" +
                $"\nResident: {request.Resident.Name}" +
                $"\nService Type: {request.ServiceType}" +
                $"\nUrgency Score: {request.UrgencyScore}" +
                $"\nAdjusted Resolution: {CalculateAdjustedResolution(request)} hours" +
                $"\nHousehold Impact Score: {CalculateImpactScore(request):F2}");
        }
    }
}
