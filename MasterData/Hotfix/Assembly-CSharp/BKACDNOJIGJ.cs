using CommonFrameWork;
using UnityEngine;

public class BKACDNOJIGJ : LAFHHMMEIFI
{
	private Transform JKGCGJEILDL;

	private AMJOFOKMMOL IGCMLFPNIFG;

	private GameObject HFHFOIBKOHI;

	public override GameObject PJAAFIACCHN()
	{
		return JKGCGJEILDL.gameObject;
	}

	public override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		IGCMLFPNIFG.FALCDMCOLAO();
		if (HFHFOIBKOHI != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(HFHFOIBKOHI);
			HFHFOIBKOHI = null;
		}
	}

	public override void OHFINPJHGHO()
	{
		base.OHFINPJHGHO();
		IGCMLFPNIFG.OHFINPJHGHO();
	}

	public override void PKBKGFGNFBL(ABODIJCIPCF OBEPKIONOOC)
	{
		IGCMLFPNIFG.PKBKGFGNFBL(OBEPKIONOOC);
		base.PKBKGFGNFBL(OBEPKIONOOC);
	}

	public override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		IGCMLFPNIFG.HEKGDJBHLCE();
	}

	public BKACDNOJIGJ(Transform IIHMKDNGOAA)
	{
		JKGCGJEILDL = IIHMKDNGOAA;
		if (Singleton<MKEEOCNKMMM>.Instance.IAFJDOGNNLM == 1)
		{
			IGCMLFPNIFG = new GFMLFGLAMAE();
		}
		else if (Singleton<MKEEOCNKMMM>.Instance.IAFJDOGNNLM == 2)
		{
			IGCMLFPNIFG = new EGNKKMGONCF();
		}
		else if (Singleton<MKEEOCNKMMM>.Instance.IAFJDOGNNLM == 3)
		{
			IGCMLFPNIFG = new BPJGDLOHICE();
		}
		else
		{
			IGCMLFPNIFG = new EGNKKMGONCF();
		}
		FAGHHFMMNLH();
	}

	public override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		if (HFHFOIBKOHI == null)
		{
			HFHFOIBKOHI = Singleton<JIHMNDGPNMF>.Instance.DJHPNDJKPND(IGCMLFPNIFG.MKOAPFHOOAG, JKGCGJEILDL);
			IGCMLFPNIFG.CABFAEFNFJI(HFHFOIBKOHI.transform);
		}
		IGCMLFPNIFG.FAGHHFMMNLH();
	}

	public override void GJALCCPPOBL()
	{
		base.GJALCCPPOBL();
		IGCMLFPNIFG.GJALCCPPOBL();
	}
}
