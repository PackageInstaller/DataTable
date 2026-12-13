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

	public DialogUITaskUIProcess(UITaskBase _1, int _1, DialogCallType _1, Action<int> _1, bool _1, List<int> _1, ProcessExecMode _1)
		: base(_1)
	{
		m_owner = _1;
		m_dialogId = _1;
		m_callType = _1;
		m_onDialogEnd = _1;
		m_fireEndEventOnPanelPreClose = _1;
		m_ignoreOptionIndexList = _1;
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

	private void OnDialogEnd(int _1, DialogEndReason _1)
	{
		if (m_state == UIProcessState.Started)
		{
			if (_1 == DialogEndReason.Interrupted)
			{
				OnStop(StopOption.Cancel);
				return;
			}
			if (!IsOwnerRunning())
			{
				OnStop(StopOption.Cancel);
				return;
			}
			m_onDialogEnd?.Invoke(_1);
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
