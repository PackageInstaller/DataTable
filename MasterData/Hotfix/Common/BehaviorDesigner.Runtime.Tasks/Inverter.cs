namespace BehaviorDesigner.Runtime.Tasks;

[TaskDescription("The inverter task will invert the return value of the child task after it has finished executing. If the child returns success, the inverter task will return failure. If the child returns failure, the inverter task will return success.")]
[TaskIcon("{SkinColor}InverterIcon.png")]
public class Inverter : Decorator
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
		return status switch
		{
			TaskStatus.Success => TaskStatus.Failure, 
			TaskStatus.Failure => TaskStatus.Success, 
			_ => status, 
		};
	}

	public override void OnEnd()
	{
		executionStatus = TaskStatus.Inactive;
	}

	public Inverter()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
	}
}
