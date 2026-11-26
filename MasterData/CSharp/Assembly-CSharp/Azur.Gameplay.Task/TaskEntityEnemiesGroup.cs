using System;
using Azur.Gameplay.Core;
using Azur.Gameplay.GameEvent;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Task;

public class TaskEntityEnemiesGroup : TaskEntityBase
{
	private bool m_IsWaitingAllEnemyRemoved;

	private bool m_HasReportedComplete;

	public override void Creat()
	{
		base.Creat();
	}

	public override void Init(int taskId, int nodeId, TaskContentBaseData contentData, Action<bool> callBack)
	{
		UnregisterAllEnemyRemovedListener();
		m_HasReportedComplete = false;
		base.Init(taskId, nodeId, contentData, callBack);
	}

	public override void Update()
	{
		base.Update();
	}

	public override void Execute()
	{
		base.Execute();
		base.RegisterLinstener(TriggerOver);
		StepOver();
	}

	public void TriggerOver()
	{
		SetTaskContent();
	}

	public override void Refresh()
	{
		base.Refresh();
		SetTaskContent();
	}

	public override bool IsComplate()
	{
		return base.IsComplate();
	}

	public override void Complate()
	{
		UnregisterAllEnemyRemovedListener();
		base.Complate();
		RemoveEnemiesGroup();
	}

	public override void Delete()
	{
		UnregisterAllEnemyRemovedListener();
		base.Delete();
		RemoveEnemiesGroup();
	}

	private void RemoveEnemiesGroup()
	{
		TaskCondEnemiesGroupData contentData = GetContentData<TaskCondEnemiesGroupData>();
		if (!contentData.useExistEnemy)
		{
			TaskObjectControlHandler baseHandle = m_taskCore.GetBaseHandle<TaskObjectControlHandler>();
			for (int i = 0; i < contentData.enemiesDatas.Count; i++)
			{
				baseHandle.RemoveTaskNpc(contentData.enemiesDatas.get_Item(i), m_taskId);
			}
		}
	}

	private void SetTaskContent()
	{
		TaskCondEnemiesGroupData contentData = GetContentData<TaskCondEnemiesGroupData>();
		if (contentData.useExistEnemy)
		{
			long createNpcId = contentData.createNpcId;
			if (AzurWorld.TaskMgr.CheckTaskEnemiesComplete(m_taskId, createNpcId))
			{
				UnregisterAllEnemyRemovedListener();
				SendServerMsgCompelete();
			}
			else
			{
				RegisterAllEnemyRemovedListener();
			}
		}
		else
		{
			UnregisterAllEnemyRemovedListener();
			TaskObjectControlHandler baseHandle = m_taskCore.GetBaseHandle<TaskObjectControlHandler>();
			for (int i = 0; i < contentData.enemiesDatas.Count; i++)
			{
				baseHandle.CreateTaskNpc(contentData.enemiesDatas.get_Item(i), m_taskId);
			}
		}
	}

	private void OnAllEnemyRemoved(ETaskEvent id, VarList args)
	{
		TaskCondEnemiesGroupData contentData = GetContentData<TaskCondEnemiesGroupData>();
		if (args.GetInt(0) == m_taskId)
		{
			long num = args.GetLong(1);
			if (contentData.createNpcId == num)
			{
				UnregisterAllEnemyRemovedListener();
				SendServerMsgCompelete();
			}
		}
	}

	private void RegisterAllEnemyRemovedListener()
	{
		if (!m_IsWaitingAllEnemyRemoved)
		{
			AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.TaskEnemiesAllRemoved, OnAllEnemyRemoved);
			m_IsWaitingAllEnemyRemoved = true;
		}
	}

	private void UnregisterAllEnemyRemovedListener()
	{
		if (m_IsWaitingAllEnemyRemoved)
		{
			AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.TaskEnemiesAllRemoved, OnAllEnemyRemoved);
			m_IsWaitingAllEnemyRemoved = false;
		}
	}

	private void SendServerMsgCompelete()
	{
		if (!m_HasReportedComplete)
		{
			m_HasReportedComplete = true;
			TaskCondEnemiesGroupData contentData = GetContentData<TaskCondEnemiesGroupData>();
			m_taskStore.ReqDoTaskIndexStep(contentData.conditionId, TaskDerivedIdUtility.ToServerId(contentData.createNpcId), m_taskId, m_nodeId, index);
		}
	}
}
