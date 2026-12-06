using System.Collections.Generic;

public abstract class IJNDDCFHCDL : LBLOGPKEDLI
{
	private List<ENHANIIMJNA> MPECHNBKHJN = new List<ENHANIIMJNA>();

	private uint PHAFFGLOADE;

	private uint PIKFFIPGDPJ;

	public List<ENHANIIMJNA> PCDGAKJNFKG => MPECHNBKHJN;

	public void HCFCNJMDLHM(AAOGAKBJMDP NOLAEEJIMGG)
	{
		(bool, bool) tuple = LIIKAAJBOOL(NOLAEEJIMGG);
		uint num = CLPAJEJMHOO();
		if (tuple.Item1 && tuple.Item2)
		{
			if (PIKFFIPGDPJ != num)
			{
				MAOHHLJACDI.IKGMFACKCPA(JHBBJCFBLBE.NBEIDALGGAH(GNGCBBDALLC.RemoveEffect, KBCCFPEPHBO.MEKONCAOKFG(PIKFFIPGDPJ)));
			}
			MAOHHLJACDI.IKGMFACKCPA(JHBBJCFBLBE.NBEIDALGGAH(GNGCBBDALLC.AddEffect, KBCCFPEPHBO.MEKONCAOKFG(num)));
			PIKFFIPGDPJ = num;
		}
	}

	protected IJNDDCFHCDL(BDMBBEEBBJP JFBOPDPJMIN)
		: base(JFBOPDPJMIN)
	{
	}

	private uint CLPAJEJMHOO()
	{
		return 14 + (PHAFFGLOADE - 1);
	}

	private (bool, bool) LIIKAAJBOOL(AAOGAKBJMDP PKLKEAKBAFM)
	{
		ENHANIIMJNA.KGHIFMCOBLC(PKLKEAKBAFM, MAOHHLJACDI.EJNJEKKMDMC, ref MPECHNBKHJN);
		if (MPECHNBKHJN.Count > 0)
		{
			int num = 0;
			for (int i = 0; i < MPECHNBKHJN.Count; i++)
			{
				if (num < MPECHNBKHJN.get_Item(i).DMDHNFMPFJG.LLHOLOLDGHL)
				{
					num = MPECHNBKHJN.get_Item(i).DMDHNFMPFJG.LLHOLOLDGHL;
				}
			}
			if (num != PHAFFGLOADE)
			{
				PHAFFGLOADE = (uint)num;
				return (true, true);
			}
			return (false, false);
		}
		return (true, false);
	}
}
