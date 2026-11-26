using System.Collections.Generic;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;

namespace Azur.Gameplay.Task;

public class TaskEndNode : TaskNodeBase
{
	private long m_regId;

	protected int nowIndex = -1;

	protected List<TaskEntityBase> beforeEntities = new List<TaskEntityBase>();

	protected List<int> m_taskNodeIdList = new List<int>();

	protected TaskStore m_taskStore;

	protected bool m_IsOver;

	private bool m_IsRequestingReward;

	public TaskEndExportData nodeData => GetNodeData<TaskEndExportData>();

	public override void RefreshCurrentAction()
	{
		if (nowIndex >= 0 && nowIndex < beforeEntities.Count)
		{
			RefreshAction(beforeEntities.get_Item(nowIndex));
		}
	}

	public override TaskEntityBase GetCurrentAction()
	{
		if (nowIndex < 0 || nowIndex >= beforeEntities.Count)
		{
			return null;
		}
		return beforeEntities.get_Item(nowIndex);
	}

	public override void NodeCreat()
	{
		base.NodeCreat();
		m_taskStore = StoreManager.GetStore<TaskStore>();
	}

	public override void NodeInit(int taskId, TaskBaseNodeData nodeData)
	{
		base.NodeInit(taskId, nodeData);
		SetTaskEntityContent(this.nodeData.beforActionList, beforeEntities, taskId, nodeData.id, OnEntityExecuteActionOver);
		nowIndex = 0;
	}

	public override void NodeDelete()
	{
		base.NodeDelete();
		m_taskCore.GetBaseHandle<TaskRegisterEventHandler>().UnregEventListener(m_regId);
	}

	public override void NodeExecute()
	{
		base.NodeExecute();
		if (beforeEntities != null && beforeEntities.Count > 0)
		{
			TaskRegisterEventHandler baseHandle = m_taskCore.GetBaseHandle<TaskRegisterEventHandler>();
			m_regId = baseHandle.RegProcedureListener(taskId, nodeId, 64, TriggerSuccess);
		}
		else
		{
			TriggerSuccess();
		}
	}

	public override void NodeRefresh()
	{
		base.NodeRefresh();
		if (beforeEntities != null && beforeEntities.Count > 0)
		{
			TaskRegisterEventHandler baseHandle = m_taskCore.GetBaseHandle<TaskRegisterEventHandler>();
			m_regId = baseHandle.RegProcedureListener(taskId, nodeId, 64, TriggerSuccess);
		}
		else
		{
			TriggerSuccess();
		}
	}

	public override void NodeCheck()
	{
		base.NodeCheck();
		if (!m_taskStore.IsFinishTask(taskId) && m_IsOver)
		{
			OverPageCallBack();
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		for (int i = 0; i < beforeEntities.Count; i++)
		{
			TaskEntityBase taskEntityBase = beforeEntities.get_Item(i);
			taskEntityBase.Delete();
			ClassManager.Free(taskEntityBase);
		}
		beforeEntities.Clear();
		m_IsOver = false;
		m_IsRequestingReward = false;
	}

	protected void ToExecuteTaskEntity()
	{
		m_taskStore.GetExecuteTaskNodeIdList(taskId, m_taskNodeIdList);
		if (m_taskNodeIdList.Count > 1)
		{
			SendTaskNodeOver();
			return;
		}
		if (beforeEntities.Count > 0 && beforeEntities.Count > nowIndex)
		{
			beforeEntities.get_Item(nowIndex).Execute();
			return;
		}
		m_IsOver = true;
		if (nodeData.isOpenPage)
		{
			TriggerOver();
		}
		else
		{
			OverPageCallBack();
		}
	}

	private void TriggerSuccess()
	{
		m_regId = 0L;
		ToExecuteTaskEntity();
	}

	private void TriggerOver()
	{
		OverPageCallBack();
		WorldAdapter.TaskOpenPage("pageTaskBase", taskId, nodeId, 1, isOver: true, null, null);
	}

	private void OverPageCallBack()
	{
		if (m_IsRequestingReward)
		{
			return;
		}
		m_IsRequestingReward = true;
		TDTask data = TDBaseTable<TDTaskTable, TDTask, int>.GetData(taskId);
		if (!AzurWorld.HomeMgr.isInHome)
		{
			EventAdapter<AliveVoiceManager.VoiceType>.instance.Dispatch(AliveVoiceManager.VoiceType.EVoiceMissionComplete);
		}
		if (data.type == 9)
		{
			m_IsRequestingReward = false;
			m_taskCore.GetBaseHandle<TaskNodeParamHandler>().SetNeedTickOverTask(taskId);
			SendTaskNodeOver();
			return;
		}
		TaskStore store = StoreManager.GetStore<TaskStore>();
		int callbackVersion = version;
		store.ReqReceiveTaskReward(taskId, (int errorcode, object msgdata) =>
		{
			OnTaskRewardOver(callbackVersion, errorcode, msgdata);
		});
	}

	private void OnTaskRewardOver(int callbackVersion, int errorcode, object msgdata)
	{
		if (callbackVersion == version && nodeData != null && !AzurWorld.TaskMgr.IsFullReconnectPending)
		{
			m_IsRequestingReward = false;
			if (errorcode == 0)
			{
				SendTaskNodeOver();
				m_IsOver = false;
			}
		}
	}

	private void OnEntityExecuteActionOver(bool isOver)
	{
		if (isOver)
		{
			TaskEntityBase taskEntityBase = beforeEntities.SafeGetDataSlient(nowIndex);
			if (!taskEntityBase.IsComplate())
			{
				taskEntityBase.Complate();
			}
			nowIndex++;
			ToExecuteTaskEntity();
		}
	}
}
