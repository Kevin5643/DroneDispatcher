using System;
using System.IO;

namespace DroneDispatcher
{
    public class CsvLogger
    {
        public void LogDispatch(string droneId, string location)
        {
            string logEntry = $"{DateTime.Now},{droneId},{location}";

            using (StreamWriter writer = new StreamWriter("dispatch_log.csv", true))
            {
                writer.WriteLine(logEntry);
            }
        }
    }
}