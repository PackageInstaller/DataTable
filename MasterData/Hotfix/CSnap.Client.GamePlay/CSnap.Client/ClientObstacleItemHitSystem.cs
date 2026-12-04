using CSnap.Core;
using CustomGamePlay;
using Entitas;

namespace CSnap.Client;

public class ClientObstacleItemHitSystem : ClientProcessReliableMsgBaseSystem<ClientObstacleItemHitNotifyReliable>
{
	protected override bool ProcessSingleReliableMsg(ClientObstacleItemHitNotifyReliable notify)
	{
		World world = GetWorld();
		Entity entity = world.GetEntity(notify.entityId);
		if (entity != null)
		{
			IEntityActor entityActor = world.GetEntityActor<IEntityActor>(entity);
			if (entityActor != null && entityActor is IBeHitTriggerAble beHitTriggerAble)
			{
				ImpactInfo impactInfo = new ImpactInfo();
				impactInfo.HitLocation = notify.position;
				beHitTriggerAble.OnHit(world, impactInfo);
			}
		}
		return true;
	}
}
