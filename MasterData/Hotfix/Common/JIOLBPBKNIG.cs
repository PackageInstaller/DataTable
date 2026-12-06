using System.Runtime.CompilerServices;

public struct JIOLBPBKNIG
{
	public uint PHEDDMOBEBD;

	public uint DKLDMOIJKBG;

	public bool AANOMJOAADJ(JIOLBPBKNIG FAGMGGJEEDO)
	{
		if (PHEDDMOBEBD != FAGMGGJEEDO.PHEDDMOBEBD || DKLDMOIJKBG != FAGMGGJEEDO.DKLDMOIJKBG)
		{
			if (PHEDDMOBEBD == FAGMGGJEEDO.DKLDMOIJKBG)
			{
				return DKLDMOIJKBG == FAGMGGJEEDO.PHEDDMOBEBD;
			}
			return false;
		}
		return true;
	}

	public override bool Equals(object BPNAMLNEDMJ)
	{
		if (BPNAMLNEDMJ is JIOLBPBKNIG jIOLBPBKNIG)
		{
			if (jIOLBPBKNIG.PHEDDMOBEBD != PHEDDMOBEBD || jIOLBPBKNIG.DKLDMOIJKBG != DKLDMOIJKBG)
			{
				if (jIOLBPBKNIG.PHEDDMOBEBD == DKLDMOIJKBG)
				{
					return jIOLBPBKNIG.DKLDMOIJKBG == PHEDDMOBEBD;
				}
				return false;
			}
			return true;
		}
		return false;
	}

	[SpecialName]
	public static JIOLBPBKNIG MEKONCAOKFG(uint JCMPGFFGENB)
	{
		return new JIOLBPBKNIG(JCMPGFFGENB, JCMPGFFGENB);
	}

	public override int GetHashCode()
	{
		return (int)((PHEDDMOBEBD + 1) * (DKLDMOIJKBG + 1));
	}

	public JIOLBPBKNIG(uint ACCGGGPIHAM, uint FMDHHEJLPML)
	{
		PHEDDMOBEBD = ACCGGGPIHAM;
		DKLDMOIJKBG = FMDHHEJLPML;
	}
}
