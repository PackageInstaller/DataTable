using System;
using System.Collections.Generic;
using Lens.Framework;
using Lens.Gameplay.BehaviorTree;

namespace Lens.Gameplay.Modules.BigWorld;

public abstract class DecoratorTask : IBattleTask, ITask, IClass, IDecorator
{
	int ITask.id { get; set; }

	int ITask.parentIndex { get; set; }

	[Obsolete]
	public int childIndex { get; set; }

	public List<ITask> children { get; set; }

	public ETaskResult lastResult { get; set; }

	float ITask.lastExecuteTime { get; set; }

	bool ITask.isReevaluating { get; set; }

	bool ITask.isDisabled { get; set; }

	bool ITask.lastReevaluateResult { get; set; }

	float ITask.lastReevaluateTime { get; set; }

	int[] ITask.abortableSiblings { get; set; }

	string ITask.lastExecuteReason { get; set; }

	ETaskType ITask.taskType
	{
		get
		{
			return ETaskType.Decorator;
		}
		set
		{
		}
	}

	public uint objIndex { get; set; }

	public int version { get; set; }

	public abstract ETaskResult Execute(ETaskResult childResult);

	public virtual void Parse(MyDictionary<string, MyFloat> data)
	{
	}

	public virtual void SharedVariableChanged(string key, MyFloat value)
	{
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
		((ITask)this).lastResult = ETaskResult.None;
	}

	public virtual void OnDrawGizmos()
	{
	}

	public virtual void OnDrawGizmosSelected()
	{
	}
}
