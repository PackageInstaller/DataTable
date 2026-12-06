using System;
using System.Collections.Generic;

public sealed class DDCJMIHCJIP : JHOIHDNJFEO
{
	private IOBKECPIFCH GFKKHOKALEE;

	private readonly Dictionary<long, List<GEIPEGNNEFI>> PDACGFGCGLH = new Dictionary<long, List<GEIPEGNNEFI>>();

	private static bool FDGBHBKKKGK(List<GEIPEGNNEFI> AJNKDGFJBHI, GEIPEGNNEFI IEELGIJIDAL)
	{
		for (int i = 0; i < AJNKDGFJBHI.Count; i++)
		{
			if (AJNKDGFJBHI.get_Item(i) == IEELGIJIDAL)
			{
				return true;
			}
		}
		return false;
	}

	public void CFJOGLCOHPD(PMLBKGEGJGL KIEJJIILIIG)
	{
		if (KIEJJIILIIG == null)
		{
			throw new ArgumentNullException("evt");
		}
		if (PDACGFGCGLH.TryGetValue(KIEJJIILIIG.JJEIJPAPPME, out var value))
		{
			for (int i = 0; i < value.Count; i++)
			{
				value.get_Item(i).CINCEPAENNM(GFKKHOKALEE, KIEJJIILIIG);
			}
		}
	}

	public void HBADCEFODGB(long ABKJENFFECL, GEIPEGNNEFI BKAAJALFCPE)
	{
		if (BKAAJALFCPE == null)
		{
			throw new ArgumentNullException("handler");
		}
		if (!PDACGFGCGLH.TryGetValue(ABKJENFFECL, out var value))
		{
			value = new List<GEIPEGNNEFI>();
			PDACGFGCGLH.set_Item(ABKJENFFECL, value);
		}
		if (!FDGBHBKKKGK(value, BKAAJALFCPE))
		{
			value.Add(BKAAJALFCPE);
		}
	}

	internal void DAJJBNBJHPK(IOBKECPIFCH DJDJEPMCFMI)
	{
		GFKKHOKALEE = DJDJEPMCFMI ?? throw new ArgumentNullException("ai");
	}
}
