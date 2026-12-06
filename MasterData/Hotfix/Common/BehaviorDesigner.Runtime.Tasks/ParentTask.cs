using System.Collections.Generic;

namespace BehaviorDesigner.Runtime.Tasks;

public abstract class ParentTask : BehaviorTree.Task
{
	[SerializedField]
	protected List<BehaviorTree.Task> children;

	public List<BehaviorTree.Task> Children
	{
		get
		{
			return children;
		}
		private set
		{
			children = value;
		}
	}

	public virtual int MaxChildren()
	{
		return int.MaxValue;
	}

	public virtual bool CanRunParallelChildren()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public virtual int CurrentChildIndex()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public virtual bool CanExecute()
	{
		/*Error: Unknown opcode: 0x24*/;
	}

	public virtual TaskStatus Decorate(TaskStatus status)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public virtual bool CanReevaluate()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public virtual void OnChildExecuted(TaskStatus childStatus)
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	public virtual void OnChildExecuted(int childIndex, TaskStatus childStatus)
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	public virtual void OnChildStarted()
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	public virtual void OnChildStarted(int childIndex)
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	public virtual TaskStatus OverrideStatus(TaskStatus status)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public virtual TaskStatus OverrideStatus()
	{
		return TaskStatus.Running;
	}

	public virtual void OnConditionalAbort(int childIndex)
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	public override float GetUtility()
	{
		float num = 0f;
		if (children != null)
		{
			for (int i = 0; i < children.Count; i++)
			{
				if (children.get_Item(i) != null && !children.get_Item(i).Disabled)
				{
					num += children.get_Item(i).GetUtility();
				}
			}
		}
		return num;
	}

	public override void OnDrawGizmos()
	{
		if (children == null)
		{
			return;
		}
		for (int i = 0; i < children.Count; i++)
		{
			if (children.get_Item(i) != null && !children.get_Item(i).Disabled)
			{
				children.get_Item(i).OnDrawGizmos();
			}
		}
	}

	public ParentTask AddChild(BehaviorTree.Task child)
	{
		if (children == null)
		{
			children = new List<BehaviorTree.Task>();
		}
		children.Add(child);
		return this;
	}

	public void InsertChild(BehaviorTree.Task child, int index)
	{
		if (children == null)
		{
			children = new List<BehaviorTree.Task>();
		}
		children.Insert(index, child);
	}

	public void ReplaceAddChild(BehaviorTree.Task child, int index)
	{
		if (children != null && index < children.Count)
		{
			children.set_Item(index, child);
		}
		else
		{
			AddChild(child);
		}
	}
}
