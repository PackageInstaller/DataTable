namespace BehaviorDesigner.Runtime.Tasks;

[TaskDescription("Similar to the sequence task, the parallel task will run each child task until a child task returns failure. The difference is that the parallel task will run all of its children tasks simultaneously versus running each task one at a time. Like the sequence class, the parallel task will return success once all of its children tasks have return success. If one tasks returns failure the parallel task will end all of the child tasks and return failure.")]
[TaskIcon("{SkinColor}ParallelIcon.png")]
public class Parallel : Composite
{
	private int currentChildIndex;

	private TaskStatus[] executionStatus;

	public override void OnAwake()
	{
		executionStatus = new TaskStatus[children.Count];
	}

	public override void OnChildStarted(int childIndex)
	{
		currentChildIndex++;
		executionStatus[childIndex] = TaskStatus.Running;
	}

	public override bool CanRunParallelChildren()
	{
		/*Error: Unknown opcode: 0x24*/;
	}

	public override int CurrentChildIndex()
	{
		return currentChildIndex;
	}

	public override bool CanExecute()
	{
		return currentChildIndex < children.Count;
	}

	public override void OnChildExecuted(int childIndex, TaskStatus childStatus)
	{
		executionStatus[childIndex] = childStatus;
	}

	public override TaskStatus OverrideStatus(TaskStatus status)
	{
		bool flag = true;
		for (int i = 0; i < executionStatus.Length; i++)
		{
			if (executionStatus[i] == TaskStatus.Running)
			{
				flag = false;
			}
			else if (executionStatus[i] == TaskStatus.Failure)
			{
				return TaskStatus.Failure;
			}
		}
		if (!flag)
		{
			return TaskStatus.Running;
		}
		return TaskStatus.Success;
	}

	public override void OnConditionalAbort(int childIndex)
	{
		currentChildIndex = 0;
		for (int i = 0; i < executionStatus.Length; i++)
		{
			executionStatus[i] = TaskStatus.Inactive;
		}
	}

	public override void OnEnd()
	{
		for (int i = 0; i < executionStatus.Length; i++)
		{
			executionStatus[i] = TaskStatus.Inactive;
		}
		currentChildIndex = 0;
	}

	public Parallel()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (-1 < 53)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}
}
