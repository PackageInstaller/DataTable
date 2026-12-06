using System.Collections.Generic;
using UnityEngine;

public class MBEHNNDHJDD
{
	private GameObject NBJJJOKPKGF;

	private GridBorderCtrlNew DDOOHFACLCE;

	private EOCNHCBHJFJ JGHHBEOCEFO;

	private MLGCBFDMNPA PEIMNEINELE;

	private LJDMKEIMDCM PCCOADKMDPB;

	public bool CLMHKIKNFKA
	{
		get
		{
			if (NBJJJOKPKGF != null)
			{
				return NBJJJOKPKGF.activeSelf;
			}
			return false;
		}
		set
		{
			if (NBJJJOKPKGF != null)
			{
				NBJJJOKPKGF.SetActive(value);
			}
		}
	}

	public MBEHNNDHJDD(MLGCBFDMNPA LBAGFFMFJLC, LJDMKEIMDCM DMLAAAJAFLL, EOCNHCBHJFJ FFEPFJOLBDL)
	{
		PEIMNEINELE = LBAGFFMFJLC;
		PCCOADKMDPB = DMLAAAJAFLL;
		JGHHBEOCEFO = FFEPFJOLBDL;
		NBJJJOKPKGF = FFEPFJOLBDL.ECBKDJFMJJO();
		DDOOHFACLCE = NBJJJOKPKGF.GetComponent<GridBorderCtrlNew>();
		DDOOHFACLCE.NKAOICDCIAH(1f);
		DDOOHFACLCE.ENKLCNJMAOM(APEBDBONLFN.OJBEACEOCJG(KLCKALGFNBN(PCCOADKMDPB.DIDECFAOCKC)));
	}

	public void FDPMGGCBKAK(List<uint> LCGOJHCHIFM)
	{
		List<NCNLJOAEJGK> list = new List<NCNLJOAEJGK>();
		PJMCJFAEDFP pJMCJFAEDFP = null;
		foreach (uint item in LCGOJHCHIFM)
		{
			if (pJMCJFAEDFP == null)
			{
				pJMCJFAEDFP = PEIMNEINELE.JINMJKMEGOE.ICELANLPIMM(item);
			}
			NCNLJOAEJGK nCNLJOAEJGK = pJMCJFAEDFP.EFNOKNLJFLE(item);
			if (nCNLJOAEJGK != null)
			{
				list.Add(nCNLJOAEJGK);
			}
		}
		DDOOHFACLCE.HCDOICMOAEB(list, StageSide.NAN, BKJIFAPNIJJ: true);
	}

	public void GCOIBHGFMOC()
	{
		if (NBJJJOKPKGF != null)
		{
			JGHHBEOCEFO.IOJJBCHGHEE(NBJJJOKPKGF);
		}
		NBJJJOKPKGF = null;
	}

	private HNLEPPBJLBO KLCKALGFNBN(string DJJEAPHOLIM)
	{
		switch (DJJEAPHOLIM)
		{
		case "burn":
			return HNLEPPBJLBO.eMagicFiledUC1;
		case "corrosion":
			return HNLEPPBJLBO.eMagicFiledUC2;
		case "frosts":
			return HNLEPPBJLBO.eMagicFiledUC3;
		case "lightning":
			return HNLEPPBJLBO.eMagicFiledUC4;
		case "other":
			return HNLEPPBJLBO.eMagicFiledUC5;
		case "water":
			return HNLEPPBJLBO.eMagicFiledUC6;
		default:
			Debug.LogError("不支持的材质类型:" + DJJEAPHOLIM);
			return HNLEPPBJLBO.eNum;
		}
	}
}
