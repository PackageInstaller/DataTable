using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units.World;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.Azur.WorldHud;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;

namespace Azur.Gameplay.Task;

public class TaskDeleteWorldControl : TaskBaseCommonControl
{
	private static long s_NextTaskDeleteNpcOwnerId = 1L;

	private static readonly Dictionary<ulong, HashSet<long>> s_TaskDeleteNpcOwners = new Dictionary<ulong, HashSet<long>>();

	private TaskObjectMutexHandler m_MutexHandler;

	private long m_TaskDeleteNpcOwnerId;

	private Dictionary<int, uint> m_CustomDeleteNpcHandleId;

	private Action<int> m_OnCustomDeleteNpcCompleted;

	private Dictionary<int, uint> m_CustomHideWorldNpcHandlerId;

	private Action<int, int> m_OnCustomHideWorldNpcCompleted;

	private TaskDeleteWorldController taskData => TryGetControllerData<TaskDeleteWorldController>();

	protected override void OnCreateObject(TaskBaseCommonController controller, int taskId)
	{
		base.OnCreateObject(controller, taskId);
		m_TaskDeleteNpcOwnerId = s_NextTaskDeleteNpcOwnerId++;
		InitCustomDeleteNpcHandleId();
		m_Status = EStatus.Init;
		m_MutexHandler = m_TaskCore.GetBaseHandle<TaskObjectMutexHandler>();
		AddEventListener();
		(taskData?.npcIdList?.Count).GetValueOrDefault();
		CheckIfNpcNeedChange();
	}

	public override void OnReset()
	{
		RestoreEntity();
		base.OnReset();
		m_MutexHandler = null;
		m_TaskDeleteNpcOwnerId = 0L;
	}

	public override bool IsCanDelete()
	{
		return CheckStateIsFinished();
	}

	public override void ResetObject()
	{
		RestoreEntity();
		RemoveEventListener();
		ClearCustomDeleteNpcHandleId();
	}

	private void CheckIfNpcNeedChange(bool forceApply = false)
	{
		bool flag = CheckStateIsAlive();
		bool flag2 = CheckNowTransTask();
		bool flag3 = taskData != null && taskData.isAllTask;
		if (!flag)
		{
			return;
		}
		if (!flag2 && !flag3)
		{
			RestoreEntity();
		}
		else if (taskData != null && taskData.npcIdList != null)
		{
			for (int i = 0; i < taskData.npcIdList.Count; i++)
			{
				TaskValueTuple taskValueTuple = taskData.npcIdList.get_Item(i);
				int argKey = taskValueTuple.argKey2;
				int argKey2 = taskValueTuple.argKey1;
				SetTaskWorldNpcVisible(argKey, argKey2, visible: false, needShowMask: true, forceApply);
			}
		}
	}

	private long GetTaskDeleteNpcOwnerId()
	{
		if (m_TaskDeleteNpcOwnerId == 0L)
		{
			m_TaskDeleteNpcOwnerId = s_NextTaskDeleteNpcOwnerId++;
		}
		return m_TaskDeleteNpcOwnerId;
	}

	private static ulong GetTaskDeleteNpcKey(int mapId, int worldMapId)
	{
		return ((ulong)(uint)mapId << 32) | (uint)worldMapId;
	}

	public static bool IsTaskDeleteNpcHidden(int mapId, int worldMapId)
	{
		ulong taskDeleteNpcKey = GetTaskDeleteNpcKey(mapId, worldMapId);
		if (s_TaskDeleteNpcOwners.TryGetValue(taskDeleteNpcKey, out var value))
		{
			return value.Count > 0;
		}
		return false;
	}

	private static void DispatchMapNodeRefresh(int mapId)
	{
		if (mapId == AzurWorld.Instance.CurWorldId)
		{
			EventAdapter<EMapStoreEvent>.instance.Dispatch(EMapStoreEvent.refreshByTypeNodes);
		}
	}

	private bool AddTaskDeleteNpcOwner(int mapId, int worldMapId)
	{
		ulong taskDeleteNpcKey = GetTaskDeleteNpcKey(mapId, worldMapId);
		if (!s_TaskDeleteNpcOwners.TryGetValue(taskDeleteNpcKey, out var value))
		{
			value = new HashSet<long>();
			s_TaskDeleteNpcOwners.set_Item(taskDeleteNpcKey, value);
		}
		bool flag = value.Count > 0;
		bool flag2 = value.Add(GetTaskDeleteNpcOwnerId());
		return !flag & flag2;
	}

	private bool RemoveTaskDeleteNpcOwner(int mapId, int worldMapId)
	{
		ulong taskDeleteNpcKey = GetTaskDeleteNpcKey(mapId, worldMapId);
		if (!s_TaskDeleteNpcOwners.TryGetValue(taskDeleteNpcKey, out var value))
		{
			return true;
		}
		value.Remove(GetTaskDeleteNpcOwnerId());
		if (value.Count > 0)
		{
			return false;
		}
		s_TaskDeleteNpcOwners.Remove(taskDeleteNpcKey);
		return true;
	}

	private void SetTaskWorldNpcVisible(int mapId, int worldMapId, bool visible, bool needShowMask = true, bool forceApply = false)
	{
		bool flag;
		if (visible)
		{
			flag = RemoveTaskDeleteNpcOwner(mapId, worldMapId);
			if (!flag)
			{
				return;
			}
			SetTaskDeleteNpcHudVisible(mapId, worldMapId, visible: true);
		}
		else
		{
			bool flag2 = AddTaskDeleteNpcOwner(mapId, worldMapId);
			if (!flag2 && !forceApply)
			{
				return;
			}
			flag = flag2;
			if (CheckWorldMapNpcOccupied(mapId, worldMapId))
			{
				RemoveTaskDeleteNpcOwner(mapId, worldMapId);
				RestoreTaskWorldNpcVisibleForMutex(mapId, worldMapId);
				return;
			}
			SetTaskDeleteNpcHudVisible(mapId, worldMapId, visible: false);
		}
		_ = (mapId != AzurWorld.Instance.CurWorldId) & flag;
		SetWorldMapWorldNpcVisible(mapId, worldMapId, visible, needShowMask, flag);
		if (mapId == AzurWorld.Instance.CurWorldId)
		{
			SetWorldEntityVisible(worldMapId, visible, needShowMask);
		}
		DispatchMapNodeRefresh(mapId);
	}

	private void SetTaskDeleteNpcHudVisible(int mapId, int worldMapId, bool visible)
	{
		if (mapId == AzurWorld.Instance.CurWorldId && AzurWorld.WorldMapMgr.GetWorldMapUnit(worldMapId) is WorldNpc worldNpc)
		{
			worldNpc.GetComponent<AzurUnitHUDComponent>()?.SetVisible(visible, WorldHudDefine.EHudHideReason.TaskDeleteNpc);
		}
	}

	private void RestoreTaskWorldNpcVisibleForMutex(int mapId, int worldMapId)
	{
		SetWorldMapWorldNpcVisible(mapId, worldMapId, visible: true, needShowMask: false);
		if (mapId == AzurWorld.Instance.CurWorldId)
		{
			SetWorldEntityVisible(worldMapId, visible: true, needShowMask: false, ignoreMutex: true);
		}
		DispatchMapNodeRefresh(mapId);
	}

	private bool CheckWorldMapNpcOccupied(int mapId, int worldMapId)
	{
		if (m_MutexHandler == null)
		{
			return false;
		}
		int num = 0;
		WorldUnit worldUnit = null;
		if (mapId == AzurWorld.Instance.CurWorldId)
		{
			worldUnit = AzurWorld.WorldMapMgr.GetWorldMapUnit(worldMapId);
		}
		if (worldUnit != null)
		{
			num = worldUnit.SpawnerId;
		}
		if (num == 0)
		{
			TDWorldmap data = TDWorldmapTable.GetData(worldMapId, mapId);
			if (data != null)
			{
				num = data.spawnerId;
			}
		}
		if (num == 0 || !m_MutexHandler.CheckObjectIsOccupied(num, m_taskId))
		{
			return false;
		}
		int taskEntityMutex = m_MutexHandler.GetTaskEntityMutex(num);
		return m_TaskCore.GetBaseHandle<TaskNPCEventHandler>()?.HasTaskNpcEvent(taskEntityMutex, worldMapId, mapId) ?? true;
	}

	private void SetWorldEntityVisible(int worldMapId, bool visible, bool needShowMask = true, bool ignoreMutex = false)
	{
		WorldUnit worldMapUnit = AzurWorld.WorldMapMgr.GetWorldMapUnit(worldMapId);
		if (worldMapUnit is WorldNpc { IsVATNPC: not false } || worldMapUnit == null || (!ignoreMutex && m_MutexHandler.CheckObjectIsOccupied(worldMapUnit.SpawnerId, m_taskId)))
		{
			return;
		}
		IWorldInstance instance = worldMapUnit.GetInstance<IWorldInstance>();
		if (instance != null && instance is WorldEntity worldEntity)
		{
			if (visible)
			{
				AzurWorld.visbleMgr.SetEntityVisible(show: true, worldEntity.data.entityId, EEntityHideSource.TaskDeleteNpc);
			}
			else
			{
				SetEntityVisibleWithPerformance(worldEntity.BindHandle, needShowMask);
			}
		}
	}

	private void SetWorldMapWorldNpcVisible(int mapId, int worldMapId, bool visible, bool needShowMask = true, bool logMissingWorldNpc = false)
	{
		if (mapId != AzurWorld.Instance.CurWorldId)
		{
			AzurWorld.visbleMgr.SetWorldUnitVisibleByWorldMapId(visible, mapId, worldMapId, EEntityHideSource.TaskDeleteNpc);
			return;
		}
		WorldNpc worldNpc = AzurWorld.WorldMapMgr.GetWorldMapUnit(worldMapId) as WorldNpc;
		if (visible || worldNpc == null)
		{
			_ = !visible & logMissingWorldNpc;
			AzurWorld.visbleMgr.SetWorldUnitVisibleByWorldMapId(visible, mapId, worldMapId, EEntityHideSource.TaskDeleteNpc);
		}
		else
		{
			SetWorldNpcVisibleWithPerformance(mapId, worldNpc, needShowMask);
		}
	}

	private void InitCustomDeleteNpcHandleId()
	{
		m_CustomDeleteNpcHandleId = AzurCollectionPool<Dictionary<int, uint>, KeyValuePair<int, uint>>.Get();
		m_CustomHideWorldNpcHandlerId = AzurCollectionPool<Dictionary<int, uint>, KeyValuePair<int, uint>>.Get();
		m_OnCustomDeleteNpcCompleted = OnCustomDeleteNpcCompleted;
		m_OnCustomHideWorldNpcCompleted = OnCustomHideWorldNpcCompleted;
	}

	private void ClearCustomDeleteNpcHandleId()
	{
		if (m_CustomDeleteNpcHandleId != null)
		{
			AzurCollectionPool<Dictionary<int, uint>, KeyValuePair<int, uint>>.Release(m_CustomDeleteNpcHandleId);
		}
		if (m_CustomHideWorldNpcHandlerId != null)
		{
			AzurCollectionPool<Dictionary<int, uint>, KeyValuePair<int, uint>>.Release(m_CustomHideWorldNpcHandlerId);
		}
		m_CustomHideWorldNpcHandlerId = null;
		m_CustomDeleteNpcHandleId = null;
	}

	private void SetEntityVisibleWithPerformance(EntityHandle entity, bool needShowMask = true)
	{
		int entityId = entity.entity.data.entityId;
		if (AzurWorld.visbleMgr.IsEntityVisible(entityId) && !m_CustomDeleteNpcHandleId.ContainsKey(entityId))
		{
			NpcDeletType npcDeletType = (NpcDeletType)taskData.npcDeleteType;
			if (!GetStartNodeBeforeActionOver())
			{
				npcDeletType = NpcDeletType.DeactivNPC;
			}
			switch (npcDeletType)
			{
			case NpcDeletType.DeactivNPC:
				AzurWorld.visbleMgr.SetEntityVisible(show: false, entityId, EEntityHideSource.TaskDeleteNpc);
				break;
			case NpcDeletType.BlackMaskDeactive:
			{
				uint value3 = WorldHelper.BlackMaskDeactiveEntity(entity, destroy: false, 0.5f, 1f, 0.5f, EEntityHideSource.TaskDeleteNpc, null, m_OnCustomDeleteNpcCompleted, needShowMask);
				m_CustomDeleteNpcHandleId.Add(entityId, value3);
				break;
			}
			case NpcDeletType.Dissolve:
			{
				uint value2 = WorldHelper.DissolveEntity(entity, destroy: false, 2f, isShow: false, EEntityHideSource.TaskDeleteNpc, null, m_OnCustomDeleteNpcCompleted);
				m_CustomDeleteNpcHandleId.Add(entityId, value2);
				break;
			}
			case NpcDeletType.FadeOut:
			{
				uint value = WorldHelper.FadeOutEntity(entity, destroy: false, 2f, EEntityHideSource.TaskDeleteNpc, null, m_OnCustomDeleteNpcCompleted);
				m_CustomDeleteNpcHandleId.Add(entityId, value);
				break;
			}
			}
		}
	}

	private void SetWorldNpcVisibleWithPerformance(int mapId, WorldNpc npcUnit, bool needShowMask = true)
	{
		if (npcUnit != null && !m_CustomHideWorldNpcHandlerId.ContainsKey(npcUnit.WorldMapId))
		{
			NpcDeletType npcDeletType = (NpcDeletType)taskData.npcDeleteType;
			if (!GetStartNodeBeforeActionOver())
			{
				npcDeletType = NpcDeletType.DeactivNPC;
			}
			if (!npcUnit.ViewActive)
			{
				npcDeletType = NpcDeletType.DeactivNPC;
			}
			int worldMapId = npcUnit.WorldMapId;
			switch (npcDeletType)
			{
			case NpcDeletType.DeactivNPC:
				AzurWorld.visbleMgr.SetWorldUnitVisibleByWorldMapId(isVisible: false, mapId, worldMapId, EEntityHideSource.TaskDeleteNpc);
				break;
			case NpcDeletType.BlackMaskDeactive:
			{
				uint value3 = WorldHelper.BlackMaskDeactivateWorldNpc(mapId, worldMapId, 0.5f, 1f, 0.5f, EEntityHideSource.TaskDeleteNpc, null, m_OnCustomHideWorldNpcCompleted);
				m_CustomHideWorldNpcHandlerId.Add(worldMapId, value3);
				break;
			}
			case NpcDeletType.Dissolve:
			{
				uint value2 = WorldHelper.DissolveWorldNpc(mapId, worldMapId, 2f, isShow: false, EEntityHideSource.TaskDeleteNpc, null, m_OnCustomHideWorldNpcCompleted);
				m_CustomHideWorldNpcHandlerId.Add(worldMapId, value2);
				break;
			}
			case NpcDeletType.FadeOut:
			{
				uint value = WorldHelper.FadeOutWorldNpc(mapId, worldMapId, isShow: false, 2f, EEntityHideSource.TaskDeleteNpc, null, m_OnCustomHideWorldNpcCompleted);
				m_CustomHideWorldNpcHandlerId.Add(worldMapId, value);
				break;
			}
			}
		}
	}

	private void OnCustomDeleteNpcCompleted(int entityId)
	{
		m_CustomDeleteNpcHandleId?.Remove(entityId);
	}

	private void OnCustomHideWorldNpcCompleted(int mapId, int worldMapId)
	{
		m_CustomHideWorldNpcHandlerId?.Remove(worldMapId);
	}

	private void RestoreEntity()
	{
		if (taskData.npcIdList != null)
		{
			for (int i = 0; i < taskData.npcIdList.Count; i++)
			{
				TaskValueTuple taskValueTuple = taskData.npcIdList.get_Item(i);
				int argKey = taskValueTuple.argKey2;
				int argKey2 = taskValueTuple.argKey1;
				SetTaskWorldNpcVisible(argKey, argKey2, visible: true);
			}
		}
	}

	private bool CheckMeetCondition(int npcId)
	{
		if (taskData == null)
		{
			return false;
		}
		if (taskData.npcIdList == null || taskData.npcIdList.Count == 0)
		{
			return false;
		}
		for (int i = 0; i < taskData.npcIdList.Count; i++)
		{
			if (AzurWorld.Instance.CurWorldId == taskData.npcIdList.get_Item(i).argKey2 && npcId == taskData.npcIdList.get_Item(i).argKey1)
			{
				return true;
			}
		}
		return false;
	}

	private void AddEventListener()
	{
		EventAdapter<EWorldObjectEvent>.instance.Listen(EWorldObjectEvent.WorldUnitActiveStateChange, WorldUnitActiveStateChange);
		EventAdapter<EWorldObjectEvent>.instance.Listen(EWorldObjectEvent.WorldUnitGameObjectChange, WorldUnitGameObjectChange);
		EventAdapter<EWorldObjectEvent>.instance.Listen(EWorldObjectEvent.WorldNpcUnitCreate, OnWorldNpcUnitCreate);
		AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.LateUpdateTaskServerData, TriggerTask);
		AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.CallRefreshTaskMutex, OnRefreshTaskMutex);
	}

	private void RemoveEventListener()
	{
		EventAdapter<EWorldObjectEvent>.instance.Cancel(EWorldObjectEvent.WorldUnitActiveStateChange, WorldUnitActiveStateChange);
		EventAdapter<EWorldObjectEvent>.instance.Cancel(EWorldObjectEvent.WorldUnitGameObjectChange, WorldUnitGameObjectChange);
		EventAdapter<EWorldObjectEvent>.instance.Cancel(EWorldObjectEvent.WorldNpcUnitCreate, OnWorldNpcUnitCreate);
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.LateUpdateTaskServerData, TriggerTask);
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.CallRefreshTaskMutex, OnRefreshTaskMutex);
	}

	private void TriggerTask(ETaskEvent id, VarList args)
	{
		CheckIfNpcNeedChange(forceApply: true);
	}

	private void OnRefreshTaskMutex(ETaskEvent id, VarList args)
	{
		CheckIfNpcNeedChange(forceApply: true);
	}

	private void WorldUnitActiveStateChange(EWorldObjectEvent id, VarList args)
	{
		int num = args.GetInt(1);
		if (args.GetBool(2) && CheckStateIsAlive() && (CheckNowTransTask() || taskData.isAllTask) && CheckMeetCondition(num))
		{
			SetTaskWorldNpcVisible(AzurWorld.Instance.CurWorldId, num, visible: false, needShowMask: false, forceApply: true);
		}
	}

	private void WorldUnitGameObjectChange(EWorldObjectEvent id, VarList args)
	{
		if (CheckStateIsAlive() && (CheckNowTransTask() || taskData.isAllTask))
		{
			int num = args.GetInt(1);
			if (CheckMeetCondition(num))
			{
				SetTaskWorldNpcVisible(AzurWorld.Instance.CurWorldId, num, visible: false, needShowMask: true, forceApply: true);
			}
		}
	}

	private void OnWorldNpcUnitCreate(EWorldObjectEvent id, VarList args)
	{
		if (CheckStateIsAlive() && (CheckNowTransTask() || taskData.isAllTask))
		{
			int num = args.GetInt(1);
			if (CheckMeetCondition(num) && AzurWorld.WorldMapMgr.GetWorldMapUnit(num) is WorldNpc { IsVATNPC: not false })
			{
				SetTaskWorldNpcVisible(AzurWorld.Instance.CurWorldId, num, visible: false, needShowMask: true, forceApply: true);
			}
		}
	}
}
