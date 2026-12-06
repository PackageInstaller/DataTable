using System.Collections.Generic;

public class JNNOHDBODEI : KJHCBGLKHPJ, IAOOPEPOJDO
{
	private MBAIELLLPIB DLIOGPHHGBC;

	private int DGABLDABIJC;

	public JNNOHDBODEI()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0x24*/;
	}

	public void PMJGEMOPFGI(ref JHBBJCFBLBE IPGDKGJKDNO)
	{
		GNGCBBDALLC fJLCJIEGCKC = IPGDKGJKDNO.FJLCJIEGCKC;
		if (fJLCJIEGCKC == GNGCBBDALLC.StateChange)
		{
			IBCFHMJCAII(KBCCFPEPHBO.MEKONCAOKFG(IPGDKGJKDNO.BGHNGDJOPPC));
		}
	}

	private void EPPIPHOEEOE(string BJJOMCGHLOM, BCJFNAKFEHD PAPJDGEPNMB, KBCCFPEPHBO BLBAOLKJKLI)
	{
		OMBGDGCFJPF oMBGDGCFJPF = DIMLPEDMIBI.KEKHHLLMHOM;
		if (oMBGDGCFJPF == null)
		{
			if (!string.IsNullOrEmpty(BJJOMCGHLOM))
			{
				NKPCJIMOOLG.NHADPLDNKPF("SetAniState " + BJJOMCGHLOM + " Failed _animator is null path = " + DIMLPEDMIBI.BEDLNMOFOIA);
			}
			return;
		}
		switch (PAPJDGEPNMB)
		{
		case BCJFNAKFEHD.ForceSet:
			oMBGDGCFJPF.NABEDBMGPJL(BJJOMCGHLOM);
			break;
		case BCJFNAKFEHD.Trigger:
			BBOJNKMMFFK();
			oMBGDGCFJPF.BMJFGEPHPBG(BJJOMCGHLOM);
			break;
		case BCJFNAKFEHD.SetBool:
			oMBGDGCFJPF.BELHMFKCNDA(BJJOMCGHLOM, KBCCFPEPHBO.MEKONCAOKFG(BLBAOLKJKLI));
			break;
		case BCJFNAKFEHD.SetFloat:
			oMBGDGCFJPF.OLJGFBHAAMP(BJJOMCGHLOM, KBCCFPEPHBO.MEKONCAOKFG(BLBAOLKJKLI));
			break;
		case BCJFNAKFEHD.SetInt:
			oMBGDGCFJPF.IKNPIAKLFMJ(BJJOMCGHLOM, KBCCFPEPHBO.MEKONCAOKFG(BLBAOLKJKLI));
			break;
		}
	}

	private void BBOJNKMMFFK()
	{
		HashSet<string> hashSet = DLIOGPHHGBC.BCDDHNMFBMK();
		if (hashSet == null)
		{
			return;
		}
		foreach (string item in hashSet)
		{
			DIMLPEDMIBI.KEKHHLLMHOM?.EHMDJBPDNHP(item);
		}
	}

	public void KLILEMFNENK(MBAIELLLPIB OHOBGIGFMNL)
	{
		DLIOGPHHGBC = OHOBGIGFMNL;
	}

	private void IBCFHMJCAII(int DCNCKLOKFJM)
	{
		if (!DLIOGPHHGBC.HPLEJNFMHJN(DCNCKLOKFJM, out var HOOOEBMAFED))
		{
			return;
		}
		foreach (BHFILJAOGFE item in HOOOEBMAFED)
		{
			EPPIPHOEEOE(item.BJJOMCGHLOM, item.BIAIIEJMPKO, item.BLBAOLKJKLI);
		}
	}

	public override void Init()
	{
	}
}
