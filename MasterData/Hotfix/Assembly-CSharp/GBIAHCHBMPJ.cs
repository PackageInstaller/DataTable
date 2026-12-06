using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GBIAHCHBMPJ : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public MLOBFBNHHHG NMFNCAJDPAA;

	private uint KKNKCAKIKIE;

	private uint GFCPGBHJGNN;

	private Dictionary<uint, int> OJHODPDLBKN = new Dictionary<uint, int>();

	private RepeatedField<uint> BMPAGFIFFDE;

	private MIDFACGIAKO OOKFGAFBANN;

	private List<POGIBKOOGKK> LDOJCMJOCIK = new List<POGIBKOOGKK>();

	private List<ONCOKMIIGEG> HIBGJEDABEM = new List<ONCOKMIIGEG>();

	private Dictionary<int, int> CEOJDFHOJGN = new Dictionary<int, int>();

	private List<int> HLAJBIFJJNA = new List<int>();

	private int JOHLHFMCCPE = -1;

	private int EFPLBCBBJNH;

	private int DDGNGLPBODC;

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild FAHNHJHIINI;

	private ScrollListChild CDMDPMJEKLB;

	private Text LDIMAGLOLCN;

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void HEIOIBOCHLK()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I4, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	[CompilerGenerated]
	private void NLBOAKODONP(object BPHHALPPCME)
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ < (int)((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	public GBIAHCHBMPJ(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		NMFNCAJDPAA = BLBAOLKJKLI.CEGOMBCLFEM as MLOBFBNHHHG;
	}

	[CompilerGenerated]
	private void NMJDOLAGPDL(object BPHHALPPCME)
	{
		GFJDEFLHLDC();
	}

	private void GFJDEFLHLDC()
	{
		NMFNCAJDPAA.LBMGENDDBAI = () =>
		{
			Singleton<HNODGCDADKL>.Instance.KIFBIJDKLMC(JBMCOJOIJKO.FNFAPNNDOMG.PMBOGKDFDJP.MiniGameFlipCard, (int errCode) =>
			{
				if (errCode == -1000001)
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnConfirmEvent, JBMCOJOIJKO.FNFAPNNDOMG.PMBOGKDFDJP.MiniGameFlipCard, null);
				}
			});
		};
		OBBAHOMKLNP();
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIActivityTourRewardDialog, NMFNCAJDPAA);
	}

	protected override void ALOHINJCNFG()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*OpCode not supported: DebugBreak*/;
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)/*Error near IL_0004: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void BBGFDHAOCDG(int JFDBEBMJNEE, ONCOKMIIGEG OIAPNLFMIFI)
	{
		if (DDGNGLPBODC >= BMPAGFIFFDE.Count)
		{
			return;
		}
		if (DDGNGLPBODC == BMPAGFIFFDE.Count - 1)
		{
			foreach (ONCOKMIIGEG item in HIBGJEDABEM)
			{
				item.LIFGEAPPCNK(NMBFAHLNFFF: false);
			}
		}
		uint lAKMBNMDEAB = BMPAGFIFFDE[DDGNGLPBODC];
		OIAPNLFMIFI.GCIGLEJIGJG(lAKMBNMDEAB);
		DDGNGLPBODC++;
		JPEAOPCAEDK.EBPLGDHFGAM($"第{DDGNGLPBODC}次翻牌，点的第{JFDBEBMJNEE + 1}块牌子");
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		FAHNHJHIINI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpReward");
		CDMDPMJEKLB = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpFlip");
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		Singleton<MessageSystemEx>.Instance.RemoveListener(LNMNGHLKAMN.OnFlipCardEnd, GFJDEFLHLDC);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LNMNGHLKAMN.OnFlipTipsChange, ENGDKLKLHCH);
		foreach (POGIBKOOGKK item in LDOJCMJOCIK)
		{
			item.MHEEICBDOEE();
		}
		LDOJCMJOCIK.Clear();
		foreach (ONCOKMIIGEG item2 in HIBGJEDABEM)
		{
			item2.MHEEICBDOEE();
		}
		HIBGJEDABEM.Clear();
		HLAJBIFJJNA.Clear();
		CEOJDFHOJGN.Clear();
	}

	private void BKLNOBHICGJ()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(LNMNGHLKAMN.OnFlipCardEnd, GFJDEFLHLDC);
		Singleton<MessageSystemEx>.Instance.AddListener(LNMNGHLKAMN.OnFlipTipsChange, ENGDKLKLHCH);
	}

	private void MKHLFCNAION()
	{
		if (JOHLHFMCCPE >= 0 && JOHLHFMCCPE < HIBGJEDABEM.Count)
		{
			HIBGJEDABEM.get_Item(JOHLHFMCCPE).PDPNHMKHHCN();
		}
		JOHLHFMCCPE = BPEABJHNNOE.BJAJAFCJOJB(HLAJBIFJJNA);
		HIBGJEDABEM.get_Item(JOHLHFMCCPE).CPCHGLNICCL();
	}

	private void BLNADMDHGNK()
	{
		for (int i = 0; i < OOKFGAFBANN.BJHIGAPDGBP.Count; i++)
		{
			CGDHPKGCMEG dataById = LKPKEOCIFAI.CJEBKEMLJOF.GetDataById(OOKFGAFBANN.BJHIGAPDGBP[i]);
			POGIBKOOGKK pOGIBKOOGKK = new POGIBKOOGKK(FAHNHJHIINI.GHHMGPGKEBD());
			pOGIBKOOGKK.PKBKGFGNFBL(dataById);
			LDOJCMJOCIK.Add(pOGIBKOOGKK);
			CEOJDFHOJGN.Add(pOGIBKOOGKK.DGFOFDJFBIJ, i);
			if (i + 1 == KKNKCAKIKIE)
			{
				GFCPGBHJGNN = (uint)pOGIBKOOGKK.DGFOFDJFBIJ;
			}
		}
		foreach (POGIBKOOGKK item in LDOJCMJOCIK)
		{
			item.IIOABMACGMK.SetAsFirstSibling();
		}
		JOHLHFMCCPE = -1;
		DDGNGLPBODC = 0;
		EFPLBCBBJNH = 0;
		for (int j = 0; j < 9; j++)
		{
			ONCOKMIIGEG oNCOKMIIGEG = new ONCOKMIIGEG(CDMDPMJEKLB.GHHMGPGKEBD());
			oNCOKMIIGEG.LJCOPBIBGJG(j, BBGFDHAOCDG);
			HIBGJEDABEM.Add(oNCOKMIIGEG);
		}
	}

	private void GFJDEFLHLDC(DNJBEJGCEKM DKMPBDOFJNA)
	{
		int num = (int)DKMPBDOFJNA.PGLIFEADPLM;
		HLAJBIFJJNA.Remove(num);
		JPEAOPCAEDK.EBPLGDHFGAM($"完成了第{EFPLBCBBJNH + 1}次翻牌，点的第{num + 1}块牌子");
		uint key = BMPAGFIFFDE[EFPLBCBBJNH];
		LDOJCMJOCIK.get_Item(CEOJDFHOJGN.get_Item((int)key)).FJAOONEBIHP();
		EFPLBCBBJNH++;
		if (EFPLBCBBJNH < BMPAGFIFFDE.Count)
		{
			return;
		}
		LDOJCMJOCIK.get_Item((int)(KKNKCAKIKIE - 1)).FKHKJLLHDAL();
		int num2 = 0;
		for (int i = 0; i < HIBGJEDABEM.Count; i++)
		{
			HIBGJEDABEM.get_Item(i).LIFGEAPPCNK(NMBFAHLNFFF: false);
			HIBGJEDABEM.get_Item(i).HMNPJGGCJKO();
			if (HIBGJEDABEM.get_Item(i).DGFOFDJFBIJ == GFCPGBHJGNN)
			{
				HIBGJEDABEM.get_Item(i).ICEGILBLCNF((float)num2 * 0.25f);
				num2++;
			}
		}
		JMNKAHAFJKC(2f, (object BPHHALPPCME) =>
		{
			GFJDEFLHLDC();
		});
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		BPEABJHNNOE.JFHELBAHNIM(EANLGNOHIBE);
		CGDHPKGCMEG dataById = LKPKEOCIFAI.CJEBKEMLJOF.GetDataById(NMFNCAJDPAA.JHNIONLDMFA);
		OOKFGAFBANN = LKPKEOCIFAI.APCEODIKKOJ.GetDataById(dataById.NLNIODAMACF);
		KKNKCAKIKIE = dataById.LLHOLOLDGHL;
		NICAMBEOHOH dataById2 = LKPKEOCIFAI.LOKEIHGDLCH.GetDataById(dataById.LLHOLOLDGHL);
		if (dataById2 != null)
		{
			OJHODPDLBKN.Clear();
			foreach (uint item in dataById2.BJHIGAPDGBP)
			{
				DPLNPIIIFOI dataById3 = LKPKEOCIFAI.KKNEPGBDGAP.GetDataById(item);
				OJHODPDLBKN.Add(item, (int)dataById3.HKBKMKOIBMD);
			}
			uint num = BPEABJHNNOE.OLHNGIBBFEO(OJHODPDLBKN);
			DPLNPIIIFOI dataById4 = LKPKEOCIFAI.KKNEPGBDGAP.GetDataById(num);
			BMPAGFIFFDE = dataById4.CJNEODFGAGP;
		}
		HLAJBIFJJNA.Clear();
		HLAJBIFJJNA.AddRange(new List<int> { 0, 1, 2, 3, 4, 5, 6, 7, 8 });
		JPEAOPCAEDK.EBPLGDHFGAM(BMPAGFIFFDE.ToString());
		BKLNOBHICGJ();
		BLNADMDHGNK();
		JMNKAHAFJKC(3f, (object BPHHALPPCME) =>
		{
			//IL_0004: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0006: Stack underflow*/ < (int)((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/])
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		});
	}

	private void ENGDKLKLHCH(DNJBEJGCEKM DKMPBDOFJNA)
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ < (int)((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}
}
