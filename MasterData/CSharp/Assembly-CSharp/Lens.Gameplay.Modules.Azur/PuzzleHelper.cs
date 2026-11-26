using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Units.World;
using Azur.Gameplay.World.Service.Map;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public static class PuzzleHelper
{
	public static void SyncPuzzleState(ICommonStateBinder stateBox, int entityId = 0, OnNetMsgCallback callBack = null)
	{
		int objId = 0;
		if (stateBox is IDynamicContent dynamicContent)
		{
			objId = dynamicContent.ContainerObjId;
		}
		else if (stateBox is WorldObject worldObject)
		{
			objId = worldObject.WorldId;
		}
		else if (stateBox is WorldUnitStateComponent worldUnitStateComponent)
		{
			objId = worldUnitStateComponent.TargetUnit.WorldMapId;
		}
		Vector3 targetPos = Vector3.zero;
		int spawnerId = 0;
		if (entityId == 0)
		{
			WorldUnit worldMapUnit = AzurWorld.WorldMapMgr.GetWorldMapUnit(objId);
			targetPos = worldMapUnit.BornPos;
			spawnerId = worldMapUnit.SpawnerId;
		}
		else
		{
			EntityHandle entity = EntityManager.GetEntity(entityId);
			if (entity != null && entity.entity != null)
			{
				targetPos = entity.entity.data.transform.position;
				if (entity.entity.data is WorldEntityData worldEntityData)
				{
					spawnerId = worldEntityData.spawnerId;
				}
			}
		}
		targetPos.y += WorldHelper.GetRewradHeight(spawnerId);
		global::Azur.Gameplay.World.Service.Map.CommonState.SyncStateData(objId, global::Azur.Gameplay.World.Service.Map.CommonState.ParseFormBinder(stateBox), targetPos, callBack);
	}

	public static void SyncBreakItemState(WorldObject stateBox, int curHp, int entityId = 0, WorldObjInteractType interactType = WorldObjInteractType.InteractNormal)
	{
		int worldId = stateBox.WorldId;
		Vector3 targetPos = Vector3.zero;
		int spawnerId = 0;
		if (entityId == 0)
		{
			WorldUnit worldMapUnit = AzurWorld.WorldMapMgr.GetWorldMapUnit(worldId);
			targetPos = worldMapUnit.BornPos;
			spawnerId = worldMapUnit.SpawnerId;
		}
		else
		{
			EntityHandle entity = EntityManager.GetEntity(entityId);
			if (entity != null && entity.entity != null)
			{
				targetPos = entity.entity.data.transform.position;
				if (entity.entity.data is WorldEntityData worldEntityData)
				{
					spawnerId = worldEntityData.spawnerId;
				}
			}
		}
		targetPos.y += WorldHelper.GetRewradHeight(spawnerId);
		global::Azur.Gameplay.World.Service.Map.CommonState.StateData stateData = global::Azur.Gameplay.World.Service.Map.CommonState.ParseFormBinder(stateBox);
		stateData.curHp = (uint)curHp;
		stateData.interactType = interactType;
		global::Azur.Gameplay.World.Service.Map.CommonState.SyncStateData(worldId, stateData, targetPos);
	}
}
