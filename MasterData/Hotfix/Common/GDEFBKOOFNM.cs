using System.Collections.Generic;
using GF2.Data;

internal class GDEFBKOOFNM
{
	public static (int, int) ECIOEIDHADP(GPCIGLFGLEC DCIAPEFGHDL, GPCIGLFGLEC GECAKIOODAE)
	{
		if (DCIAPEFGHDL == null || GECAKIOODAE == null)
		{
			return default;
		}
		int item = 0;
		int item2 = 0;
		int num = int.MinValue;
		int num2 = 0;
		foreach (KeyValuePair<int, (DevelopProperty, DevelopProperty)> item3 in DPHKMHGNKDM.HNKPKNPPOAB)
		{
			if (item3.Key != 0)
			{
				num2 = DCIAPEFGHDL.JOKJKBCBJAG(item3.Value.Item1, false) - GECAKIOODAE.JOKJKBCBJAG(item3.Value.Item2, false);
				if (num2 > num)
				{
					num = num2;
					item = DCIAPEFGHDL.JOKJKBCBJAG(item3.Value.Item1, false);
					item2 = GECAKIOODAE.JOKJKBCBJAG(item3.Value.Item2, false);
				}
			}
		}
		return (item, item2);
	}

	public static OPPGECBNNPP? PACBIFEPMLC(KPMGCBPIFBH BPNAMLNEDMJ, KPMGCBPIFBH IEELGIJIDAL)
	{
		if (!BPNAMLNEDMJ.CIDMEPDFGNC(out GPCIGLFGLEC AAKDAINNPBB) || !IEELGIJIDAL.CIDMEPDFGNC(out GPCIGLFGLEC AAKDAINNPBB2))
		{
			return null;
		}
		return PACBIFEPMLC(AAKDAINNPBB, AAKDAINNPBB2);
	}

	public static OPPGECBNNPP? PACBIFEPMLC(GPCIGLFGLEC DCIAPEFGHDL, GPCIGLFGLEC GECAKIOODAE)
	{
		OPPGECBNNPP? result = null;
		int num = 0;
		if (DCIAPEFGHDL == null || GECAKIOODAE == null)
		{
			return null;
		}
		for (int i = 1; i < DPHKMHGNKDM.OFDNGHHBFKG; i++)
		{
			if (DPHKMHGNKDM.CMBKHECFGJB((uint)i, out var DHDCAJCCIJN))
			{
				int num2 = DCIAPEFGHDL.JOKJKBCBJAG(DHDCAJCCIJN.LPBELJFFCCI, false);
				int num3 = GECAKIOODAE.JOKJKBCBJAG(DHDCAJCCIJN.DFEBBEEBGKE, false);
				int num4 = num2 - num3;
				if (num4 > num)
				{
					num = num4;
					result = DHDCAJCCIJN;
				}
			}
		}
		return result;
	}

	public GDEFBKOOFNM()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xAA*/;
	}
}
