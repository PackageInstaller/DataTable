using System;
using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Flows;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units;
using Azur.Gameplay.Units.World;
using Azur.Gameplay.World;
using Lens.Framework.Extension;
using Lens.Gameplay;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.Config.Base;
using Lens.Gameplay.UI;
using UnityEngine;

namespace Azur.Gameplay.Task;

public class TaskClearWorldControl : TaskBaseCommonControl
{
	private enum ESelectType
	{
		Position,
		WorldmapNpcId,
		TaskCreateNpcId
	}

	private Vector3 m_centerPos = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);

	private List<int> m_clearEntityIds = new List<int>();

	private List<ulong> m_clearVATInstanceIds = new List<ulong>();

	private List<PlayableUnitCreateInfo> m_ClearedPlayables = new List<PlayableUnitCreateInfo>();

	private List<PlayableUnit> m_TempUnits = new List<PlayableUnit>();

	private List<ulong> m_ClearedEnemyGroup = new List<ulong>();

	private List<ulong> m_ReserveEnemyGroup = new List<ulong>();

	private bool m_IsClear;

	private bool m_IsValid = true;

	private bool m_IsPlayerInClearRange;

	private List<Vector3> checkRangeCenters = new List<Vector3>
	{
		new Vector3(float.MaxValue, float.MaxValue, float.MaxValue)
	};

	private float m_PositionCheckInterval = 0.4f;

	private int m_MaxCountPerFrame = 5;

	private float m_PositionCheckTimer;

	private List<EntityHandle> m_PendingCheckEntities = new List<EntityHandle>();

	private int m_PendingCheckIndex;

	private TaskClearWorldController taskData => TryGetControllerData<TaskClearWorldController>();

	private TaskClearWorldNpcHandler m_Handle => m_TaskCore.GetBaseHandle<TaskClearWorldNpcHandler>();

	private TaskObjectMutexHandler m_MutexHandle => m_TaskCore.GetBaseHandle<TaskObjectMutexHandler>();

	protected override void OnCreateObject(TaskBaseCommonController controller, int taskId)
	{
		base.OnCreateObject(controller, taskId);
		m_IsValid = true;
		ClearEntityIds();
		AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.LateUpdateTaskServerData, OnLateUpdateTaskServerData);
		if (CheckStateIsFinished())
		{
			TryRestoreEntity();
			m_IsValid = false;
		}
		else if (CheckStateIsAlive())
		{
			if (AzurWorld.Instance.CurWorldId == taskData.worldMapId)
			{
				TryFindPos();
			}
			if (m_IsValid && (CheckNowTransTask() || taskData.isAllTask))
			{
				TryClearEntity();
			}
		}
	}

	private void TryClearEntity()
	{
		if (m_IsClear || taskData == null)
		{
			return;
		}
		if (AzurWorld.Instance.CurWorldId != taskData.worldMapId)
		{
			GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.CutWorldComplete, OnCutWorldComplete);
			GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.CutWorldComplete, OnCutWorldComplete);
			return;
		}
		m_IsClear = true;
		List<TaskClearShape> list = new List<TaskClearShape>();
		if (taskData.clearParameters == null)
		{
			TaskClearShape item = default;
			item.taskId = m_taskId;
			item.nodeId = taskData.nodeId;
			item.rangeType = taskData.rangeType;
			item.radius = taskData.radius;
			item.rangeSize = taskData.rangeSize;
			item.center = m_centerPos;
			list.Add(item);
		}
		else
		{
			TaskClearShape item2 = default;
			for (int i = 0; i < taskData.clearParameters.Size(); i++)
			{
				ClearWorldParameterData clearWorldParameterData = taskData.clearParameters.get_Item(i);
				item2.taskId = m_taskId;
				item2.nodeId = taskData.nodeId;
				item2.rangeType = clearWorldParameterData.rangeType;
				item2.radius = clearWorldParameterData.rangeSize.x;
				item2.rangeSize = clearWorldParameterData.rangeSize;
				item2.center = checkRangeCenters.get_Item(i);
				list.Add(item2);
			}
		}
		AzurWorld.TaskMgr.Dispatch(ETaskEvent.TaskClearWorldStart, VarList.Get() < m_taskId < taskData.nodeId < list);
		DoControlStart();
		ClearEntity();
		UpdatePlayerClearRangeState(forceCheck: true);
	}

	private void TryRestoreEntity()
	{
		if (!m_IsClear)
		{
			return;
		}
		if (m_IsPlayerInClearRange)
		{
			m_IsPlayerInClearRange = false;
			NotifyRadarTaskClearRefresh();
		}
		m_IsClear = false;
		DoControlEnd();
		RestoreEntityIds();
		RestorePlayable();
		List<TaskClearShape> list = new List<TaskClearShape>();
		if (taskData.clearParameters == null)
		{
			TaskClearShape item = default;
			item.taskId = m_taskId;
			item.nodeId = taskData.nodeId;
			item.rangeType = taskData.rangeType;
			item.radius = taskData.radius;
			item.rangeSize = taskData.rangeSize;
			item.center = m_centerPos;
			list.Add(item);
		}
		else
		{
			TaskClearShape item2 = default;
			for (int i = 0; i < taskData.clearParameters.Size(); i++)
			{
				ClearWorldParameterData clearWorldParameterData = taskData.clearParameters.get_Item(i);
				item2.taskId = m_taskId;
				item2.nodeId = taskData.nodeId;
				item2.rangeType = clearWorldParameterData.rangeType;
				item2.radius = clearWorldParameterData.rangeSize.x;
				item2.rangeSize = clearWorldParameterData.rangeSize;
				item2.center = checkRangeCenters.get_Item(i);
				list.Add(item2);
			}
		}
		AzurWorld.TaskMgr.Dispatch(ETaskEvent.TaskClearWorldFinish, VarList.Get() < m_taskId < taskData.nodeId < list);
	}

	public bool ShouldHideRadarMapNode(Vector3 nodePos, EWorldObjectType objectType, int playableId)
	{
		if (!TryGetRadarClearRule(out var _, out var _, out var clearObjectTypes))
		{
			return false;
		}
		if (!CheckPosInRange(nodePos))
		{
			return false;
		}
		if (clearObjectTypes.Contains((int)objectType))
		{
			return true;
		}
		if (playableId > 0)
		{
			return clearObjectTypes.Contains(101);
		}
		return false;
	}

	public bool TryGetRadarClearRule(out Vector3 center, out float radius, out int[] clearObjectTypes)
	{
		center = default;
		radius = 0f;
		clearObjectTypes = null;
		TaskClearWorldController taskClearWorldController = taskData;
		if (taskClearWorldController == null || !m_IsValid || (!m_IsClear && !CheckStateIsAlive()))
		{
			return false;
		}
		if (AzurWorld.Instance.CurWorldId != taskClearWorldController.worldMapId)
		{
			return false;
		}
		if (!EnsureClearCenterPos())
		{
			return false;
		}
		Vector3? mainPlayerPos = GetMainPlayerPos();
		if (!mainPlayerPos.HasValue || !CheckPosInRange(mainPlayerPos.Value))
		{
			return false;
		}
		if (taskClearWorldController.clearObjectTypes == null || taskClearWorldController.clearObjectTypes.Length == 0)
		{
			return false;
		}
		center = m_centerPos;
		radius = taskClearWorldController.radius;
		clearObjectTypes = taskClearWorldController.clearObjectTypes;
		return true;
	}

	private bool EnsureClearCenterPos()
	{
		if (taskData == null || AzurWorld.Instance.CurWorldId != taskData.worldMapId)
		{
			return false;
		}
		if (taskData.clearParameters == null && m_centerPos.x != float.MaxValue && m_centerPos.y != float.MaxValue && m_centerPos.z != float.MaxValue)
		{
			return true;
		}
		if (taskData.clearParameters != null)
		{
			foreach (Vector3 checkRangeCenter in checkRangeCenters)
			{
				if (checkRangeCenter.x != float.MaxValue && checkRangeCenter.y != float.MaxValue && checkRangeCenter.z != float.MaxValue)
				{
					return true;
				}
			}
		}
		TryFindPos();
		if (taskData.clearParameters == null)
		{
			if (m_centerPos.x != float.MaxValue && m_centerPos.y != float.MaxValue)
			{
				return m_centerPos.z != float.MaxValue;
			}
			return false;
		}
		foreach (Vector3 checkRangeCenter2 in checkRangeCenters)
		{
			if (checkRangeCenter2.x != float.MaxValue && checkRangeCenter2.y != float.MaxValue && checkRangeCenter2.z != float.MaxValue)
			{
				return true;
			}
		}
		return false;
	}

	private static void NotifyRadarTaskClearRefresh()
	{
		EventAdapter<EMapStoreEvent>.instance.Dispatch(EMapStoreEvent.refreshByTypeNodes);
	}

	private Vector3? GetMainPlayerPos()
	{
		MyPlayerData myPlayerData = AzurWorld.playerMgr.myPlayerData;
		if (myPlayerData == null || myPlayerData.mainControlEntityId <= 0)
		{
			return null;
		}
		Entity entity = EntityManager.GetAliveEntity(myPlayerData.mainControlEntityId)?.entity;
		if (entity?.data == null)
		{
			return null;
		}
		return entity.data.GetPosition();
	}

	private void UpdatePlayerClearRangeState(bool forceCheck)
	{
		if (!EnsureClearCenterPos())
		{
			return;
		}
		Vector3? mainPlayerPos = GetMainPlayerPos();
		if (mainPlayerPos.HasValue)
		{
			bool flag = CheckPosInRange(mainPlayerPos.Value);
			if (forceCheck || flag != m_IsPlayerInClearRange)
			{
				m_IsPlayerInClearRange = flag;
				NotifyRadarTaskClearRefresh();
			}
		}
	}

	public override void OnReset()
	{
		ResetObject();
		base.OnReset();
	}

	public override void ResetObject()
	{
		EventAdapter<EWorldObjectEvent>.instance.Cancel(EWorldObjectEvent.DefaultEntityCreated, OnDefaultEntityCreated);
		EventAdapter<EWorldObjectEvent>.instance.Cancel(EWorldObjectEvent.WorldNpcEntityCreated, OnWorldNpcEntityCreated);
		EventAdapter<EWorldObjectEvent>.instance.Cancel(EWorldObjectEvent.OnGroupMonsterCreated, OnGroupMonsterCreated);
		EventAdapter<EWorldObjectEvent>.instance.Cancel(EWorldObjectEvent.WorldPlayableCreate, OnWorldPlayableCreated);
		EventAdapter<EWorldObjectEvent>.instance.Cancel(EWorldObjectEvent.WorldUnitGameObjectChange, OnWorldUnitGameObjectChange);
		EventAdapter<EWorldObjectEvent>.instance.Cancel(EWorldObjectEvent.WorldBreakableReady, OnBreakableReady);
		GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.CutWorldStart, OnCutWorldStart);
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.LateUpdateTaskServerData, OnLateUpdateTaskServerData);
		GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.CutWorldComplete, OnCutWorldComplete);
		TryRestoreEntity();
		m_PendingCheckEntities.Clear();
		m_PendingCheckIndex = 0;
		m_PositionCheckTimer = 0f;
		m_IsPlayerInClearRange = false;
	}

	public override bool IsCanDelete()
	{
		return !m_IsValid;
	}

	private void TryFindPos()
	{
		if (m_IsClear)
		{
			return;
		}
		TaskClearWorldController taskClearWorldController = taskData;
		if (taskClearWorldController == null)
		{
			m_IsValid = false;
		}
		else if (taskClearWorldController.clearParameters != null)
		{
			checkRangeCenters.Clear();
			checkRangeCenters.Resize(taskClearWorldController.clearParameters.Size());
			for (int i = 0; i < taskClearWorldController.clearParameters.Size(); i++)
			{
				ClearWorldParameterData clearWorldParameterData = taskClearWorldController.clearParameters.get_Item(i);
				if (clearWorldParameterData.selectType == 0)
				{
					checkRangeCenters.set_Item(i, (Vector3)clearWorldParameterData.selectPosition);
				}
				else if (clearWorldParameterData.selectType == 1)
				{
					TDWorldmap data = TDWorldmapTable.GetData(checked((int)clearWorldParameterData.selectNpcId), taskClearWorldController.worldMapId);
					if (data != null)
					{
						checkRangeCenters.set_Item(i, data.position.ToVec3());
						continue;
					}
					checkRangeCenters.set_Item(i, Vector3.positiveInfinity);
					m_IsValid = false;
				}
				else if (clearWorldParameterData.selectType == 2)
				{
					if (AzurWorld.TaskMgr.GetTaskCreateNpc(m_taskId, clearWorldParameterData.selectNpcId) is TaskNpcObject taskNpcObject)
					{
						checkRangeCenters.set_Item(i, taskNpcObject.npcPos);
						continue;
					}
					checkRangeCenters.set_Item(i, Vector3.positiveInfinity);
					m_IsValid = false;
				}
				else
				{
					checkRangeCenters.set_Item(i, Vector3.positiveInfinity);
					m_IsValid = false;
				}
			}
		}
		else if (taskClearWorldController.selectType == 0)
		{
			m_centerPos = taskClearWorldController.selectPosition;
		}
		else if (taskClearWorldController.selectType == 1)
		{
			TDWorldmap data2 = TDWorldmapTable.GetData(checked((int)taskClearWorldController.selectNpcId), taskClearWorldController.worldMapId);
			if (data2 != null)
			{
				m_centerPos = data2.position.ToVec3();
			}
			else
			{
				m_IsValid = false;
			}
		}
		else if (taskClearWorldController.selectType == 2)
		{
			if (AzurWorld.TaskMgr.GetTaskCreateNpc(m_taskId, taskClearWorldController.selectNpcId) is TaskNpcObject taskNpcObject2)
			{
				m_centerPos = taskNpcObject2.npcPos;
			}
			else
			{
				m_IsValid = false;
			}
		}
		else
		{
			m_IsValid = false;
		}
	}

	private void DoControlStart()
	{
		TaskClearWorldController taskClearWorldController = taskData;
		if (taskClearWorldController != null)
		{
			if (taskClearWorldController.clearObjectTypes == null || taskClearWorldController.clearObjectTypes.Length == 0)
			{
				m_IsValid = false;
				return;
			}
			EventAdapter<EWorldObjectEvent>.instance.Listen(EWorldObjectEvent.DefaultEntityCreated, OnDefaultEntityCreated);
			EventAdapter<EWorldObjectEvent>.instance.Listen(EWorldObjectEvent.WorldNpcEntityCreated, OnWorldNpcEntityCreated);
			EventAdapter<EWorldObjectEvent>.instance.Listen(EWorldObjectEvent.OnGroupMonsterCreated, OnGroupMonsterCreated);
			EventAdapter<EWorldObjectEvent>.instance.Listen(EWorldObjectEvent.WorldPlayableCreate, OnWorldPlayableCreated);
			EventAdapter<EWorldObjectEvent>.instance.Listen(EWorldObjectEvent.WorldUnitGameObjectChange, OnWorldUnitGameObjectChange);
			EventAdapter<EWorldObjectEvent>.instance.Listen(EWorldObjectEvent.WorldBreakableReady, OnBreakableReady);
			GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.CutWorldStart, OnCutWorldStart);
			GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.CutWorldComplete, OnCutWorldComplete);
			GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.CutWorldComplete, OnCutWorldComplete);
		}
	}

	private void OnCutWorldStart(EGameFlowEvent id, VarList args)
	{
		m_ClearedPlayables.Clear();
		m_PendingCheckEntities.Clear();
	}

	private void OnCutWorldComplete(EGameFlowEvent id, VarList args)
	{
		if (AzurWorld.Instance.CurWorldId == taskData.worldMapId && m_IsValid)
		{
			TryFindPos();
			if (!m_IsClear && m_IsValid && CheckStateIsAlive() && (CheckNowTransTask() || taskData.isAllTask))
			{
				TryClearEntity();
			}
		}
		else
		{
			UnregisterCallbackOnCutWorld();
		}
	}

	private void UnregisterCallbackOnCutWorld()
	{
		EventAdapter<EWorldObjectEvent>.instance.Cancel(EWorldObjectEvent.DefaultEntityCreated, OnDefaultEntityCreated);
		EventAdapter<EWorldObjectEvent>.instance.Cancel(EWorldObjectEvent.WorldNpcEntityCreated, OnWorldNpcEntityCreated);
		EventAdapter<EWorldObjectEvent>.instance.Cancel(EWorldObjectEvent.OnGroupMonsterCreated, OnGroupMonsterCreated);
		EventAdapter<EWorldObjectEvent>.instance.Cancel(EWorldObjectEvent.WorldPlayableCreate, OnWorldPlayableCreated);
		EventAdapter<EWorldObjectEvent>.instance.Cancel(EWorldObjectEvent.WorldUnitGameObjectChange, OnWorldUnitGameObjectChange);
		EventAdapter<EWorldObjectEvent>.instance.Cancel(EWorldObjectEvent.WorldBreakableReady, OnBreakableReady);
		GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.CutWorldStart, OnCutWorldStart);
		TryRestoreEntity();
	}

	private void ClearEntity()
	{
		ClearEntityIds();
		m_clearVATInstanceIds.Clear();
		GetInRangeOtherEntities((EntityHandle entityHandle) =>
		{
			if (entityHandle != null && entityHandle.IsValid())
			{
				WorldEntity entity = entityHandle.GetEntity<WorldEntity>();
				if (entity is MonsterEntity monsterEntity)
				{
					SetEnemyGroupVisible(monsterEntity, isHide: true);
				}
				else if (!m_MutexHandle.CheckObjectIsOccupied(entity.worldData.spawnerId, m_taskId))
				{
					m_clearEntityIds.Add(entity.data.entityId);
					m_Handle.SetWorldObjectIsHide(entity.data.entityId, taskData.taskId, taskData.nodeId, isHide: true);
				}
			}
		});
		ClearInRangeVAT();
		ClearInRangePlayable();
	}

	private long GetCenterNpcId()
	{
		TaskClearWorldController taskClearWorldController = taskData;
		if (taskClearWorldController == null)
		{
			return 0L;
		}
		if (taskClearWorldController.selectType == 1 || taskClearWorldController.selectType == 2)
		{
			return taskClearWorldController.selectNpcId;
		}
		return 0L;
	}

	private void GetInRangeOtherEntities(Action<EntityHandle> action)
	{
		foreach (EntityHandle allEntity in EntityManager.GetAllEntities())
		{
			if (allEntity == null || !allEntity.IsValid() || CheckCanShow(allEntity.entity))
			{
				continue;
			}
			if (allEntity.entity is MonsterEntity monsterEntity)
			{
				int i = 0;
				for (int maxEnemyCount = monsterEntity.data.BelongGroup.MaxEnemyCount; i < maxEnemyCount; i++)
				{
					EntityHandle entity = EntityManager.GetEntity(monsterEntity.data.BelongGroup.GetEntityIDByEnemyIndex(i));
					if (entity != null && entity.IsValid())
					{
						action(entity);
					}
				}
			}
			else
			{
				action(allEntity);
			}
		}
	}

	private void ClearInRangeVAT()
	{
		foreach (AzurUnit allUnit in AzurWorld.worldUnitMgr.GetAllUnits())
		{
			if (allUnit is WorldUnit worldUnit && worldUnit.WorldInstance is VATInstance && !CheckCanShowForVAT(worldUnit))
			{
				AzurWorld.visbleMgr.SetWorldUnitVisibleByWorldUnitUId(isVisible: false, worldUnit.id, EEntityHideSource.TaskClearWorld);
				m_clearVATInstanceIds.Add(worldUnit.id);
			}
		}
	}

	private void ClearInRangePlayable()
	{
		if (taskData == null || taskData.clearObjectTypes == null || !taskData.clearObjectTypes.Contains(101))
		{
			return;
		}
		foreach (PlayableUnitCreateInfo clearedPlayable in m_ClearedPlayables)
		{
			_ = clearedPlayable;
		}
		m_ClearedPlayables.Clear();
		foreach (KeyValuePair<int, PlayableUnit> playableUnit in AzurWorld.PlayableUnitMgr.PlayableUnits)
		{
			PlayableUnit value = playableUnit.Value;
			if (CheckPosInRange(value.Pos) && value.createReason != EPlayableCreateReason.Task)
			{
				m_ClearedPlayables.Add(new PlayableUnitCreateInfo(value.id, value.Pos, value.createReason, value.worldmapId, value.isDisableNodeAoiMode, value.alwaysShow));
				m_Handle.SetPlayableIsHide(value, taskData.taskId, taskData.nodeId, isHide: true);
			}
		}
	}

	private void RestorePlayable()
	{
		for (int i = 0; i < m_ClearedPlayables.Count; i++)
		{
			PlayableUnitCreateInfo createInfo = m_ClearedPlayables.get_Item(i);
			int id = createInfo.id;
			PlayableUnit unit = AzurWorld.PlayableUnitMgr.GetUnit(id);
			if (unit != null)
			{
				m_Handle.SetPlayableIsHide(unit, taskData.taskId, taskData.nodeId, isHide: false);
			}
			else if (TDBaseTable<TDPlayableTable, TDPlayable, int>.GetData(id).parentID <= 0)
			{
				PlayableUnit playableUnit = AzurWorld.PlayableUnitMgr.CreateUnit(createInfo);
				m_Handle.SetPlayableIsHide(playableUnit, taskData.taskId, taskData.nodeId, isHide: false);
			}
		}
	}

	private bool CheckCanShow(Entity entity)
	{
		TaskClearWorldController taskClearWorldController = taskData;
		if (taskClearWorldController == null)
		{
			return true;
		}
		if (!(entity is WorldEntity worldEntity))
		{
			return true;
		}
		long centerNpcId = GetCenterNpcId();
		if (centerNpcId != 0L && worldEntity.worldData.worldMapId == centerNpcId)
		{
			return true;
		}
		if (m_TaskCore.GetBaseHandle<TaskObjectControlHandler>().GetIsTaskCreateTargetID(worldEntity.worldData.worldMapId))
		{
			return true;
		}
		if ((worldEntity.worldData.dynamic || worldEntity.worldData.worldMapId == 0 || IsMonsterDynamic(worldEntity.worldData.worldMapId)) && AzurWorld.TaskMgr.IsTaskObjectValid(worldEntity.data.entityId))
		{
			return true;
		}
		int playableID = -1;
		WorldUnit worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(worldEntity.worldData.worldUnitId);
		if (PlayableUnitHelper.GetEntityPlayableUnit(worldEntity.BindHandle, out playableID) || PlayableUnitHelper.GetWorldUnitPlayableUnit(worldUnit, out playableID))
		{
			PlayableUnit unit = AzurWorld.PlayableUnitMgr.GetUnit(playableID);
			if (unit != null && unit.createReason == EPlayableCreateReason.Task)
			{
				return true;
			}
			if (m_ClearedPlayables.Any((PlayableUnitCreateInfo playable) => playable.id == playableID))
			{
				return false;
			}
			return true;
		}
		Vector3 position = worldEntity.transform.position;
		if (!CheckPosInRange(position))
		{
			return true;
		}
		if (taskClearWorldController.clearObjectTypes == null || taskClearWorldController.clearObjectTypes.Length == 0)
		{
			return true;
		}
		EWorldObjectType eWorldObjectType = worldEntity.worldData.worldType;
		if (eWorldObjectType == EWorldObjectType.None && entity is MonsterEntity { data: { BelongGroup: not null } data } monsterEntity)
		{
			TDWorldmap data2 = TDWorldmapTable.GetData(data.BelongUnit.ObjID, data.worldId);
			if (data2 != null)
			{
				TDWorldSpawner data3 = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(data2.spawnerId);
				if (data3 != null)
				{
					eWorldObjectType = (EWorldObjectType)data3.objectType;
				}
			}
			else
			{
				TDWorldSpawner data4 = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(monsterEntity.data.spawnerId);
				if (data4 != null)
				{
					eWorldObjectType = (EWorldObjectType)data4.objectType;
				}
			}
		}
		if (taskClearWorldController.clearObjectTypes == null || !taskClearWorldController.clearObjectTypes.Contains((int)eWorldObjectType))
		{
			return true;
		}
		return false;
	}

	private bool CheckCanShowForVAT(WorldUnit worldUnit)
	{
		TaskClearWorldController taskClearWorldController = taskData;
		if (taskClearWorldController == null)
		{
			return true;
		}
		long centerNpcId = GetCenterNpcId();
		if (centerNpcId != 0L && worldUnit.WorldMapId == centerNpcId)
		{
			return true;
		}
		if (m_TaskCore.GetBaseHandle<TaskObjectControlHandler>().GetIsTaskCreateTargetID(worldUnit.WorldMapId))
		{
			return true;
		}
		if (worldUnit.Dynamic || worldUnit.WorldMapId == 0)
		{
			return true;
		}
		Vector3 currentPos = worldUnit.GetCurrentPos();
		if (!CheckPosInRange(currentPos))
		{
			return true;
		}
		if (taskClearWorldController.clearObjectTypes == null || taskClearWorldController.clearObjectTypes.Length == 0)
		{
			return true;
		}
		EWorldObjectType eWorldObjectType = worldUnit.ObjectType;
		if (eWorldObjectType == EWorldObjectType.None)
		{
			if (worldUnit.BasicType == EWorldBasicType.NPC)
			{
				eWorldObjectType = EWorldObjectType.Npc;
			}
			else if (worldUnit.BasicType == EWorldBasicType.Item)
			{
				eWorldObjectType = EWorldObjectType.Item;
			}
		}
		if (taskClearWorldController.clearObjectTypes == null || !taskClearWorldController.clearObjectTypes.Contains((int)eWorldObjectType))
		{
			return true;
		}
		return false;
	}

	private void DoControlEnd()
	{
		EventAdapter<EWorldObjectEvent>.instance.Cancel(EWorldObjectEvent.DefaultEntityCreated, OnDefaultEntityCreated);
		EventAdapter<EWorldObjectEvent>.instance.Cancel(EWorldObjectEvent.WorldNpcEntityCreated, OnWorldNpcEntityCreated);
		EventAdapter<EWorldObjectEvent>.instance.Cancel(EWorldObjectEvent.OnGroupMonsterCreated, OnGroupMonsterCreated);
		EventAdapter<EWorldObjectEvent>.instance.Cancel(EWorldObjectEvent.WorldPlayableCreate, OnWorldPlayableCreated);
		EventAdapter<EWorldObjectEvent>.instance.Cancel(EWorldObjectEvent.WorldUnitGameObjectChange, OnWorldUnitGameObjectChange);
		EventAdapter<EWorldObjectEvent>.instance.Cancel(EWorldObjectEvent.WorldBreakableReady, OnBreakableReady);
	}

	private void RestoreEntityIds()
	{
		foreach (int clearEntityId in m_clearEntityIds)
		{
			if (EntityManager.GetEntity(clearEntityId)?.entity is WorldEntity worldEntity)
			{
				_ = worldEntity.worldData.worldMapId;
			}
			m_Handle.SetWorldObjectIsHide(clearEntityId, taskData.taskId, taskData.nodeId, isHide: false);
		}
		ClearEntityIds();
		foreach (ulong clearVATInstanceId in m_clearVATInstanceIds)
		{
			AzurWorld.visbleMgr.SetWorldUnitVisibleByWorldUnitUId(isVisible: true, clearVATInstanceId, EEntityHideSource.TaskClearWorld);
		}
		m_clearVATInstanceIds.Clear();
		foreach (ulong item in m_ClearedEnemyGroup)
		{
			SetEnemyGroupVisible(item, isHide: false, save: false);
		}
		m_ClearedEnemyGroup.Clear();
		m_ReserveEnemyGroup.Clear();
	}

	private void SetEnemyGroupVisible(MonsterEntity monsterEntity, bool isHide, bool save = true)
	{
		EnemyGroupUnit belongGroup = monsterEntity.data.BelongGroup;
		if (isHide && m_ReserveEnemyGroup.Contains(monsterEntity.data.BelongGroup.UUID))
		{
			return;
		}
		if (isHide)
		{
			if (!taskData.clearSpacialMonster)
			{
				TDWorldmap data = TDWorldmapTable.GetData(monsterEntity.worldData.worldMapId, taskData.worldMapId);
				if (data != null && data.expandParams.ContainsKey("specialRandomBornPos"))
				{
					m_ReserveEnemyGroup.Add(monsterEntity.data.BelongGroup.UUID);
					SetEnemyGroupVisible(monsterEntity.data.BelongGroup.UUID, isHide: false, save);
					return;
				}
			}
			if (taskData.clearEnemySpecialTypes == null)
			{
				foreach (EnemyUnit enemyUnit in belongGroup.GetEnemyUnitList())
				{
					if (enemyUnit.IsAlive() && enemyUnit.SpecialTypeParam != 0)
					{
						m_ReserveEnemyGroup.Add(monsterEntity.data.BelongGroup.UUID);
						SetEnemyGroupVisible(monsterEntity.data.BelongGroup.UUID, isHide: false, save);
						return;
					}
				}
			}
			else
			{
				foreach (EnemyUnit enemyUnit2 in belongGroup.GetEnemyUnitList())
				{
					if (enemyUnit2.IsAlive() && !taskData.clearEnemySpecialTypes.Contains(enemyUnit2.SpecialTypeParam))
					{
						m_ReserveEnemyGroup.Add(monsterEntity.data.BelongGroup.UUID);
						SetEnemyGroupVisible(monsterEntity.data.BelongGroup.UUID, isHide: false, save);
						return;
					}
				}
			}
		}
		SetEnemyGroupVisible(monsterEntity.data.BelongGroup.UUID, isHide, save);
	}

	private void SetEnemyGroupVisible(ulong uuid, bool isHide, bool save = true)
	{
		if (save)
		{
			if (!isHide)
			{
				if (m_ClearedEnemyGroup.Contains(uuid))
				{
					m_ClearedEnemyGroup.Remove(uuid);
				}
			}
			else if (!m_ClearedEnemyGroup.Contains(uuid))
			{
				m_ClearedEnemyGroup.Add(uuid);
			}
		}
		m_Handle.SetWorldObjectIsHide(uuid, taskData.taskId, taskData.nodeId, isHide);
		EnemyGroupUnit enemyGroupUnit = AzurWorld.EnemyGroupMgr.GetEnemyGroupUnit(uuid);
		if (enemyGroupUnit != null)
		{
			if (isHide)
			{
				enemyGroupUnit.IsForbidEnterBattle = true;
				enemyGroupUnit.CutOutBattle();
			}
			else
			{
				enemyGroupUnit.IsForbidEnterBattle = false;
			}
		}
	}

	private void OnWorldNpcEntityCreated(EWorldObjectEvent id, VarList args)
	{
		if ((!AzurWorld.TaskMgr.GetIsTraceTask(m_taskId) && !taskData.isAllTask) || AzurWorld.Instance.CurWorldId != taskData.worldMapId || !CheckStateIsAlive())
		{
			return;
		}
		ulong unitId = args.GetUlong(0);
		args.GetInt(1);
		bool flag = args.GetBool(2);
		WorldUnit worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(unitId);
		if (worldUnit == null)
		{
			return;
		}
		if (flag)
		{
			WorldEntity instance = worldUnit.GetInstance<WorldEntity>();
			if (instance != null && !(instance is MonsterEntity))
			{
				int entityId = instance.data.entityId;
				if (!m_clearEntityIds.Contains(entityId) && !CheckCanShow(instance))
				{
					m_clearEntityIds.Add(entityId);
					m_Handle.SetWorldObjectIsHide(entityId, taskData.taskId, taskData.nodeId, isHide: true);
				}
			}
		}
		else if (worldUnit.WorldInstance is VATInstance && !m_clearVATInstanceIds.Contains(worldUnit.id) && !CheckCanShowForVAT(worldUnit))
		{
			AzurWorld.visbleMgr.SetWorldUnitVisibleByWorldUnitUId(isVisible: false, worldUnit.id, EEntityHideSource.TaskClearWorld);
			m_clearVATInstanceIds.Add(worldUnit.id);
		}
	}

	private void OnDefaultEntityCreated(EWorldObjectEvent id, VarList args)
	{
		if ((AzurWorld.TaskMgr.GetIsTraceTask(m_taskId) || taskData.isAllTask) && AzurWorld.Instance.CurWorldId == taskData.worldMapId && CheckStateIsAlive())
		{
			WorldEntity worldEntity = (args.GetObject(2) as EntityHandle)?.GetEntity<WorldEntity>();
			if (worldEntity != null && !(worldEntity is MonsterEntity) && !CheckCanShow(worldEntity))
			{
				m_clearEntityIds.Add(worldEntity.data.entityId);
				m_Handle.SetWorldObjectIsHide(worldEntity.data.entityId, taskData.taskId, taskData.nodeId, isHide: true);
			}
		}
	}

	private void OnGroupMonsterCreated(EWorldObjectEvent id, VarList args)
	{
		if ((AzurWorld.TaskMgr.GetIsTraceTask(m_taskId) || taskData.isAllTask) && AzurWorld.Instance.CurWorldId == taskData.worldMapId && CheckStateIsAlive())
		{
			MonsterEntity monsterEntity = EntityManager.GetEntity(args.GetInt(1))?.GetEntity<MonsterEntity>();
			if (monsterEntity != null && !CheckCanShow(monsterEntity))
			{
				SetEnemyGroupVisible(monsterEntity, isHide: true);
			}
		}
	}

	private void OnWorldPlayableCreated(EWorldObjectEvent id, VarList args)
	{
		if ((AzurWorld.TaskMgr.GetIsTraceTask(m_taskId) || taskData.isAllTask) && AzurWorld.Instance.CurWorldId == taskData.worldMapId && CheckStateIsAlive() && taskData.clearObjectTypes != null && taskData.clearObjectTypes.Contains(101))
		{
			int id2 = args.GetInt(0);
			PlayableUnit unit = AzurWorld.PlayableUnitMgr.GetUnit(id2);
			if (unit != null && CheckPosInRange(unit.Pos) && unit.createReason != EPlayableCreateReason.Task)
			{
				m_ClearedPlayables.Add(new PlayableUnitCreateInfo(unit.id, unit.Pos, unit.createReason, unit.worldmapId, unit.isDisableNodeAoiMode, unit.alwaysShow));
				m_Handle.SetPlayableIsHide(unit, taskData.taskId, taskData.nodeId, isHide: true);
			}
		}
	}

	private void OnWorldUnitGameObjectChange(EWorldObjectEvent id, VarList args)
	{
		if (AzurWorld.Instance.CurWorldId == taskData.worldMapId)
		{
			ulong unitId = args.GetUlong(0);
			WorldUnit worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(unitId);
			if (worldUnit != null && worldUnit.ObjectType != EWorldObjectType.BreakableItem)
			{
				ProcessWorldUnitGameObjectChange(id, unitId);
			}
		}
	}

	private void OnBreakableReady(EWorldObjectEvent id, VarList args)
	{
		if (AzurWorld.Instance.CurWorldId == taskData.worldMapId)
		{
			int count = args.count;
			for (int i = 0; i < count; i++)
			{
				ulong unitId = args.GetUlong(i);
				ProcessWorldUnitGameObjectChange(id, unitId);
			}
		}
	}

	private void ProcessWorldUnitGameObjectChange(EWorldObjectEvent id, ulong unitId)
	{
		if ((!AzurWorld.TaskMgr.GetIsTraceTask(m_taskId) && !taskData.isAllTask) || AzurWorld.Instance.CurWorldId != taskData.worldMapId || !CheckStateIsAlive())
		{
			return;
		}
		WorldUnit worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(unitId);
		if (worldUnit == null)
		{
			return;
		}
		WorldEntity instance = worldUnit.GetInstance<WorldEntity>();
		if (instance != null && !(instance is MonsterEntity))
		{
			if (!CheckCanShow(instance))
			{
				m_clearEntityIds.Add(instance.data.entityId);
				m_Handle.SetWorldObjectIsHide(instance.data.entityId, taskData.taskId, taskData.nodeId, isHide: true);
			}
		}
		else if (worldUnit.WorldInstance is VATInstance && !m_clearVATInstanceIds.Contains(worldUnit.id) && !CheckCanShowForVAT(worldUnit))
		{
			AzurWorld.visbleMgr.SetWorldUnitVisibleByWorldUnitUId(isVisible: false, worldUnit.id, EEntityHideSource.TaskClearWorld);
			m_clearVATInstanceIds.Add(worldUnit.id);
		}
	}

	public override void UpdateObject()
	{
		base.UpdateObject();
		if (!m_IsClear || !m_IsValid)
		{
			return;
		}
		UpdatePlayerClearRangeState(forceCheck: false);
		if (AzurWorld.Instance.CurWorldId == taskData.worldMapId && !CheckStateIsFinished() && CheckStateIsAlive() && CheckNowTransTask() && !taskData.isAllTask)
		{
			m_PositionCheckTimer += Time.deltaTime;
			if (m_PositionCheckTimer >= m_PositionCheckInterval)
			{
				m_PositionCheckTimer -= m_PositionCheckInterval;
				StartRefreshClearRangeEntities();
			}
			ProcessPendingClearRangeEntities(m_MaxCountPerFrame);
		}
	}

	private void StartRefreshClearRangeEntities()
	{
		if (m_PendingCheckIndex < m_PendingCheckEntities.Count)
		{
			return;
		}
		m_PendingCheckEntities.Clear();
		foreach (EntityHandle allEntity in EntityManager.GetAllEntities())
		{
			if (allEntity.IsValid())
			{
				m_PendingCheckEntities.Add(allEntity);
			}
		}
		m_PendingCheckIndex = 0;
	}

	private void ProcessPendingClearRangeEntities(int maxCountPerFrame)
	{
		if (m_PendingCheckIndex >= m_PendingCheckEntities.Count)
		{
			return;
		}
		int num = Math.Min(m_PendingCheckIndex + maxCountPerFrame, m_PendingCheckEntities.Count);
		while (m_PendingCheckIndex < num)
		{
			EntityHandle entityHandle = m_PendingCheckEntities.get_Item(m_PendingCheckIndex);
			if (entityHandle.IsValid())
			{
				Entity entity = entityHandle.entity;
				if (entity != null)
				{
					int entityId = entity.data.entityId;
					if (!m_clearEntityIds.Contains(entityId) && !CheckCanShow(entity))
					{
						if (entity is MonsterEntity monsterEntity)
						{
							if (monsterEntity.data.BelongGroup.CurrentEnemyState != EWorldEnemyState.Battle)
							{
								SetEnemyGroupVisible(monsterEntity, isHide: true);
							}
						}
						else
						{
							m_clearEntityIds.Add(entityId);
							m_Handle.SetWorldObjectIsHide(entityId, taskData.taskId, taskData.nodeId, isHide: true);
							((entity as WorldEntity)?.worldData?.worldMapId).GetValueOrDefault();
						}
					}
				}
			}
			m_PendingCheckIndex++;
		}
		_ = m_PendingCheckIndex;
		_ = m_PendingCheckEntities.Count;
	}

	private void OnLateUpdateTaskServerData(ETaskEvent id, VarList args)
	{
		if (taskData == null || !m_IsValid)
		{
			return;
		}
		if (CheckStateIsFinished())
		{
			m_IsValid = false;
			TryRestoreEntity();
			return;
		}
		if (!CheckStateIsAlive())
		{
			TryRestoreEntity();
			return;
		}
		if (AzurWorld.Instance.CurWorldId == taskData.worldMapId)
		{
			TryFindPos();
		}
		if (m_IsValid && (CheckNowTransTask() || taskData.isAllTask))
		{
			TryClearEntity();
		}
		else
		{
			TryRestoreEntity();
		}
	}

	private void ClearEntityIds()
	{
		m_clearEntityIds.Clear();
	}

	private void TryShowHiddenEntities()
	{
		for (int i = 0; i < m_clearEntityIds.Count; i++)
		{
			m_Handle.SetWorldObjectIsHide(m_clearEntityIds.get_Item(i), taskData.taskId, taskData.nodeId, isHide: false);
		}
	}

	private void TryHideEntity(int id)
	{
		m_Handle.SetWorldObjectIsHide(id, taskData.taskId, taskData.nodeId, isHide: true);
	}

	private bool IsMonsterDynamic(int worldMapId)
	{
		return TDWorldmapTable.GetData(worldMapId, AzurWorld.Instance.CurWorldId) == null;
	}

	private bool CheckPosInRange(Vector3 checkPos)
	{
		if (taskData.clearParameters == null)
		{
			Vector3 centerPos = m_centerPos;
			int rangeType = taskData.rangeType;
			float radius = taskData.radius;
			switch (rangeType)
			{
			case 0:
				checkPos.y = m_centerPos.y;
				return Vector3.Distance(centerPos, checkPos) <= radius;
			case 1:
			{
				Vector3 vector = new Vector3(taskData.rangeSize.x * 0.5f, taskData.rangeSize.y * 0.5f, taskData.rangeSize.z * 0.5f);
				if (centerPos.x - vector.x <= checkPos.x && checkPos.x <= centerPos.x + vector.x && centerPos.z - vector.z <= checkPos.z && checkPos.z <= centerPos.z + vector.z && centerPos.y - vector.y <= checkPos.y)
				{
					return checkPos.y <= centerPos.y + vector.y;
				}
				return false;
			}
			case 2:
				return Vector3.Distance(centerPos, checkPos) <= radius;
			default:
				MJLog.LogError("[TaskExec][ClearWorldControl] 清场范围类型错误 | rangeType={0}", rangeType, ELogModule.Task);
				return false;
			}
		}
		bool flag = false;
		for (int i = 0; i < taskData.clearParameters.Size(); i++)
		{
			ClearWorldParameterData clearWorldParameterData = taskData.clearParameters.get_Item(i);
			Vector3 a = checkRangeCenters.get_Item(i);
			int rangeType2 = clearWorldParameterData.rangeType;
			float x = clearWorldParameterData.rangeSize.x;
			switch (rangeType2)
			{
			case 0:
				checkPos.y = a.y;
				flag |= Vector3.Distance(a, checkPos) <= x;
				break;
			case 1:
			{
				Vector3 vector2 = clearWorldParameterData.rangeSize.ToVector3() * 0.5f;
				flag |= a.x - vector2.x <= checkPos.x && checkPos.x <= a.x + vector2.x && a.z - vector2.z <= checkPos.z && checkPos.z <= a.z + vector2.z && a.y - vector2.y <= checkPos.y && checkPos.y <= a.y + vector2.y;
				break;
			}
			case 2:
				flag |= Vector3.Distance(a, checkPos) <= x;
				break;
			default:
				MJLog.LogError("[TaskExec][ClearWorldControl] 清场范围类型错误 | rangeType={0}", rangeType2, ELogModule.Task);
				break;
			}
		}
		return flag;
	}
}
