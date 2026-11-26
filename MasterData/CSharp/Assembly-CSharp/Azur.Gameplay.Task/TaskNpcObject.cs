using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units;
using Azur.Gameplay.Units.World;
using Azur.Gameplay.World.WorldInteract;
using Cysharp.Text;
using Lens.Framework;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.Task;

public class TaskNpcObject : TaskBaseObject
{
	private enum ENpcDeleteReason
	{
		None,
		NotSameScene,
		NotTracking,
		TaskCompleted,
		Other,
		OccupiedByOtherTask
	}

	private WorldUnit m_TaskUnit;

	private EWorldBasicType m_BasicType;

	private bool m_isNeedDelete;

	private bool m_isCreated;

	private Action m_specialCallback;

	private bool m_IsDeleting;

	private uint m_CustomDeleteNpcHandleId;

	private TaskObjectMutexHandler m_ObjectMutexHandler;

	private const string C_DEFAULT_EFFECT_PATH = "Effect/Common/pre_common_ghostfade_01.prefab";

	private bool createdGhost;

	private bool m_WaitFullReconnectRecreate;

	private bool m_SkipImmediateAoiCalcAfterFullReconnect;

	private bool m_RecoveringFullReconnectRecreate;

	private bool m_LogFullReconnectDebug;

	private HashSet<string> m_FullReconnectDebugPhases;

	private int m_BattleVisibilityDebugState = -1;

	public TaskNpcOverrideData taskNpcData => TryGetOverrideData<TaskNpcOverrideData>();

	public Vector3 npcPos => taskNpcData.vecPos;

	public long npcId => taskNpcData.createNpcId;

	public override void CreateObject()
	{
		base.CreateObject();
		AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.TaskChangeTraceTask, OnChangeTraceTask);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnSceneLoadStart, OnSceneLoadStart);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnEnterBattle, OnEnterBattle);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnExitBattle, OnExitBattle);
		EventAdapter<EWorldObjectEvent>.instance.RegisterEvent(EWorldObjectEvent.WorldUnitGameObjectChange, OnWorldObjChange);
	}

	private void OnWorldObjChange(EWorldObjectEvent id, VarList args)
	{
		bool flag = args.GetBool(2);
		if (m_TaskUnit == null || m_TaskUnit.id != args.GetUlong(0))
		{
			return;
		}
		LogFullReconnectDebug("WorldUnitGameObjectChange active=" + flag);
		if ((taskNpcData.needGhostFade & flag) && GetAliveEntity()?.entity is AliveEntity aliveEntity && aliveEntity.IsValid())
		{
			EffectTransmitArgs effectTransmitArgs = ClassManager.Get<EffectTransmitArgs>();
			effectTransmitArgs.effectSourceInfo = EffectSourceInfo.Create(EffectSourceType.Normal);
			effectTransmitArgs.bindType = EEffectBindType.Local;
			effectTransmitArgs.bindTarget = EEffectBindTarget.Self;
			TDGame data = TDGameTable.GetData(taskNpcData.ghostPrefabID);
			if (data == null)
			{
				effectTransmitArgs.path = "Effect/Common/pre_common_ghostfade_01.prefab";
			}
			else
			{
				effectTransmitArgs.path = data.value;
			}
			effectTransmitArgs.duration = -1;
			aliveEntity.Transmit(ETransmitType.CreateEffect, effectTransmitArgs);
			ClassManager.Free(effectTransmitArgs);
		}
		if (BattleManager.IsInBattle(EntityManager.MainPlayer))
		{
			OnEnterBattle((EWorldEvent)0, null);
		}
		if (flag)
		{
			m_TaskUnit.GetComponent<InteractionComponent>()?.RefreshInteract();
			m_TaskCore?.GetBaseHandle<TaskNPCEventHandler>()?.RefreshTaskCreateNpcEvent(taskId, createNpcId);
		}
	}

	public override void InitTaskObjectInfor(TaskBaseOverrideData npcData, int taskId, TaskCore taskCore = null)
	{
		base.InitTaskObjectInfor(npcData, taskId, taskCore);
		m_ObjectMutexHandler = m_TaskCore?.GetBaseHandle<TaskObjectMutexHandler>();
		ToCreateNpc();
	}

	public EntityHandle GetAliveEntity()
	{
		if (m_TaskUnit == null)
		{
			return null;
		}
		return m_TaskUnit.GetInstance<WorldEntity>()?.BindHandle;
	}

	public int GetAliveEntityId()
	{
		if (m_TaskUnit == null)
		{
			return 0;
		}
		return m_TaskUnit.TryGetEntityId();
	}

	public bool HasValidAliveEntity()
	{
		return GetAliveEntity()?.IsValid() ?? false;
	}

	private bool HasValidRuntimeTarget()
	{
		if (HasValidAliveEntity())
		{
			return true;
		}
		if (m_TaskUnit is WorldGoItem { WorldGoItemInstance: var worldGoItemInstance })
		{
			return worldGoItemInstance?.gameObject != null;
		}
		return false;
	}

	public bool IsTaskNpcRuntimeReady(bool requirePendingInteractEvent = false)
	{
		if (m_TaskUnit == null || m_TaskUnit.IsDispose())
		{
			return false;
		}
		if (!HasValidRuntimeTarget())
		{
			return false;
		}
		if (requirePendingInteractEvent)
		{
			return HasPendingTaskNpcEvent();
		}
		return true;
	}

	public bool TryRefreshAndGetRuntimeReadyWorldUnit(out WorldUnit worldUnit, bool requirePendingInteractEvent = false)
	{
		worldUnit = m_TaskUnit;
		return IsTaskNpcRuntimeReady(requirePendingInteractEvent);
	}

	public override bool TryDeleteEntity()
	{
		if (taskNpcData.isNowDelete)
		{
			CustomDeleteNpcObject((NpcDeletType)taskNpcData.npcDeletType, destroy: true);
			if (taskNpcData.npcDeletType != 0)
			{
				return true;
			}
			return false;
		}
		m_isNeedDelete = true;
		return true;
	}

	public override bool DestroyObject(bool forceDelete = false)
	{
		if (forceDelete)
		{
			if (m_TaskUnit != null)
			{
				RemoveAOITask();
			}
			return true;
		}
		return IsDeleted(forceDelete);
	}

	public override void OnReset()
	{
		base.OnReset();
		m_ObjectMutexHandler = null;
		if (m_TaskUnit != null)
		{
			RemoveAOITask();
		}
		m_isNeedDelete = false;
		m_isCreated = false;
		m_BasicType = EWorldBasicType.None;
		m_IsDeleting = false;
		m_CustomDeleteNpcHandleId = 0u;
		m_WaitFullReconnectRecreate = false;
		m_SkipImmediateAoiCalcAfterFullReconnect = false;
		m_RecoveringFullReconnectRecreate = false;
		m_LogFullReconnectDebug = false;
		m_FullReconnectDebugPhases?.Clear();
		m_BattleVisibilityDebugState = -1;
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.TaskChangeTraceTask, OnChangeTraceTask);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnSceneLoadStart, OnSceneLoadStart);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnEnterBattle, OnEnterBattle);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnExitBattle, OnExitBattle);
		EventAdapter<EWorldObjectEvent>.instance.UnregisterEvent(EWorldObjectEvent.WorldUnitGameObjectChange, OnWorldObjChange);
	}

	public override void SetVisableObject(bool isShow = false, EEntityHideSource source = EEntityHideSource.TaskCreateNpc)
	{
		if (m_TaskUnit != null)
		{
			VisibleComponent component = m_TaskUnit.GetComponent<VisibleComponent>();
			if (component != null)
			{
				component.SetEntityVisible(isShow, source);
				LogFullReconnectDebug("SetVisableObject show=" + isShow + " source=" + source);
			}
		}
	}

	private bool OnNpcCreateCheck(out ENpcDeleteReason reason)
	{
		reason = ENpcDeleteReason.Other;
		if (!AzurWorld.Instance.inGame)
		{
			return false;
		}
		bool flag = m_WaitFullReconnectRecreate || m_RecoveringFullReconnectRecreate;
		if (m_WaitFullReconnectRecreate)
		{
			return false;
		}
		int curWorldId = AzurWorld.Instance.CurWorldId;
		TDBaseTable<TDTaskTable, TDTask, int>.GetData(taskId);
		if (m_IsDeleting)
		{
			return false;
		}
		if (AzurWorld.TaskMgr.IsFinishTask(taskId))
		{
			reason = ENpcDeleteReason.TaskCompleted;
			return false;
		}
		if (taskNpcData == null)
		{
			return false;
		}
		if (taskNpcData.sceneId != curWorldId)
		{
			reason = ENpcDeleteReason.NotSameScene;
			return false;
		}
		bool flag2 = CheckTrackOperate(limitToFirst: false);
		bool flag3 = (!flag2 & flag) && HasPendingTaskNpcEvent();
		if (!flag2 && !flag3)
		{
			reason = ENpcDeleteReason.NotTracking;
			return false;
		}
		bool flag4 = false;
		if (taskNpcData.overrideNodeIds == null || taskNpcData.overrideNodeIds.Length == 0)
		{
			flag4 = true;
		}
		else
		{
			for (int i = 0; i < taskNpcData.overrideNodeIds.Length; i++)
			{
				if (CheckOverrideNodeCanShowTaskNpc(taskNpcData.overrideNodeIds[i]))
				{
					flag4 = true;
					break;
				}
			}
		}
		if (!flag4)
		{
			return false;
		}
		if (m_ObjectMutexHandler.CheckTaskNodeMutexOccupiedByOther(taskId))
		{
			reason = ENpcDeleteReason.OccupiedByOtherTask;
			return false;
		}
		reason = ENpcDeleteReason.None;
		return true;
	}

	private bool HasPendingTaskNpcEvent()
	{
		return (m_TaskCore?.GetBaseHandle<TaskNPCEventHandler>())?.HasTaskCreateNpcEvent(taskId, createNpcId) ?? false;
	}

	public bool IsWaitingFullReconnectRecreate()
	{
		return m_WaitFullReconnectRecreate;
	}

	public void RefreshAfterFullReconnectReady()
	{
		bool waitFullReconnectRecreate = m_WaitFullReconnectRecreate;
		LogFullReconnectDebug("RefreshAfterFullReconnectReady begin waiting=" + waitFullReconnectRecreate + " skipImmediateAoi=" + m_SkipImmediateAoiCalcAfterFullReconnect);
		m_WaitFullReconnectRecreate = false;
		m_RecoveringFullReconnectRecreate = waitFullReconnectRecreate;
		try
		{
			RefreshAfterWorldReady();
			LogFullReconnectDebug("RefreshAfterFullReconnectReady end");
		}
		finally
		{
			m_RecoveringFullReconnectRecreate = false;
		}
	}

	public override ulong GetCreateOnlyKey()
	{
		if (m_TaskUnit != null)
		{
			return m_TaskUnit.id;
		}
		return 0uL;
	}

	private bool IsDeleted(bool forceDelete = false)
	{
		if (forceDelete)
		{
			return true;
		}
		if (!m_isNeedDelete)
		{
			return false;
		}
		if (m_IsDeleting)
		{
			return false;
		}
		if (taskNpcData.isNowDelete)
		{
			NpcDeletType npcDeletType = (NpcDeletType)taskNpcData.npcDeletType;
			CustomDeleteNpcObject(npcDeletType, destroy: true);
			if (npcDeletType != NpcDeletType.DeactivNPC)
			{
				return m_TaskUnit == null;
			}
			return true;
		}
		if (m_TaskUnit == null)
		{
			return true;
		}
		int curWorldId = AzurWorld.Instance.CurWorldId;
		if (taskNpcData.sceneId != curWorldId)
		{
			RemoveAOITask();
			return true;
		}
		return false;
	}

	private void CustomDeleteNpcObject(NpcDeletType deletType, bool destroy = false)
	{
		if (m_IsDeleting)
		{
			return;
		}
		CancelCustomDeleteNpcObject();
		EntityHandle aliveEntity = GetAliveEntity();
		if (aliveEntity != null)
		{
			m_IsDeleting = true;
			switch (deletType)
			{
			case NpcDeletType.DeactivNPC:
				m_IsDeleting = false;
				RemoveAOITask();
				break;
			case NpcDeletType.Dissolve:
				m_CustomDeleteNpcHandleId = WorldHelper.DissolveEntity(aliveEntity, destroy, 2f, isShow: false, EEntityHideSource.Common, OnEndFunction);
				break;
			case NpcDeletType.BlackMaskDeactive:
				m_CustomDeleteNpcHandleId = WorldHelper.BlackMaskDeactiveEntity(aliveEntity, destroy, 0.5f, 1f, 0.5f, EEntityHideSource.Common, OnEndFunction, null, isShowMask: true, deactiveOnMaskLoadComplete: true, isContinuous: true);
				break;
			case NpcDeletType.FadeOut:
				m_CustomDeleteNpcHandleId = WorldHelper.FadeOutEntity(aliveEntity, destroy, 2f, EEntityHideSource.Common, OnEndFunction);
				break;
			default:
				MJLog.LogError(ZString.Format("[TaskExec][NPCObject] 未知的NPC消失类型: {0}", deletType));
				break;
			}
		}
		else
		{
			m_IsDeleting = false;
			RemoveAOITask();
		}
	}

	private void CancelCustomDeleteNpcObject()
	{
		if (m_CustomDeleteNpcHandleId != 0)
		{
			WorldHelper.CancelEntityOut(m_CustomDeleteNpcHandleId);
		}
		m_CustomDeleteNpcHandleId = 0u;
		m_IsDeleting = false;
	}

	private void OnEnterBattle(EWorldEvent id, VarList args)
	{
		RefreshBattleVisibility(isInBattle: true, logDebug: true);
	}

	private void OnExitBattle(EWorldEvent id, VarList args)
	{
		RefreshBattleVisibility(isInBattle: false, logDebug: true);
	}

	public void RefreshBattleVisibility(bool logDebug = false)
	{
		bool isInBattle = BattleManager.IsInBattle(EntityManager.MainPlayer);
		RefreshBattleVisibility(isInBattle, logDebug);
	}

	private void RefreshBattleVisibility(bool isInBattle, bool logDebug)
	{
		if (taskNpcData.hideInBattle && GetAliveEntity()?.entity is AliveEntity aliveEntity && aliveEntity.IsValid())
		{
			bool flag = (m_TaskCore?.GetBaseHandle<TaskNPCEventHandler>())?.HasBattleInteractTaskNpcEvent(taskId, createNpcId) ?? false;
			bool flag2 = isInBattle && !flag;
			AzurWorld.visbleMgr.SetEntityVisible(!flag2, aliveEntity.data.entityId, EEntityHideSource.TaskBattleHide);
			int num = (isInBattle ? 1 : 0) | (flag ? 2 : 0) | (flag2 ? 4 : 0);
			if (m_BattleVisibilityDebugState != num)
			{
				m_BattleVisibilityDebugState = num;
			}
			if (logDebug)
			{
				LogFullReconnectDebug("RefreshBattleVisibility show=" + !flag2 + " isInBattle=" + isInBattle + " hasBattleInteract=" + flag + " source=" + EEntityHideSource.TaskBattleHide);
			}
		}
	}

	public WorldUnit GetTaskWorldUnit()
	{
		return m_TaskUnit;
	}

	private void OnChangeTraceTask(ETaskEvent id, VarList args)
	{
		RefreshExistingNpcForTraceChanged();
		EntityHandle aliveEntity = GetAliveEntity();
		if (aliveEntity != null && aliveEntity.IsValid() && aliveEntity.GetEntity<AliveEntity>() is WorldItemEntity && m_specialCallback != null && m_ObjectMutexHandler.CheckTaskNodeMutexOccupiedByOther(taskId))
		{
			AzurWorld.InteractMgr.TryRemoveWorldInteractComponent(GetAliveEntity());
		}
	}

	private void RefreshExistingNpcForTraceChanged()
	{
		if (m_TaskUnit != null && taskNpcData != null && !CheckTrackOperate(limitToFirst: false))
		{
			CreateCheckData();
		}
	}

	public void SetSpecialCallback(Action callback)
	{
		m_specialCallback = callback;
	}

	public void TriggerSpecialCallback()
	{
		if (m_specialCallback != null)
		{
			m_specialCallback();
		}
	}

	private void OnEndFunction()
	{
		m_CustomDeleteNpcHandleId = 0u;
		m_IsDeleting = false;
		RemoveAOITask();
	}

	private void CreateAOITask()
	{
		if (m_TaskUnit != null)
		{
			return;
		}
		WorldUnitCreateData worldUnitData = GetWorldUnitData(out m_BasicType);
		if (m_BasicType == EWorldBasicType.NPC)
		{
			worldUnitData.isTaskCreateAndFadeIn = taskNpcData.npcCreateType == 1;
			m_TaskUnit = AzurWorld.worldNpcMgr.CreateDynamicNpc(worldUnitData);
		}
		else
		{
			m_TaskUnit = AzurWorld.worldUnitMgr.CreateWorldUnit(worldUnitData);
		}
		if (m_TaskUnit == null)
		{
			MJLog.LogError("[TaskExec][NPCObject] 任务创建NPC 创建NPC单位ID {0} 创建相关任务 {1} 创建失败, 可能是Spawner: {2} 不存在", createNpcId, taskId, worldUnitData.spawnerId, ELogModule.Task);
			return;
		}
		LogFullReconnectDebug("CreateAOITask success basicType=" + m_BasicType.ToString() + " aoiId=" + m_TaskUnit.DefaultAOIContainerId + " skipImmediateAoi=" + m_SkipImmediateAoiCalcAfterFullReconnect);
		if (taskNpcData.ignoreAOI)
		{
			AzurWorld.AOI.SetIgnoreRangeCheck(m_TaskUnit.DefaultAOIContainerId, ignore: true);
			WorldAOIMgr.SetIgnoreHeight(m_TaskUnit.DefaultAOIContainerId, iHeight: true);
		}
		if (m_SkipImmediateAoiCalcAfterFullReconnect)
		{
			m_SkipImmediateAoiCalcAfterFullReconnect = false;
		}
		else
		{
			TryCalcTaskNpcAoiImmediately();
			if (m_TaskUnit == null)
			{
				return;
			}
		}
		DispatchTaskNpcOccupyOver(m_TaskUnit.id);
		InteractionComponent interactionComponent = m_TaskUnit.AddComponent<InteractionComponent>();
		m_TaskUnit.AddComponent<VisibleComponent>();
		if (taskNpcData.interactList != null)
		{
			for (int i = 0; i < taskNpcData.interactList.Count; i++)
			{
				interactionComponent.AddDynamicInteract(new DynamicInteract
				{
					id = taskNpcData.interactList.get_Item(i).argKey1,
					param = taskNpcData.interactList.get_Item(i).argParam
				});
			}
		}
	}

	private void DispatchTaskNpcOccupyOver(ulong worldUnitId)
	{
		AzurWorld.TaskMgr.Dispatch(ETaskEvent.TaskNpcOccupyOver, VarList.Get() < taskId < createNpcId < worldUnitId);
	}

	private void RemoveAOITask()
	{
		if (m_IsDeleting)
		{
			return;
		}
		m_isNeedDelete = true;
		if (m_TaskUnit != null)
		{
			ulong id = m_TaskUnit.id;
			if (m_BasicType == EWorldBasicType.NPC)
			{
				AzurWorld.worldNpcMgr.RemoveDynamicNpc(m_TaskUnit as WorldNpc);
			}
			else
			{
				AzurWorld.worldUnitMgr.DestroyWorldUnit(m_TaskUnit);
			}
			m_TaskUnit = null;
			DispatchTaskNpcRemoveOver(id);
		}
	}

	private void DispatchTaskNpcRemoveOver(ulong worldUnitId)
	{
		AzurWorld.TaskMgr.Dispatch(ETaskEvent.TaskNpcRemoveOver, VarList.Get() < taskId < createNpcId < worldUnitId);
	}

	private void ToCreateNpc()
	{
		if (WorldSceneManager.IsLoadingComplete(null))
		{
			CreateCheckData();
		}
		if (m_TaskUnit != null && BattleManager.IsInBattle(EntityManager.MainPlayer))
		{
			OnEnterBattle((EWorldEvent)0, null);
		}
	}

	public override void RefreshAfterWorldReady()
	{
		ToCreateNpc();
	}

	private void OnSceneLoadStart(EWorldEvent id, VarList args)
	{
		RemoveAOITask();
	}

	private void CreateCheckData()
	{
		bool flag = OnNpcCreateCheck(out var reason);
		LogFullReconnectDebug("CreateCheckData canCreate=" + flag + " reason=" + reason);
		if (flag)
		{
			CancelCustomDeleteNpcObject();
			if (m_TaskUnit == null)
			{
				CreateAOITask();
			}
			else if (m_TaskUnit.IsDispose())
			{
				m_TaskUnit = null;
				CreateAOITask();
			}
			return;
		}
		if (!m_WaitFullReconnectRecreate)
		{
			m_SkipImmediateAoiCalcAfterFullReconnect = false;
		}
		if (m_TaskUnit != null)
		{
			if (!taskNpcData.isAllTask && reason == ENpcDeleteReason.NotTracking)
			{
				CustomDeleteNpcObject(NpcDeletType.DeactivNPC);
			}
			else if (taskNpcData.isNowDelete)
			{
				CustomDeleteNpcObject((NpcDeletType)taskNpcData.npcDeletType);
			}
		}
	}

	public override void ClearRuntimeForFullReconnect()
	{
		m_FullReconnectDebugPhases?.Clear();
		m_LogFullReconnectDebug = true;
		LogFullReconnectDebug("ClearRuntimeForFullReconnect");
		m_WaitFullReconnectRecreate = true;
		m_SkipImmediateAoiCalcAfterFullReconnect = true;
		m_RecoveringFullReconnectRecreate = false;
		CancelCustomDeleteNpcObject();
		RemoveAOITask();
	}

	public override void ClearRuntimeForWorldTeardown()
	{
		CancelCustomDeleteNpcObject();
		if (m_TaskUnit != null)
		{
			if (m_TaskUnit.IsDispose())
			{
				m_TaskUnit = null;
			}
			else
			{
				RemoveAOITask();
			}
		}
	}

	private bool CheckOverrideNodeCanShowTaskNpc(int overrideNodeId)
	{
		if (AzurWorld.TaskMgr.CheckTaskNodeIsExecuting(taskId, overrideNodeId))
		{
			return true;
		}
		if (AzurWorld.TaskMgr.CheckTaskNodeIsFinished(taskId, overrideNodeId))
		{
			return false;
		}
		return m_taskStore.GetTaskNodeBeforIsFinish(taskId, overrideNodeId);
	}

	private void LogFullReconnectDebug(string phase)
	{
		if (!m_LogFullReconnectDebug)
		{
			return;
		}
		if (m_FullReconnectDebugPhases == null)
		{
			m_FullReconnectDebugPhases = new HashSet<string>();
		}
		if (!m_FullReconnectDebugPhases.Add(phase))
		{
			return;
		}
		try
		{
			LogFullReconnectDebugInternal(phase);
		}
		catch (Exception ex)
		{
			MJLog.LogError("[TaskExec][NPCObject] debug log failed phase:{0}", phase, ELogModule.Task);
			MJLog.LogException(ex);
		}
	}

	private void LogFullReconnectDebugInternal(string phase)
	{
		GameObject worldInstanceGameObject = GetWorldInstanceGameObject(m_TaskUnit?.WorldInstance);
		if (!(worldInstanceGameObject == null))
		{
			worldInstanceGameObject.activeSelf.ToString();
		}
		if (!(worldInstanceGameObject == null))
		{
			worldInstanceGameObject.activeInHierarchy.ToString();
		}
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		if (worldInstanceGameObject != null)
		{
			Renderer[] componentsInChildren = worldInstanceGameObject.GetComponentsInChildren<Renderer>(includeInactive: true);
			num = componentsInChildren.Length;
			foreach (Renderer renderer in componentsInChildren)
			{
				if (!(renderer == null))
				{
					if (renderer.enabled)
					{
						num2++;
					}
					if (renderer.gameObject.activeInHierarchy)
					{
						num3++;
					}
					if (renderer.forceRenderingOff)
					{
						num4++;
					}
				}
			}
		}
		_ = "total=" + num + ",enabled=" + num2 + ",active=" + num3 + ",forceOff=" + num4;
		List<EEntityHideSource> reasons = new List<EEntityHideSource>();
		EntityHandle aliveEntity = GetAliveEntity();
		if (aliveEntity != null && aliveEntity.IsValid())
		{
			AzurWorld.visbleMgr.GetEntityHideReasonForDebug(aliveEntity, ref reasons, VisibleManager.EVisibleSetterChannel.Logic);
		}
		FormatHideSources(reasons);
		reasons.Clear();
		if (aliveEntity != null && aliveEntity.IsValid())
		{
			AzurWorld.visbleMgr.GetEntityHideReasonForDebug(aliveEntity, ref reasons, VisibleManager.EVisibleSetterChannel.View);
		}
		FormatHideSources(reasons);
		List<EEntityHideSource> uidHideSources = new List<EEntityHideSource>();
		List<EEntityHideSource> worldMapIdHideSources = new List<EEntityHideSource>();
		if (m_TaskUnit != null)
		{
			AzurWorld.visbleMgr.GetWorldUnitHideResourcesForDebug(m_TaskUnit.id, ref uidHideSources, ref worldMapIdHideSources, VisibleManager.EVisibleSetterChannel.Logic);
		}
		FormatWorldUnitHideSources(uidHideSources, worldMapIdHideSources);
		uidHideSources.Clear();
		worldMapIdHideSources.Clear();
		if (m_TaskUnit != null)
		{
			AzurWorld.visbleMgr.GetWorldUnitHideResourcesForDebug(m_TaskUnit.id, ref uidHideSources, ref worldMapIdHideSources, VisibleManager.EVisibleSetterChannel.View);
		}
		FormatWorldUnitHideSources(uidHideSources, worldMapIdHideSources);
	}

	private static GameObject GetWorldInstanceGameObject(IWorldInstance worldInstance)
	{
		if (worldInstance is WorldInstance worldInstance2)
		{
			return worldInstance2.gameObject;
		}
		if (worldInstance is WorldEntity { transform: var transform })
		{
			Transform transform2 = transform?.GetRawTransform();
			if (!(transform2 == null))
			{
				return transform2.gameObject;
			}
			return null;
		}
		Component component = worldInstance as Component;
		if (!(component == null))
		{
			return component.gameObject;
		}
		return null;
	}

	private static string FormatHideSources(List<EEntityHideSource> sources)
	{
		if (sources.Count != 0)
		{
			return string.Join(",", sources);
		}
		return "None";
	}

	private static string FormatWorldUnitHideSources(List<EEntityHideSource> uidSources, List<EEntityHideSource> worldMapSources)
	{
		return "uid=" + FormatHideSources(uidSources) + ";worldMap=" + FormatHideSources(worldMapSources);
	}

	private void TryCalcTaskNpcAoiImmediately()
	{
		if (m_TaskUnit != null && m_TaskUnit.WorldInstance == null)
		{
			int defaultAOIContainerId = m_TaskUnit.DefaultAOIContainerId;
			if (defaultAOIContainerId != 0 && AzurWorld.AOI != null)
			{
				AzurWorld.AOI.CalcImmediately(defaultAOIContainerId);
			}
		}
	}
}
