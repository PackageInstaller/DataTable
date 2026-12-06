using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

public class EJDBFJJAKCN : OGCELHEDEOL
{
	private bool MCFPHPCNPJF = true;

	private ELFHGMIKNKC KMPKOHMBMDN;

	private List<NOADNCDGBHJ> INJDNGLCGPC;

	private List<ComScreenItemV2> JGLJGKHJBCG = new List<ComScreenItemV2>();

	public override void FJCKNDEFDKB()
	{
		base.FJCKNDEFDKB();
		CIKOMNEDFOD.BDIBGPCBLAC(KGLHBNLBMMA: true);
		CIKOMNEDFOD.JIEDEFFGOIN(KGLHBNLBMMA: false);
		CIKOMNEDFOD.EHMENBBMPBH(KGLHBNLBMMA: true);
	}

	private void MJCNDPFNFAC()
	{
		for (int i = 0; i < INJDNGLCGPC.Count; i++)
		{
			INJDNGLCGPC.get_Item(i).GFLKJFMLJML(i);
		}
		if (MCFPHPCNPJF)
		{
			CIKOMNEDFOD.LEIOLHOIMBN();
			MCFPHPCNPJF = false;
		}
	}

	private void HKNDIELMINJ()
	{
		if (INJDNGLCGPC == null)
		{
			INJDNGLCGPC = new List<NOADNCDGBHJ>();
			StcTableDataMap<GFCHEELDFEG> stcTableDataMap = LKPKEOCIFAI.KJBMONJDMAI;
			Transform original = CIKOMNEDFOD.JKJIPOOHDMK(out var NMMILDIJDLE);
			for (int i = 0; i < stcTableDataMap.Count; i++)
			{
				List<BBIPLPPPFFN> list = Singleton<EEDEOLNDCFF>.Instance.FMENAMAHCJI(stcTableDataMap[i].GFJBMGCOCDC);
				if (list.Count <= 0)
				{
					continue;
				}
				NOADNCDGBHJ nOADNCDGBHJ = new NOADNCDGBHJ(UnityEngine.Object.Instantiate(original, NMMILDIJDLE), MGGCPEDCKBF.BNJDLOOAEBI.RepositorySouvenir);
				nOADNCDGBHJ.PKBKGFGNFBL(stcTableDataMap[i]);
				INJDNGLCGPC.Add(nOADNCDGBHJ);
				List<OIJFLKHENML> list2 = new List<OIJFLKHENML>();
				foreach (BBIPLPPPFFN item in list)
				{
					list2.Add(HOMJKCMHFCE.OMFPOKKFHHO(item.CICBJAGANKJ));
				}
				JGLJGKHJBCG.Add(Singleton<NNHAJKKJGGJ>.Instance.EJLIILEDFIJ(CIKOMNEDFOD.GHJAPALCBLL(), list2, HKNDIELMINJ));
			}
			if (INJDNGLCGPC.Count == 0)
			{
				CIKOMNEDFOD.JIEDEFFGOIN(KGLHBNLBMMA: true);
				CIKOMNEDFOD.LAKNIAHDNPB(HOMJKCMHFCE.OEFJKLGKDEC(540088));
			}
			KMPKOHMBMDN = Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object BPHHALPPCME) =>
			{
				MJCNDPFNFAC();
			});
		}
		else
		{
			if (INJDNGLCGPC.Count == 0)
			{
				CIKOMNEDFOD.JIEDEFFGOIN(KGLHBNLBMMA: true);
				CIKOMNEDFOD.LAKNIAHDNPB(HOMJKCMHFCE.OEFJKLGKDEC(540088));
			}
			MJCNDPFNFAC();
		}
	}

	public override void LCLBPPALKCI()
	{
		//IL_000a: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (((IntPtr[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] != (IntPtr)3)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ > /*Error near IL_0008: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((sbyte[])/*Error near IL_0009: Stack underflow*/)[/*Error near IL_0009: Stack underflow*/] = (sbyte)/*Error near IL_0009: Stack underflow*/;
		if ((int)/*Error near IL_000c: Stack underflow*/ >= 8)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 2;
		/*Error: End of method reached without returning.*/;
	}

	public override void OOBMAFNFHCM()
	{
		HKNDIELMINJ();
	}

	public EJDBFJJAKCN(MHOBOHLHCGA NMMILDIJDLE, uint ONMOPBIIKHF, CanvasGroup IIHMKDNGOAA)
		: base(NMMILDIJDLE, ONMOPBIIKHF, IIHMKDNGOAA)
	{
		INJDNGLCGPC = null;
	}

	public override void ENGADFKMDHK()
	{
		base.ENGADFKMDHK();
		MCFPHPCNPJF = true;
		CIKOMNEDFOD.BDIBGPCBLAC(KGLHBNLBMMA: false);
		foreach (NOADNCDGBHJ item in INJDNGLCGPC)
		{
			item.PCFANCANBJF();
			item.AGHHMENBCAK(IDJOLHPECMD: false);
		}
		if (KMPKOHMBMDN != null)
		{
			KMPKOHMBMDN.OFCHJEBIIKP();
		}
	}

	public override void MHEEICBDOEE()
	{
		foreach (NOADNCDGBHJ item in INJDNGLCGPC)
		{
			item.MHEEICBDOEE();
		}
		base.MHEEICBDOEE();
		foreach (ComScreenItemV2 item2 in JGLJGKHJBCG)
		{
			item2.MHEEICBDOEE();
		}
		JGLJGKHJBCG.Clear();
	}

	[CompilerGenerated]
	private void GMIGGNHMPAD(object BPHHALPPCME)
	{
		MJCNDPFNFAC();
	}
}
