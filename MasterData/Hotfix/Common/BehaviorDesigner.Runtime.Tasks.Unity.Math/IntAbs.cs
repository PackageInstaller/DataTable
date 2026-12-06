namespace BehaviorDesigner.Runtime.Tasks.Unity.Math;

[TaskDescription("Stores the absolute value of the int.")]
[TaskCategory("Math")]
public class IntAbs : Action
{
	[Tooltip("The int to return the absolute value of")]
	public SharedInt intVariable;

	public override TaskStatus OnUpdate()
	{
		intVariable.Value = CGEMHMDNGBH.GILFOBPFLDA(intVariable.Value);
		return TaskStatus.Success;
	}

	public override void OnReset()
	{
		intVariable = 0;
	}
}
