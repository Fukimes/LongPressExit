using System;
using HarmonyLib;
using MelonLoader;
using UnityEngine;

namespace LongPressExit.Patch
{
    [HarmonyPatch(typeof(Application), nameof(Application.Quit), new Type[] { })]
    internal static class ApplicationQuitPatch
    {
        [HarmonyPrefix]
        private static bool QuitPrefix()
        {
            MelonLogger.Msg("[" + BuildInfo.Name + "] Quitting game...");
            System.Diagnostics.Process.GetCurrentProcess().Kill();
            return false;
        }
    }
}
