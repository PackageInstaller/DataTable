using System;
using CustomLive2d;

public static class IINMFOCDJEG
{
	public static string IMDHIJHAJBP(CustomLive2dMotionData AHOHJDKHGJH)
	{
		if (!(AHOHJDKHGJH == null))
		{
			if (!string.IsNullOrWhiteSpace(AHOHJDKHGJH.MotionName))
			{
				return AHOHJDKHGJH.MotionName;
			}
			return AHOHJDKHGJH.name;
		}
		return string.Empty;
	}

	public static CustomLive2dMotionData GBPDGBBILFE(CustomLive2dMotionData[] LNBKKFJAACP, string LOFOELMBDBM)
	{
		if (LNBKKFJAACP == null)
		{
			return null;
		}
		string text = LOFOELMBDBM?.Trim() ?? string.Empty;
		CustomLive2dMotionData[] array = LNBKKFJAACP;
		foreach (CustomLive2dMotionData customLive2dMotionData in array)
		{
			if (customLive2dMotionData != null && (text.Length == 0 || string.Equals(IMDHIJHAJBP(customLive2dMotionData), text, StringComparison.OrdinalIgnoreCase) || string.Equals(customLive2dMotionData.name, text, StringComparison.OrdinalIgnoreCase)))
			{
				return customLive2dMotionData;
			}
		}
		array = LNBKKFJAACP;
		foreach (CustomLive2dMotionData customLive2dMotionData2 in array)
		{
			if (customLive2dMotionData2 != null && (IMDHIJHAJBP(customLive2dMotionData2).IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0 || customLive2dMotionData2.name.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0))
			{
				return customLive2dMotionData2;
			}
		}
		return null;
	}

	public static bool FLMEKNNALIK(CustomLive2dExpressionData[] BACPCPDJNLD, string LOFOELMBDBM, int JFDBEBMJNEE, out int KOOLEEOEOHN)
	{
		KOOLEEOEOHN = -1;
		string text = LOFOELMBDBM?.Trim() ?? string.Empty;
		if (BACPCPDJNLD == null || BACPCPDJNLD.Length == 0)
		{
			if (text.Length != 0)
			{
				if (JFDBEBMJNEE <= 0)
				{
					return string.Equals(text, "Idle", StringComparison.OrdinalIgnoreCase);
				}
				return false;
			}
			return true;
		}
		if (JFDBEBMJNEE >= 0 && JFDBEBMJNEE < BACPCPDJNLD.Length && BACPCPDJNLD[JFDBEBMJNEE] != null)
		{
			KOOLEEOEOHN = JFDBEBMJNEE;
			return true;
		}
		for (int i = 0; i < BACPCPDJNLD.Length; i++)
		{
			if (BACPCPDJNLD[i] != null && string.Equals(BACPCPDJNLD[i].ExpressionName, text, StringComparison.OrdinalIgnoreCase))
			{
				KOOLEEOEOHN = i;
				return true;
			}
		}
		string value = ((text.Length == 0) ? "Idle" : text);
		for (int j = 0; j < BACPCPDJNLD.Length; j++)
		{
			if (BACPCPDJNLD[j] != null && (BACPCPDJNLD[j].ExpressionName ?? string.Empty).IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0)
			{
				KOOLEEOEOHN = j;
				return true;
			}
		}
		if (text.Length == 0)
		{
			for (int k = 0; k < BACPCPDJNLD.Length; k++)
			{
				if (BACPCPDJNLD[k] != null)
				{
					KOOLEEOEOHN = k;
					return true;
				}
			}
		}
		if (string.Equals(text, "Awkward", StringComparison.OrdinalIgnoreCase))
		{
			for (int l = 0; l < BACPCPDJNLD.Length; l++)
			{
				if (BACPCPDJNLD[l] != null && string.Equals(BACPCPDJNLD[l].ExpressionName, "EMO_Suomi_Awkwar_01", StringComparison.OrdinalIgnoreCase))
				{
					KOOLEEOEOHN = l;
					return true;
				}
			}
		}
		return false;
	}

	public static string IEGPOKKDJJL(string LJOKKHADJFE)
	{
		string text = (LJOKKHADJFE ?? string.Empty).Replace('\\', '/').Trim();
		while (text.Contains("//"))
		{
			text = text.Replace("//", "/");
		}
		while (text.StartsWith("./", StringComparison.Ordinal) || text.StartsWith("/", StringComparison.Ordinal))
		{
			text = (text.StartsWith("./", StringComparison.Ordinal) ? text.Substring(2) : text.Substring(1));
		}
		if (text.Length == 0)
		{
			return string.Empty;
		}
		if (!text.StartsWith("Assets/", StringComparison.OrdinalIgnoreCase))
		{
			text = (text.StartsWith("ConfigPrefab/", StringComparison.OrdinalIgnoreCase) ? ("Assets/" + text) : ("Assets/ConfigPrefab/" + text.TrimStart('/')));
		}
		int num = text.IndexOf("/Character/", StringComparison.OrdinalIgnoreCase);
		if (num >= 0)
		{
			text = text.Substring(0, num) + "/Character_Custom/" + text.Substring(num + "/Character/".Length);
		}
		return text;
	}
}
