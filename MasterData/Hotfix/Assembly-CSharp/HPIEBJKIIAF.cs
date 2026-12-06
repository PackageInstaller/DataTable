using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.ExternalTools.Browsers;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HPIEBJKIIAF : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private static bool JHPECIMBFIG;

	private List<string> OFNAHCDJEPK = new List<string>();

	private Action LBMGENDDBAI;

	private bool HPBIEIFPJGA;

	private AJKNCHEJGEA JOHJLLCFNCC;

	private LuaBindingNew EBPOFLJGDIC;

	private Button DFKHKPJCBEP;

	private BrowserHelper OOPBKOINELO;

	private RectTransform ILBNOKLMDJP;

	private RectTransform LIGHKPBNEGM;

	private void KHCJDBILGHP(DNJBEJGCEKM DKMPBDOFJNA)
	{
		string text = DKMPBDOFJNA.PGLIFEADPLM.ToString();
		OFNAHCDJEPK.Add(text);
		OOPBKOINELO.FJCKNDEFDKB(text);
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		if (JOHJLLCFNCC != null)
		{
			JOHJLLCFNCC.OFCHJEBIIKP();
			JOHJLLCFNCC = null;
		}
		if (JHPECIMBFIG)
		{
			OOPBKOINELO.ENGADFKMDHK();
			FMEBAMIBCNF.CCOGMDMLLJN();
			JHPECIMBFIG = false;
		}
		LBMGENDDBAI?.Invoke();
	}

	public HPIEBJKIIAF(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
	}

	private void DOHGDLMKCCI(DNJBEJGCEKM DKMPBDOFJNA)
	{
		ILBNOKLMDJP.KJKHOEOBEPE(JLDANEKNAAH: true);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		LBMGENDDBAI = MMCIMBBDCPD.CEGOMBCLFEM as Action;
		JHPECIMBFIG = true;
		MLMKNPCIAIB(1010u, KHCJDBILGHP);
		MLMKNPCIAIB(1382u, IGLBPNJEJOC);
		MLMKNPCIAIB(1453u, APOKMIGBIJK);
		MLMKNPCIAIB(1452u, AAJPLABLHLH);
		MLMKNPCIAIB(1011u, NAIEJAEGLLC);
		MLMKNPCIAIB(1012u, DOHGDLMKCCI);
		IPPHGLHMOEI(LBMGENDDBAI);
	}

	private void LGNBAMPEMPD(bool JMIBAFKJDJF)
	{
		OOPBKOINELO.IGAKFEBDJKI(JMIBAFKJDJF);
		LIGHKPBNEGM.KJKHOEOBEPE(!JMIBAFKJDJF);
	}

	private void AAJPLABLHLH(DNJBEJGCEKM DKMPBDOFJNA)
	{
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	public static void PGGIPMNNIKI(Action LBMGENDDBAI = null)
	{
		if (JHPECIMBFIG && FMEBAMIBCNF.JNNADCCEOJF)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIPostBrowser, LBMGENDDBAI);
		}
		else
		{
			LBMGENDDBAI?.Invoke();
		}
	}

	private void IGLBPNJEJOC(DNJBEJGCEKM DKMPBDOFJNA)
	{
		LBMGENDDBAI = null;
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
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

	private void IPPHGLHMOEI(Action LBMGENDDBAI)
	{
		ILBNOKLMDJP.KJKHOEOBEPE(JLDANEKNAAH: true);
		MHCKECCEIAH.DCCGIKDBLPO(DFKHKPJCBEP).onClick = (GameObject PJIBLJBPEAO) =>
		{
			if (OFNAHCDJEPK.Count > 1)
			{
				string fMBBPDFFBOA = OFNAHCDJEPK.get_Item(OFNAHCDJEPK.Count - 1);
				OFNAHCDJEPK.RemoveAt(OFNAHCDJEPK.Count - 1);
				OOPBKOINELO.FJCKNDEFDKB(fMBBPDFFBOA);
			}
			else
			{
				ENGADFKMDHK();
			}
		};
		string postWebUrl = ClientConfig.GetPostWebUrl();
		OFNAHCDJEPK.Add(postWebUrl);
		HPBIEIFPJGA = false;
		OOPBKOINELO.FJCKNDEFDKB(postWebUrl, DBCBNIIACHO.Normal, () =>
		{
			if (JOHJLLCFNCC == null)
			{
				LGNBAMPEMPD(JMIBAFKJDJF: true);
			}
			HPBIEIFPJGA = true;
			if (Singleton<KOOODOBOGBA>.Instance.LIMOMLFDKAH().LLODOHKONNJ.NHKPCEKHMKG != 554 && Singleton<KOOODOBOGBA>.Instance.LIMOMLFDKAH().LLODOHKONNJ.NHKPCEKHMKG != 549)
			{
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIPostBrowser);
			}
		});
		LGNBAMPEMPD(JMIBAFKJDJF: false);
		if (JOHJLLCFNCC != null)
		{
			JOHJLLCFNCC.OFCHJEBIIKP();
			JOHJLLCFNCC = null;
		}
		JOHJLLCFNCC = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object BPHHALPPCME) =>
		{
			if (HPBIEIFPJGA)
			{
				LGNBAMPEMPD(JMIBAFKJDJF: true);
			}
			JOHJLLCFNCC = null;
		});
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

	private void APOKMIGBIJK(DNJBEJGCEKM DKMPBDOFJNA)
	{
	}

	[CompilerGenerated]
	private void NENENDFPEDA(object BPHHALPPCME)
	{
		if (HPBIEIFPJGA)
		{
			LGNBAMPEMPD(JMIBAFKJDJF: true);
		}
		JOHJLLCFNCC = null;
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void NAIEJAEGLLC(DNJBEJGCEKM DKMPBDOFJNA)
	{
		ILBNOKLMDJP.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	[CompilerGenerated]
	private void FLOFPEIFMHB()
	{
		if (JOHJLLCFNCC == null)
		{
			LGNBAMPEMPD(JMIBAFKJDJF: true);
		}
		HPBIEIFPJGA = true;
		if (Singleton<KOOODOBOGBA>.Instance.LIMOMLFDKAH().LLODOHKONNJ.NHKPCEKHMKG != 554 && Singleton<KOOODOBOGBA>.Instance.LIMOMLFDKAH().LLODOHKONNJ.NHKPCEKHMKG != 549)
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIPostBrowser);
		}
	}

	private void ENGADFKMDHK()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIPostBrowser);
	}

	[CompilerGenerated]
	private void FJAOOGBCKNL(GameObject PJIBLJBPEAO)
	{
		if (OFNAHCDJEPK.Count > 1)
		{
			string fMBBPDFFBOA = OFNAHCDJEPK.get_Item(OFNAHCDJEPK.Count - 1);
			OFNAHCDJEPK.RemoveAt(OFNAHCDJEPK.Count - 1);
			OOPBKOINELO.FJCKNDEFDKB(fMBBPDFFBOA);
		}
		else
		{
			ENGADFKMDHK();
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		DFKHKPJCBEP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BgClose");
		OOPBKOINELO = EBPOFLJGDIC.GMBACJEEACH<BrowserHelper>("mBrowser");
		ILBNOKLMDJP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mPanelRoot");
		LIGHKPBNEGM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Loading");
	}
}
