using System;

public class HAOBKFPHLIJ
{
	private static Random HIHEIMDGKII = new Random();

	public static int GIHANCHNOKE
	{
		set
		{
			HIHEIMDGKII = new Random(value);
		}
	}

	public HAOBKFPHLIJ()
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

	public static float IOGPPMLPBDE(float AHODKMPDNEP, float HIDMHKCBMGC)
	{
		float num = (float)HIHEIMDGKII.NextDouble();
		return AHODKMPDNEP + (HIDMHKCBMGC - AHODKMPDNEP) * num;
	}

	public static int IOGPPMLPBDE(int AHODKMPDNEP, int HIDMHKCBMGC)
	{
		return HIHEIMDGKII.Next(AHODKMPDNEP, HIDMHKCBMGC);
	}
}
