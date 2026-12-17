using System.Collections.Generic;
using Il2CppSLZ.Marrow;
using UnityEngine;

namespace PelvisLock
{
    public class RepPelvisLock
    {
        public static readonly Dictionary<byte, RepPelvisLock> Reps = new Dictionary<byte, RepPelvisLock>();

        public readonly byte SmallId;
        public RigManager Manager;
        public Seat seat;

        public RepPelvisLock(byte smallId, RigManager manager)
        {
            SmallId = smallId;
            Manager = manager;

            if (Reps.TryGetValue(smallId, out var old))
            {
                old.Destroy();
                Reps.Remove(smallId);
            }
            Reps.Add(smallId, this);

            seat = SeatFactory.Create("PelvisLockSeat" + smallId, local: false);
        }

        public void LockPlayerRep()
        {
            if (Manager == null || seat == null) return;
            SeatFactory.Lock(seat, Manager);
        }

        public void Unlock()
        {
            if (seat != null) seat.DeRegister();
        }

        public void Update()
        {
            if (Manager != null && seat != null && Manager.activeSeat == null)
                seat.transform.rotation = SeatFactory.GetPelvis(Manager).rotation;
        }

        public void Destroy()
        {
            if (seat != null) Object.Destroy(seat.gameObject);
        }
    }
}
