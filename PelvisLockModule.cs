using System;
using LabFusion.SDK.Modules;

namespace PelvisLock
{
    public class PelvisLockModule : Module
    {
        public override string Name => "PelvisLock_Improved";
        public override string Author => "rickydotzero";
        public override Version Version => new Version(1, 0, 0);
        public override ConsoleColor Color => ConsoleColor.Red;

        protected override void OnModuleRegistered()
        {
            LoggerInstance.Log("PelvisLock module registered");
        }
    }
}
