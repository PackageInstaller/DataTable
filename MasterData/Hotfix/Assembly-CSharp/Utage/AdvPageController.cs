namespace Utage;

public class AdvPageController
{
	public bool IsKeepText { get; private set; }

	public bool IsWaitInput { get; private set; }

	public bool IsBr { get; private set; }

	public static bool IsPageEndType(AdvPageControllerType type)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ >= /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0007: Read out of bounds.*/;
	}

	public static bool IsWaitInputType(AdvPageControllerType type)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0009: Stack underflow*/ <= /*Error near IL_0009: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0009: stloc 1 (out-of-bounds)*/;
		if (/*Error near IL_000c: Stack underflow*/ > /*Error near IL_000c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 2;
		/*Error near IL_000d: Read out of bounds.*/;
	}

	public static bool IsBrType(AdvPageControllerType type)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = (short)/*Error near IL_0003: Stack underflow*/;
		_ = 320944652;
		/*Error near IL_0008: Read out of bounds.*/;
	}

	public void Update(AdvPageControllerType type)
	{
		IsKeepText = !IsPageEndType(type);
		IsWaitInput = IsWaitInputType(type);
		IsBr = IsBrType(type);
	}

	public void Clear()
	{
		IsKeepText = false;
		IsWaitInput = false;
		IsBr = false;
	}

	public AdvPageController()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}
}
