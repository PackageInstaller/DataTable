using System;
using System.Collections.Generic;

public class GDBJCAIAGKJ
{
	private Dictionary<int, List<KANLOOJIFNH>> MMACDCPCKPG;

	public bool HPLEJNFMHJN(int DCNCKLOKFJM, out List<KANLOOJIFNH> BLBAOLKJKLI)
	{
		if (MMACDCPCKPG == null)
		{
			BLBAOLKJKLI = null;
			return false;
		}
		return MMACDCPCKPG.TryGetValue(DCNCKLOKFJM, out BLBAOLKJKLI);
	}

	public GDBJCAIAGKJ NHADGMBGJIC<T>(T DCNCKLOKFJM, KANLOOJIFNH BLBAOLKJKLI) where T : Enum
	{
		return NHADGMBGJIC(DCNCKLOKFJM.GetHashCode(), BLBAOLKJKLI);
	}

	public GDBJCAIAGKJ NHADGMBGJIC(int DCNCKLOKFJM, KANLOOJIFNH BLBAOLKJKLI)
	{
		if (MMACDCPCKPG == null)
		{
			MMACDCPCKPG = new Dictionary<int, List<KANLOOJIFNH>>();
		}
		List<KANLOOJIFNH> value = null;
		if (!MMACDCPCKPG.TryGetValue(DCNCKLOKFJM, out value))
		{
			value = new List<KANLOOJIFNH>();
			MMACDCPCKPG.Add(DCNCKLOKFJM, value);
		}
		value.Add(BLBAOLKJKLI);
		return this;
	}

	public GDBJCAIAGKJ()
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
