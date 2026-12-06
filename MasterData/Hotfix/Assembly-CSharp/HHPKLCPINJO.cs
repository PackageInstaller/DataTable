using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

public class HHPKLCPINJO : FJEFNFEBJGF
{
	private ELFHGMIKNKC KMPKOHMBMDN;

	private List<NOADNCDGBHJ> FJFDHKGBFEF = new List<NOADNCDGBHJ>();

	private void BKLDALJCLOM()
	{
		StcTableDataMap<APIBJBIEHPH> stcTableDataMap = LKPKEOCIFAI.BBNLCBCONGA;
		Transform original = CIKOMNEDFOD.FKLCNELGPAG(out var NMMILDIJDLE);
		for (int i = 0; i < stcTableDataMap.Count; i++)
		{
			NOADNCDGBHJ nOADNCDGBHJ = new NOADNCDGBHJ(Object.Instantiate(original, NMMILDIJDLE), MGGCPEDCKBF.BNJDLOOAEBI.ItemCompound);
			List<uint> list = new List<uint>();
			APIBJBIEHPH aPIBJBIEHPH = stcTableDataMap[i];
			for (int j = 0; j < aPIBJBIEHPH.JPFCMHEDDEJ.Count; j++)
			{
				uint num = aPIBJBIEHPH.JPFCMHEDDEJ[j];
				if (HOMJKCMHFCE.LCKCNCHCODK(num, HOMJKCMHFCE.AMIMOHLAOML.ItemCompose))
				{
					list.Add(num);
				}
			}
			nOADNCDGBHJ.PKBKGFGNFBL(aPIBJBIEHPH.LOFOELMBDBM.EFBNCCHMFCE, list);
			FJFDHKGBFEF.Add(nOADNCDGBHJ);
		}
	}

	public override void MHEEICBDOEE()
	{
		base.MHEEICBDOEE();
		for (int i = 0; i < FJFDHKGBFEF.Count; i++)
		{
			FJFDHKGBFEF.get_Item(i).MHEEICBDOEE();
		}
		FJFDHKGBFEF.Clear();
	}

	public override void ENGADFKMDHK()
	{
		base.ENGADFKMDHK();
		for (int i = 0; i < FJFDHKGBFEF.Count; i++)
		{
			FJFDHKGBFEF.get_Item(i).PCFANCANBJF();
		}
		if (KMPKOHMBMDN != null)
		{
			KMPKOHMBMDN.OFCHJEBIIKP();
		}
	}

	[CompilerGenerated]
	private void BNKINCOCALH(object BPHHALPPCME)
	{
		MJCNDPFNFAC();
	}

	private void MJCNDPFNFAC()
	{
		for (int i = 0; i < FJFDHKGBFEF.Count; i++)
		{
			FJFDHKGBFEF.get_Item(i).GFLKJFMLJML(i);
		}
	}

	public HHPKLCPINJO(MHOBOHLHCGA NMMILDIJDLE, uint IECNHDFLHMK, CanvasGroup IIHMKDNGOAA)
		: base(NMMILDIJDLE, IECNHDFLHMK, IIHMKDNGOAA)
	{
	}

	public override void OOBMAFNFHCM()
	{
		if (FJFDHKGBFEF.Count == 0)
		{
			BKLDALJCLOM();
			KMPKOHMBMDN = Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object BPHHALPPCME) =>
			{
				MJCNDPFNFAC();
			});
		}
		else
		{
			MJCNDPFNFAC();
		}
	}
}
