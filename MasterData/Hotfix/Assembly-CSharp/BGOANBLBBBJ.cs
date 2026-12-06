using System.Collections.Generic;
using CommonFrameWork;

public class BGOANBLBBBJ : global::AHAAAPDFHHJ<HFAAKPCGECJ>
{
	protected override void HPEMFOAJBLD()
	{
		if (Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM?.BDAKCEJPGGK != null && Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.BDAKCEJPGGK.FMHDOCKNKHF)
		{
			List<GEDOJPFMCMG> list = global::CBJBMMNFNCJ<List<GEDOJPFMCMG>>.BPNNBLKPKGL();
			Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.PDNNEGPDELJ(Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB, list, GIPEKEEIOOH: false);
			for (int i = 0; i < list.Count; i++)
			{
				GEDOJPFMCMG gEDOJPFMCMG = list.get_Item(i);
				if (gEDOJPFMCMG.GFBBPOKJGNF == GFBBPOKJGNF.kAlive && !(gEDOJPFMCMG is AKFJNFHECHA))
				{
					ILMGPPBJBAA iPGDKGJKDNO = new ILMGPPBJBAA(gEDOJPFMCMG.LJBPBDCPGBG(), 0L);
					PEIMNEINELE.JBGLABAJHFF.PMGDPILBKOB(iPGDKGJKDNO);
				}
			}
			global::CBJBMMNFNCJ<List<GEDOJPFMCMG>>.ReleaseGlobal(list);
		}
		KIKIGOOBEJP();
	}

	public BGOANBLBBBJ(MLGCBFDMNPA LBAGFFMFJLC)
		: base(LBAGFFMFJLC)
	{
	}
}
