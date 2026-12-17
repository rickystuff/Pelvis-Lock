using BoneLib;
using Il2CppSLZ.Marrow;
using LabFusion.Entities;
using LabFusion.Network;
using LabFusion.Player;
using LabFusion.SDK.Modules;
using MelonLoader;
using UnityEngine;

namespace PelvisLock
{
    public class PelvisLockMod : MelonMod
    {
        public static Seat seat;
        public static RigManager Manager;

        public static bool Locked;

        public static bool ModEnabled = true;

        public static float DoubleTapWindow = 0.35f;

        private static float _lastLeftPress = -999f;

        public override void OnInitializeMelon()
        {
            ModuleManager.RegisterModule<PelvisLockModule>();
            ModuleMessageManager.RegisterHandler<PelvisLockMessage>();

            NetworkPlayer.OnNetworkRigCreated += OnNetworkRigCreated;

            PelvisLockMenu.Create();
        }

        private static void OnNetworkRigCreated(NetworkPlayer player, RigManager rig)
        {
            if (player.PlayerID.IsMe)
                return;

            new RepPelvisLock(player.PlayerID.SmallID, rig);
        }

        private static bool EnsureLocalSeat()
        {
            var rig = Player.RigManager;
            if (rig == null)
                return false;

            if (Manager != rig || seat == null)
            {
                if (seat != null) Object.Destroy(seat.gameObject);
                Manager = rig;
                Locked = false;
                seat = SeatFactory.Create("PelvisLockSeat" + Random.Range(0, 10000), local: true);
            }
            return true;
        }

        public static void Toggle()
        {
            if (!ModEnabled || !EnsureLocalSeat())
                return;

            if (Manager.activeSeat != null && Manager.activeSeat != seat)
                return;

            if (!Locked) LockPelvis();
            else Unlock();
        }

        public static void LockPelvis()
        {
            SeatFactory.Lock(seat, Manager);
            Locked = true;
            SendState(false);
        }

        public static void Unlock()
        {
            SendState(true);
            seat.DeRegister();
            Locked = false;
        }

        public static void SetModEnabled(bool value)
        {
            ModEnabled = value;

            if (!value && Locked && seat != null)
                Unlock();
        }

        private static void SendState(bool isUnseat)
        {
            if (!NetworkInfo.HasServer)
                return;

            MessageRelay.RelayModule<PelvisLockMessage, PelvisLockData>(
                new PelvisLockData { IsUnseat = isUnseat },
                CommonMessageRoutes.ReliableToOtherClients);
        }

        public override void OnUpdate()
        {
            foreach (var rep in RepPelvisLock.Reps.Values)
                rep.Update();

            if (Manager != null && seat != null && Manager.activeSeat == null)
                seat.transform.rotation = SeatFactory.GetPelvis(Manager).rotation;

            if (!ModEnabled)
                return;

            var left = Player.LeftController;
            if (left == null || !left.GetThumbStickDown())
                return;

            float now = Time.time;
            if (now - _lastLeftPress <= DoubleTapWindow)
            {
                _lastLeftPress = -999f;
                Toggle();
            }
            else
            {
                _lastLeftPress = now;
            }
        }
    }
}
