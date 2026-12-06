namespace BehaviorDesigner.Runtime.Tasks.Unity.Math;

[TaskDescription("Lerp the float by an amount.")]
[TaskCategory("Math")]
public class Lerp : Action
{
	[Tooltip("The from value")]
	public SharedFloat fromValue;

	[Tooltip("The to value")]
	public SharedFloat toValue;

	[Tooltip("The amount to lerp")]
	public SharedFloat lerpAmount;

	[RequiredField]
	[Tooltip("The lerp resut")]
	public SharedFloat storeResult;

	public override TaskStatus OnUpdate()
	{
		storeResult.Value = CGEMHMDNGBH.AFNKAFAGNIB(fromValue.Value, toValue.Value, lerpAmount.Value);
		return TaskStatus.Success;
	}

	public override void OnReset()
	{
		fromValue = (toValue = (lerpAmount = (storeResult = 0f)));
	}
}
