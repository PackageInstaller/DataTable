namespace BehaviorDesigner.Runtime.Tasks;

public class PriorityTask : Composite
{
	[Tooltip("Custom Priority")]
	public SharedInt Priority;

	public override int GetPriority()
	{
		return Priority.Value;
	}

	public override int MaxChildren()
	{
		/*Error: Unknown opcode: 0x24*/;
	}

	public PriorityTask()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (-1 < 53)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}
}
