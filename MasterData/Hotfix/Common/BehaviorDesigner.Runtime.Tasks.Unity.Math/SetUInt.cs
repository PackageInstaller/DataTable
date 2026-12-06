namespace BehaviorDesigner.Runtime.Tasks.Unity.Math;

[TaskCategory("Math")]
[TaskDescription("Sets an uint value")]
public class SetUInt : Action
{
	[Tooltip("The uint value to set")]
	public SharedUInt intValue;

	[Tooltip("The variable to store the result")]
	public SharedUInt storeResult;

	public override TaskStatus OnUpdate()
	{
		storeResult.Value = intValue.Value;
		return TaskStatus.Success;
	}

	public override void OnReset()
	{
		intValue.Value = 0u;
		storeResult.Value = 0u;
	}
}
