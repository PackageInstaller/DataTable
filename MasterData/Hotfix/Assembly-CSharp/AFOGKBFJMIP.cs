using System.Runtime.CompilerServices;
using CommonFrameWork;

public class AFOGKBFJMIP : OPJJFOFOIDL
{
	private LLJHFDJMNJB KMBDIALLCAC;

	public void EBKGJBNLAEI()
	{
		uint hHOEPFGJBEK = KMBDIALLCAC.LNKJCPAPCKK.EJNJEKKMDMC;
		JCFBEKBMEJI.MJPCBDEJIBN.MCOJBBDEDDG(hHOEPFGJBEK);
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIDarkZoneTaskPanelInGame);
	}

	[CompilerGenerated]
	private void ELLFOKMODHM(object BPNAMLNEDMJ)
	{
		EBKGJBNLAEI();
	}

	public void ILKAPCEKEPE(LLJHFDJMNJB FPGEFLMBLHH)
	{
		KMBDIALLCAC = FPGEFLMBLHH;
		string text = JPJIPLPMFMC(FPGEFLMBLHH);
		if (text != null)
		{
			PDOCNHDPILG.DLPJCGHFIBL(text);
		}
		else
		{
			BHGHHCKEFLI();
		}
	}

	public AFOGKBFJMIP()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public bool FOEMOECPPDF(LLJHFDJMNJB FPGEFLMBLHH)
	{
		CCPAMCMKACC cCPAMCMKACC = FPGEFLMBLHH.LNKJCPAPCKK.EOOGFICNNAN;
		if (cCPAMCMKACC == CCPAMCMKACC.InteractObj)
		{
			return FPGEFLMBLHH.LNKJCPAPCKK.EECLMFDFDOC.JKHMLMIAGKA == PMGDNBGNODK.TeleportPoint;
		}
		return false;
	}

	private void BHGHHCKEFLI()
	{
		string fGEANDDHBBM = HOMJKCMHFCE.OEFJKLGKDEC(903723);
		string fCMKJABEDAA = HOMJKCMHFCE.OEFJKLGKDEC(903717);
		MessageBox.FJCKNDEFDKB(fGEANDDHBBM, fCMKJABEDAA, null, (object BPNAMLNEDMJ) =>
		{
			EBKGJBNLAEI();
		});
	}

	private string JPJIPLPMFMC(LLJHFDJMNJB FPGEFLMBLHH)
	{
		if (FPGEFLMBLHH.LNKJCPAPCKK.EOOGFICNNAN != CCPAMCMKACC.InteractObj)
		{
			return null;
		}
		if (FPGEFLMBLHH.FECAHMOIFMO == HOMOEOCDEBP.Inactive)
		{
			return HOMJKCMHFCE.OEFJKLGKDEC(903718);
		}
		if (FPGEFLMBLHH.FECAHMOIFMO == HOMOEOCDEBP.ActiveButDisable)
		{
			return HOMJKCMHFCE.OEFJKLGKDEC(903743);
		}
		if (DMAIBPDOCDD.FCFADJCFOJB.FOBPJKHOMBP)
		{
			return HOMJKCMHFCE.OEFJKLGKDEC(903733);
		}
		if (BADMHDJFNBB.NJDAHKKCOKB.AGKLHECLKBL.MNBPAODDDJG.FOBPJKHOMBP)
		{
			return HOMJKCMHFCE.OEFJKLGKDEC(903731);
		}
		return null;
	}
}
