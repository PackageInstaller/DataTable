using System;

public static class FMKLCJLDKLL
{
	public static bool BBAGJIDGKCG(this LDIPIIIMMBJ APFAALIFNEL, out IDDGBICOFFF JBHALDKIHPF)
	{
		if (APFAALIFNEL.BMNIEEOHEIA == LDIPIIIMMBJ.IFDEMKNHOHE.CenterCoverData)
		{
			JBHALDKIHPF = APFAALIFNEL.BFLHGFHMBDA;
			return true;
		}
		JBHALDKIHPF = null;
		return false;
	}

	public static bool BBAGJIDGKCG(this LDIPIIIMMBJ APFAALIFNEL, out JPLAEPGOBMC PJAEGCBHDPL)
	{
		if (APFAALIFNEL.BMNIEEOHEIA == LDIPIIIMMBJ.IFDEMKNHOHE.EdgeCoverData)
		{
			PJAEGCBHDPL = APFAALIFNEL.DHDMMHGINNK;
			return true;
		}
		PJAEGCBHDPL = null;
		return false;
	}

	public static bool BBAGJIDGKCG<T>(this LDIPIIIMMBJ APFAALIFNEL, out T IHIJNGMLPPK) where T : class
	{
		Type typeFromHandle = typeof(T);
		if (typeFromHandle == typeof(IDDGBICOFFF))
		{
			bool result = APFAALIFNEL.BBAGJIDGKCG(out IDDGBICOFFF JBHALDKIHPF);
			IHIJNGMLPPK = JBHALDKIHPF as T;
			return result;
		}
		if (typeFromHandle == typeof(JPLAEPGOBMC))
		{
			bool result2 = APFAALIFNEL.BBAGJIDGKCG(out JPLAEPGOBMC PJAEGCBHDPL);
			IHIJNGMLPPK = PJAEGCBHDPL as T;
			return result2;
		}
		IHIJNGMLPPK = null;
		return false;
	}

	public static bool BBAGJIDGKCG(this LDIPIIIMMBJ APFAALIFNEL, out FMCCBHMBKNL AHBFKFHOOEP)
	{
		if (APFAALIFNEL.BMNIEEOHEIA == LDIPIIIMMBJ.IFDEMKNHOHE.FourCrossData)
		{
			AHBFKFHOOEP = APFAALIFNEL.ANGAPIGHKME;
			return true;
		}
		AHBFKFHOOEP = null;
		return false;
	}
}
