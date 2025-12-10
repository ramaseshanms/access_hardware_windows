using System;
using WindowsInput;
using WindowsInput.Native;

public static class KeyboardMouse
{
    public static void TestKeyboardMouse()
    {
        Console.WriteLine("--- Keyboard & Mouse ---");

        var sim = new InputSimulator();
        sim.Keyboard.TextEntry("Hello from Keyboard & Mouse!");
        sim.Keyboard.KeyPress(VirtualKeyCode.RETURN);

        Console.WriteLine("Typed a message using InputSimulator.");
    }
}
