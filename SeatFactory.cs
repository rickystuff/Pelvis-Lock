using Il2CppSLZ.Marrow;
using UnityEngine;

namespace PelvisLock
{
    public static class SeatFactory
    {
        public static Transform GetPelvis(RigManager rig) => rig.physicsRig.m_pelvis;

        public static Seat Create(string name, bool local)
        {
            var go = new GameObject(name);
            var seat = go.AddComponent<Seat>();

            seat.footLf = new GameObject("FootL").transform;
            seat.footLf.parent = seat.transform;
            seat.footRt = new GameObject("FootR").transform;
            seat.footRt.parent = seat.transform;

            seat.spineRom = new Vector4(60f, 180f, 60f, 40f);

            seat.gameObject.AddComponent<BoxCollider>().isTrigger = true;
            if (!local)
                seat.GetComponent<BoxCollider>().center = Vector3.one * 5000f;

            seat.minSeatBounds = new Vector3(0.1f, 0f, 0.1f);
            seat.maxSeatBounds = new Vector3(5f, 0f, 5f);

            seat.gameObject.AddComponent<Rigidbody>().isKinematic = true;
            seat.seatRb = seat.GetComponent<Rigidbody>();
            seat.blockUnseatAction = true;

            if (local)
                seat.gameObject.AddComponent<Atv>().driverSeat = seat;

            return seat;
        }

        public static void Lock(Seat seat, RigManager rig)
        {
            Transform pelvis = GetPelvis(rig);
            seat.transform.position = pelvis.position + new Vector3(0f, -0.2f, 0f);
            seat.transform.rotation = pelvis.rotation;

            Vector3 feet = rig.physicsRig.feet.transform.position;
            seat.footLf.position = feet - pelvis.right * 0.1f;
            seat.footRt.position = feet + pelvis.right * 0.1f;
            seat.Register(rig);
        }
    }
}
