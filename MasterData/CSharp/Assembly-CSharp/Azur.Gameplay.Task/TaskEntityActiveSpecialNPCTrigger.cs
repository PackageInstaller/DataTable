using System;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Azur.Gameplay.Task.TaskEventRegisterData;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Protocal.Cs;

namespace Azur.Gameplay.Task;

public class TaskEntityActiveSpecialNPCTrigger : TaskEntityBase
{
	private int m_InteractSId;

	private TaskSpecialNPCEventHandler m_SpecialEventHandler;

	private RegistEventData m_RegData;

	private TaskCondActiveSpecialNPCTriggerData triggerData => GetContentData<TaskCondActiveSpecialNPCTriggerData>();

	public override void Init(int taskId, int nodeId, TaskContentBaseData contentData, Action<bool> callBack)
	{
		base.Init(taskId, nodeId, contentData, callBack);
		m_SpecialEventHandler = m_taskCore.GetBaseHandle<TaskSpecialNPCEventHandler>();
		m_eventHandler = m_taskCore.GetBaseHandle<TaskNPCEventHandler>();
		if (GetCreateNpcTimeData(triggerData, out var _, out var _))
		{
			EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnTimeHourChange, OnTimeHourChange);
		}
	}

	public override void Execute()
	{
		base.Execute();
		base.RegisterLinstener(TryExecute);
		StepOver();
	}

	public void TryExecute()
	{
		if (m_RegData == null)
		{
			m_RegData = GetEventData(triggerData);
		}
		SetTaskContent();
	}

	public override void Refresh()
	{
		base.Refresh();
		SetTaskContent();
	}

	public override void Complate()
	{
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnTimeHourChange, OnTimeHourChange);
		RemoveNpcEvent();
		base.Complate();
	}

	public override void Delete()
	{
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnTimeHourChange, OnTimeHourChange);
		RemoveNpcEvent();
		base.Delete();
	}

	public override TaskInfoData GetProgress()
	{
		TaskInfoData progress = base.GetProgress();
		progress.hasTime = triggerData.hasTime;
		progress.startTime = triggerData.startTime;
		progress.endTime = triggerData.endTime;
		return progress;
	}

	private void SetTaskContent()
	{
		OnTimeHourChange(EWorldEvent.OnTimeHourChange, null);
	}

	private void OnTimeHourChange(EWorldEvent id, VarList _)
	{
		if (IsComplate())
		{
			RemoveNpcEvent();
		}
		else if (IsCanCreateNPC())
		{
			AddNpcEvent();
		}
		else
		{
			RemoveNpcEvent();
		}
	}

	private bool IsCanCreateNPC()
	{
		if (!GetCreateNpcTimeData(triggerData, out var startTime, out var endTime))
		{
			return true;
		}
		float nowTaskPassTime = m_taskCore.GetBaseHandle<TaskNodeParamHandler>().GetNowTaskPassTime();
		if (nowTaskPassTime >= (float)startTime)
		{
			return nowTaskPassTime < (float)endTime;
		}
		return false;
	}

	public void TriggerOver()
	{
		SendServerMsgCompelete();
		if (triggerData.isDestroySpecialNpc && m_taskCore.GetBaseHandle<TaskObjectControlHandler>().GetTaskWorldObject(m_RegData.taskId, m_RegData.npcId) is TaskNpcObject)
		{
			RemoveNpcEvent();
		}
	}

	public void ChestTriggerOver(bool isTrigger)
	{
		EntityHandle npcEntity = TaskHelper.GetNpcEntity(m_taskId, ETaskNpcSelectType.SelectCreateNpc, triggerData.npcData.sceneId, triggerData.npcData.createNpcId);
		if (npcEntity == null || !npcEntity.IsValid())
		{
			return;
		}
		WorldEntity entity = npcEntity.GetEntity<WorldEntity>();
		if (entity == null || !entity.IsValid())
		{
			return;
		}
		int num = entity.worldData?.CurrentBlueprintRID ?? 0;
		if (num == 0 || !AzurWorld.GraphOwnerMgr.GetAzurGraphOwner(num, out var azurGraphOwner))
		{
			return;
		}
		GraphOwner graphOwner = azurGraphOwner.GetGraphOwner();
		if (graphOwner == null || !azurGraphOwner.CheckInitialized() || graphOwner.graph == null)
		{
			return;
		}
		graphOwner.graph.blackboard.SetVariableValue("TaskInteracted", true);
		Rewards rewards = ProtoFactory.Get<Rewards>();
		rewards.Reset();
		rewards.seq = 0u;
		rewards.src = 120u;
		for (int i = 0; i < triggerData.chestItemDatas.Count; i++)
		{
			TaskCondActiveSpecialNPCTriggerChestItemData taskCondActiveSpecialNPCTriggerChestItemData = triggerData.chestItemDatas.get_Item(i);
			for (int j = 0; j < taskCondActiveSpecialNPCTriggerChestItemData.itemCount; j++)
			{
				CommonItem commonItem = ProtoFactory.Get<CommonItem>();
				commonItem.Reset();
				commonItem.itemid = (uint)taskCondActiveSpecialNPCTriggerChestItemData.itemId;
				commonItem.itemnum = 1u;
				commonItem.itemtype = 3u;
				rewards.rewards.Add(commonItem);
			}
		}
		AzurWorld.DropItemMgr.DropReward(entity.transform.worldPosition, rewards, 0, 0, 0f, 0, null, ignoreRewardUI: true);
	}

	private void AddNpcEvent()
	{
		if (triggerData.isNowCreate)
		{
			TryCreateTaskNpc(triggerData.npcData);
		}
		if (m_RegData == null)
		{
			m_RegData = GetEventData(triggerData);
		}
		m_SpecialEventHandler.SetTaskCreateSpecialNpcEvent(m_RegData, triggerData.specialNpcType);
		m_SpecialEventHandler.SetTaskSpecialNpcEvent(m_RegData);
	}

	private void RemoveNpcEvent()
	{
		long value;
		if (m_RegData != null)
		{
			value = m_RegData.npcId;
		}
		else
		{
			value = (triggerData.isNowCreate ? triggerData.npcData.createNpcId : triggerData.createNpcId);
		}
		m_eventHandler.RemoveLocalTaskNpcEvent(m_RegData);
		m_RegData = null;
		if (triggerData.isNowCreate)
		{
			m_taskCore.GetBaseHandle<TaskObjectControlHandler>().RemoveTaskNpc(triggerData.npcData, m_taskId);
		}
		VarList varList = VarList.Get();
		varList.AddInt(m_taskId);
		varList.AddBool(value: false);
		varList.AddLong(value);
		AzurWorld.TaskMgr.Dispatch(ETaskEvent.TaskHasSpecialNpc, varList);
	}

	private bool GetCreateNpcTimeData(TaskCondActiveSpecialNPCTriggerData triggerData, out int startTime, out int endTime)
	{
		startTime = (endTime = -1);
		if (triggerData == null)
		{
			return false;
		}
		if (!triggerData.hasTime)
		{
			return false;
		}
		startTime = triggerData.startTime;
		endTime = triggerData.endTime;
		return true;
	}

	private RegistEventData GetEventData(TaskCondActiveSpecialNPCTriggerData triggerData)
	{
		bool flag = triggerData.specialNpcType == 4;
		RegistEventData registerData = m_taskCore.GetBaseHandle<TaskNPCEventHandler>().GetRegisterData();
		registerData.npcId = (triggerData.isNowCreate ? triggerData.npcData.createNpcId : triggerData.createNpcId);
		registerData.sceneId = (triggerData.isNowCreate ? triggerData.npcData.sceneId : triggerData.mapData.sceneId);
		registerData.eventId = ((triggerData.interactID == 0) ? 13 : triggerData.interactID);
		registerData.taskId = m_taskId;
		registerData.nodeId = m_nodeId;
		registerData.index = index;
		registerData.rangeCheck = triggerData.isRangeCheck;
		registerData.rangeLength = triggerData.rangeLength;
		registerData.btnText = "";
		if (flag)
		{
			registerData.btnText = TDWordsTable.Get(triggerData.chestBtnText);
			registerData.eventFunc = ChestTriggerOver;
		}
		registerData.specialEventFunc = TriggerOver;
		registerData.interactAddCb = OnInteractAdd;
		return registerData;
	}

	private void OnInteractAdd(int arg2)
	{
		m_RegData.registerSid = arg2;
	}

	private void SendServerMsgCompelete()
	{
		RegistEventData eventData = GetEventData(triggerData);
		m_taskStore.ReqDoTaskIndexStep(triggerData.conditionId, TaskDerivedIdUtility.ToServerId(eventData.npcId), m_taskId, m_nodeId, index);
	}
}
