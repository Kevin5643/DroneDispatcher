using DroneDispatcher;

namespace DroneDispatcher.Tests
{
    [TestClass]
    public class BugFixRegressionTests
    {
        // Regression test for Bug 1: FactoryController.DispatchAll() used to loop with
        // "droneNumber <= droneFleet.Count", causing an IndexOutOfRange crash on the last iteration.
        [TestMethod]
        public void DispatchAll_WithFullFleet_DoesNotThrowIndexOutOfRange()
        {
            // Arrange
            FactoryController controller = new FactoryController();
            controller.AddDrone(new StandardDrone("DRN-Alpha"));
            controller.AddDrone(new StandardDrone("DRN-Beta"));
            controller.AddDrone(new StandardDrone("DRN-Gamma"));

            // Act
            Action act = () => controller.DispatchAll("Assembly Line B", 20);

            // Assert
            act.Should_Not_Throw();
        }

        // Regression test for Bug 2: BaseDrone.FlyTo() used to subtract battery cost directly,
        // allowing BatteryLevel to go negative on a long-distance flight.
        [TestMethod]
        public void FlyTo_WithMassiveDistance_BatteryDoesNotDropBelowZero()
        {
            // Arrange
            StandardDrone drone = new StandardDrone("DRN-Test");

            // Act
            drone.FlyTo("Warehouse", 1000);

            // Assert
            Assert.IsTrue(drone.BatteryLevel >= 0, "BatteryLevel should never drop below 0.");
            Assert.AreEqual(0, drone.BatteryLevel);
        }

        // Regression test for Bug 3: CsvLogger.LogDispatch() used to leave the StreamWriter open,
        // causing an IOException ("file in use") on the very next call.
        [TestMethod]
        public void LogDispatch_CalledTwiceInARow_DoesNotThrow()
        {
            // Arrange
            CsvLogger logger = new CsvLogger();

            // Act
            Action act = () =>
            {
                logger.LogDispatch("DRN-Alpha", "Assembly Line B");
                logger.LogDispatch("DRN-Beta", "Assembly Line B");
            };

            // Assert
            act.Should_Not_Throw();
        }
    }

    internal static class ActionAssertExtensions
    {
        public static void Should_Not_Throw(this Action action)
        {
            try
            {
                action();
            }
            catch (Exception ex)
            {
                Assert.Fail($"Expected no exception, but got: {ex.GetType().Name} - {ex.Message}");
            }
        }
    }
}
