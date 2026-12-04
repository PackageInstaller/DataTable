using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public static class ShieldUtils
{
	public static void SetProxyShieldActive(World world, uint entityId, FShieldInfo info)
	{
		Entity entity = world.GetEntity(entityId);
		if (entity != null)
		{
			if (world.IsRunningDedicatedServer())
			{
				(entity.GetEntityActor<IEntityActor>() as IProxyShield)?.SetProxyShieldActive(info);
			}
			else if (world.IsRunningClient())
			{
				(entity.GetEntityActor<IEntityActor>() as IProxyShield)?.SetProxyShieldActive(info);
			}
		}
	}
}
