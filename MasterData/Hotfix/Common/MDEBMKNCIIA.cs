using System.Collections.Generic;

public class MDEBMKNCIIA
{
	public MDEBMKNCIIA()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xAA*/;
	}

	public static void MHPINICHNFC(HHJMIOFNAOC AEIHLNILLBN, EDJAKPLCBOF FJLCJIEGCKC, List<uint> KGNMBIOBCLO)
	{
		if (KGNMBIOBCLO == null)
		{
			return;
		}
		for (int i = 0; i < AEIHLNILLBN.KGCGOMHGGGG.Count; i++)
		{
			foreach (uint item in LKPKEOCIFAI.BCCJLOJOKFF.GetDataById(AEIHLNILLBN.KGCGOMHGGGG[i]).BLEEPHPJDJO)
			{
				IBNMKMMAJFP dataById = LKPKEOCIFAI.PIOKPAOAMHC.GetDataById(item);
				if (dataById.OLGDGFKCDHD == FJLCJIEGCKC)
				{
					KGNMBIOBCLO.Add(dataById.IHCHOJFOAAJ);
				}
			}
		}
	}
}
