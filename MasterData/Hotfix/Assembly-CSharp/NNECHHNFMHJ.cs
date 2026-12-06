using System;
using System.Collections.Generic;

public class NNECHHNFMHJ
{
	private Dictionary<int, NOBGLCCDBLE> MMACDCPCKPG;

	public NNECHHNFMHJ NHADGMBGJIC<T>(T DCNCKLOKFJM, NOBGLCCDBLE BLBAOLKJKLI) where T : Enum
	{
		return NHADGMBGJIC(DCNCKLOKFJM.GetHashCode(), BLBAOLKJKLI);
	}

	public bool HPLEJNFMHJN(int DCNCKLOKFJM, out NOBGLCCDBLE BLBAOLKJKLI)
	{
		if (MMACDCPCKPG == null)
		{
			BLBAOLKJKLI = default;
			return false;
		}
		return MMACDCPCKPG.TryGetValue(DCNCKLOKFJM, out BLBAOLKJKLI);
	}

	public NNECHHNFMHJ NHADGMBGJIC(int DCNCKLOKFJM, NOBGLCCDBLE BLBAOLKJKLI)
	{
		if (MMACDCPCKPG == null)
		{
			MMACDCPCKPG = new Dictionary<int, NOBGLCCDBLE>();
		}
		MMACDCPCKPG.set_Item(DCNCKLOKFJM, BLBAOLKJKLI);
		return this;
	}

	public NNECHHNFMHJ()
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
