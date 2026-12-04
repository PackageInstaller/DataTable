using CSnap.Core;
using CSnap.Math;

namespace CustomGamePlay;

public class ClientProcessEffectNotifyReliableSystem : ClientProcessReliableMsgBaseSystem<SendEffectNotifyReliable>
{
	protected override bool ProcessSingleReliableMsg(SendEffectNotifyReliable msg)
	{
		if (msg.EffectIndex == 0)
		{
			return true;
		}
		VFXBaseSpawnParam oneObject = CommonObjectPool.Instance().GetOneObject<VFXBaseSpawnParam>();
		oneObject.VFXTypeId = 0u;
		oneObject.VFXIndexId = msg.EffectIndex;
		oneObject.Position = msg.WorldPosition;
		oneObject.Rotation = quaternion.identity;
		oneObject.ReceiverEntityId = msg.ReceiverEntityId;
		oneObject.SpawnerEntityId = msg.SpawnerEntityId;
		oneObject.Scale = msg.Scale;
		VFXUtils.SpawnAsyncVFX(GetWorld(), oneObject);
		return true;
	}
}
