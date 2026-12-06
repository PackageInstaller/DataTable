using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class KJPNJHFFAFB : KKJBIFHOBME
{
	[CompilerGenerated]
	private FCIOAMHJMGM LODGDCKJMIJ__BackingField;

	private readonly Dictionary<int, FCIOAMHJMGM> JIMDALMNEBJ = new Dictionary<int, FCIOAMHJMGM>();

	private Func<int, FCIOAMHJMGM> JFOLFEGBNEH;

	private Func<int, object> BPLDKNIIIJH;

	public FCIOAMHJMGM MBIMCDNKBDI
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
		foreach (FCIOAMHJMGM value in JIMDALMNEBJ.Values)
		{
			value?.GCOIBHGFMOC();
		}
	}

	public void LPJIKLHNGFA(Func<int, FCIOAMHJMGM> MGPIJNJBPOH)
	{
		JFOLFEGBNEH = MGPIJNJBPOH;
	}

	public void CNDBBOIPNFJ(int JLILOHMHILB, int MAAAEGGLGON)
	{
		if (JLILOHMHILB >= 0)
		{
			if (!JIMDALMNEBJ.TryGetValue(JLILOHMHILB, out var value))
			{
				value = JFOLFEGBNEH?.Invoke(JLILOHMHILB);
				JIMDALMNEBJ.Add(JLILOHMHILB, value);
			}
			value?.BNMIMODLHDJ();
		}
		if (MAAAEGGLGON >= 0)
		{
			if (!JIMDALMNEBJ.TryGetValue(MAAAEGGLGON, out var value2))
			{
				value2 = JFOLFEGBNEH?.Invoke(MAAAEGGLGON);
				JIMDALMNEBJ.Add(MAAAEGGLGON, value2);
			}
			value2?.FJCKNDEFDKB();
			MBIMCDNKBDI = value2;
		}
	}
}
