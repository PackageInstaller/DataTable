namespace BehaviorDesigner.Runtime.Tasks;

[TaskIcon("{SkinColor}ReturnSuccessIcon.png")]
[TaskDescription("The return success task will always return success except when the child task is running.")]
public class ReturnSuccess : Decorator
{
	private TaskStatus executionStatus;

	public override bool CanExecute()
	{
		if (executionStatus != TaskStatus.Inactive)
		{
			return executionStatus == TaskStatus.Running;
		}
		return true;
	}

	public override void OnChildExecuted(TaskStatus childStatus)
	{
		executionStatus = childStatus;
	}

	public override TaskStatus Decorate(TaskStatus status)
	{
		if (status == TaskStatus.Failure)
		{
			return TaskStatus.Success;
		}
		return status;
	}

	public override void OnEnd()
	{
		executionStatus = TaskStatus.Inactive;
	}

	public ReturnSuccess()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
	}
}
