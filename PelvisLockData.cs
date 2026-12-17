using LabFusion.Network.Serialization;

namespace PelvisLock
{
    public class PelvisLockData : INetSerializable
    {
        public bool IsUnseat;

        public void Serialize(INetSerializer serializer)
        {
            serializer.SerializeValue(ref IsUnseat);
        }
    }
}
