using System;

namespace Azur.Gameplay.World.WorldInteract;

public class CommonInOutAction : WorldInteractActionBase
{
	private Action m_EnterAction;

	private Action m_LeaveAction;

	internal void SetEnterAction(Action action)
	{
		m_EnterAction = action;
	}

	internal void SetLeaveAction(Action action)
	{
		m_LeaveAction = action;
	}

	internal void ClearEnterAction()
	{
		m_EnterAction = null;
	}

	internal void ClearLeaveAction()
	{
		m_LeaveAction = null;
	}

	protected override void OnTriggerInteract(WorldInteractActionInvoker.InteractReason reason)
	{
		switch (reason)
		{
		case WorldInteractActionInvoker.InteractReason.Enter:
			m_EnterAction?.Invoke();
			break;
		case WorldInteractActionInvoker.InteractReason.Leave:
			m_LeaveAction?.Invoke();
			break;
		}
	}

	protected override void OnDestroy()
	{
		m_EnterAction = null;
		m_LeaveAction = null;
		base.OnDestroy();
	}
}
