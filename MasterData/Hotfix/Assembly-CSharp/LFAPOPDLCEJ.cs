using System.Collections.Generic;
using UnityEngine;

public class LFAPOPDLCEJ : MDCOPBEKDBP
{
	private readonly uint NEEOELMIOIA;

	private readonly bool MDKPKCFGIME;

	private readonly bool MAFBFDIAJGA;

	public LFAPOPDLCEJ(IList<int> OIPNMIIEPGM)
		: base(OIPNMIIEPGM)
	{
		MAFBFDIAJGA = OIPNMIIEPGM != null && OIPNMIIEPGM.Count == 2 && OIPNMIIEPGM.get_Item(0) > 0 && (OIPNMIIEPGM.get_Item(1) == 0 || OIPNMIIEPGM.get_Item(1) == 1);
		if (!MAFBFDIAJGA)
		{
			Debug.LogError("[TimeSegmentCondition] Invalid parameters. Expected [segmentId > 0, 0 or 1].");
			return;
		}
		NEEOELMIOIA = (uint)OIPNMIIEPGM.get_Item(0);
		MDKPKCFGIME = OIPNMIIEPGM.get_Item(1) == 1;
	}

	public override bool DMJLOACCBPO(NOIBENINIII DKCCIKDMMLJ)
	{
		if (!MAFBFDIAJGA)
		{
			return false;
		}
		NNPMFOJLHLO nNPMFOJLHLO = DMAIBPDOCDD.NLLDHFAACJG;
		if (nNPMFOJLHLO != null && nNPMFOJLHLO.FFEHOKGMHLO(NEEOELMIOIA, out var MGHJFLKMKPK))
		{
			return MGHJFLKMKPK == MDKPKCFGIME;
		}
		return false;
	}
}
