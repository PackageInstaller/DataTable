namespace BehaviorDesigner.Runtime.Tasks;

[TaskDescription("The return failure task will always return failure except when the child task is running.")]
[TaskIcon("{SkinColor}ReturnFailureIcon.png")]
public class ReturnFailure : Decorator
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
		if (status == TaskStatus.Success)
		{
			return TaskStatus.Failure;
		}
		return status;
	}

	public override void OnEnd()
	{
		executionStatus = TaskStatus.Inactive;
	}

	public ReturnFailure()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
	}
}
