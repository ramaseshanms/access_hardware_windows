using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Laptop Playground ===\n");

        KeyboardMouse.TestKeyboardMouse();
        Display.TestDisplay();
        Battery.TestBattery();
        Audio.TestAudio();

        Console.WriteLine("\nDone. Press any key to exit.");
        Console.ReadKey();
    }
}
