using System;
using System.Collections.Generic;
using System.Linq;

namespace ProcessScheduling
{
    class Process
    {
        public string ProcessName { get; set; }
        public int ArrivalTime { get; set; }
        public int BurstTime { get; set; }
        public int Priority { get; set; }

        public Process(string processName, int arrivalTime, int burstTime, int priority = 0)
        {
            ProcessName = processName;
            ArrivalTime = arrivalTime;
            BurstTime = burstTime;
            Priority = priority;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Select the scheduling algorithm: ");
            Console.WriteLine("1. First Come First Serve (FCFS)");
            Console.WriteLine("2. Shortest Job First (SJF)");
            Console.WriteLine("3. Non-Pre Emptive Priority Scheduling (NPP)");

            int algorithmChoice = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter the number of processes/jobs: ");
            int numProcesses = int.Parse(Console.ReadLine());

            List<Process> processes = new List<Process>();

            for (int i = 0; i < numProcesses; i++)
            {
                Console.Write("Enter the name of process " + (i + 1) + ": ");
                string processName = Console.ReadLine();

                Console.Write("Enter the arrival time for process " + (i + 1) + ": ");
                int arrivalTime = Convert.ToInt32(Console.ReadLine());

                Console.Write("Enter the burst time for process " + (i + 1) + ": ");
                int burstTime = Convert.ToInt32(Console.ReadLine());

                if (algorithmChoice == 3)
                {
                    Console.Write("Enter the priority for process " + (i + 1) + ": ");
                    int priority = Convert.ToInt32(Console.ReadLine());
                    processes.Add(new Process(processName, arrivalTime, burstTime, priority));
                }
                else
                {
                    processes.Add(new Process(processName, arrivalTime, burstTime));
                }
            }

            // Sort processes based on the selected scheduling algorithm
            switch (algorithmChoice)
            {
                case 1: // FCFS
                    processes.Sort((p1, p2) => p1.ArrivalTime.CompareTo(p2.ArrivalTime));
                    break;
                case 2: // SJF
                    processes.Sort((p1, p2) => p1.BurstTime.CompareTo(p2.BurstTime));
                    break;
                case 3: // NPP
                    processes.Sort((p1, p2) => p1.Priority.CompareTo(p2.Priority));
                    break;
                default:
                    Console.WriteLine("Invalid algorithm choice. Please restart the program and select a valid option.");
                    return;
            }

            // Calculate the total CPU utilization
            int totalBurstTime = processes.Sum(p => p.BurstTime); // Sum of all burst times
            int totalTimeSpan = processes.Max(p => p.ArrivalTime + p.BurstTime) - processes.Min(p => p.ArrivalTime); // Time from first arrival to last completion
            double cpuUtilization = (double)totalBurstTime / totalTimeSpan * 100;

            // Display process order
            Console.WriteLine("\nOrder of Processes:");
            foreach (var process in processes)
            {
                Console.WriteLine("Process Name: " + process.ProcessName 
                                + ", Arrival Time: " + process.ArrivalTime 
                                + ", Burst Time: " + process.BurstTime 
                                + (algorithmChoice == 3 ? ", Priority: " + process.Priority : ""));
            }

            // Display total CPU utilization
            Console.WriteLine("\nTotal CPU Utilization: " + cpuUtilization.ToString("F2") + "%");

            Console.ReadKey();
        }
    }
}
