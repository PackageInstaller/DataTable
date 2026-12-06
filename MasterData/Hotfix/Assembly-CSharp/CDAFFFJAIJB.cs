using System.Collections.Generic;

public static class CDAFFFJAIJB
{
	public static void GCOIBHGFMOC<T>(this HashSet<T> JPFCMHEDDEJ)
	{
		JPFCMHEDDEJ?.Clear();
		JPFCMHEDDEJ = null;
	}

	public static void GCOIBHGFMOC<T1, T2>(this Dictionary<T1, T2> ELPCHDDGFPI)
	{
		ELPCHDDGFPI?.Clear();
		ELPCHDDGFPI = null;
	}

	public static void GCOIBHGFMOC<T>(this List<T> JPFCMHEDDEJ)
	{
		JPFCMHEDDEJ?.Clear();
		JPFCMHEDDEJ = null;
	}

	public static string PLELEGCDIFP(this HashSet<BDMBBEEBBJP> JPFCMHEDDEJ)
	{
		string text = "";
		if (JPFCMHEDDEJ == null)
		{
			return text;
		}
		foreach (BDMBBEEBBJP item in JPFCMHEDDEJ)
		{
			if (!string.IsNullOrEmpty(text))
			{
				text += ",";
			}
			text += item.EJNJEKKMDMC;
		}
		return text;
	}
}
