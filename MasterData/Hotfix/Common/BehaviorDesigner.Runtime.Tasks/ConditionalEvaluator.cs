namespace BehaviorDesigner.Runtime.Tasks;

[TaskIcon("{SkinColor}ConditionalEvaluatorIcon.png")]
[TaskDescription("Evaluates the specified conditional task. If the conditional task returns success then the child task is run and the child status is returned. If the conditional task does not return success then the child task is not run and a failure status is immediately returned.")]
public class ConditionalEvaluator : Decorator
{
	[Tooltip("Should the conditional task be reevaluated every tick?")]
	public SharedBool reevaluate;

	[InspectTask]
	[Tooltip("The conditional task to evaluate")]
	public Conditional conditionalTask;

	private TaskStatus executionStatus;

	private bool checkConditionalTask = true;

	private bool conditionalTaskFailed;

	public override void OnAwake()
	{
		if (conditionalTask != null)
		{
			conditionalTask.Owner = Owner;
			conditionalTask.OnAwake();
		}
	}

	public override void OnStart()
	{
		if (conditionalTask != null)
		{
			conditionalTask.OnStart();
		}
	}

	public override void OnBehaviorRestart()
	{
		base.OnBehaviorRestart();
		conditionalTask?.OnBehaviorRestart();
	}

	public override void OnBehaviorComplete()
	{
		base.OnBehaviorComplete();
		conditionalTask?.OnBehaviorComplete();
	}

	public override bool CanExecute()
	{
		if (checkConditionalTask)
		{
			checkConditionalTask = false;
			OnUpdate();
		}
		if (conditionalTaskFailed)
		{
			return false;
		}
		if (executionStatus != TaskStatus.Inactive)
		{
			return executionStatus == TaskStatus.Running;
		}
		return true;
	}

	public override bool CanReevaluate()
	{
		return reevaluate.Value;
	}

	public override TaskStatus OnUpdate()
	{
		TaskStatus taskStatus = TaskStatus.Failure;
		if (conditionalTask != null)
		{
			taskStatus = conditionalTask.OnUpdate();
		}
		conditionalTaskFailed = TaskStatus.Failure == taskStatus;
		return taskStatus;
	}

	public override void OnChildExecuted(TaskStatus childStatus)
	{
		executionStatus = childStatus;
	}

	public override TaskStatus OverrideStatus()
	{
		/*Error: Unknown opcode: 0x24*/;
	}

	public override TaskStatus OverrideStatus(TaskStatus status)
	{
		if (conditionalTaskFailed)
		{
			return TaskStatus.Failure;
		}
		return status;
	}

	public override void OnEnd()
	{
		executionStatus = TaskStatus.Inactive;
		checkConditionalTask = true;
		conditionalTaskFailed = false;
		if (conditionalTask != null)
		{
			conditionalTask.OnEnd();
		}
	}

	public override void OnReset()
	{
		conditionalTask = null;
	}
}
