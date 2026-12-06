namespace BehaviorDesigner.Runtime.Tasks.Unity.Math;

[TaskDescription("Performs comparison between two integers: less than, less than or equal to, equal to, not equal to, greater than or equal to, or greater than.")]
[TaskCategory("Math")]
public class UIntComparison : Conditional
{
	public enum Operation
	{
		LessThan,
		LessThanOrEqualTo,
		EqualTo,
		NotEqualTo,
		GreaterThanOrEqualTo,
		GreaterThan
	}

	[Tooltip("The operation to perform")]
	public Operation operation;

	[Tooltip("The first uinteger")]
	public SharedUInt integer1;

	[Tooltip("The second uinteger")]
	public SharedUInt integer2;

	public override TaskStatus OnUpdate()
	{
		switch (operation)
		{
		case Operation.LessThan:
			if (integer1.Value >= integer2.Value)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		case Operation.LessThanOrEqualTo:
			if (integer1.Value > integer2.Value)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		case Operation.EqualTo:
			if (integer1.Value != integer2.Value)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		case Operation.NotEqualTo:
			if (integer1.Value == integer2.Value)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		case Operation.GreaterThanOrEqualTo:
			if (integer1.Value < integer2.Value)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		case Operation.GreaterThan:
			if (integer1.Value <= integer2.Value)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		default:
			return TaskStatus.Failure;
		}
	}

	public override void OnReset()
	{
		operation = Operation.LessThan;
		integer1.Value = 0u;
		integer2.Value = 0u;
	}
}
