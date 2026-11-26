using System.Collections.Generic;
using Lens.Framework;
using Lens.Gameplay.BehaviorTree;

namespace Lens.Gameplay.Modules.BigWorld;

public abstract class LeafTask : IBattleTask, ITask, IClass
{
	public object owner;

	public BehaviorTree tree;

	public int[] abortableSiblings;

	int ITask.id { get; set; }

	int ITask.parentIndex { get; set; }

	int ITask.childIndex { get; set; }

	public List<ITask> children { get; set; }

	ETaskResult ITask.lastResult { get; set; }

	float ITask.lastExecuteTime { get; set; }

	bool ITask.isReevaluating { get; set; }

	bool ITask.isDisabled { get; set; }

	bool ITask.lastReevaluateResult { get; set; }

	float ITask.lastReevaluateTime { get; set; }

	int[] ITask.abortableSiblings { get; set; }

	public string lastExecuteReason { get; set; }

	ETaskType ITask.taskType
	{
		get
		{
			return ETaskType.Leaf;
		}
		set
		{
		}
	}

	public uint objIndex { get; set; }

	public int version { get; set; }

	public abstract ETaskResult Execute(ETaskResult lastResult);

	public virtual void Parse(MyDictionary<string, MyFloat> data)
	{
	}

	public virtual void ParseString(MyDictionary<string, string> data)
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
		((ITask)this).lastResult = ETaskResult.None;
	}

	public virtual void OnDrawGizmos()
	{
	}

	public virtual void OnDrawGizmosSelected()
	{
	}

	protected virtual void UpdateExecutionReason(int index)
	{
	}

	protected void UpdateAIError(EAIErrorCode code)
	{
	}
}
