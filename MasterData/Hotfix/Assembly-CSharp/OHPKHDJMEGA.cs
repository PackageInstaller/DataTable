using System;
using System.Collections.Generic;

public static class OHPKHDJMEGA
{
	public const int KBJEBHCKKBN = int.MaxValue;

	public static string BDOIKGFFFLP(string KPCLALOPPDC)
	{
		if (KPCLALOPPDC != null)
		{
			return KPCLALOPPDC.Trim();
		}
		return string.Empty;
	}

	public static void ALODDBLOHII<T>(IReadOnlyList<T> IMJEPJKHLDA, string KPCLALOPPDC, int ADMFKLMEHJJ, Func<T, uint> BGCDEEEANCA, Func<T, string> FPOOHPGOFBF, List<int> BOPNBGKHDLI, out int KJINGCOFNIN)
	{
		KJINGCOFNIN = 0;
		KPCLALOPPDC = BDOIKGFFFLP(KPCLALOPPDC);
		if (IMJEPJKHLDA == null || KPCLALOPPDC.Length == 0)
		{
			return;
		}
		int num = -1;
		if (uint.TryParse(KPCLALOPPDC, out var result) && result != 0)
		{
			for (int i = 0; i < IMJEPJKHLDA.Count; i++)
			{
				if (BGCDEEEANCA(IMJEPJKHLDA.get_Item(i)) == result)
				{
					num = i;
					break;
				}
			}
		}
		if (num >= 0)
		{
			BOPNBGKHDLI.Add(num);
			KJINGCOFNIN++;
		}
		for (int j = 0; j < IMJEPJKHLDA.Count; j++)
		{
			if (num >= 0 && BGCDEEEANCA(IMJEPJKHLDA.get_Item(j)) == result)
			{
				continue;
			}
			string text = FPOOHPGOFBF(IMJEPJKHLDA.get_Item(j));
			if (text != null && text.IndexOf(KPCLALOPPDC, StringComparison.OrdinalIgnoreCase) >= 0)
			{
				KJINGCOFNIN++;
				if (BOPNBGKHDLI.Count < ADMFKLMEHJJ)
				{
					BOPNBGKHDLI.Add(j);
				}
			}
		}
	}
}
