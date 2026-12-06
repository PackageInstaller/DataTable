using System.Collections.Generic;

internal static class OMKPHKOBLBF
{
	private static readonly HashSet<int> MLGLDPFEMJA = new HashSet<int> { 61131, 61132, 2061132, 3061131, 3061132, 6313, 63132, 2063132, 3063131, 3063132 };

	public static void KGBGJLBHOPO(int MHNEDBJJAJC, ref FBLHNNAALNC EJMMIBJBKCK)
	{
		KIGIFPPMDJM dataById = LKPKEOCIFAI.BFMCMPGPCLP.GetDataById(MHNEDBJJAJC, ignoreEmpty: true);
		if (dataById != null && !dataById.AHDFAEALMLD)
		{
			if (MLGLDPFEMJA.Contains(MHNEDBJJAJC))
			{
				EJMMIBJBKCK.EFDLDMJEMGM++;
			}
			else if (dataById.LLHOLOLDGHL == 1)
			{
				EJMMIBJBKCK.DJCJOFMPHGB++;
			}
			else if (dataById.LLHOLOLDGHL == 1)
			{
				EJMMIBJBKCK.PNOJFNEEGKI++;
			}
		}
	}
}
