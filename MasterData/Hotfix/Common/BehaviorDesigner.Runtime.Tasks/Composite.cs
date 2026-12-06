namespace BehaviorDesigner.Runtime.Tasks;

public abstract class Composite : ParentTask
{
	[Tooltip("Specifies the type of conditional abort. More information is located at http://www.opsive.com/assets/BehaviorDesigner/documentation.php?id=89.")]
	[SerializedField]
	protected AbortType abortType;

	public AbortType AbortType
	{
		get
		{
			return abortType;
		}
		set
		{
			abortType = value;
		}
	}

	public virtual bool OnReevaluationStarted()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public virtual void OnReevaluationEnded(TaskStatus status)
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	protected Composite()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xE8*/;
	}
}
