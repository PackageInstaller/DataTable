using System.Collections.Generic;
using UnityEngine;

public class NHAEPHIFDOO : KJHCBGLKHPJ, HJMBKBNJAML, IAOOPEPOJDO
{
	private InteractiveContourOutliner PABBLMEGGJP;

	private bool DNHKJFKPMFN;

	private OKGMDDMBDBM DLIOGPHHGBC;

	private Transform NDNOIOMJCGA
	{
		get
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Stack underflow*/;
			/*Error near IL_0003: Unknown opcode: 0xFA*/;
		}
	}

	public void KLILEMFNENK(OKGMDDMBDBM OHOBGIGFMNL)
	{
		DLIOGPHHGBC = OHOBGIGFMNL;
	}

	private void FCHGPGONDMM(bool JLDANEKNAAH)
	{
		if (null != PABBLMEGGJP)
		{
			PABBLMEGGJP.enabled = JLDANEKNAAH && DNHKJFKPMFN;
		}
	}

	public void HKNEPIEJNNK(IKDBLFHJGFF IMKMEEMFBJP)
	{
		if (IMKMEEMFBJP.MPLBMOBPADA(out var BPNAMLNEDMJ))
		{
			PABBLMEGGJP = BPNAMLNEDMJ.GGIKAPJFCNL<InteractiveContourOutliner>();
		}
		EKADJHEHALL((int)DIMLPEDMIBI.MAOHHLJACDI.BFNMHCFDELN);
	}

	public override void Init()
	{
	}

	public void LBDLCCAFBDM(IKDBLFHJGFF IMKMEEMFBJP)
	{
		Destroy();
	}

	public override void Destroy()
	{
		GBLINPOCEEC(LHAKAMMMCHM: false);
		PABBLMEGGJP = null;
		DNHKJFKPMFN = false;
	}

	public void GALMANNLBNI()
	{
		LBDLCCAFBDM(DIMLPEDMIBI);
		HKNEPIEJNNK(DIMLPEDMIBI);
	}

	private void EKADJHEHALL(int DCNCKLOKFJM)
	{
		if (!DLIOGPHHGBC.HPLEJNFMHJN(DCNCKLOKFJM, out List<BJLJOELEJPG> BLBAOLKJKLI))
		{
			return;
		}
		foreach (BJLJOELEJPG item in BLBAOLKJKLI)
		{
			GBLINPOCEEC(item.IHFNNGEKEBJ);
		}
	}

	public NHAEPHIFDOO()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0x24*/;
	}

	private void GBLINPOCEEC(bool LHAKAMMMCHM)
	{
		DNHKJFKPMFN = LHAKAMMMCHM;
		if (DIMLPEDMIBI.MAOHHLJACDI.BIAEBBCDNMK)
		{
			LHAKAMMMCHM = false;
		}
		if (!(PABBLMEGGJP == null))
		{
			bool kICKGBKOBGA = DIMLPEDMIBI.MAOHHLJACDI.EECLMFDFDOC.KICKGBKOBGA;
			bool flag = DMAIBPDOCDD.PCGCBGNLJIK.BBHKGOMOLNN();
			if (kICKGBKOBGA && !flag)
			{
				PABBLMEGGJP.enabled = false;
			}
			else
			{
				PABBLMEGGJP.enabled = LHAKAMMMCHM;
			}
		}
	}

	public void PMJGEMOPFGI(ref JHBBJCFBLBE IPGDKGJKDNO)
	{
		switch (IPGDKGJKDNO.FJLCJIEGCKC)
		{
		case GNGCBBDALLC.StateChange:
			EKADJHEHALL(KBCCFPEPHBO.MEKONCAOKFG(IPGDKGJKDNO.BGHNGDJOPPC));
			break;
		case GNGCBBDALLC.TriggerInteractiveCanBeAim:
			GBLINPOCEEC(KBCCFPEPHBO.MEKONCAOKFG(IPGDKGJKDNO.BGHNGDJOPPC));
			break;
		case GNGCBBDALLC.Visible:
			FCHGPGONDMM(KBCCFPEPHBO.MEKONCAOKFG(IPGDKGJKDNO.BGHNGDJOPPC));
			break;
		}
	}
}
