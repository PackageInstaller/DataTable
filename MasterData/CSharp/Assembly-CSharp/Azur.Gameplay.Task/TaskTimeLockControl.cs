using Azur.Gameplay.Core;
using Azur.Gameplay.Flows;
using Azur.Gameplay.WorldElapse;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Task;

public class TaskTimeLockControl : TaskBaseCommonControl
{
	private enum EStatus
	{
		Init,
		Start,
		End
	}

	private EStatus m_status;

	private bool m_isLock;

	private TaskTimeLockController taskData => TryGetControllerData<TaskTimeLockController>();

	protected override void OnCreateObject(TaskBaseCommonController controller, int taskId)
	{
		base.OnCreateObject(controller, taskId);
		m_status = EStatus.Init;
	}

	public override void UpdateObject()
	{
		base.UpdateObject();
		if (m_status == EStatus.Init)
		{
			if (CheckStateIsAlive())
			{
				if (AzurWorld.Instance.CurWorldId == taskData.lockSceneId && AzurWorld.TaskMgr.GetNowTransTaskId() == taskData.taskId)
				{
					m_status = EStatus.Start;
					if (taskData.lockTime > 0f)
					{
						DoTimeLockStart();
					}
				}
			}
			else if (CheckStateIsFinished())
			{
				m_status = EStatus.End;
			}
		}
		else if (m_status == EStatus.Start)
		{
			if (!CheckStateIsAlive())
			{
				m_status = EStatus.End;
				DoTimeLockEnd();
			}
			if (AzurWorld.TaskMgr.GetNowTransTaskId() == taskData.taskId)
			{
				if (m_isLock)
				{
					return;
				}
				if (AzurWorld.Instance.CurWorldId == taskData.lockSceneId)
				{
					m_isLock = true;
					AzurWorld.WorldElapseMgr.PauseWorld(ETimePauseTypeFlag.Task);
					GameTime.SetTimeOfDay(taskData.lockTime * 100f);
				}
			}
			else
			{
				if (!m_isLock)
				{
					return;
				}
				AzurWorld.WorldElapseMgr.ResumeWorld(ETimePauseTypeFlag.Task);
				m_isLock = false;
			}
			if (CheckStateIsFinished())
			{
				m_status = EStatus.End;
				DoTimeLockEnd();
			}
		}
		else if (m_status == EStatus.End)
		{
			DoTimeLockEnd();
		}
	}

	public override bool IsCanDelete()
	{
		return m_status == EStatus.End;
	}

	public override void ResetObject()
	{
		base.ResetObject();
		GameFlow.flowEvent.Cancel(EGameFlowEvent.CutWorldEnd, OnSceneLoaded);
		GameFlow.flowEvent.Cancel(EGameFlowEvent.TransferSceneEnd, OnSceneLoaded);
		AzurWorld.WorldElapseMgr.ResumeWorld(ETimePauseTypeFlag.Task);
	}

	private void DoTimeLockStart()
	{
		m_isLock = true;
		WorldAdapter.ShowBlackMaskPro(0f, taskData.maskTime, 0.1f);
		GameFlow.flowEvent.Listen(EGameFlowEvent.CutWorldEnd, OnSceneLoaded);
		GameFlow.flowEvent.Listen(EGameFlowEvent.TransferSceneEnd, OnSceneLoaded);
		AzurWorld.WorldElapseMgr.PauseWorld(ETimePauseTypeFlag.Task);
		GameTime.SetTimeOfDay(taskData.lockTime * 100f);
	}

	private void DoTimeLockEnd()
	{
		m_isLock = false;
		GameFlow.flowEvent.Cancel(EGameFlowEvent.CutWorldEnd, OnSceneLoaded);
		GameFlow.flowEvent.Cancel(EGameFlowEvent.TransferSceneEnd, OnSceneLoaded);
		AzurWorld.WorldElapseMgr.ResumeWorld(ETimePauseTypeFlag.Task);
	}

	private void OnSceneLoaded(EGameFlowEvent id, VarList args)
	{
		if (AzurWorld.Instance.CurWorldId == taskData.lockSceneId)
		{
			if (taskData.taskId == AzurWorld.TaskMgr.GetNowTransTaskId())
			{
				m_isLock = true;
				AzurWorld.WorldElapseMgr.PauseWorld(ETimePauseTypeFlag.Task);
				GameTime.SetTimeOfDay(taskData.lockTime * 100f);
			}
		}
		else
		{
			m_isLock = false;
			AzurWorld.WorldElapseMgr.ResumeWorld(ETimePauseTypeFlag.Task);
		}
	}
}
