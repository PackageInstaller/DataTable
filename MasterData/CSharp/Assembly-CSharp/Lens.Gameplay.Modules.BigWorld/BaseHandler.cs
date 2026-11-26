using System;
using System.Collections.Generic;
using Azur.Core.MMap;
using Lens.Framework;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using XLua;

namespace Lens.Gameplay.Modules.BigWorld;

public class BaseHandler : IClass
{
	public delegate bool CustomElementExecuteDelegate(IElement element);

	[BlackList]
	public Action<bool, PreciseCollisionType, MyVector3, int> materialColorHandler;

	public Action<CameraShakeData, MyFloat> shakerHandler;

	public Action<List<MyVector3>, List<MyVector3>, List<MyVector3>, MyFloat, int> customShakerHandler;

	public Action moveHandler;

	public Action checkMoveTarget;

	public Action setPreVelocityHandler;

	public EventListHandler<int> stateChange = new EventListHandler<int>();

	public EventListHandler<EEntityAliveState> aliveStateChangeHandler;

	public Action<int, MyFloat, bool> lookAtHandle;

	public EventListHandler<EUIEventType, BaseEventArgs> uiEventHandler;

	public EventListHandler<EBoardCastEventType, int> boardCastEventHandler;

	public EventListHandler<EBoardCastEventType, ConfigBoardCastBehaviorData> boardCastEventPerfectHandler;

	public CustomElementExecuteDelegate customElementExecuteRuleHandler;

	public Action<EAnimationType> enterStateHandler;

	public Action<EAnimationType> exitStateHandler;

	public EventListHandler<int, StateNotifyType, string> animatorStateChangeHandler;

	public EventListHandler<EFsmStateType, EFsmStateType> onFsmStateChange;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public BaseHandler()
	{
		stateChange = new EventListHandler<int>();
		onFsmStateChange = new EventListHandler<EFsmStateType, EFsmStateType>();
		animatorStateChangeHandler = new EventListHandler<int, StateNotifyType, string>();
		uiEventHandler = new EventListHandler<EUIEventType, BaseEventArgs>();
		boardCastEventHandler = new EventListHandler<EBoardCastEventType, int>();
		boardCastEventPerfectHandler = new EventListHandler<EBoardCastEventType, ConfigBoardCastBehaviorData>();
		aliveStateChangeHandler = new EventListHandler<EEntityAliveState>();
	}

	public void AddUIEventHandler(Action<EUIEventType, BaseEventArgs> item)
	{
		uiEventHandler.Add(item);
	}

	public void RemoveUIEventHandler(Action<EUIEventType, BaseEventArgs> item)
	{
		uiEventHandler.Remove(item);
	}

	public void AddEnterStateHandler(Action<EAnimationType> handler)
	{
		enterStateHandler = (Action<EAnimationType>)Delegate.Combine(enterStateHandler, handler);
	}

	public void RemoveEnterStateHandler(Action<EAnimationType> handler)
	{
		enterStateHandler = (Action<EAnimationType>)Delegate.Remove(enterStateHandler, handler);
	}

	public void AddExitStateHandler(Action<EAnimationType> handler)
	{
		exitStateHandler = (Action<EAnimationType>)Delegate.Combine(exitStateHandler, handler);
	}

	public void RemoveExitStateHandler(Action<EAnimationType> handler)
	{
		exitStateHandler = (Action<EAnimationType>)Delegate.Remove(exitStateHandler, handler);
	}

	public virtual void OnReset()
	{
		stateChange.Clear();
		uiEventHandler.Clear();
		materialColorHandler = null;
		shakerHandler = null;
		moveHandler = null;
		setPreVelocityHandler = null;
		checkMoveTarget = null;
		lookAtHandle = null;
		customElementExecuteRuleHandler = null;
		onFsmStateChange.Clear();
		animatorStateChangeHandler.Clear();
		boardCastEventHandler.Clear();
		boardCastEventPerfectHandler.Clear();
		if (Macro.SKILL_OPT_VALUE)
		{
			customShakerHandler = null;
			enterStateHandler = null;
			exitStateHandler = null;
			aliveStateChangeHandler.Clear();
		}
	}
}
