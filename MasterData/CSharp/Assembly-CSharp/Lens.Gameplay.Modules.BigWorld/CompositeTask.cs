using System.Collections.Generic;
using Lens.Framework;
using Lens.Gameplay.BehaviorTree;

namespace Lens.Gameplay.Modules.BigWorld;

public abstract class CompositeTask : IBattleTask, ITask, IClass, IComposite
{
	public int childIndex { get; set; }

	public List<ITask> children { get; set; }

	public int[] tasks { get; set; }

	public bool isRunning { get; set; }

	public ETaskResult lastResult { get; set; }

	public ECompositeAbortType abortType { get; set; }

	int ITask.id { get; set; }

	int ITask.parentIndex { get; set; }

	float ITask.lastExecuteTime { get; set; }

	float ITask.lastReevaluateTime { get; set; }

	bool ITask.isReevaluating { get; set; }

	bool ITask.lastReevaluateResult { get; set; }

	bool ITask.isDisabled { get; set; }

	int[] ITask.abortableSiblings { get; set; }

	string ITask.lastExecuteReason { get; set; }

	ETaskType ITask.taskType
	{
		get
		{
			return ETaskType.Composite;
		}
		set
		{
		}
	}

	public uint objIndex { get; set; }

	public int version { get; set; }

	public virtual void Parse(MyDictionary<string, MyFloat> data)
	{
	}

	public abstract ETaskResult Execute(ETaskResult childResult);

	public abstract bool MoveNext();

	public virtual bool CanRunParallelChildren()
	{
		return false;
	}

	public virtual void OnEnter()
	{
	}

	public virtual void OnFinish()
	{
	}

	public virtual void OnReset()
	{
		children.Clear();
		lastResult = ETaskResult.None;
	}
}
