using System.Collections.Generic;
using Darkov.Common;
using UnityEngine;

internal sealed class PJMHEMDCKDO
{
	public readonly List<BKGIAHOFACG> FHEKCGFFFOA = new List<BKGIAHOFACG>();

	public readonly List<DarkovMapNameConfig> OKCKFIKGGLN = new List<DarkovMapNameConfig>();

	public readonly List<EKBHOIHCBHH> CKNPHAENDJK = new List<EKBHOIHCBHH>();

	public bool NFPCBJLKFBL(Vector3 OPADFCOKLIM, BKGIAHOFACG OFFJPDGKNDL)
	{
		if (OFFJPDGKNDL != null && OFFJPDGKNDL.PCPFALMGEFF && OFFJPDGKNDL.FFAHJOPCPBL.HINKHPHGKJN)
		{
			if (OFFJPDGKNDL.DKFNAKMCHAF.regionId != 0)
			{
				return IMPLPJJFJDB(OPADFCOKLIM) == OFFJPDGKNDL.DKFNAKMCHAF.regionId;
			}
			return true;
		}
		return false;
	}

	public BKGIAHOFACG PLJMIAOMFKL(uint IHCHOJFOAAJ)
	{
		foreach (BKGIAHOFACG item in FHEKCGFFFOA)
		{
			if (item.DKFNAKMCHAF.regionId == IHCHOJFOAAJ)
			{
				return item;
			}
		}
		return null;
	}

	public BKGIAHOFACG IJGOIGAOIKK()
	{
		foreach (BKGIAHOFACG item in FHEKCGFFFOA)
		{
			if (item.PCPFALMGEFF)
			{
				return item;
			}
		}
		return null;
	}

	public uint IMPLPJJFJDB(Vector3 OPADFCOKLIM)
	{
		foreach (BKGIAHOFACG item in FHEKCGFFFOA)
		{
			if (item.DKFNAKMCHAF.IFJABGMAMOB(OPADFCOKLIM))
			{
				return item.DKFNAKMCHAF.regionId;
			}
		}
		return 0u;
	}
}
