using System.Linq;
using CSnap.Core;
using CSnap.Math;
using Entitas;
using GamePlay;

namespace CustomGamePlay;

public static class LaserUtils
{
	public static Entity? SpawnLaser(World world, float3 startPoint, float3 endPoint, uint casterID, uint ownerID, int laserID, bool bIsClientEntity = false)
	{
		if (!bIsClientEntity)
		{
			if (world.IsRunningDedicatedServer())
			{
				return SpawnServerLaser_Server(world, startPoint, endPoint, casterID, ownerID, laserID);
			}
			if (world.IsRunningClient())
			{
				SpawnServerLaser_Client(world, startPoint, endPoint, casterID, ownerID, laserID);
			}
		}
		else
		{
			if (world.IsRunningClient())
			{
				return SpawnClientLaser_Client(world, startPoint, endPoint, casterID, ownerID, laserID);
			}
			if (world.IsRunningDedicatedServer())
			{
				SpawnClientLaser_Server(world, startPoint, endPoint, casterID, ownerID, laserID);
			}
		}
		return null;
	}

	public static Entity OnNotifySpawnClientLaser_Client(World world, float3 startPoint, float3 endPoint, uint casterID, uint ownerID, int laserID)
	{
		LaserSpawnParameter laserSpawnParameter = world.AcquireEntitySpawnParameters<LaserEntityFactory, LaserSpawnParameter>(0u);
		laserSpawnParameter.LogicPosition = float3.zero;
		laserSpawnParameter.StartPosition = startPoint;
		laserSpawnParameter.EndPosition = endPoint;
		laserSpawnParameter.CasterID = casterID;
		laserSpawnParameter.OwnerID = ownerID;
		laserSpawnParameter.LaserID = laserID;
		return world.CreateEntity<Game>(EEntityUsage.ClientOnly, laserSpawnParameter);
	}

	private static Entity SpawnServerLaser_Server(World world, float3 startPoint, float3 endPoint, uint casterID, uint ownerID, int laserID)
	{
		LaserSpawnParameter laserSpawnParameter = world.AcquireEntitySpawnParameters<LaserEntityFactory, LaserSpawnParameter>(0u);
		laserSpawnParameter.LogicPosition = float3.zero;
		laserSpawnParameter.StartPosition = startPoint;
		laserSpawnParameter.EndPosition = endPoint;
		laserSpawnParameter.CasterID = casterID;
		laserSpawnParameter.OwnerID = ownerID;
		laserSpawnParameter.LaserID = laserID;
		return world.CreateEntity<Game>(EEntityUsage.Replicated, laserSpawnParameter);
	}

	private static void SpawnServerLaser_Client(World world, float3 startPoint, float3 endPoint, uint casterID, uint ownerID, int laserID)
	{
		if (ReliableMsgManager.Alloc(ReliableEventIndex<SendCreateLaserInfoReliable>.Index) is SendCreateLaserInfoReliable sendCreateLaserInfoReliable)
		{
			sendCreateLaserInfoReliable.startPoint = startPoint;
			sendCreateLaserInfoReliable.endPoint = endPoint;
			sendCreateLaserInfoReliable.casterID = casterID;
			sendCreateLaserInfoReliable.ownerID = ownerID;
			sendCreateLaserInfoReliable.laserID = laserID;
			sendCreateLaserInfoReliable.bIsClientEntity = false;
			ReliableEventUtil.ClientSendReliableEvent(world, sendCreateLaserInfoReliable);
		}
	}

	private static Entity SpawnClientLaser_Client(World world, float3 startPoint, float3 endPoint, uint casterID, uint ownerID, int laserID)
	{
		LaserSpawnParameter laserSpawnParameter = world.AcquireEntitySpawnParameters<LaserEntityFactory, LaserSpawnParameter>(0u);
		laserSpawnParameter.LogicPosition = float3.zero;
		laserSpawnParameter.StartPosition = startPoint;
		laserSpawnParameter.EndPosition = endPoint;
		laserSpawnParameter.CasterID = casterID;
		laserSpawnParameter.OwnerID = ownerID;
		laserSpawnParameter.LaserID = laserID;
		if (world.GetEntity(ownerID).IsAutonomousEntity(world) && ReliableMsgManager.Alloc(ReliableEventIndex<SendCreateLaserInfoReliable>.Index) is SendCreateLaserInfoReliable sendCreateLaserInfoReliable)
		{
			sendCreateLaserInfoReliable.startPoint = startPoint;
			sendCreateLaserInfoReliable.endPoint = endPoint;
			sendCreateLaserInfoReliable.casterID = casterID;
			sendCreateLaserInfoReliable.ownerID = ownerID;
			sendCreateLaserInfoReliable.laserID = laserID;
			sendCreateLaserInfoReliable.bIsClientEntity = true;
			sendCreateLaserInfoReliable.NetOwnerID = world.GetSingletonComponent<ReplicatedSessionComponent>().PlayerId;
			ReliableEventUtil.ClientSendReliableEvent(world, sendCreateLaserInfoReliable);
		}
		return world.CreateEntity<Game>(EEntityUsage.ClientOnly, laserSpawnParameter);
	}

	private static void SpawnClientLaser_Server(World world, float3 startPoint, float3 endPoint, uint casterID, uint ownerID, int laserID)
	{
		Entity entity = world.GetEntity(ownerID);
		CreateLaserNotify item = new CreateLaserNotify
		{
			startPoint = startPoint,
			endPoint = endPoint,
			casterID = casterID,
			ownerID = ownerID,
			laserID = laserID,
			NetOwnerID = world.GetSingletonComponent<AllConnectedPlayerIdComponent>().AllConnectedPlayerId.First()
		};
		if (0 == 0)
		{
			ActorRemoteEvent_CreateLaser oneObject = CommonObjectPool.Instance().GetOneObject<ActorRemoteEvent_CreateLaser>();
			oneObject.CreateLaserNotifies.Add(item);
			entity.GetComponent<ActorEventComponent>()?.AddActorRemoteEvent(world, entity, oneObject);
		}
	}
}
