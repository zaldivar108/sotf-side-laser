using System;

namespace SideLaser;

/// <summary>The menu's fine-tuning, in centimetres. Zero is the mod's own position.</summary>
public readonly record struct LaserAdjust(float Height, float Distance, float Forward);

/// <summary>
/// Where the laser sits relative to the pistol's top mount: metres right, up and forward, and the roll around the barrel.
/// </summary>
public readonly record struct LaserPose(float X, float Y, float Z, float RollDegrees);

/// <summary>The maths, kept free of game types so it can be tested outside the game.</summary>
public static class LaserLogic
{
    public const string Left = "Left";
    public const string Right = "Right";

    public const float MinHeight = -3f;
    public const float MaxHeight = 3f;
    public const float MinDistance = -1f;
    public const float MaxDistance = 3f;
    public const float MinForward = -5f;
    public const float MaxForward = 5f;

    // Measured on the game's models: the rail's side is 2.1 cm from the gun's centre line,
    // and the middle of that side is 3.45 cm below the top mount.
    private const float SideOffset = 0.021f;
    private const float DropBelowMount = 0.0345f;

    // The laser's foot points down on top of the gun, so a quarter turn makes it face the gun's side.
    private const float QuarterTurn = 90f;
    private const float MetresPerCentimetre = 0.01f;

    /// <summary>Safe against hand-edited config values. An unknown side counts as left.</summary>
    public static LaserPose SidePose(string? side, LaserAdjust adjust)
    {
        float height = Metres(adjust.Height, MinHeight, MaxHeight);
        float distance = Metres(adjust.Distance, MinDistance, MaxDistance);
        float forward = Metres(adjust.Forward, MinForward, MaxForward);
        bool onRight = string.Equals(side, Right, StringComparison.OrdinalIgnoreCase);
        float direction = onRight ? 1f : -1f;

        return new LaserPose(
            direction * (SideOffset + distance),
            height - DropBelowMount,
            forward,
            -direction * QuarterTurn);
    }

    private static float Metres(float centimetres, float min, float max) =>
        float.IsNaN(centimetres) ? 0f : Math.Clamp(centimetres, min, max) * MetresPerCentimetre;
}
