using UnityEngine;

internal static class ELIIHHFJKBD
{
	public static bool GPAHFGCPCKK(ref Color OPECJMCDENM, Color OHIONKIABCO)
	{
		if (OPECJMCDENM.r == OHIONKIABCO.r && OPECJMCDENM.g == OHIONKIABCO.g && OPECJMCDENM.b == OHIONKIABCO.b && OPECJMCDENM.a == OHIONKIABCO.a)
		{
			return false;
		}
		OPECJMCDENM = OHIONKIABCO;
		return true;
	}

	public static bool EBIAJMPPMDE<T>(ref T OPECJMCDENM, T OHIONKIABCO) where T : struct
	{
		if (OPECJMCDENM.Equals(OHIONKIABCO))
		{
			return false;
		}
		OPECJMCDENM = OHIONKIABCO;
		return true;
	}

	public static bool LKNHJHABDEN<T>(ref T OPECJMCDENM, T OHIONKIABCO) where T : class
	{
		if ((OPECJMCDENM == null && OHIONKIABCO == null) || (OPECJMCDENM != null && OPECJMCDENM.Equals(OHIONKIABCO)))
		{
			return false;
		}
		OPECJMCDENM = OHIONKIABCO;
		return true;
	}
}
