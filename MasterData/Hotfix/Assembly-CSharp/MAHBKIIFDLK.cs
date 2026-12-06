using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

public class MAHBKIIFDLK : OGCELHEDEOL
{
	private bool MCFPHPCNPJF = true;

	private ELFHGMIKNKC KMPKOHMBMDN;

	private List<BBIPLPPPFFN> JCPCIDBBCPH = new List<BBIPLPPPFFN>();

	private List<NOADNCDGBHJ> INJDNGLCGPC;

	private void NLJEHPDKONE()
	{
		JCPCIDBBCPH.Clear();
		List<BBIPLPPPFFN> list = Singleton<EEDEOLNDCFF>.Instance.FPNGLKMIJOJ();
		if (list == null)
		{
			return;
		}
		for (int i = 0; i < list.Count; i++)
		{
			BBIPLPPPFFN bBIPLPPPFFN = list.get_Item(i);
			if (bBIPLPPPFFN != null)
			{
				OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(bBIPLPPPFFN.CICBJAGANKJ);
				if (dataById != null && dataById.LHDBHFGNLEJ != 0)
				{
					JCPCIDBBCPH.Add(bBIPLPPPFFN);
				}
			}
		}
		if (JCPCIDBBCPH.Count > 0)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIComExpirationPopDialog, JCPCIDBBCPH);
		}
	}

	public override void FJCKNDEFDKB()
	{
		base.FJCKNDEFDKB();
		CIKOMNEDFOD.BDIBGPCBLAC(KGLHBNLBMMA: true);
		CIKOMNEDFOD.JIEDEFFGOIN(KGLHBNLBMMA: false);
		CIKOMNEDFOD.EHMENBBMPBH(KGLHBNLBMMA: false);
		NLJEHPDKONE();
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

	public MAHBKIIFDLK(MHOBOHLHCGA NMMILDIJDLE, uint ONMOPBIIKHF, CanvasGroup IIHMKDNGOAA)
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

	public override void LCLBPPALKCI()
	{
		OOBMAFNFHCM();
		NLJEHPDKONE();
	}

	private void HPMKHHBEEJC()
	{
		if (INJDNGLCGPC == null)
		{
			INJDNGLCGPC = new List<NOADNCDGBHJ>();
			StcTableDataMap<CDLPODLFJMG> stcTableDataMap = LKPKEOCIFAI.BGNBEBPNFMK;
			Transform original = CIKOMNEDFOD.JKJIPOOHDMK(out var NMMILDIJDLE);
			for (int i = 0; i < stcTableDataMap.Count; i++)
			{
				NOADNCDGBHJ nOADNCDGBHJ = new NOADNCDGBHJ(Object.Instantiate(original, NMMILDIJDLE));
				nOADNCDGBHJ.PKBKGFGNFBL(stcTableDataMap[i]);
				INJDNGLCGPC.Add(nOADNCDGBHJ);
			}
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

	public override void OOBMAFNFHCM()
	{
		HPMKHHBEEJC();
	}

	[CompilerGenerated]
	private void HBFLMNNMAOM(object BPHHALPPCME)
	{
		MJCNDPFNFAC();
	}

	public override void MHEEICBDOEE()
	{
		for (int i = 0; i < INJDNGLCGPC.Count; i++)
		{
			INJDNGLCGPC.get_Item(i).MHEEICBDOEE();
		}
		base.MHEEICBDOEE();
	}
}
