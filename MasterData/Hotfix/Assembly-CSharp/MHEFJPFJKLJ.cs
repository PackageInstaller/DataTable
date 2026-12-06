using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;

public abstract class MHEFJPFJKLJ<T> : global::GHFAAMMIEKH<T>
{
	private List<EAAGEMAGBLA> MLBLOCIKJMK;

	protected abstract IList<long> PEFEKEGHKIN { get; }

	protected override void HPEMFOAJBLD()
	{
		if (Singleton<OGNDAJIEOHA>.Instance.JJBEPKGGLCI == JEDDCELOEPH.JEEDBIGHHOM.Auto || !JBNKNOFENBF(out var OAFONDNILCF))
		{
			KIKIGOOBEJP();
			return;
		}
		List<float> list = new List<float>(PEFEKEGHKIN.Count);
		list.Add(0f);
		for (int i = 1; i < PEFEKEGHKIN.Count; i++)
		{
			list.Add(list.get_Item(i - 1) + Random.Range(0.1f, 0.75f));
		}
		AJOOKCLJMAP.KHGMCOKBBNE(list);
		for (int j = 0; j < PEFEKEGHKIN.Count; j++)
		{
			long bJHIGAPDGBP = PEFEKEGHKIN.get_Item(j);
			FOLIEOFGDCF fOLIEOFGDCF = PEIMNEINELE.DKOAFMOOAJI.FCEHIPINJJN(bJHIGAPDGBP)?.LJBPBDCPGBG();
			if (fOLIEOFGDCF != null && !fOLIEOFGDCF.LADOMFNPHAO)
			{
				IKCHAJCEOOO iEELGIJIDAL = new IKCHAJCEOOO(fOLIEOFGDCF, 0L);
				CIOHFPANNOF cCBAGNIFEIF = new CIOHFPANNOF(fOLIEOFGDCF, iEELGIJIDAL);
				HOOKCBGHHLC lKALAAJENMF = new HOOKCBGHHLC
				{
					BJHIGAPDGBP = (uint)OAFONDNILCF,
					NDGCIJLPDHM = OAFONDNILCF
				};
				EAAGEMAGBLA eAAGEMAGBLA = new EAAGEMAGBLA(fOLIEOFGDCF, iEELGIJIDAL, lKALAAJENMF, new PODGOHLEGFN(), CACGBPABACK.KFEPNBEHGIC, cCBAGNIFEIF, list.get_Item(j));
				PEIMNEINELE.JBGLABAJHFF.PMGDPILBKOB(eAAGEMAGBLA);
				MLBLOCIKJMK.Add(eAAGEMAGBLA);
			}
		}
	}

	protected override void EOGKACAJDCG()
	{
		base.EOGKACAJDCG();
		Vector3 zero = Vector3.zero;
		int num = 0;
		for (int i = 0; i < PEFEKEGHKIN.Count; i++)
		{
			long bJHIGAPDGBP = PEFEKEGHKIN.get_Item(i);
			FOLIEOFGDCF fOLIEOFGDCF = PEIMNEINELE.DKOAFMOOAJI.FCEHIPINJJN(bJHIGAPDGBP)?.LJBPBDCPGBG();
			if (fOLIEOFGDCF != null && !fOLIEOFGDCF.LADOMFNPHAO)
			{
				zero += fOLIEOFGDCF.BHHDFGNPJGE.DNDDFBCEICN;
				num++;
			}
		}
		if (num > 0)
		{
			zero.y = 0f;
			zero /= (float)num;
			PEIMNEINELE.DBKDFKOEEIF.SendMessage(221031u, zero);
		}
	}

	public MHEFJPFJKLJ(MLGCBFDMNPA LBAGFFMFJLC)
		: base(LBAGFFMFJLC)
	{
		MLBLOCIKJMK = new List<EAAGEMAGBLA>();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		foreach (EAAGEMAGBLA item in MLBLOCIKJMK)
		{
			if (!item.EJDNGDNKGOK())
			{
				return;
			}
		}
		KIKIGOOBEJP();
	}
}
