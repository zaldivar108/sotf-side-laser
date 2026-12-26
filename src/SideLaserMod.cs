using System;
using System.Collections.Generic;
using HarmonyLib;
using RedLoader;
using Sons.Items.Core;
using Sons.Weapon;
using SonsSdk;
using SUI;
using UnityEngine;

namespace SideLaser;

/// <summary>
/// Moves the pistol's laser sight from the top of the gun to its side.
/// The game finds the red dot from the gun's own bullet point and then turns the beam towards the dot,
/// so moving the attachment does not change where the dot lands.
/// Changes live in memory only, never in the save. Undo: delete SideLaser.dll and the SideLaser folder from Mods.
/// </summary>
public class SideLaserMod : SonsMod
{
    private sealed record TrackedLaser(Transform Laser, Vector3 GamePosition, Quaternion GameRotation);

    private static readonly List<TrackedLaser> Tracked = new();

    protected override void OnInitializeMod()
    {
        Config.Init(ApplyToAll);
        HarmonyInstance.Patch(
            AccessTools.Method(typeof(WeaponMods), nameof(WeaponMods.ApplyMod)),
            postfix: new HarmonyMethod(AccessTools.Method(typeof(SideLaserMod), nameof(AfterApplyMod))));
    }

    protected override void OnSdkInitialized() => SettingsRegistry.CreateSettings(this, null, typeof(Config));

    private static void AfterApplyMod(WeaponMods __instance, WeaponMod weaponMod, bool __result)
    {
        try
        {
            if (!__result || weaponMod == null)
            {
                return;
            }

            Transform? attached = FindAttached(__instance, weaponMod.AttachesToSlot);
            if (attached == null || attached.GetComponentInChildren<LaserSight>(true) == null)
            {
                return;
            }

            // The shotgun takes the same laser. Only the held pistol has this controller.
            if (__instance.GetComponent<CompactPistolWeaponController>() == null)
            {
                RLog.Msg($"[SideLaser] Laser on {__instance.name} left as is: not the held pistol.");
                return;
            }

            Tracked.RemoveAll(known => known.Laser == null);
            if (Tracked.Exists(known => known.Laser == attached))
            {
                // Already moved, so its current place is not the game's own.
                ApplyToAll();
                return;
            }

            var added = new TrackedLaser(attached, attached.localPosition, attached.localRotation);
            Tracked.Add(added);
            Apply(added);
            RLog.Msg($"[SideLaser] Laser on {__instance.name}: enabled {Config.Enabled.Value}, side {Config.Side.Value}, "
                + $"position {attached.localPosition.ToString("F4")}.");
        }
        catch (Exception ex)
        {
            RLog.Error($"[SideLaser] Laser left as the game has it: {ex}");
        }
    }

    /// <summary>The newest object on the slot. An older one can still be there until the end of the frame.</summary>
    private static Transform? FindAttached(WeaponMods weapon, WeaponMod.Slot slot)
    {
        foreach (WeaponMods.ModLink link in weapon._modLocations)
        {
            if (link.Slot != slot || link.Location == null)
            {
                continue;
            }

            int count = link.Location.childCount;
            return count == 0 ? null : link.Location.GetChild(count - 1);
        }

        return null;
    }

    private static void Apply(TrackedLaser tracked)
    {
        if (!Config.Enabled.Value)
        {
            tracked.Laser.localPosition = tracked.GamePosition;
            tracked.Laser.localRotation = tracked.GameRotation;
            return;
        }

        LaserPose pose = LaserLogic.SidePose(Config.Side.Value,
            new LaserAdjust(Config.Height.Value, Config.Distance.Value, Config.Forward.Value));
        tracked.Laser.localPosition = tracked.GamePosition + new Vector3(pose.X, pose.Y, pose.Z);
        tracked.Laser.localRotation = Quaternion.Euler(0f, 0f, pose.RollDegrees) * tracked.GameRotation;
    }

    /// <summary>Runs when a setting changes, so the menu works without a restart.</summary>
    private static void ApplyToAll()
    {
        try
        {
            foreach (TrackedLaser tracked in Tracked)
            {
                if (tracked.Laser != null)
                {
                    Apply(tracked);
                }
            }
        }
        catch (Exception ex)
        {
            RLog.Error($"[SideLaser] Could not apply the new position: {ex}");
        }
    }
}
