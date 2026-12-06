namespace BehaviorDesigner.Runtime.Tasks.Unity.Math;

[TaskDescription("Performs a math operation on two Uints: Add, Subtract, Multiply, Divide, Min, or Max.")]
[TaskCategory("Math")]
public class UintOperator : Action
{
	public enum Operation
	{
		Add,
		Subtract,
		Multiply,
		Divide,
		Min,
		Max,
		Modulo
	}

	[Tooltip("The first unsigned integer")]
	public SharedUInt uint1;

	[Tooltip("The second unsigned integer")]
	public SharedUInt uint2;

	[Tooltip("The unsigned integer variable to store the result")]
	public SharedUInt storeResult;

	[Tooltip("The operation to perform")]
	public Operation operation;

	public override TaskStatus OnUpdate()
	{
		if (uint1.IsNone || uint2.IsNone || storeResult.IsNone)
		{
			return TaskStatus.Failure;
		}
		switch (operation)
		{
		case Operation.Add:
			storeResult.Value = uint1.Value + uint2.Value;
			break;
		case Operation.Subtract:
			storeResult.Value = uint1.Value - uint2.Value;
			break;
		case Operation.Multiply:
			storeResult.Value = uint1.Value * uint2.Value;
			break;
		case Operation.Divide:
			if (uint2.Value != 0)
			{
				storeResult.Value = uint1.Value / uint2.Value;
			}
			break;
		case Operation.Min:
			storeResult.Value = ((uint1.Value <= uint2.Value) ? uint1.Value : uint2.Value);
			break;
		case Operation.Max:
			storeResult.Value = ((uint1.Value >= uint2.Value) ? uint1.Value : uint2.Value);
			break;
		case Operation.Modulo:
			storeResult.Value = uint1.Value % uint2.Value;
			break;
		}
		return TaskStatus.Success;
	}

	public override void OnReset()
	{
		operation = Operation.Add;
		uint1.Value = 0u;
		uint2.Value = 0u;
		storeResult.Value = 0u;
	}
}
