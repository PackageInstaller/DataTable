namespace BehaviorDesigner.Runtime.Tasks.Unity.Math;

[TaskDescription("Lerp the angle by an amount.")]
[TaskCategory("Math")]
public class LerpAngle : Action
{
	[Tooltip("The from value")]
	public SharedFloat fromValue;

	[Tooltip("The to value")]
	public SharedFloat toValue;

	[Tooltip("The amount to lerp")]
	public SharedFloat lerpAmount;

	[Tooltip("The lerp resut")]
	[RequiredField]
	public SharedFloat storeResult;

	public override TaskStatus OnUpdate()
	{
		storeResult.Value = CGEMHMDNGBH.JEOBKFAMKAP(fromValue.Value, toValue.Value, lerpAmount.Value);
		return TaskStatus.Success;
	}

	public override void OnReset()
	{
		fromValue = (toValue = (lerpAmount = (storeResult = 0f)));
	}
}
