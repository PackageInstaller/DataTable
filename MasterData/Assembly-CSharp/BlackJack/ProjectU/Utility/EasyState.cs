using System;

namespace BlackJack.ProjectU.Utility;

public class EasyState
{
	public Action onEnterEvent;

	public Action onUpdateEvent;

	public Action onExitEvent;

	public EasyState(Action p1, Action p2, Action p3)
	{
		onEnterEvent = p1;
		onUpdateEvent = p2;
		onExitEvent = p3;
	}

	public EasyState()
	{
	}

	public virtual void OnInit()
	{
	}

	public virtual void OnEnter()
	{
		if (onEnterEvent != null)
		{
			onEnterEvent();
		}
	}

	public virtual void OnUpdate()
	{
		if (onUpdateEvent != null)
		{
			onUpdateEvent();
		}
	}

	public virtual void OnExit()
	{
		if (onExitEvent != null)
		{
			onExitEvent();
		}
	}
}
