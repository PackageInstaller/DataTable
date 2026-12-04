using System;

namespace BoBo.CharacterControllerFramework.GameplayTasks;

public class GameplayTask : IGameplayTaskOwnerInterface, IDisposable
{
	public delegate void GenericGameplayTaskDelegate();

	private IGameplayTaskOwnerInterface TaskOwner;

	protected GameplayTasksComponent TasksComponent;

	protected uint Priority;

	protected bool bOwnedByTasksComponent;

	private EGameplayTaskState TaskState;

	public GameplayTask()
	{
		bOwnedByTasksComponent = false;
		TaskState = EGameplayTaskState.Uninitialized;
		Priority = FGameplayTasks.DefaultPriority;
	}

	public void ReadyForActivation()
	{
		if ((bool)TasksComponent)
		{
			PerformActivation();
		}
		else
		{
			EndTask();
		}
	}

	protected virtual void Activate()
	{
	}

	public GameplayTasksComponent GetGameplayTasksComponent(GameplayTask Task)
	{
		return TasksComponent;
	}

	public void OnGameplayTaskInitialized(GameplayTask Task)
	{
	}

	protected void InitTask(IGameplayTaskOwnerInterface InTaskOwner, uint InPriority)
	{
		Priority = InPriority;
		TaskOwner = InTaskOwner;
		TaskState = EGameplayTaskState.AwaitingActivation;
		InTaskOwner.OnGameplayTaskInitialized(this);
		GameplayTasksComponent gameplayTasksComponent = (TasksComponent = InTaskOwner.GetGameplayTasksComponent(this));
		bOwnedByTasksComponent = TaskOwner == gameplayTasksComponent;
		if ((bool)gameplayTasksComponent && !bOwnedByTasksComponent)
		{
			gameplayTasksComponent.OnGameplayTaskInitialized(this);
		}
	}

	protected virtual void OnDestroy(bool bInOwnerFinished)
	{
		TaskState = EGameplayTaskState.Finished;
		if ((bool)TasksComponent)
		{
			TasksComponent.OnGameplayTaskActivated(this);
		}
		Dispose();
	}

	public virtual void Dispose()
	{
	}

	protected virtual void Pause()
	{
	}

	protected virtual void Resume()
	{
	}

	public static T NewTask<T>(IGameplayTaskOwnerInterface TaskOwner) where T : GameplayTask, new()
	{
		if (TaskOwner == null)
		{
			return null;
		}
		T val = new T();
		val.InitTask(TaskOwner, TaskOwner.GetGameplayTaskDefaultPriority());
		return val;
	}

	private void PerformActivation()
	{
		if (TaskState != EGameplayTaskState.Active)
		{
			TaskState = EGameplayTaskState.Active;
			Activate();
			if (!IsFinished())
			{
				TasksComponent.OnGameplayTaskActivated(this);
			}
		}
	}

	private bool IsFinished()
	{
		return TaskState == EGameplayTaskState.Finished;
	}

	public void EndTask()
	{
		if (TaskState != EGameplayTaskState.Finished)
		{
			OnDestroy(bInOwnerFinished: false);
		}
	}

	public virtual void ExternalConfirm(bool bEndTask)
	{
		if (bEndTask)
		{
			EndTask();
		}
	}

	public virtual void ExternalCancel()
	{
		EndTask();
	}
}
