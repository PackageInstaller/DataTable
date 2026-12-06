using System.Collections.Generic;
using UnityEngine;

public sealed class MJKJIBGBHKH : KOLPNPLOFNL
{
	private readonly Dictionary<uint, CCGPGODDNDF> IFKLGJPBMOM = new Dictionary<uint, CCGPGODDNDF>();

	public void NIJCKENBIHJ()
	{
		IFKLGJPBMOM.Clear();
	}

	public unsafe void LDLOOKIHCMO(CCGPGODDNDF NANICIJNHKA)
	{
		//IL_000a: Invalid comparison between Unknown and I4
		//IL_0010: Invalid comparison between Unknown and I8
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0007: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0009: Stack underflow*/ <= /*Error near IL_0009: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000c: Stack underflow*/ == -1)
		{
			if (/*Error near IL_000e: Stack underflow*/ < /*Error near IL_000e: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((long)/*Error near IL_0012: Stack underflow*/ > *(long*)2)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0017: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_001c: Stack underflow*/ <= /*Error near IL_001c: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_001e: Stack underflow*/ <= /*Error near IL_001e: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
		}
		/*Error near IL_001e: Read out of bounds.*/;
	}

	public unsafe void Update(CCGPGODDNDF NANICIJNHKA)
	{
		//IL_000a: Invalid comparison between Unknown and I4
		//IL_0010: Invalid comparison between Unknown and I8
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0007: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0009: Stack underflow*/ <= /*Error near IL_0009: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000c: Stack underflow*/ == -1)
		{
			if (/*Error near IL_000e: Stack underflow*/ < /*Error near IL_000e: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((long)/*Error near IL_0012: Stack underflow*/ > *(long*)2)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0017: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_001c: Stack underflow*/ <= /*Error near IL_001c: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_001e: Stack underflow*/ <= /*Error near IL_001e: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
		}
		/*Error near IL_001e: Read out of bounds.*/;
	}

	public void BPHECINOEEH(CCGPGODDNDF NANICIJNHKA)
	{
		if (NANICIJNHKA != null && NANICIJNHKA.DECAHODEMEC != 0)
		{
			IFKLGJPBMOM.Remove(NANICIJNHKA.DECAHODEMEC);
		}
	}

	public List<CCGPGODDNDF> EHMPPDHGAEJ(Vector3 OEKBDIEELED, float KKLLNAOJDIL)
	{
		List<CCGPGODDNDF> list = new List<CCGPGODDNDF>();
		float num = KKLLNAOJDIL * KKLLNAOJDIL;
		foreach (KeyValuePair<uint, CCGPGODDNDF> item in IFKLGJPBMOM)
		{
			CCGPGODDNDF value = item.Value;
			if (value != null && (value.BMPKMJAHGJB - OEKBDIEELED).sqrMagnitude <= num)
			{
				list.Add(value);
			}
		}
		return list;
	}
}
