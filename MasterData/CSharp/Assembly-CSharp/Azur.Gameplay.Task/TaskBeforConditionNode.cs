using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.GameEvent;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;

namespace Azur.Gameplay.Task;

public class TaskBeforConditionNode : TaskNodeBase
{
	private TaskEntityBase m_taskExecuteEntity;

	private bool m_isAcceptRequesting;

	private bool m_needRetryAccept;

	private bool m_taskAcceptDisabled;

	private int m_acceptGateReconcileTimerId;

	private Queue<TaskEntityBase> m_actionAEntities = new Queue<TaskEntityBase>();

	private List<TaskEntityBase> m_conditionEntities = new List<TaskEntityBase>();

	private List<int> m_eventIdList = new List<int>();

	private TaskConditionNodeData nodeData => GetNodeData<TaskConditionNodeData>();

	public override void RefreshCurrentAction()
	{
		RefreshAction(m_taskExecuteEntity);
	}

	public override TaskEntityBase GetCurrentAction()
	{
		return m_taskExecuteEntity;
	}

	public void SetBaseNodeDataList(List<BeforBaseData> result)
	{
		if (result != null)
		{
			for (int i = 0; i < result.Count; i++)
			{
				SetBeforBaseNodeNPCEvent(result.get_Item(i), i);
			}
		}
	}

	public void SetBeforBaseNodeNPCEvent(BeforBaseData baseData, int index)
	{
		bool flag = false;
		if (baseData == null || baseData.conditions == null)
		{
			return;
		}
		for (int i = 0; i < baseData.conditions.Count; i++)
		{
			TaskContentBaseData taskContentBaseData = baseData.conditions.get_Item(i);
			if (taskContentBaseData.contentType == 15200)
			{
				TaskEntityBase taskEntityBase = TaskHelper.GetTaskEntityBase(taskContentBaseData) as TaskEntityBase;
				m_conditionEntities.Add(taskEntityBase);
				taskEntityBase.SetCore(m_taskCore);
				taskEntityBase.Init(taskId, baseData.nodeId, taskContentBaseData, (bool isOver) =>
				{
					OpenTaskEventOver(isOver, index, baseData);
				});
				taskEntityBase.Execute();
				flag = true;
			}
		}
		if (!flag && baseData.actions != null && baseData.actions.Count > 0)
		{
			for (int num = 0; num < baseData.actions.Count; num++)
			{
				TaskContentBaseData taskContentBaseData2 = baseData.actions.get_Item(num);
				TaskEntityBase taskEntityBase2 = TaskHelper.GetTaskEntityBase(taskContentBaseData2) as TaskEntityBase;
				taskEntityBase2.Init(taskId, nodeId, taskContentBaseData2, ExecuteCallBack);
				m_actionAEntities.Enqueue(taskEntityBase2);
			}
		}
	}

	private void ExecuteCallBack(bool isOver)
	{
		if (m_actionAEntities.Count > 0)
		{
			if (m_taskExecuteEntity != null)
			{
				m_taskExecuteEntity.Complate();
				m_taskExecuteEntity.Delete();
				ClassManager.Free(m_taskExecuteEntity);
				m_taskExecuteEntity = null;
			}
			TaskEntityBase taskEntityBase = m_actionAEntities.Dequeue();
			taskEntityBase.Execute();
			m_taskExecuteEntity = taskEntityBase;
		}
		else
		{
			RequestTaskAccept();
		}
	}

	private void RequestTaskAccept()
	{
		if (m_isAcceptRequesting)
		{
			return;
		}
		TaskLockInfo taskIsOpenCondition = AzurWorld.TaskMgr.GetTaskIsOpenCondition(taskId);
		if (taskIsOpenCondition == null || !taskIsOpenCondition.pass)
		{
			if (m_taskExecuteEntity != null)
			{
				m_taskExecuteEntity.Complate();
				m_taskExecuteEntity.Delete();
				ClassManager.Free(m_taskExecuteEntity);
				m_taskExecuteEntity = null;
			}
			if (m_acceptGateReconcileTimerId > 0)
			{
				return;
			}
			TaskBeforConditionGroup group = (m_taskCore?.GetBaseHandle<TaskDataHandler>())?.GetTaskStartData();
			if (group != null)
			{
				m_acceptGateReconcileTimerId = TimerMgr.instance.Once((float _) =>
				{
					group.CreatBeforNodeData();
				}, 0f, "TaskAcceptGateReconcile");
			}
		}
		else
		{
			m_isAcceptRequesting = true;
			m_needRetryAccept = false;
			TaskStore store = StoreManager.GetStore<TaskStore>();
			int callbackVersion = version;
			store.ReqGetTaskAccept(taskId, (int errorcode, object msgdata) =>
			{
				OnGetTaskAcceptOver(callbackVersion, errorcode, msgdata);
			});
		}
	}

	private void OnGetTaskAcceptOver(int callbackVersion, int errorcode, object msgdata)
	{
		if (callbackVersion != version || taskId <= 0 || AzurWorld.TaskMgr.IsFullReconnectPending)
		{
			return;
		}
		m_isAcceptRequesting = false;
		if (errorcode == ClientProtocal.ClientCallBackErrorCode)
		{
			m_needRetryAccept = true;
			return;
		}
		if (m_taskExecuteEntity != null)
		{
			m_taskExecuteEntity.Complate();
			m_taskExecuteEntity.Delete();
			ClassManager.Free(m_taskExecuteEntity);
			m_taskExecuteEntity = null;
		}
		if (errorcode == 0)
		{
			AzurWorld.TaskMgr.Dispatch(ETaskEvent.TaskAccepted, VarList.Get() < taskId);
		}
	}

	public override void NodeCreat()
	{
		base.NodeCreat();
	}

	public override void NodeInit(int taskId, TaskBaseNodeData nodeData)
	{
		base.NodeInit(taskId, nodeData);
	}

	public override void NodeDelete()
	{
		base.NodeDelete();
	}

	public override void NodeExecute()
	{
		base.NodeExecute();
	}

	public override void NodeCheck()
	{
		base.NodeCheck();
		if (m_needRetryAccept)
		{
			RequestTaskAccept();
		}
	}

	public override void NodeRefresh()
	{
		base.NodeRefresh();
		if (m_needRetryAccept)
		{
			RequestTaskAccept();
		}
		for (int i = 0; i < m_conditionEntities.Count; i++)
		{
			TaskEntityBase taskEntityBase = m_conditionEntities.get_Item(i);
			if (taskEntityBase != null && !taskEntityBase.IsComplate() && !taskEntityBase.IsStepOver())
			{
				taskEntityBase.Refresh();
			}
		}
	}

	public bool HasActiveAcceptFlow()
	{
		if (m_isAcceptRequesting || m_taskExecuteEntity != null)
		{
			return true;
		}
		for (int i = 0; i < m_conditionEntities.Count; i++)
		{
			if (m_conditionEntities.get_Item(i) is TaskEntityStoryOpenTask taskEntityStoryOpenTask && taskEntityStoryOpenTask.IsPreAcceptStoryPlaying())
			{
				return true;
			}
		}
		return false;
	}

	public void DisableTaskAccept()
	{
		m_taskAcceptDisabled = true;
		for (int i = 0; i < m_conditionEntities.Count; i++)
		{
			if (m_conditionEntities.get_Item(i) is TaskEntityStoryOpenTask taskEntityStoryOpenTask)
			{
				taskEntityStoryOpenTask.DisableTaskAccept();
			}
		}
	}

	public bool IsTaskAcceptDisabled()
	{
		return m_taskAcceptDisabled;
	}

	public override void OnReset()
	{
		if (m_acceptGateReconcileTimerId > 0)
		{
			TimerMgr.instance.Stop(m_acceptGateReconcileTimerId);
			m_acceptGateReconcileTimerId = 0;
		}
		base.OnReset();
		m_taskAcceptDisabled = false;
		if (m_taskExecuteEntity != null)
		{
			m_taskExecuteEntity.Delete();
			ClassManager.Free(m_taskExecuteEntity);
			m_taskExecuteEntity = null;
		}
		for (int i = 0; i < m_conditionEntities.Count; i++)
		{
			TaskEntityBase taskEntityBase = m_conditionEntities.get_Item(i);
			taskEntityBase.Delete();
			ClassManager.Free(taskEntityBase);
		}
		while (m_actionAEntities.Count > 0 && m_actionAEntities.Count != 0)
		{
			TaskEntityBase taskEntityBase2 = m_actionAEntities.Dequeue();
			taskEntityBase2.Delete();
			ClassManager.Free(taskEntityBase2);
		}
		m_conditionEntities.Clear();
		m_isAcceptRequesting = false;
		m_needRetryAccept = false;
	}

	private void OpenTaskEventOver(bool isOver, int overIndex, BeforBaseData baseData)
	{
		PlayConditionAction(baseData);
	}

	private void PlayConditionAction(BeforBaseData baseData, int index = 0)
	{
		bool flag = true;
		for (int i = 0; i < m_conditionEntities.Count; i++)
		{
			if (!m_conditionEntities.get_Item(i).IsComplate())
			{
				flag = false;
			}
		}
		if (flag)
		{
			ExecuteCallBack(isOver: true);
		}
	}
}
