using System.Collections.Generic;

namespace Azur.Gameplay.Task;

public abstract class ChainState
{
	public ChainState nextState;

	public virtual void OnEnter()
	{
	}

	public virtual ChainState SetNext(ChainState chainState)
	{
		nextState = chainState;
		return nextState;
	}

	public virtual void UpdateChainData(ITaskAnimationHandler taskCell, Dictionary<int, TaskTargetChangeType> index2TaskDetailState, TaskChangeStateType changeStateType, int taskId, int nodeId)
	{
	}

	public virtual void OnExit()
	{
	}

	public virtual void OnExecute(TaskAnimType LastTaskAnimType = TaskAnimType.None, TaskAnimState LastTaskAnimState = TaskAnimState.None)
	{
	}
}
