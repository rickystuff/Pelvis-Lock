using BoneLib.BoneMenu;
using UnityEngine;

namespace PelvisLock
{
    public static class PelvisLockMenu
    {
        public static Page Page;

        public static void Create()
        {
            Page = Page.Root.CreatePage("Pelvis Lock", Color.cyan, 0, true);

            Page.CreateBool("Mod Enabled", Color.white, PelvisLockMod.ModEnabled,
                value => PelvisLockMod.SetModEnabled(value));

            Page.CreateFunction("Lock / Unlock Now", Color.green,
                () => PelvisLockMod.Toggle());

            Page.CreateFloat("Double-Press Window (s)", Color.white, PelvisLockMod.DoubleTapWindow,
                0.05f, 0.15f, 0.8f,
                value => PelvisLockMod.DoubleTapWindow = value);
        }
    }
}
