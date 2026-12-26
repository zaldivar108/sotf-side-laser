using System;
using RedLoader;

namespace SideLaser;

public static class Config
{
    public static ConfigCategory Category { get; private set; } = null!;
    public static ConfigEntry<bool> Enabled { get; private set; } = null!;
    public static ConfigEntry<string> Side { get; private set; } = null!;
    public static ConfigEntry<float> Height { get; private set; } = null!;
    public static ConfigEntry<float> Distance { get; private set; } = null!;
    public static ConfigEntry<float> Forward { get; private set; } = null!;

    public static void Init(Action onChanged)
    {
        Category = ConfigSystem.CreateFileCategory("SideLaser", "Side Laser", "SideLaser.cfg");
        Enabled = Category.CreateEntry("enabled", true, "Laser on the side", "Off: the pistol's laser sits on top, as in the game.");
        Side = Category.CreateEntry("side", LaserLogic.Left, "Side", "Which side of the pistol the laser sits on. Shells come out on the right.");
        Side.SetOptions(LaserLogic.Left, LaserLogic.Right);
        Height = Category.CreateEntry("height_cm", 0f, "Height (cm)", "Moves the laser up, or down below 0.");
        Height.SetRange(LaserLogic.MinHeight, LaserLogic.MaxHeight);
        Distance = Category.CreateEntry("distance_cm", 0f, "Distance from gun (cm)", "Moves the laser away from the gun, or closer below 0.");
        Distance.SetRange(LaserLogic.MinDistance, LaserLogic.MaxDistance);
        Forward = Category.CreateEntry("forward_cm", 0f, "Forward (cm)", "Moves the laser towards the muzzle, or back below 0.");
        Forward.SetRange(LaserLogic.MinForward, LaserLogic.MaxForward);

        Enabled.OnValueChanged.Subscribe((_, _) => onChanged());
        Side.OnValueChanged.Subscribe((_, _) => onChanged());
        Height.OnValueChanged.Subscribe((_, _) => onChanged());
        Distance.OnValueChanged.Subscribe((_, _) => onChanged());
        Forward.OnValueChanged.Subscribe((_, _) => onChanged());
    }
}
