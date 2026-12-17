using LabFusion.Network;
using LabFusion.SDK.Modules;

namespace PelvisLock
{
    public class PelvisLockMessage : ModuleMessageHandler
    {
        protected override void OnHandleMessage(ReceivedMessage received)
        {
            if (!received.Sender.HasValue)
                return;

            var data = received.ReadData<PelvisLockData>();

            if (RepPelvisLock.Reps.TryGetValue(received.Sender.Value, out RepPelvisLock rep))
            {
                if (data.IsUnseat)
                    rep.Unlock();
                else
                    rep.LockPlayerRep();
            }
        }
    }
}
