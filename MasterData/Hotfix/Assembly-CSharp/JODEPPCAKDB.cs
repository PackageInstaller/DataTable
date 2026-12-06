using UnityEngine;

internal static class JODEPPCAKDB
{
	public static int EFJLNDJBHLM(int KKNJLNOCKJM)
	{
		int num = MKDCCIFBIGJ(KKNJLNOCKJM);
		return Mathf.Clamp(Mathf.CeilToInt((float)num / 2f), 1, num);
	}

	public static int MKDCCIFBIGJ(int KKNJLNOCKJM)
	{
		return Mathf.Max(1, KKNJLNOCKJM - 1);
	}

	public static int LACLIAFNBKE(int EEJLKGKJBAE, int KKNJLNOCKJM)
	{
		return Mathf.Clamp(EEJLKGKJBAE, 1, MKDCCIFBIGJ(KKNJLNOCKJM));
	}
}
