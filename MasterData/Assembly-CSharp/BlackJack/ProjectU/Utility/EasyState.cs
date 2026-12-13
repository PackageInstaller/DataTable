using System;

namespace BlackJack.ProjectU.Utility;

public class EasyState
{
	public Action onEnterEvent;

	public Action onUpdateEvent;

	public Action onExitEvent;

	public EasyState(Action _1, Action _1, Action _1)
	{
		onEnterEvent = _1;
		onUpdateEvent = _1;
		onExitEvent = _1;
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
