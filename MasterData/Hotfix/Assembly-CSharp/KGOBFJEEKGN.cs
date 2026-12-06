using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;

public class KGOBFJEEKGN : AANBDOODFMI
{
	private GridFieldCtrl NHAOIMAEEIB;

	private StageSide MKFGODECOIG;

	private IReadOnlyList<uint> GCKEFKJAOHM;

	private List<uint> AIKCMCCIGEA = new List<uint>();

	private bool CINLHDAIDOC = true;

	private int GDHAIDGEEKM;

	private MLGCBFDMNPA PEIMNEINELE;

	private bool GFMPAKECILO;

	private void MBEFFIJMEAH(bool JIFBELEBMFM)
	{
		PMFFACMCHPO(JIFBELEBMFM);
	}

	private void PMFFACMCHPO(bool JIFBELEBMFM = false)
	{
		NHAOIMAEEIB.NIJCKENBIHJ();
		CINLHDAIDOC = JIFBELEBMFM;
		List<BIGJNAILOBD> list = global::CBJBMMNFNCJ<List<BIGJNAILOBD>>.BPNNBLKPKGL();
		Singleton<AHNCODGNMBN>.Instance.FLAIOLPDAJD(GDHAIDGEEKM, list);
		foreach (BIGJNAILOBD item in list)
		{
			if (!item.LADOMFNPHAO && item.BGMELEHLILO)
			{
				NHAOIMAEEIB.DLNDBBIBGJH(item.BHHDFGNPJGE.GPNEDNDNELJ, item.AKDAELLJHIL == PLBOEFMNBMH.Normal);
			}
		}
		NHAOIMAEEIB.GPNFPMLCOFO();
		global::CBJBMMNFNCJ<List<BIGJNAILOBD>>.ReleaseGlobal(list);
	}

	public void KOLGOMADMEO()
	{
		MLLJGOONJAF();
	}

	private bool FKCEDANECPM()
	{
		foreach (KeyValuePair<long, BIGJNAILOBD> item in PEIMNEINELE.DKOAFMOOAJI.JKJBKMHKIKK)
		{
			BIGJNAILOBD value = item.Value;
			if (value != null && value.EFNHPKGFDGL && value.MGGGMPEFDMF == GDHAIDGEEKM && value.AKDAELLJHIL == PLBOEFMNBMH.Normal)
			{
				return false;
			}
		}
		return true;
	}

	public void MLLJGOONJAF()
	{
		if (FCJGDHBMMAM() || JIPNNHAPOOJ())
		{
			FMKKHOFBPGA();
		}
		else
		{
			MBEFFIJMEAH(FKCEDANECPM());
		}
	}

	public void NMFPABAAILM(bool NPAPDIMPIKI = true)
	{
	}

	private bool FCJGDHBMMAM()
	{
		foreach (KeyValuePair<long, BIGJNAILOBD> item in PEIMNEINELE.DKOAFMOOAJI.JKJBKMHKIKK)
		{
			BIGJNAILOBD value = item.Value;
			if (value != null && value.EFNHPKGFDGL && value.MGGGMPEFDMF == GDHAIDGEEKM && !value.LADOMFNPHAO && value.BGMELEHLILO)
			{
				return false;
			}
		}
		return true;
	}

	public bool NKNPBLGFFLF()
	{
		return GFMPAKECILO;
	}

	public void GCOIBHGFMOC()
	{
		if (NHAOIMAEEIB != null)
		{
			NHAOIMAEEIB.GCOIBHGFMOC();
		}
		NHAOIMAEEIB = null;
	}

	private void FMKKHOFBPGA()
	{
		FADGNPKGPFK(NMBFAHLNFFF: false);
	}

	private bool JIPNNHAPOOJ()
	{
		foreach (KeyValuePair<long, BIGJNAILOBD> item in PEIMNEINELE.DKOAFMOOAJI.JKJBKMHKIKK)
		{
			BIGJNAILOBD value = item.Value;
			if (value != null && value.EFNHPKGFDGL && value.MGGGMPEFDMF == GDHAIDGEEKM && (!value.HIJCFNFCGLI || value.KCOENLDPDOC))
			{
				return false;
			}
		}
		return true;
	}

	private void FADGNPKGPFK(bool NMBFAHLNFFF)
	{
		if (!NMBFAHLNFFF && NHAOIMAEEIB != null)
		{
			NHAOIMAEEIB.NIJCKENBIHJ();
		}
	}

	public KGOBFJEEKGN(MLGCBFDMNPA LBAGFFMFJLC, int BPOPHCGMIPA, IReadOnlyList<uint> FEDPBMDGIDJ, uint AILPIGOFFEO)
	{
		GCKEFKJAOHM = FEDPBMDGIDJ;
		PEIMNEINELE = LBAGFFMFJLC;
		GDHAIDGEEKM = BPOPHCGMIPA;
		GameObject gameObject = new GameObject("GridFieldCtrl");
		NHAOIMAEEIB = gameObject.AddComponent<GridFieldCtrl>();
		NHAOIMAEEIB.LPGHBBNLIFA(LBAGFFMFJLC);
		IKBLMGCOLMH dataById = LKPKEOCIFAI.GBHMMCGNKNB.GetDataById(AILPIGOFFEO);
		if (dataById != null)
		{
			string[] bPNAMLNEDMJ = dataById.DONLBNFBNAL.Split('|');
			string oEKBDIEELED = bPNAMLNEDMJ.PIDHLKAKPIE(0);
			string kNELCIEDFOI = bPNAMLNEDMJ.PIDHLKAKPIE(1);
			string iKEGEMHHBDA = bPNAMLNEDMJ.PIDHLKAKPIE(2);
			string kIAIPBHOIMA = bPNAMLNEDMJ.PIDHLKAKPIE(3);
			NHAOIMAEEIB.KGMBOHALCFO(oEKBDIEELED, kNELCIEDFOI, iKEGEMHHBDA, kIAIPBHOIMA);
		}
	}

	public void HDILKEHDKOH(uint ADGAEJOCILH)
	{
		AIKCMCCIGEA.Add(ADGAEJOCILH);
		if (AIKCMCCIGEA.Count == GCKEFKJAOHM.Count)
		{
			GFMPAKECILO = true;
			MLLJGOONJAF();
		}
	}
}
