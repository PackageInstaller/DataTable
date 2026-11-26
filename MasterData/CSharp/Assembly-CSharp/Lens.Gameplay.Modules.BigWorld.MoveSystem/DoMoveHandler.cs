using System;
using System.Collections.Generic;
using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld.MoveSystem;

public class DoMoveHandler : IClass
{
	public bool IsValid;

	public List<SteeringBehavior> behaviors;

	public Timer timer;

	private DoMoveHandlerFactory owner;

	public EventListHandler onKillCB = new EventListHandler();

	public bool CanHandlerAutoFinish { get; private set; } = true;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public List<SteeringBehavior> CreateOrGetNewBehaviors()
	{
		if (behaviors == null)
		{
			behaviors = new List<SteeringBehavior>();
		}
		else
		{
			behaviors.Clear();
		}
		return behaviors;
	}

	public void Init(DoMoveHandlerFactory _owner, List<SteeringBehavior> _behaviors)
	{
		behaviors = _behaviors;
		IsValid = true;
		timer = null;
		owner = _owner;
		CanHandlerAutoFinish = true;
	}

	public SteeringBehavior GetSteeringBehavior<T>() where T : SteeringBehavior
	{
		if (behaviors == null)
		{
			return null;
		}
		foreach (SteeringBehavior behavior in behaviors)
		{
			if (behavior is T)
			{
				return behavior;
			}
		}
		return null;
	}

	public MovePostPipeline GetPostPipeline()
	{
		return owner?.m_system.MMovePipeLine;
	}

	public DoMoveHandler WithTimer(float countDown)
	{
		timer = ClassManager.Get<Timer>();
		timer.countDown = countDown;
		return this;
	}

	public DoMoveHandler WithAutoFinish(bool autoFinish)
	{
		foreach (SteeringBehavior behavior in behaviors)
		{
			behavior.AutoFinish = autoFinish;
		}
		return this;
	}

	public DoMoveHandler WithHandlerAutoFinish(bool autoFinish)
	{
		CanHandlerAutoFinish = autoFinish;
		return this;
	}

	public DoMoveHandler WithOnFinishCallback(Action callback)
	{
		foreach (SteeringBehavior behavior in behaviors)
		{
			behavior.OnStopCallBack = (Action)Delegate.Combine(behavior.OnStopCallBack, callback);
		}
		return this;
	}

	public void WithAngularVelocity(float angularVelocity)
	{
		DoMoveHandlerFactory doMoveHandlerFactory = owner;
		if (doMoveHandlerFactory != null)
		{
			doMoveHandlerFactory.m_system.MMovePipeLine.AngularVelocity = angularVelocity;
		}
	}

	public void WithDirChangeSlerpTime(float dirChangeSlerpTime)
	{
		DoMoveHandlerFactory doMoveHandlerFactory = owner;
		if (doMoveHandlerFactory != null)
		{
			doMoveHandlerFactory.m_system.MMovePipeLine.DirChangeSlerpTime = dirChangeSlerpTime;
		}
	}

	public void WithSpeedAcceleration(float speedAcceleration)
	{
		DoMoveHandlerFactory doMoveHandlerFactory = owner;
		if (doMoveHandlerFactory != null)
		{
			doMoveHandlerFactory.m_system.MMovePipeLine.SpeedAcceleration = speedAcceleration;
		}
	}

	public void SetPipelineParam<T>(string name, T value)
	{
		owner?.m_system.MMovePipeLine.SetPipeLineParam(name, value);
	}

	public T GetPipelineParam<T>(string name)
	{
		DoMoveHandlerFactory doMoveHandlerFactory = owner;
		if (doMoveHandlerFactory != null)
		{
			return doMoveHandlerFactory.m_system.MMovePipeLine.GetPipeLineparam<T>(name);
		}
		return default;
	}

	public bool IsFinish()
	{
		bool flag = false;
		bool flag2 = true;
		for (int i = 0; i < behaviors.Count; i++)
		{
			SteeringBehavior steeringBehavior = behaviors.get_Item(i);
			if (steeringBehavior.AutoFinish && steeringBehavior.IsFinished())
			{
				flag = true;
			}
			if (steeringBehavior.Enabled)
			{
				flag2 = false;
			}
		}
		return flag | flag2;
	}

	public void Kill()
	{
		if (IsValid)
		{
			onKillCB?.Invoke();
			owner.Stop(this);
		}
	}

	public void OnReset()
	{
		IsValid = false;
		foreach (SteeringBehavior behavior in behaviors)
		{
			ClassManager.Free(behavior);
		}
		behaviors.Clear();
		if (timer != null)
		{
			ClassManager.Free(timer);
		}
		owner = null;
		CanHandlerAutoFinish = true;
		onKillCB.Clear();
	}
}
