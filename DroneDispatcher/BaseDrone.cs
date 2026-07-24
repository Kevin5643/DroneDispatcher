using System;

namespace DroneDispatcher
{
    public abstract class BaseDrone
    {
        public string DroneID { get; private set; }
        public int BatteryLevel { get; protected set; }
        public int Speed { get; private set; }

        public BaseDrone(string id, int speed)
        {
            DroneID = id;
            Speed = speed;
            BatteryLevel = 100;
        }

        public virtual void FlyTo(string location, int distance)
        {
            int batteryCost = distance * 2;

            BatteryLevel = Math.Max(0, BatteryLevel - batteryCost);

            Console.WriteLine($"Drone {DroneID} flew to {location}. Battery remaining: {BatteryLevel}%");
        }
    }
}