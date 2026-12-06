using System;
using System.Collections.Generic;

internal static class LFNPAAAIMGF
{
	public static bool AJMMGNNEHJJ(ushort OCMBBOHMIPN, out EAJDIHKOENN MMFFNBMOIDG)
	{
		MMFFNBMOIDG = default;
		if (!AEMEKFMHGBC.AJMMGNNEHJJ(OCMBBOHMIPN, out var MMFFNBMOIDG2))
		{
			return false;
		}
		MMFFNBMOIDG = new EAJDIHKOENN(MMFFNBMOIDG2);
		return true;
	}

	public static IReadOnlyList<EAJDIHKOENN> JLMICOGNMBA(ulong ICJMOIOAEJB)
	{
		IReadOnlyList<BCHKHEDFKBF> readOnlyList = AEMEKFMHGBC.JLMICOGNMBA(ICJMOIOAEJB);
		if (readOnlyList.Count == 0)
		{
			return Array.Empty<EAJDIHKOENN>();
		}
		List<EAJDIHKOENN> list = new List<EAJDIHKOENN>(readOnlyList.Count);
		for (int i = 0; i < readOnlyList.Count; i++)
		{
			list.Add(new EAJDIHKOENN(readOnlyList.get_Item(i)));
		}
		return list;
	}
}
