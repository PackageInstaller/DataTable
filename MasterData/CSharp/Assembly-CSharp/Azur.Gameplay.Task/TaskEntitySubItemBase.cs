using System;
using Azur.Gameplay.Modules;
using Azur.Gameplay.Table;
using Azur.Gameplay.Task.TaskEventRegisterData;
using Azur.Gameplay.UI;

namespace Azur.Gameplay.Task;

public abstract class TaskEntitySubItemBase : TaskEntityBase
{
	public enum SelectType
	{
		SelectNpc,
		SelectCreateNpc,
		NowCreateNpc
	}

	private int m_InteractSId;

	private TaskObjectControlHandler m_objHandler;

	private RegistEventData m_RegData;

	public override void Init(int taskId, int nodeId, TaskContentBaseData contentData, Action<bool> callBack)
	{
		base.Init(taskId, nodeId, contentData, callBack);
		m_objHandler = m_taskCore.GetBaseHandle<TaskObjectControlHandler>();
	}

	public sealed override void Execute()
	{
		base.Execute();
		ITaskCondSubItemData subItemData = GetSubItemData();
		EnsureTaskCreateNpcObjects(subItemData);
		m_taskCore.GetBaseHandle<TaskSubmitEventHandler>().AddTaskSubmitEventData(m_taskId, m_nodeId, subItemData.npcId, ToSubmitEventData());
		switch ((SelectType)subItemData.npcType)
		{
		case SelectType.SelectNpc:
			m_RegData = GetEventData(subItemData.npcId);
			m_eventHandler.SetTaskNpcEvent(m_RegData);
			break;
		case SelectType.SelectCreateNpc:
			m_RegData = GetEventData(subItemData.npcId);
			m_eventHandler.SetTaskCreateNpcEvent(m_RegData);
			break;
		case SelectType.NowCreateNpc:
			m_RegData = GetEventData(subItemData.createNpcData.createNpcId);
			TryCreateTaskNpc(subItemData.createNpcData);
			m_eventHandler.SetTaskCreateNpcEvent(m_RegData);
			break;
		}
		StepOver();
	}

	private void EnsureTaskCreateNpcObjects(ITaskCondSubItemData data)
	{
		if (data != null && data.npcType == 1)
		{
			TaskContainerGroup taskNpcCreatList = m_taskCore.GetBaseHandle<TaskDataHandler>()?.GetTaskLoadData(m_taskId, isCreat: false);
			m_objHandler?.SetTaskNpcCreatList(taskNpcCreatList);
		}
	}

	private TaskSubmitEventData ToSubmitEventData()
	{
		TaskSubmitEventData taskSubmitEventData = new TaskSubmitEventData();
		ITaskCondSubItemData subItemData = GetSubItemData();
		taskSubmitEventData.indexInNode = (subItemData as TaskConditionBaseData).index;
		taskSubmitEventData.itemBigType = (EItemType)subItemData.itemBigType;
		taskSubmitEventData.conditionInfoId = subItemData.conditionInfoId;
		taskSubmitEventData.conditionId = subItemData.conditionId;
		InitSubmitEventData(taskSubmitEventData);
		return taskSubmitEventData;
	}

	protected abstract void InitSubmitEventData(TaskSubmitEventData eventData);

	private ITaskCondSubItemData GetSubItemData()
	{
		return GetContentData<TaskConditionBaseData>() as ITaskCondSubItemData;
	}

	public void TriggerOver(bool isTrigger = true)
	{
		ITaskCondSubItemData subItemData = GetSubItemData();
		PageTaskSubmitOptions pageTaskSubmitOptions = new PageTaskSubmitOptions();
		pageTaskSubmitOptions.taskId = m_taskId;
		pageTaskSubmitOptions.nodeId = m_nodeId;
		pageTaskSubmitOptions.npcId = subItemData.npcId;
		UIManager.Open("pageTaskSubmit", pageTaskSubmitOptions);
	}

	public override void Complate()
	{
		base.Complate();
		ITaskCondSubItemData subItemData = GetSubItemData();
		switch ((SelectType)subItemData.npcType)
		{
		case SelectType.SelectNpc:
			m_eventHandler.RemoveTaskNpcEvent(m_RegData);
			m_RegData = null;
			break;
		case SelectType.SelectCreateNpc:
			m_eventHandler.RemoveLocalTaskNpcEvent(m_RegData);
			m_RegData = null;
			break;
		case SelectType.NowCreateNpc:
			m_eventHandler.RemoveLocalTaskNpcEvent(m_RegData);
			m_objHandler.RemoveTaskNpc(subItemData.createNpcData, m_taskId);
			m_RegData = null;
			break;
		}
	}

	public override void Delete()
	{
		m_InteractSId = 0;
		if (m_RegData != null)
		{
			ITaskCondSubItemData subItemData = GetSubItemData();
			switch ((SelectType)subItemData.npcType)
			{
			case SelectType.SelectNpc:
				m_eventHandler.RemoveTaskNpcEvent(m_RegData);
				break;
			case SelectType.SelectCreateNpc:
				m_eventHandler.RemoveLocalTaskNpcEvent(m_RegData);
				break;
			case SelectType.NowCreateNpc:
				m_eventHandler.RemoveLocalTaskNpcEvent(m_RegData);
				m_objHandler.RemoveTaskNpc(subItemData.createNpcData, m_taskId);
				break;
			}
			m_RegData = null;
		}
		base.Delete();
	}

	private RegistEventData GetEventData(long npcId)
	{
		ITaskCondSubItemData subItemData = GetSubItemData();
		RegistEventData registerData = m_taskCore.GetBaseHandle<TaskNPCEventHandler>().GetRegisterData();
		registerData.npcId = npcId;
		registerData.sceneId = subItemData.mapId;
		registerData.eventId = 13;
		registerData.taskId = m_taskId;
		registerData.nodeId = m_nodeId;
		registerData.index = index;
		registerData.rangeCheck = false;
		registerData.rangeLength = 0;
		registerData.btnText = TDTaskTargetTable.GetDataBtnText(subItemData.conditionInfoId);
		registerData.eventFunc = TriggerOver;
		registerData.interactAddCb = OnInteractAdd;
		return registerData;
	}

	private void OnInteractAdd(int arg2)
	{
		m_RegData.registerSid = arg2;
	}
}
