using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;
using GamePlay;
using cfg.common;

namespace CustomGamePlay;

public static class DropItemUtils
{
	private static List<uint> allDropEntityId = new List<uint>();

	public static void DropSpecialBD(World world, Entity targetPlayerEntity, int bdId)
	{
		int dropItemId = 1000001;
		Entity playerControlRole = GamePlayStaticUtils.GetPlayerControlRole(world, targetPlayerEntity.ID);
		if (playerControlRole != null)
		{
			float3 logicPosition = playerControlRole.GetComponent<TransformPositionComponent, Game>().LogicPosition;
			float3 logicRotation = playerControlRole.GetComponent<TransformRotationComponent, Game>().LogicRotation;
			(float3, EDropItemWayEnum) tuple = CheckDropPosition(world, logicPosition);
			SpawnDropItemByParam(world, logicPosition, tuple.Item1, quaternion.Euler(logicRotation), dropItemId, targetPlayerEntity.ID, tuple.Item2, targetPlayerEntity.ID, (int)targetPlayerEntity.ID, bdId);
		}
	}

	public static uint SpawnDropItemByParam(World world, float3 startPosition, float3 finalPosition, quaternion spawnRotation, int dropItemId, uint casterId, EDropItemWayEnum dropItemWay = EDropItemWayEnum.None, uint ownerID = 0u, int visibleID = -1, int actualId = 0)
	{
		if (world.IsRunningDedicatedServer())
		{
			return SpawnDropItem_Server(world, startPosition, finalPosition, spawnRotation, dropItemId, casterId, dropItemWay, ownerID, visibleID, actualId);
		}
		if (world.IsRunningClient())
		{
			SpawnDropItem_Client(world, startPosition, finalPosition, spawnRotation, dropItemId, casterId, dropItemWay, ownerID);
			return 0u;
		}
		return 0u;
	}

	public static void SpawnDropItem(World world, float3 startPosition, float3 finalPosition, quaternion spawnRotation, int dropItemId, uint casterId, EDropItemWayEnum dropItemWay = EDropItemWayEnum.None, uint ownerID = 0u)
	{
		if (world.IsRunningDedicatedServer())
		{
			SpawnDropItem_Server(world, startPosition, finalPosition, spawnRotation, dropItemId, casterId, dropItemWay, ownerID);
		}
		else if (world.IsRunningClient())
		{
			SpawnDropItem_Client(world, startPosition, finalPosition, spawnRotation, dropItemId, casterId, dropItemWay, ownerID);
		}
	}

	private static uint SpawnDropItem_Server(World world, float3 startPosition, float3 finalPosition, quaternion spawnRotation, int dropItemId, uint casterId, EDropItemWayEnum dropItemWay, uint ownerId = 0u, int visibleEntityId = -1, int actualId = 0)
	{
		uint num = 0u;
		if (world.IsRunningDedicatedServer())
		{
			DropItemSpawnParameter dropItemSpawnParameter = world.AcquireEntitySpawnParameters<DropItemEntityFactory, DropItemSpawnParameter>(0u);
			dropItemSpawnParameter.SpawnRotation = spawnRotation;
			dropItemSpawnParameter.StartPosition = startPosition;
			dropItemSpawnParameter.SpawnPosition = finalPosition;
			dropItemSpawnParameter.DropItemId = dropItemId;
			dropItemSpawnParameter.CasterEntityId = casterId;
			dropItemSpawnParameter.OwnerEntityId = ownerId;
			dropItemSpawnParameter.dropItemWay = dropItemWay;
			dropItemSpawnParameter.VisibleEntityId = visibleEntityId;
			dropItemSpawnParameter.ActualId = actualId;
			num = world.CreateEntity<Game>(EEntityUsage.Replicated, dropItemSpawnParameter).ID;
			if (!allDropEntityId.Contains(num))
			{
				allDropEntityId.Add(num);
			}
		}
		return num;
	}

	private static void SpawnDropItem_Client(World world, float3 startPosition, float3 finalPosition, quaternion spawnRotation, int dropItemId, uint casterId, EDropItemWayEnum dropItemWay, uint ownerId)
	{
		if (ReliableMsgManager.Alloc(ReliableEventIndex<SendCreateDropItemInfoReliable>.Index) is SendCreateDropItemInfoReliable sendCreateDropItemInfoReliable)
		{
			sendCreateDropItemInfoReliable.SpawnPosition = finalPosition;
			sendCreateDropItemInfoReliable.SpawnRotation = spawnRotation;
			sendCreateDropItemInfoReliable.DropItemId = dropItemId;
			sendCreateDropItemInfoReliable.CasterId = casterId;
			sendCreateDropItemInfoReliable.OwnerId = ownerId;
			sendCreateDropItemInfoReliable.DropItemWay = dropItemWay;
			ReliableEventUtil.ClientSendReliableEvent(world, sendCreateDropItemInfoReliable);
		}
	}

	public static void UnmarkDropEntityId(uint entityId)
	{
		allDropEntityId.Remove(entityId);
	}

	public static void DeSpawnDropItemByParam(World world, EDropItemTypeEnum dropType, int visibleID = -1, List<uint>? ignoreEntityIdList = null)
	{
		List<uint> list = new List<uint>();
		TbDropItemConfig tbDropItemConfig = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbDropItemConfig;
		foreach (uint item in allDropEntityId)
		{
			Entity entity = world.GetEntity(item);
			if (entity != null)
			{
				if (ignoreEntityIdList == null || !ignoreEntityIdList.Contains(entity.ID))
				{
					DropItemNetDataComponent component = entity.GetComponent<DropItemNetDataComponent, Game>();
					DropItemConfig dropItemConfig = tbDropItemConfig.Get(component.DropItemId);
					if (dropItemConfig != null && dropItemConfig.DropType == dropType && (visibleID == -1 || component.VisibleEntityId == visibleID))
					{
						entity.GetComponent<DropItemDataComponent, Game>().bIsNeedRemove = true;
					}
				}
			}
			else
			{
				list.Add(item);
			}
		}
		foreach (uint item2 in list)
		{
			UnmarkDropEntityId(item2);
		}
	}

	public static (float3, EDropItemWayEnum) CheckDropPosition(World world, float3 spawnPosition)
	{
		IPhysicsService service = world.GetService<IPhysicsService>(EServiceType.PhysicsService);
		EDropItemWayEnum item = EDropItemWayEnum.None;
		int environmentCheckAllFlag = PhysicsLayerDefine.GetEnvironmentCheckAllFlag();
		float3 float5 = spawnPosition;
		List<ImpactInfo> impactList = null;
		ImpactInfo impactInfo = new ImpactInfo();
		if (service.SingleLineCheck(world, spawnPosition, float3.down, 10000f, environmentCheckAllFlag, ref impactInfo))
		{
			float3 hitObjPosition = impactInfo.HitObjPosition;
			if (service.MultiLineCheck(world, float5, float3.down, 10000f, environmentCheckAllFlag, ref impactList))
			{
				foreach (ImpactInfo item2 in impactList)
				{
					bool3 bool5 = item2.HitObjPosition == hitObjPosition;
					if (bool5.x == bool5.y == bool5.z)
					{
						float5 = item2.HitLocation;
						break;
					}
				}
			}
			else if (service.MultiLineCheck(world, float5, float3.up, 1f, environmentCheckAllFlag, ref impactList))
			{
				foreach (ImpactInfo item3 in impactList)
				{
					bool3 bool6 = item3.HitObjPosition == hitObjPosition;
					if (bool6.x == bool6.y == bool6.z)
					{
						float5 = item3.HitLocation;
						break;
					}
				}
			}
			else
			{
				float5 = spawnPosition;
			}
		}
		else
		{
			item = EDropItemWayEnum.PickUpImmediately;
		}
		return (float5, item);
	}

	public static void PickWithoutEntity(World world, EDropItemTypeEnum dropItemTypeEnum, Entity casterEntity, Entity targetEntity, List<int> paramA, List<int> paramB, List<int> paramC, List<int>? pickUpParam, List<int>? extraPickUpParam)
	{
		DropItemFuncLibrary.PickUpFunc[dropItemTypeEnum](world, casterEntity, targetEntity, paramA, paramB, paramC, pickUpParam);
		if (extraPickUpParam != null)
		{
			DropItemFuncLibrary.ExecuteExtraPickUpParam(world, targetEntity, extraPickUpParam);
		}
	}
}
