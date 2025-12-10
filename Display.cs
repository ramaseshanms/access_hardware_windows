using System;
using System.Windows.Forms;

public static class Display
{
    public static void TestDisplay()
    {
        Console.WriteLine("\n--- Display ---");

        foreach (var screen in Screen.AllScreens)
        {
            Console.WriteLine($"Device: {screen.DeviceName}");
            Console.WriteLine($"Resolution: {screen.Bounds.Width}x{screen.Bounds.Height}");
            Console.WriteLine($"Primary: {screen.Primary}\n");
        }
    }
}
