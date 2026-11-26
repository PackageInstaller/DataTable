using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.Task.TaskEventRegisterData;
using Azur.Gameplay.Units.World;
using Gameplay.World.DensityLevelMarker.Runtime;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.Task;

public class TaskNPCEventHandler : TaskBaseHandle
{
	private readonly struct TaskNpcEventKey(int taskId, long npcId) : IEquatable<TaskNpcEventKey>
	{
		private readonly int m_TaskId = taskId;

		private readonly long m_NpcId = npcId;

		public int TaskId => m_TaskId;

		public long NpcId => m_NpcId;

		public bool Equals(TaskNpcEventKey other)
		{
			if (m_TaskId == other.m_TaskId)
			{
				return m_NpcId == other.m_NpcId;
			}
			return false;
		}

		public override bool Equals(object obj)
		{
			if (obj is TaskNpcEventKey other)
			{
				return Equals(other);
			}
			return false;
		}

		public override int GetHashCode()
		{
			int num = m_TaskId * 397;
			long npcId = m_NpcId;
			return num ^ npcId.GetHashCode();
		}
	}

	private Dictionary<long, List<RegistEventData>> m_eventDataDic = new Dictionary<long, List<RegistEventData>>();

	private QueueMatrix<RegistEventData> m_eventQueue = new QueueMatrix<RegistEventData>(64);

	private Dictionary<TaskNpcEventKey, List<RegistEventData>> m_eventTaskDataDic = new Dictionary<TaskNpcEventKey, List<RegistEventData>>();

	public override void OnCreate()
	{
		EventAdapter<EWorldObjectEvent>.instance.Listen(EWorldObjectEvent.WorldUnitActiveStateChange, OnWorldUnitActiveStateChange);
		EventAdapter<EWorldObjectEvent>.instance.Listen(EWorldObjectEvent.WorldNpcEntityCreated, OnWorldUnitActiveStateChange);
		AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.CallRefreshTaskMutex, OnRefreshInteractByMutex);
	}

	public override void OnUpdate(float detaleTime = 0f)
	{
	}

	public RegistEventData GetRegisterData()
	{
		if (m_eventQueue.Count > 0)
		{
			RegistEventData registEventData = m_eventQueue.Dequeue();
			registEventData.Reset();
			return registEventData;
		}
		return new RegistEventData();
	}

	public void FreeEventData(RegistEventData data)
	{
		if (data != null)
		{
			data.Reset();
			m_eventQueue.Enqueue(data);
		}
	}

	public RegistEventData SetTaskNpcEvent(long npcId, int sceneId, int eventType, int taskId, int nodeId, int index, long conditionInfoId, Action<bool> eventFunc, Action<int> interactAddCb)
	{
		if (eventFunc == null)
		{
			return null;
		}
		RegistEventData registerData = GetRegisterData();
		registerData.npcId = npcId;
		registerData.sceneId = sceneId;
		registerData.eventId = eventType;
		registerData.nodeId = nodeId;
		registerData.index = index;
		registerData.taskId = taskId;
		registerData.eventFunc = eventFunc;
		registerData.interactAddCb = interactAddCb;
		registerData.btnText = TDTaskTargetTable.GetDataBtnText(conditionInfoId);
		if (!TryAddTaskNpcData(registerData, out var registeredData))
		{
			FreeEventData(registerData);
		}
		registerData = registeredData;
		RefreshTaskNpcBattleVisibility(registerData.taskId, registerData.npcId);
		int num = TaskDerivedIdUtility.ToLegacyIntId(registerData.npcId);
		TrySetNpcDensityLevelHighPriority(registerData, num);
		if (sceneId != AzurWorld.Instance.CurWorldId)
		{
			return null;
		}
		WorldUnit worldMapUnit = AzurWorld.WorldMapMgr.GetWorldMapUnit(num);
		if (worldMapUnit == null)
		{
			return null;
		}
		CreatNPCEventData(worldMapUnit.id, registerData);
		return registerData;
	}

	public void SetTaskNpcEvent(RegistEventData regData)
	{
		if (regData == null || regData.eventFunc == null || (!TryAddTaskNpcData(regData, out var registeredData) && registeredData != regData))
		{
			return;
		}
		regData = registeredData;
		RefreshTaskNpcBattleVisibility(regData.taskId, regData.npcId);
		int num = TaskDerivedIdUtility.ToLegacyIntId(regData.npcId);
		TrySetNpcDensityLevelHighPriority(regData, num);
		if (regData.sceneId == AzurWorld.Instance.CurWorldId)
		{
			WorldUnit worldMapUnit = AzurWorld.WorldMapMgr.GetWorldMapUnit(num);
			if (worldMapUnit != null)
			{
				CreatNPCEventData(worldMapUnit.id, regData);
			}
		}
	}

	public void RemoveTaskNpcEvent(RegistEventData regData)
	{
		RemoveTaskNpcData(regData);
	}

	public void RemoveTaskNpcData(RegistEventData regData)
	{
		if (regData == null || !m_eventDataDic.ContainsKey(regData.npcId))
		{
			FreeEventData(regData);
			return;
		}
		long npcId = regData.npcId;
		int taskId = regData.taskId;
		int num = TaskDerivedIdUtility.ToLegacyIntId(regData.npcId);
		int registerSid = regData.registerSid;
		for (int i = 0; i < m_eventDataDic.get_Item(regData.npcId).Count; i++)
		{
			if (m_eventDataDic.get_Item(regData.npcId).Contains(regData))
			{
				m_eventDataDic.get_Item(regData.npcId).Remove(regData);
				break;
			}
		}
		RefreshTaskNpcBattleVisibility(taskId, npcId);
		ResetNpcDensityLevel(regData, num);
		FreeEventData(regData);
		AzurWorld.WorldMapMgr.GetWorldMapUnit(num)?.GetComponent<InteractionComponent>()?.RemoveInteractData(registerSid);
	}

	public bool HasTaskNpcEvent(int taskId, long npcId, int sceneId)
	{
		if (!m_eventDataDic.TryGetValue(npcId, out var value) || value == null)
		{
			return false;
		}
		for (int i = 0; i < value.Count; i++)
		{
			RegistEventData registEventData = value.get_Item(i);
			if (registEventData != null && registEventData.taskId == taskId && registEventData.sceneId == sceneId)
			{
				return true;
			}
		}
		return false;
	}

	private bool TryAddTaskNpcData(RegistEventData regData, out RegistEventData registeredData)
	{
		long npcId = regData.npcId;
		_ = regData.eventId;
		int taskId = regData.taskId;
		int nodeId = regData.nodeId;
		_ = regData.index;
		int sceneId = regData.sceneId;
		if (!m_eventDataDic.ContainsKey(npcId))
		{
			m_eventDataDic.set_Item(npcId, new List<RegistEventData>());
		}
		for (int i = 0; i < m_eventDataDic.get_Item(npcId).Count; i++)
		{
			RegistEventData registEventData = m_eventDataDic.get_Item(npcId).get_Item(i);
			if (registEventData.nodeId == nodeId && registEventData.taskId == taskId && registEventData.sceneId == sceneId)
			{
				registeredData = registEventData;
				return false;
			}
		}
		m_eventDataDic.get_Item(npcId).Add(regData);
		registeredData = regData;
		return true;
	}

	public void RemoveAllInteractionsByTaskId(int taskId)
	{
		if (m_eventDataDic.Count == 0)
		{
			return;
		}
		List<RegistEventData> list = new List<RegistEventData>();
		foreach (KeyValuePair<long, List<RegistEventData>> item in m_eventDataDic)
		{
			List<RegistEventData> value = item.Value;
			for (int num = value.Count - 1; num >= 0; num--)
			{
				RegistEventData registEventData = value.get_Item(num);
				if (registEventData.taskId == taskId)
				{
					list.Add(registEventData);
				}
			}
		}
		for (int i = 0; i < list.Count; i++)
		{
			RemoveTaskNpcData(list.get_Item(i));
		}
	}

	public override void OnDispose()
	{
		m_eventTaskDataDic.Clear();
		m_eventDataDic.Clear();
		EventAdapter<EWorldObjectEvent>.instance.Cancel(EWorldObjectEvent.WorldUnitActiveStateChange, OnWorldUnitActiveStateChange);
		EventAdapter<EWorldObjectEvent>.instance.Cancel(EWorldObjectEvent.WorldNpcEntityCreated, OnWorldUnitActiveStateChange);
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.CallRefreshTaskMutex, OnRefreshInteractByMutex);
	}

	private void CreatNPCEventData(ulong createId, RegistEventData regData)
	{
		if (regData.sceneId != AzurWorld.Instance.CurWorldId)
		{
			return;
		}
		WorldUnit worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(createId);
		if (worldUnit != null)
		{
			InteractionComponent component = worldUnit.GetComponent<InteractionComponent>();
			if (regData.customId == 0 || regData.customId == int.MaxValue || component == null || component.CanSetInteractData(regData.customId) || !component.HasValidInteractData(regData.customId))
			{
				CreateInteractSystem(worldUnit, regData);
			}
		}
	}

	private void OnEventDefaultEntityCreated(ulong createId, int npcId)
	{
		if (m_eventDataDic.ContainsKey(npcId))
		{
			for (int i = 0; i < m_eventDataDic.get_Item((long)npcId).Count; i++)
			{
				RegistEventData regData = m_eventDataDic.get_Item((long)npcId).get_Item(i);
				CreatNPCEventData(createId, regData);
			}
		}
	}

	private void OnWorldUnitActiveStateChange(EWorldObjectEvent id, VarList args)
	{
		if (m_taskCore == null || m_taskCore.IsDisposed)
		{
			EventAdapter<EWorldObjectEvent>.instance.Cancel(EWorldObjectEvent.WorldUnitActiveStateChange, OnWorldUnitActiveStateChange);
			EventAdapter<EWorldObjectEvent>.instance.Cancel(EWorldObjectEvent.WorldNpcEntityCreated, OnWorldUnitActiveStateChange);
			return;
		}
		ulong createId = args.GetUlong(0);
		int npcId = args.GetInt(1);
		if (args.GetBool(2))
		{
			OnEventDefaultEntityCreated(createId, npcId);
			OnEventTaskNpcCreated(createId);
		}
	}

	private void TrySetNpcDensityLevelHighPriority(RegistEventData regData, int worldMapId)
	{
		if (regData != null)
		{
			int sceneId = regData.sceneId;
			if (sceneId > 0 && AzurWorld.WorldMapMgr.GetWorldMapUnitBasicType(sceneId, worldMapId) == EWorldBasicType.NPC)
			{
				AzurWorld.worldNpcMgr.AddDensityLevelOverride(sceneId, worldMapId, DensityLevelMarkerData.EDensityOverrideSource.Task);
			}
		}
	}

	private void ResetNpcDensityLevel(RegistEventData regData, int worldMapId)
	{
		if (regData != null)
		{
			int sceneId = regData.sceneId;
			if (sceneId > 0 && AzurWorld.WorldMapMgr.GetWorldMapUnitBasicType(sceneId, worldMapId) == EWorldBasicType.NPC)
			{
				AzurWorld.worldNpcMgr.RemoveDensityLevelOverrideAfterAOIOut(sceneId, worldMapId, DensityLevelMarkerData.EDensityOverrideSource.Task);
			}
		}
	}

	public void SetTaskCreateNpcEvent(RegistEventData regData)
	{
		if (regData.eventFunc != null)
		{
			regData = AddLocalTaskNpcData(regData);
			RefreshTaskNpcBattleVisibility(regData.taskId, regData.npcId);
			if (!regData.suspendInteractRegister)
			{
				CreatTaskNPCEventData(regData);
			}
		}
	}

	private void OnEventTaskNpcCreated(ulong createId)
	{
		TaskBaseObject taskWorldObject = m_taskCore.GetBaseHandle<TaskObjectControlHandler>().GetTaskWorldObject(createId);
		if (taskWorldObject == null)
		{
			return;
		}
		TaskNpcEventKey key = new TaskNpcEventKey(taskWorldObject.taskId, taskWorldObject.createNpcId);
		if (m_eventTaskDataDic.ContainsKey(key))
		{
			if (taskWorldObject is TaskNpcObject taskNpcObject)
			{
				taskNpcObject.RefreshBattleVisibility();
			}
			for (int i = 0; i < m_eventTaskDataDic.get_Item(key).Count; i++)
			{
				RegistEventData regData = m_eventTaskDataDic.get_Item(key).get_Item(i);
				CreatTaskNPCEventData(regData);
			}
		}
	}

	public void RefreshTaskCreateNpcEvent(int taskId, long npcId)
	{
		TaskNpcEventKey key = new TaskNpcEventKey(taskId, npcId);
		if (m_eventTaskDataDic.TryGetValue(key, out var value) && value != null)
		{
			RefreshTaskNpcBattleVisibility(taskId, npcId);
			for (int i = 0; i < value.Count; i++)
			{
				CreatTaskNPCEventData(value.get_Item(i));
			}
		}
	}

	private RegistEventData AddLocalTaskNpcData(RegistEventData regData)
	{
		long npcId = regData.npcId;
		_ = regData.eventId;
		int taskId = regData.taskId;
		int nodeId = regData.nodeId;
		int index = regData.index;
		TaskNpcEventKey key = new TaskNpcEventKey(taskId, npcId);
		if (!m_eventTaskDataDic.ContainsKey(key))
		{
			m_eventTaskDataDic.set_Item(key, new List<RegistEventData>());
		}
		for (int i = 0; i < m_eventTaskDataDic.get_Item(key).Count; i++)
		{
			RegistEventData registEventData = m_eventTaskDataDic.get_Item(key).get_Item(i);
			if (registEventData.nodeId == nodeId && registEventData.index == index && registEventData.taskId == taskId)
			{
				return registEventData;
			}
		}
		m_eventTaskDataDic.get_Item(key).Add(regData);
		return regData;
	}

	public bool HasTaskCreateNpcEvent(int taskId, long npcId)
	{
		TaskNpcEventKey key = new TaskNpcEventKey(taskId, npcId);
		if (m_eventTaskDataDic.TryGetValue(key, out var value) && value != null)
		{
			return value.Count > 0;
		}
		return false;
	}

	public bool HasBattleInteractTaskNpcEvent(int taskId, long npcId)
	{
		TaskObjectMutexHandler taskObjectMutexHandler = m_taskCore?.GetBaseHandle<TaskObjectMutexHandler>();
		if (taskObjectMutexHandler != null && taskObjectMutexHandler.CheckTaskNodeMutexOccupiedByOther(taskId))
		{
			return false;
		}
		TaskNpcEventKey key = new TaskNpcEventKey(taskId, npcId);
		if (m_eventTaskDataDic.TryGetValue(key, out var value) && ContainsBattleInteract(value, taskId))
		{
			return true;
		}
		if (m_eventDataDic.TryGetValue(npcId, out var value2))
		{
			return ContainsBattleInteract(value2, taskId);
		}
		return false;
	}

	private static bool ContainsBattleInteract(List<RegistEventData> eventDatas, int taskId)
	{
		if (eventDatas == null)
		{
			return false;
		}
		for (int i = 0; i < eventDatas.Count; i++)
		{
			RegistEventData registEventData = eventDatas.get_Item(i);
			if (registEventData != null && registEventData.taskId == taskId && registEventData.eventFunc != null && registEventData.allowBattleInteract && !registEventData.suspendInteractRegister && registEventData.customId != 0 && registEventData.customId != int.MaxValue)
			{
				return true;
			}
		}
		return false;
	}

	private void RefreshTaskNpcBattleVisibility(int taskId, long npcId)
	{
		(m_taskCore.GetBaseHandle<TaskObjectControlHandler>().GetTaskWorldObject(taskId, npcId) as TaskNpcObject)?.RefreshBattleVisibility();
	}

	private void CreatTaskNPCEventData(RegistEventData regData)
	{
		if (regData == null || regData.suspendInteractRegister || !(m_taskCore.GetBaseHandle<TaskObjectControlHandler>().GetTaskWorldObject(regData.taskId, regData.npcId) is TaskNpcObject taskNpcObject))
		{
			return;
		}
		taskNpcObject.TryRefreshAndGetRuntimeReadyWorldUnit(out var worldUnit, requirePendingInteractEvent: true);
		if (worldUnit != null && !worldUnit.IsDispose())
		{
			if ((regData.customId == 0 || regData.customId == int.MaxValue) && regData.registerSid != 0 && regData.registerSid != int.MaxValue)
			{
				regData.customId = regData.registerSid;
			}
			InteractionComponent component = worldUnit.GetComponent<InteractionComponent>();
			if (regData.customId == 0 || regData.customId == int.MaxValue || component == null || component.CanSetInteractData(regData.customId) || !component.HasValidInteractData(regData.customId))
			{
				CreateInteractSystem(worldUnit, regData);
			}
		}
	}

	private void CreateInteractSystem(WorldUnit unit, RegistEventData regData)
	{
		TaskObjectMutexHandler taskObjectMutexHandler = m_taskCore?.GetBaseHandle<TaskObjectMutexHandler>();
		if (taskObjectMutexHandler != null && taskObjectMutexHandler.CheckTaskNodeMutexOccupiedByOther(regData.taskId))
		{
			if (regData.customId == int.MaxValue)
			{
				regData.customId = 0;
			}
			return;
		}
		InteractionComponent interactionComponent = unit.AddComponent<InteractionComponent>();
		if (!interactionComponent.CanSetInteractData(regData.customId))
		{
			interactionComponent.RemoveInteractData(regData.customId);
		}
		WorldInteractCustomData worldInteractCustomData = ClassManager.Get<WorldInteractCustomData>();
		worldInteractCustomData.OnReset();
		worldInteractCustomData.interactId = regData.eventId;
		worldInteractCustomData.allowBattleInteract = regData.allowBattleInteract;
		if (regData.handlFunc != null)
		{
			regData.handlFunc?.Invoke(unit, arg2: true);
		}
		worldInteractCustomData.actionCb = () =>
		{
			if (regData.eventFunc != null)
			{
				regData.eventFunc(obj: false);
			}
		};
		if (regData.rangeCheck)
		{
			worldInteractCustomData.range = regData.rangeLength;
		}
		else
		{
			worldInteractCustomData.btnName = regData.btnText;
			if (!regData.useInteractIcon)
			{
				worldInteractCustomData.btnIcon = TaskHelper.GetTaskInteractiveIconPathByTaskId(regData.taskId);
			}
		}
		bool flag = interactionComponent.SetInteractData(worldInteractCustomData, regData.taskId, out var customId);
		int sId = worldInteractCustomData.sId;
		int interactId = worldInteractCustomData.interactId;
		if (flag)
		{
			regData.customId = customId;
			regData.interactAddCb?.Invoke(customId);
		}
		else
		{
			MJLog.LogImportant("[TaskExec][NPCEventHandler_TaskTarget] SetInteractData注册交互失败任务ID:{0} 任务注册NPC:{1} 注册的SID:{2} interactId:{3}", regData.taskId, regData.npcId, sId, interactId, ELogModule.Task);
			regData.customId = 0;
		}
		RefreshTaskNpcBattleVisibility(regData.taskId, regData.npcId);
	}

	public void RemoveLocalTaskNpcEvent(RegistEventData regData)
	{
		if (regData != null)
		{
			RemoveLocalTaskNpcData(regData);
		}
	}

	public bool HideTaskCreateNpcInteract(RegistEventData regData)
	{
		if (regData == null)
		{
			return false;
		}
		RefreshTaskNpcBattleVisibility(regData.taskId, regData.npcId);
		int num = regData.customId;
		if (num == 0 || num == int.MaxValue)
		{
			num = regData.registerSid;
		}
		if (num == 0 || num == int.MaxValue)
		{
			return false;
		}
		InteractionComponent interactionComponent = ((m_taskCore.GetBaseHandle<TaskObjectControlHandler>().GetTaskWorldObject(regData.taskId, regData.npcId) as TaskNpcObject)?.GetTaskWorldUnit())?.GetComponent<InteractionComponent>();
		if (interactionComponent == null)
		{
			return false;
		}
		interactionComponent.RemoveInteractData(num);
		return true;
	}

	private void RemoveLocalTaskNpcData(RegistEventData regData)
	{
		long npcId = regData.npcId;
		int taskId = regData.taskId;
		int registerSid = regData.registerSid;
		TaskNpcEventKey key = new TaskNpcEventKey(taskId, npcId);
		if (!m_eventTaskDataDic.ContainsKey(key))
		{
			m_eventTaskDataDic.set_Item(key, new List<RegistEventData>());
		}
		for (int i = 0; i < m_eventTaskDataDic.get_Item(key).Count; i++)
		{
			if (m_eventTaskDataDic.get_Item(key).Contains(regData))
			{
				m_eventTaskDataDic.get_Item(key).Remove(regData);
				break;
			}
		}
		RefreshTaskNpcBattleVisibility(taskId, npcId);
		FreeEventData(regData);
		if (m_taskCore.GetBaseHandle<TaskObjectControlHandler>().GetTaskWorldObject(taskId, npcId) is TaskNpcObject taskNpcObject)
		{
			taskNpcObject.GetTaskWorldUnit()?.GetComponent<InteractionComponent>()?.RemoveInteractData(registerSid);
		}
	}

	private void OnRefreshInteractByMutex(ETaskEvent id, VarList args)
	{
		TaskObjectMutexHandler taskObjectMutexHandler = m_taskCore?.GetBaseHandle<TaskObjectMutexHandler>();
		if (taskObjectMutexHandler == null)
		{
			return;
		}
		taskObjectMutexHandler.RefreshAllData();
		TaskObjectControlHandler baseHandle = m_taskCore.GetBaseHandle<TaskObjectControlHandler>();
		if (baseHandle != null && m_eventTaskDataDic != null && m_eventTaskDataDic.Count > 0)
		{
			foreach (KeyValuePair<TaskNpcEventKey, List<RegistEventData>> item in m_eventTaskDataDic)
			{
				TaskNpcEventKey key = item.Key;
				int taskId = key.TaskId;
				long npcId = key.NpcId;
				List<RegistEventData> value = item.Value;
				if (value == null || value.Count == 0 || !(baseHandle.GetTaskWorldObject(taskId, npcId) is TaskNpcObject taskNpcObject))
				{
					continue;
				}
				bool flag = taskNpcObject.IsTaskNpcRuntimeReady();
				InteractionComponent interactionComponent = null;
				if (flag)
				{
					interactionComponent = taskNpcObject.GetTaskWorldUnit()?.GetComponent<InteractionComponent>();
				}
				bool flag2 = taskObjectMutexHandler.CheckTaskNodeMutexOccupiedByOther(taskId);
				for (int i = 0; i < value.Count; i++)
				{
					RegistEventData registEventData = value.get_Item(i);
					if (flag2)
					{
						if (registEventData.customId != 0 && registEventData.customId != int.MaxValue)
						{
							interactionComponent?.RemoveInteractData(registEventData.customId);
							registEventData.customId = 0;
						}
					}
					else if (registEventData.customId == 0 || registEventData.customId == int.MaxValue || interactionComponent == null || interactionComponent.CanSetInteractData(registEventData.customId))
					{
						registEventData.customId = 0;
						CreatTaskNPCEventData(registEventData);
					}
				}
				taskNpcObject.RefreshBattleVisibility();
			}
		}
		if (m_eventDataDic == null || m_eventDataDic.Count == 0)
		{
			return;
		}
		foreach (KeyValuePair<long, List<RegistEventData>> item2 in m_eventDataDic)
		{
			int objId = TaskDerivedIdUtility.ToLegacyIntId(item2.Key);
			List<RegistEventData> value2 = item2.Value;
			if (value2 == null || value2.Count == 0)
			{
				continue;
			}
			WorldUnit worldMapUnit = AzurWorld.WorldMapMgr.GetWorldMapUnit(objId);
			if (worldMapUnit == null)
			{
				continue;
			}
			InteractionComponent component = worldMapUnit.GetComponent<InteractionComponent>();
			if (component == null)
			{
				continue;
			}
			for (int j = 0; j < value2.Count; j++)
			{
				RegistEventData registEventData2 = value2.get_Item(j);
				int taskId2 = registEventData2.taskId;
				if (taskId2 == 0)
				{
					continue;
				}
				if (taskObjectMutexHandler.CheckTaskNodeMutexOccupiedByOther(taskId2))
				{
					if (registEventData2.customId != 0 && registEventData2.customId != int.MaxValue)
					{
						component.RemoveInteractData(registEventData2.customId);
						registEventData2.customId = 0;
					}
				}
				else if (registEventData2.customId == 0 || registEventData2.customId == int.MaxValue || component.CanSetInteractData(registEventData2.customId) || !component.HasValidInteractData(registEventData2.customId))
				{
					CreatNPCEventData(worldMapUnit.id, registEventData2);
				}
				RefreshTaskNpcBattleVisibility(taskId2, item2.Key);
			}
		}
	}
}
