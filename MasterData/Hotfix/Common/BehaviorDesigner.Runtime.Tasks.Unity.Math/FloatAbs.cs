namespace BehaviorDesigner.Runtime.Tasks.Unity.Math;

[TaskCategory("Math")]
[TaskDescription("Stores the absolute value of the float.")]
public class FloatAbs : Action
{
	[Tooltip("The float to return the absolute value of")]
	public SharedFloat floatVariable;

	public override TaskStatus OnUpdate()
	{
		floatVariable.Value = CGEMHMDNGBH.GILFOBPFLDA(floatVariable.Value);
		return TaskStatus.Success;
	}

	public override void OnReset()
	{
		floatVariable = 0f;
	}
}
