using System;
using System.Collections.Generic;
using System.Diagnostics;

[DebuggerStepThrough]
internal static class EOIHAJNBCIL
{
	public static Type GFAALKBEMFL(this Type PAPJDGEPNMB)
	{
		if (!PAPJDGEPNMB.GFPGOGLCHAF() && PAPJDGEPNMB.IsValueType)
		{
			return typeof(Nullable<>).MakeGenericType(PAPJDGEPNMB);
		}
		return PAPJDGEPNMB;
	}

	public static bool GFPGOGLCHAF(this Type PAPJDGEPNMB)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xBF*/;
	}

	public static void BIGIHOBPKKB<T>(this IEnumerable<T> IMJEPJKHLDA, Action<T, int> EKKHGACDHMG)
	{
		int num = 0;
		foreach (T IMJEPJKHLDum in IMJEPJKHLDA)
		{
			EKKHGACDHMG(IMJEPJKHLDum, num++);
		}
	}

	public static Type FKHEJIFPIOM(this Type PAPJDGEPNMB)
	{
		if (PAPJDGEPNMB.GFPGOGLCHAF())
		{
			return Nullable.GetUnderlyingType(PAPJDGEPNMB);
		}
		return PAPJDGEPNMB;
	}
}
