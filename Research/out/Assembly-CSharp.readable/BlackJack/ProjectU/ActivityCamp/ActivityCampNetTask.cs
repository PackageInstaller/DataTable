using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.ActivityCamp;

public class ActivityCampNetTask
{
	private ActivityCampPlayStageSendTransactionTask m_TaskStagesend;

	private ActivityCampOpeSendTransactionTask m_TaskOpesend;

	private Action<int, int> StageResultProc;

	private Action<int, int, int, sbyte, List<BagItem>> OpeSendResultProc;

	public bool IsBlocking
	{
		get
		{
			if (m_TaskOpesend == null || (m_TaskOpesend.State != Task.TaskState.Running && m_TaskOpesend.State != Task.TaskState.Paused))
			{
				if (m_TaskStagesend != null)
				{
					if (m_TaskStagesend.State != Task.TaskState.Running)
					{
						return m_TaskStagesend.State == Task.TaskState.Paused;
					}
					return true;
				}
				return false;
			}
			return true;
		}
	}

	public void SetStageSendResult(Action<int, int> p1)
	{
		StageResultProc = p1;
	}

	public void SetOpeSendResult(Action<int, int, int, sbyte, List<BagItem>> p1)
	{
		OpeSendResultProc = p1;
	}

	public void ClearResultProc()
	{
		StageResultProc = null;
		OpeSendResultProc = null;
	}

	public bool SendOpe(int p1, int p2, int p3 = -1)
	{
		if (IsBlocking)
		{
			return false;
		}
		m_TaskOpesend = new ActivityCampOpeSendTransactionTask(p1, p2, p3);
		m_TaskOpesend.ProcessResult = OpeSendResultProc;
		return m_TaskOpesend.Start();
	}

	public bool SendStage(int p1)
	{
		if (IsBlocking)
		{
			return false;
		}
		m_TaskStagesend = new ActivityCampPlayStageSendTransactionTask(p1);
		m_TaskStagesend.ProcessResult = StageResultProc;
		return m_TaskStagesend.Start();
	}
}
