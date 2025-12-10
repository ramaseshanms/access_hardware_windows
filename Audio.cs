using System;
using NAudio.CoreAudioApi;

public static class Audio
{
    public static void TestAudio()
    {
        Console.WriteLine("\n--- Audio ---");

        var deviceEnumerator = new MMDeviceEnumerator();
        var device = deviceEnumerator.GetDefaultAudioEndpoint(DataFlow.Render, Role.Multimedia);
        Console.WriteLine($"Current volume: {device.AudioEndpointVolume.MasterVolumeLevelScalar * 100}%");
        Console.WriteLine($"Muted: {device.AudioEndpointVolume.Mute}");
    }
}
