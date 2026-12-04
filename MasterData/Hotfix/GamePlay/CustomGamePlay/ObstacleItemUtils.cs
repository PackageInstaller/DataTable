#define LOG_PUBLISH
using CSnap.Core;

namespace CustomGamePlay;

public static class ObstacleItemUtils
{
	public static void SpawnObstacleItem(World world, ObstacleItemParams Params)
	{
		if (!world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbObstacleItem.DataMap.TryGetValue(Params.ObstacleItemId, out var _))
		{
			Log.Error($"[ObstacleItemUtils] ObstacleItem创建错误，表中没有ObstacleItem字段ID:{Params.ObstacleItemId}");
			return;
		}
		if (Params.RankFactorThousand == 0)
		{
			Log.Error($"[SpawnObstacleItem][exception] RankFactorThousand is 0, id is {Params.ObstacleItemId}");
		}
		if (world.IsRunningDedicatedServer() || world.IsStandalone)
		{
			SpawnObstacleItem_Server(world, Params);
		}
		else if (world.IsRunningClient())
		{
			SpawnObstacleItem_Client(world, Params);
		}
	}

	private static void SpawnObstacleItem_Server(World world, ObstacleItemParams ObstacleItemFromParams)
	{
		ObstacleItemSpawnParameter obstacleItemSpawnParameter = world.AcquireEntitySpawnParameters<ObstacleItemEntityFactory, ObstacleItemSpawnParameter>(0u);
		obstacleItemSpawnParameter.SpawnPosition = ObstacleItemFromParams.spawnPosition;
		obstacleItemSpawnParameter.SpawnRotation = ObstacleItemFromParams.spawnRotation;
		obstacleItemSpawnParameter.CasterEntityId = ObstacleItemFromParams.CasterId;
		obstacleItemSpawnParameter.OwnerEntityId = ObstacleItemFromParams.OwnerId;
		obstacleItemSpawnParameter.ObstacleItemId = ObstacleItemFromParams.ObstacleItemId;
		obstacleItemSpawnParameter.RankFactorThousand = ObstacleItemFromParams.RankFactorThousand;
		world.CreateEntity<Game>(EEntityUsage.Replicated, obstacleItemSpawnParameter);
	}

	private static void SpawnObstacleItem_Client(World world, ObstacleItemParams ObstacleItemFromParams)
	{
		if (world.GetEntity(ObstacleItemFromParams.OwnerId) != null && world.GetEntity(ObstacleItemFromParams.OwnerId).IsAutonomousEntity(world) && ReliableMsgManager.Alloc(ReliableEventIndex<SendCreateObstacleItemInfoReliable>.Index) is SendCreateObstacleItemInfoReliable sendCreateObstacleItemInfoReliable)
		{
			sendCreateObstacleItemInfoReliable.ObstacleItemId = ObstacleItemFromParams.ObstacleItemId;
			sendCreateObstacleItemInfoReliable.casterId = ObstacleItemFromParams.CasterId;
			sendCreateObstacleItemInfoReliable.ownerId = ObstacleItemFromParams.OwnerId;
			sendCreateObstacleItemInfoReliable.spawnPosition = ObstacleItemFromParams.spawnPosition;
			sendCreateObstacleItemInfoReliable.spawnRotation = ObstacleItemFromParams.spawnRotation;
			sendCreateObstacleItemInfoReliable.RankFactorThousand = ObstacleItemFromParams.RankFactorThousand;
			ReliableEventUtil.ClientSendReliableEvent(world, sendCreateObstacleItemInfoReliable);
		}
	}
}
