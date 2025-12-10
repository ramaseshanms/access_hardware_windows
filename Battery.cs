using System;
using System.Windows.Forms;

public static class Battery
{
    public static void TestBattery()
    {
        Console.WriteLine("--- Battery ---");

        var status = SystemInformation.PowerStatus;
        Console.WriteLine($"Battery charge: {status.BatteryLifePercent * 100}%");
        Console.WriteLine($"Power line status: {status.PowerLineStatus}");
        Console.WriteLine($"Battery life remaining: {status.BatteryLifeRemaining} seconds");
    }
}
