using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.Task;

public static class TaskCameraGazeLookAtResolver
{
	public const int LookAtModeNpc = 0;

	public const int LookAtModeWorldPosition = 1;

	public const int NpcTypeWorldmap = 0;

	public const int NpcTypeTaskCreate = 1;

	public static Transform GetNpcLookAtAnchor(AliveEntity alive)
	{
		if (alive == null)
		{
			return null;
		}
		return alive.model?.GetTransform("Head") ?? alive.transform.GetRawTransform();
	}

	public static bool TryResolveAliveEntity(TaskPlayWorldCameraItemTargetNPCData npcData, int taskId, TaskCore taskCore, bool requireValidHandle, out AliveEntity alive)
	{
		alive = null;
		if (npcData == null)
		{
			return false;
		}
		if (npcData.npcType == 0)
		{
			EntityHandle entityHandle = AzurWorld.WorldMapMgr.TryGetEntity(npcData.worldmapId);
			if (entityHandle == null)
			{
				entityHandle = EntityManager.GetAliveEntityToWorldMapId(npcData.worldmapId);
			}
			if (requireValidHandle && (entityHandle == null || !entityHandle.IsValid()))
			{
				return false;
			}
			alive = entityHandle?.entity as AliveEntity;
			return alive != null;
		}
		if (npcData.npcType == 1)
		{
			EntityHandle entityHandle2 = ((taskCore?.GetBaseHandle<TaskObjectControlHandler>())?.GetTaskWorldObject(taskId, npcData.taskCreateNpcId) as TaskNpcObject)?.GetAliveEntity();
			if (requireValidHandle && (entityHandle2 == null || !entityHandle2.IsValid()))
			{
				return false;
			}
			alive = entityHandle2?.entity as AliveEntity;
			return alive != null;
		}
		return false;
	}

	public static bool TryResolveNpcFollowTarget(TaskCameraGazeData data, int taskId, TaskCore taskCore, out Transform followTarget, out Vector3 lookAtWorld)
	{
		followTarget = null;
		lookAtWorld = default;
		if (data == null || data.lookAtTargetNpc == null)
		{
			return false;
		}
		if (!TryResolveAliveEntity(data.lookAtTargetNpc, taskId, taskCore, requireValidHandle: false, out var alive))
		{
			return false;
		}
		followTarget = GetNpcLookAtAnchor(alive);
		if (followTarget == null)
		{
			return false;
		}
		lookAtWorld = followTarget.position + Vector3.up * data.lookAtHeightOffset;
		return true;
	}

	public static bool TryResolveLookAtWorldPosition(TaskCameraGazeData data, int taskId, TaskCore taskCore, out Vector3 worldPosition)
	{
		worldPosition = default;
		if (data == null)
		{
			return false;
		}
		if (data.lookAtMode == 1)
		{
			if (data.lookAtWorldSceneId != AzurWorld.Instance.CurWorldId)
			{
				return false;
			}
			worldPosition = data.lookAtWorldPosition.ToVector3();
			return true;
		}
		if (data.lookAtTargetNpc == null)
		{
			return false;
		}
		if (!TryResolveAliveEntity(data.lookAtTargetNpc, taskId, taskCore, requireValidHandle: true, out var alive))
		{
			return false;
		}
		Transform npcLookAtAnchor = GetNpcLookAtAnchor(alive);
		if (npcLookAtAnchor == null)
		{
			return false;
		}
		worldPosition = npcLookAtAnchor.position + Vector3.up * data.lookAtHeightOffset;
		return true;
	}

	public static bool IsTaskCreateNpcReady(TaskCameraGazeData data, int taskId, TaskCore taskCore)
	{
		TaskPlayWorldCameraItemTargetNPCData taskPlayWorldCameraItemTargetNPCData = data?.lookAtTargetNpc;
		if (taskPlayWorldCameraItemTargetNPCData == null || taskPlayWorldCameraItemTargetNPCData.npcType != 1)
		{
			return true;
		}
		AliveEntity alive;
		return TryResolveAliveEntity(taskPlayWorldCameraItemTargetNPCData, taskId, taskCore, requireValidHandle: true, out alive);
	}
}
