namespace BehaviorDesigner.Runtime.Tasks;

[TaskIcon("{SkinColor}UntilFailureIcon.png")]
[TaskDescription("The until failure task will keep executing its child task until the child task returns failure.")]
public class UntilFailure : Decorator
{
	private TaskStatus executionStatus;

	public override bool CanExecute()
	{
		if (executionStatus != TaskStatus.Success)
		{
			return executionStatus == TaskStatus.Inactive;
		}
		return true;
	}

	public override void OnChildExecuted(TaskStatus childStatus)
	{
		executionStatus = childStatus;
	}

	public override void OnEnd()
	{
		executionStatus = TaskStatus.Inactive;
	}

	public UntilFailure()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
	}
}
