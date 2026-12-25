using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public class DialogUITaskUIProcess : UIProcess
{
	private readonly UITaskBase m_owner;

	private readonly int m_dialogId;

	private readonly DialogCallType m_callType;

	private readonly Action<int> m_onDialogEnd;

	private readonly bool m_fireEndEventOnPanelPreClose;

	private readonly List<int> m_ignoreOptionIndexList;

	public DialogUITaskUIProcess(UITaskBase p1, int p2, DialogCallType p3, Action<int> p4, bool p5, List<int> p6, ProcessExecMode p7)
		: base(p7)
	{
		m_owner = p1;
		m_dialogId = p2;
		m_callType = p3;
		m_onDialogEnd = p4;
		m_fireEndEventOnPanelPreClose = p5;
		m_ignoreOptionIndexList = p6;
	}

	protected override void OnStart()
	{
		if (!IsOwnerRunning())
		{
			OnStop(StopOption.Cancel);
			base.OnStart();
			return;
		}
		if (m_dialogId <= 0)
		{
			OnStop(StopOption.Complete);
			base.OnStart();
			return;
		}
		if (DialogUITask.StartDialogUITaskWithEndReason(m_dialogId, m_callType, OnDialogEnd, m_fireEndEventOnPanelPreClose, m_ignoreOptionIndexList) == null)
		{
			OnStop(StopOption.Cancel);
		}
		base.OnStart();
	}

	private void OnDialogEnd(int p1, DialogEndReason p2)
	{
		if (m_state == UIProcessState.Started)
		{
			if (p2 == DialogEndReason.Interrupted)
			{
				OnStop(StopOption.Cancel);
				return;
			}
			if (!IsOwnerRunning())
			{
				OnStop(StopOption.Cancel);
				return;
			}
			m_onDialogEnd?.Invoke(p1);
			OnStop(StopOption.Complete);
		}
	}

	private bool IsOwnerRunning()
	{
		if (m_owner != null)
		{
			return m_owner.State == Task.TaskState.Running;
		}
		return true;
	}
}
