using System;
using SideLaser;

int failed = 0;
void Check<T>(string name, T expected, T actual)
{
    bool ok = Equals(expected, actual);
    if (!ok) failed++;
    Console.WriteLine($"{(ok ? "ok  " : "FAIL")} {name}{(ok ? "" : $": expected {expected}, got {actual}")}");
}

bool Near(float a, float b) => Math.Abs(a - b) < 0.0001f;

// The laser model's own box, in metres, from the game's mesh: x -0.0192..0.0126, y -0.0058..0.0339.
(float MinX, float MaxX, float MaxY) Box(LaserPose pose)
{
    float minX = float.MaxValue, maxX = float.MinValue, maxY = float.MinValue;
    double angle = pose.RollDegrees * Math.PI / 180;
    foreach (float x in new[] { -0.0192f, 0.0126f })
    {
        foreach (float y in new[] { -0.0058f, 0.0339f })
        {
            float px = (float)(x * Math.Cos(angle) - y * Math.Sin(angle)) + pose.X;
            float py = (float)(x * Math.Sin(angle) + y * Math.Cos(angle)) + pose.Y;
            minX = Math.Min(minX, px);
            maxX = Math.Max(maxX, px);
            maxY = Math.Max(maxY, py);
        }
    }
    return (minX, maxX, maxY);
}

var none = new LaserAdjust(0f, 0f, 0f);
LaserPose left = LaserLogic.SidePose("Left", none);
LaserPose right = LaserLogic.SidePose("Right", none);

// The gun is about 0.017 m from centre to side, and the sights end 0.0033 m below the mount point.
Check("left: the whole laser is left of the gun's centre", true, Box(left).MaxX < -0.01f);
Check("right: the whole laser is right of the gun's centre", true, Box(right).MinX > 0.01f);
Check("left: the top is over 1 cm below the sights", true, Box(left).MaxY < -0.0133f);
Check("right: the top is over 1 cm below the sights", true, Box(right).MaxY < -0.0133f);
Check("no forward shift by default", 0f, left.Z);

LaserPose moved = LaserLogic.SidePose("Left", new LaserAdjust(1f, 2f, 3f));
Check("height is in centimetres, up", true, Near(moved.Y - left.Y, 0.01f));
Check("distance moves away from the gun on the left", true, Near(moved.X - left.X, -0.02f));
Check("forward is in centimetres", true, Near(moved.Z - left.Z, 0.03f));
LaserPose movedRight = LaserLogic.SidePose("Right", new LaserAdjust(0f, 2f, 0f));
Check("distance moves away from the gun on the right", true, Near(movedRight.X - right.X, 0.02f));

Check("unknown side falls back to left", left, LaserLogic.SidePose("banana", none));
Check("side ignores upper and lower case", right, LaserLogic.SidePose("right", none));
Check("hand-edited huge value is capped", LaserLogic.SidePose("Left", new LaserAdjust(LaserLogic.MaxHeight, 0f, 0f)),
    LaserLogic.SidePose("Left", new LaserAdjust(900f, 0f, 0f)));
Check("NaN counts as no change", left, LaserLogic.SidePose("Left", new LaserAdjust(float.NaN, float.NaN, float.NaN)));

Console.WriteLine(failed == 0 ? "ALL PASSED" : $"{failed} FAILED");
return failed == 0 ? 0 : 1;
