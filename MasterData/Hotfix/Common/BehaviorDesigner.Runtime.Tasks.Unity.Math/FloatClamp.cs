namespace BehaviorDesigner.Runtime.Tasks.Unity.Math;

[TaskDescription("Clamps the float between two values.")]
[TaskCategory("Math")]
public class FloatClamp : Action
{
	[Tooltip("The float to clamp")]
	public SharedFloat floatVariable;

	[Tooltip("The maximum value of the float")]
	public SharedFloat minValue;

	[Tooltip("The maximum value of the float")]
	public SharedFloat maxValue;

	public override TaskStatus OnUpdate()
	{
		floatVariable.Value = CGEMHMDNGBH.LACLIAFNBKE(floatVariable.Value, minValue.Value, maxValue.Value);
		return TaskStatus.Success;
	}

	public override void OnReset()
	{
		floatVariable = (minValue = (maxValue = 0f));
	}
}
