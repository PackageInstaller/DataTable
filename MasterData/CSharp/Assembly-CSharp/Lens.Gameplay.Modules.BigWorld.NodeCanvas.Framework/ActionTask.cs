using System;
using System.Collections;
using Azur.Gameplay.Core.GameCoroutine;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Services;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

public abstract class ActionTask<T> : ActionTask where T : class
{
	public sealed override Type agentType => typeof(T);

	public new T agent => base.agent as T;
}
public abstract class ActionTask : Task
{
	private Status status = Status.Resting;

	private float timeStarted;

	private bool latch;

	public float elapsedTime
	{
		get
		{
			if (!isRunning)
			{
				return 0f;
			}
			return ownerSystem.elapsedTime - timeStarted;
		}
	}

	public float deltaTime
	{
		get
		{
			if (!isRunning)
			{
				return 0f;
			}
			return ownerSystem.deltaTime;
		}
	}

	public bool isRunning => status == Status.Running;

	public bool isPaused { get; private set; }

	public void ExecuteIndependent(Component agent, IBlackboard blackboard, Action<Status> callback)
	{
		if (!isRunning)
		{
			CoroutineManager.Start(IndependentActionUpdater(agent, blackboard, callback));
		}
	}

	private IEnumerator IndependentActionUpdater(Component agent, IBlackboard blackboard, Action<Status> callback)
	{
		while (Execute(agent, blackboard) == Status.Running)
		{
			yield return null;
		}
		callback?.Invoke(status);
	}

	public Status Execute(Component agent, IBlackboard blackboard)
	{
		if (!isUserEnabled)
		{
			return Status.Optional;
		}
		if (isPaused)
		{
			OnResume();
		}
		isPaused = false;
		if (status == Status.Running)
		{
			OnUpdate();
			latch = false;
			return status;
		}
		if (latch)
		{
			latch = false;
			return status;
		}
		if (!Set(agent, blackboard))
		{
			latch = false;
			return Status.Failure;
		}
		timeStarted = ownerSystem.elapsedTime;
		status = Status.Running;
		OnExecute();
		if (status == Status.Running)
		{
			OnUpdate();
		}
		latch = false;
		return status;
	}

	public void EndAction()
	{
		EndAction(success: true);
	}

	public void EndAction(bool success)
	{
		EndAction((bool?)success);
	}

	public void EndAction(bool? success)
	{
		if (status != Status.Running)
		{
			if (!success.HasValue)
			{
				latch = false;
			}
			return;
		}
		latch = (success.HasValue ? true : false);
		isPaused = false;
		status = ((!success.HasValue) ? Status.Resting : ((success == true) ? Status.Success : Status.Failure));
		try
		{
			OnStop(!success.HasValue);
		}
		catch (Exception exception)
		{
			Lens.Gameplay.Modules.BigWorld.CanvasCore.Services.Logger.LogException(exception, "Execution", this);
		}
	}

	public void Pause()
	{
		if (status == Status.Running)
		{
			isPaused = true;
			OnPause();
		}
	}

	protected virtual void OnExecute()
	{
	}

	protected virtual void OnUpdate()
	{
	}

	protected virtual void OnStop(bool interrupted)
	{
		OnStop();
	}

	protected virtual void OnStop()
	{
	}

	protected virtual void OnPause()
	{
	}

	protected virtual void OnResume()
	{
	}

	[Obsolete("Use 'Execute'")]
	public Status ExecuteAction(Component agent, IBlackboard blackboard)
	{
		return Execute(agent, blackboard);
	}
}
