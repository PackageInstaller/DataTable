using System;
using System.Collections.Generic;
using CommonFrameWork;
using Google.Protobuf.Collections;

public class EPNGHJICFMM : EJPIMCCPBIG
{
	public static void ODLBAOGDIBO(RepeatedField<GFBMOEAPICE> LPAHGDGJNPG)
	{
		AJILDKGGBCN(PNFENFGCBFM.MBJEKCKOAJM(LPAHGDGJNPG));
	}

	protected override OMBAEBPLJPG.BPLPGODEKHO FPKOKNHAMMA()
	{
		return OMBAEBPLJPG.BPLPGODEKHO.LotteryDrop;
	}

	protected override bool IAEAODFINFO(OMBAEBPLJPG OHLLHOPBMBI, bool LDIKKALICGJ)
	{
		GFBMOEAPICE gFBMOEAPICE = OHLLHOPBMBI.EELOAIHMKKI;
		if (gFBMOEAPICE == null)
		{
			return true;
		}
		Singleton<MHJIIPMGNOD>.Instance.EAADHCANEMA(gFBMOEAPICE);
		ODLBAOGDIBO(gFBMOEAPICE);
		return true;
	}

	public EPNGHJICFMM()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((IntPtr[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (IntPtr)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xF1*/;
	}

	private static void AJILDKGGBCN(OLIIKHPCCCM.AHHDMGBFBKG DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL.DLPFEINKOFO.Count != 0)
		{
			DMLAAAJAFLL.NHMNLLPJGGG = BGEFPEMGJHD;
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESLotteryDialog, DMLAAAJAFLL);
		}
	}

	public static void ODLBAOGDIBO(GFBMOEAPICE GCOGANNPGLI)
	{
		AJILDKGGBCN(PNFENFGCBFM.MBJEKCKOAJM(GCOGANNPGLI));
	}

	private static void BGEFPEMGJHD(OLIIKHPCCCM.AHHDMGBFBKG DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("不可能出现....");
			return;
		}
		List<LDMENBGKIJH.IELKILNPLGN> list = null;
		if (DMLAAAJAFLL.DLPFEINKOFO != null)
		{
			foreach (OLIIKHPCCCM.NEBGIAKMDNP item in DMLAAAJAFLL.DLPFEINKOFO)
			{
				if (item?.CDLGLPAMBLK == null)
				{
					continue;
				}
				foreach (JBPHAKJJJHI.NGJAGBLHHFK item2 in item.CDLGLPAMBLK)
				{
					if (item2 != null && item2.KCCMFLEKIJF && item2.HFECNFHCGGM != 0 && item2.PLOJGEPEHHL != 0)
					{
						if (list == null)
						{
							list = new List<LDMENBGKIJH.IELKILNPLGN>();
						}
						list.Add(new LDMENBGKIJH.IELKILNPLGN
						{
							HFECNFHCGGM = item2.HFECNFHCGGM,
							PLOJGEPEHHL = item2.PLOJGEPEHHL,
							BBLMCHADOPG = item2.BBLMCHADOPG
						});
					}
				}
			}
		}
		if (list == null || list.Count == 0)
		{
			DMLAAAJAFLL.IDNFMHKAINI?.Invoke();
			return;
		}
		list.Sort((LDMENBGKIJH.IELKILNPLGN a, LDMENBGKIJH.IELKILNPLGN b) =>
		{
			if (a.BBLMCHADOPG && !b.BBLMCHADOPG)
			{
				return -1;
			}
			if (!a.BBLMCHADOPG && b.BBLMCHADOPG)
			{
				return 1;
			}
			int num = HOMJKCMHFCE.OMFPOKKFHHO(a.HFECNFHCGGM)?.IILPPJKCLIO ?? 1;
			int num2 = HOMJKCMHFCE.OMFPOKKFHHO(b.HFECNFHCGGM)?.IILPPJKCLIO ?? 1;
			return (num != num2) ? num2.CompareTo(num) : a.HFECNFHCGGM.CompareTo(b.HFECNFHCGGM);
		});
		LDMENBGKIJH.OBLFBAJCNJF lCHDHKPOFMB = new LDMENBGKIJH.OBLFBAJCNJF
		{
			NAKOOJHAIBA = DMLAAAJAFLL.NAKOOJHAIBA,
			IHCJFLMFEPO = HOMJKCMHFCE.OEFJKLGKDEC(2010053),
			CDLGLPAMBLK = list,
			BCCJGGAOEBJ = DMLAAAJAFLL.IDNFMHKAINI
		};
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESLotteryReceiveDialog, lCHDHKPOFMB);
	}
}
