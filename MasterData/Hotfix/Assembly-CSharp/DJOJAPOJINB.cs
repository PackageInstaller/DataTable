using System.Collections.Generic;
using System.Runtime.CompilerServices;
using LogEngine;
using UnityEngine;

public class DJOJAPOJINB : KJHCBGLKHPJ, HJMBKBNJAML, DAOMBDEIFKC, IAOOPEPOJDO
{
	private HashSet<uint> FICDADFPGPJ = new HashSet<uint>();

	private const float PPOFNKALPOG = 0.2f;

	private float HMLCNEAJDIL;

	private int ALEPANHMFCN = -1;

	[CompilerGenerated]
	private readonly HashSet<int> KHMNJOJFIAM__BackingField = new HashSet<int> { 42, 40 };

	public HashSet<int> CBFEAIEHDJG
	{
		[CompilerGenerated]
		get
		{
			return KHMNJOJFIAM__BackingField;
		}
	}

	protected virtual void MIGLAKJIOBO(int LANMKBDPNKD)
	{
		JHBBJCFBLBE IPGDKGJKDNO = JHBBJCFBLBE.NBEIDALGGAH(GNGCBBDALLC.AnimatorStateExit, KBCCFPEPHBO.MEKONCAOKFG(LANMKBDPNKD));
		DIMLPEDMIBI?.HGFIAPNJGNE(ref IPGDKGJKDNO);
	}

	private void HBMBMJPAIHN(GameObject BPNAMLNEDMJ, uint CGGKBCLLMFM)
	{
		FICDADFPGPJ.Remove(CGGKBCLLMFM);
	}

	public void AMMKJEMOPGE(float PHLIBECGKMO)
	{
	}

	public void PMJGEMOPFGI(ref JHBBJCFBLBE IPGDKGJKDNO)
	{
		switch (IPGDKGJKDNO.FJLCJIEGCKC)
		{
		case GNGCBBDALLC.AnimatorStateExit:
			KBCCFPEPHBO.MEKONCAOKFG(IPGDKGJKDNO.BGHNGDJOPPC);
			CAHMJCKOKCH();
			break;
		case GNGCBBDALLC.AnimatorPlayDzEffect:
		{
			uint iHCHOJFOAAJ = KBCCFPEPHBO.MEKONCAOKFG(IPGDKGJKDNO.BGHNGDJOPPC);
			LEOCFCLLOOO(iHCHOJFOAAJ);
			break;
		}
		case GNGCBBDALLC.AnimatorStateEffect:
		{
			int dCNCKLOKFJM = KBCCFPEPHBO.MEKONCAOKFG(IPGDKGJKDNO.BGHNGDJOPPC);
			if (DIMLPEDMIBI.KCLLOFEFEBG != null)
			{
				DIMLPEDMIBI.KCLLOFEFEBG.BJGHCNAPLKN(dCNCKLOKFJM);
			}
			break;
		}
		case GNGCBBDALLC.AnimatorStateEnter:
			break;
		}
	}

	public new void Destroy()
	{
	}

	public override void Init()
	{
	}

	public void HKNEPIEJNNK(IKDBLFHJGFF IMKMEEMFBJP)
	{
	}

	public void LBDLCCAFBDM(IKDBLFHJGFF IMKMEEMFBJP)
	{
		HMLCNEAJDIL = 0f;
		ALEPANHMFCN = 0;
		CAHMJCKOKCH();
	}

	private void LEOCFCLLOOO(uint IHCHOJFOAAJ)
	{
		if (IHCHOJFOAAJ != 0)
		{
			OANIHDEJCNP oANIHDEJCNP = DIMLPEDMIBI.LEOCFCLLOOO(IHCHOJFOAAJ, HBMBMJPAIHN);
			if (!oANIHDEJCNP.AFFJPPPMDLD())
			{
				LoggerHelper.Error("PlayDzAniEffect Failed path =  " + DIMLPEDMIBI.BEDLNMOFOIA);
			}
			else
			{
				FICDADFPGPJ.Add(oANIHDEJCNP.CGGKBCLLMFM);
			}
		}
	}

	protected virtual void GNADPJDLLCJ(int LANMKBDPNKD)
	{
		JHBBJCFBLBE IPGDKGJKDNO = JHBBJCFBLBE.NBEIDALGGAH(GNGCBBDALLC.AnimatorStateEnter, KBCCFPEPHBO.MEKONCAOKFG(LANMKBDPNKD));
		DIMLPEDMIBI?.HGFIAPNJGNE(ref IPGDKGJKDNO);
	}

	public void BFAONBCJNCE(float PHLIBECGKMO)
	{
		if (DIMLPEDMIBI.KEKHHLLMHOM == null)
		{
			return;
		}
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		if (HMLCNEAJDIL - realtimeSinceStartup > 0f)
		{
			return;
		}
		HMLCNEAJDIL = realtimeSinceStartup + 0.2f;
		int shortNameHash = DIMLPEDMIBI.KEKHHLLMHOM.KHIIBDIANCG().shortNameHash;
		if (shortNameHash != ALEPANHMFCN)
		{
			if (ALEPANHMFCN != 0)
			{
				MIGLAKJIOBO(ALEPANHMFCN);
			}
			GNADPJDLLCJ(shortNameHash);
			ALEPANHMFCN = shortNameHash;
		}
	}

	private void CAHMJCKOKCH()
	{
		if (FICDADFPGPJ == null || FICDADFPGPJ.Count <= 0)
		{
			return;
		}
		foreach (uint item in FICDADFPGPJ)
		{
			DMAIBPDOCDD.NBAOPNIFJJL.DBNCPILBMEF(item);
		}
		FICDADFPGPJ.Clear();
	}
}
