using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class OAMKHDBFMJL<T> where T : FCIOAMHJMGM, KKJBIFHOBME
{
	[CompilerGenerated]
	private T LODGDCKJMIJ__BackingField;

	private readonly Dictionary<int, T> JIMDALMNEBJ = new Dictionary<int, T>();

	private Func<int, T> JFOLFEGBNEH;

	public T MBIMCDNKBDI
	{
		[CompilerGenerated]
		get
		{
			return LODGDCKJMIJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LODGDCKJMIJ__BackingField = value;
		}
	}

	public void GCOIBHGFMOC()
	{
		foreach (T value in JIMDALMNEBJ.Values)
		{
			value?.GCOIBHGFMOC();
		}
	}

	public void LPJIKLHNGFA(Func<int, T> MGPIJNJBPOH)
	{
		JFOLFEGBNEH = MGPIJNJBPOH;
	}

	public void CNDBBOIPNFJ(int JLILOHMHILB, int MAAAEGGLGON)
	{
		if (JLILOHMHILB >= 0)
		{
			if (!JIMDALMNEBJ.TryGetValue(JLILOHMHILB, out var value))
			{
				Func<int, T> jFOLFEGBNEH = JFOLFEGBNEH;
				value = ((jFOLFEGBNEH != null) ? jFOLFEGBNEH(JLILOHMHILB) : null);
				JIMDALMNEBJ.Add(JLILOHMHILB, value);
			}
			JIMDALMNEBJ.get_Item(JLILOHMHILB)?.BNMIMODLHDJ();
		}
		if (MAAAEGGLGON >= 0)
		{
			if (!JIMDALMNEBJ.TryGetValue(MAAAEGGLGON, out var value2))
			{
				Func<int, T> jFOLFEGBNEH2 = JFOLFEGBNEH;
				value2 = ((jFOLFEGBNEH2 != null) ? jFOLFEGBNEH2(MAAAEGGLGON) : null);
				JIMDALMNEBJ.Add(MAAAEGGLGON, value2);
			}
			JIMDALMNEBJ.get_Item(MAAAEGGLGON)?.FJCKNDEFDKB();
			MBIMCDNKBDI = value2;
		}
	}
}
