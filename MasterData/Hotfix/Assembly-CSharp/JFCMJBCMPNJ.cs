using System.Collections.Generic;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JFCMJBCMPNJ : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private List<GHFEFGAOKDF> MADPGAHGNOL;

	private List<GHFEFGAOKDF> JAPABJLBAJA = new List<GHFEFGAOKDF>();

	private LuaBindingNew EBPOFLJGDIC;

	private Button OMBLGEKENFA;

	private Button EOEFCKDNDBN;

	private SuperGridScrollerController LNANFBNEMII;

	private ScrollListChild HFGHFMJGDEH;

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

	public void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem FJBGLHBOJJI)
	{
		GHFEFGAOKDF dMLAAAJAFLL = JAPABJLBAJA.get_Item(JFDBEBMJNEE);
		(FJBGLHBOJJI.DMLAAAJAFLL as EJCMCBBBHPK).PKBKGFGNFBL(dMLAAAJAFLL);
	}

	public JFCMJBCMPNJ(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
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

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		OMBLGEKENFA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Back");
		EOEFCKDNDBN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Home");
		LNANFBNEMII = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mVirtualListEx_Content");
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mTrans_Content");
	}

	public void BLCBNKFKDDL()
	{
		LNANFBNEMII.FNDPOPNPFMI = IMEGMNLEKDE;
		LNANFBNEMII.PLPAJEHLGFB = IBKHNIKNMJB;
		LNANFBNEMII.NDHGHLJMJKB = JAPABJLBAJA.Count;
		LNANFBNEMII.OOBMAFNFHCM();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MADPGAHGNOL = Singleton<DMDCDBLCFBL>.Instance.MPPDADILHJD();
		JAPABJLBAJA.Clear();
		foreach (GHFEFGAOKDF item in MADPGAHGNOL)
		{
			if (HOMJKCMHFCE.LCKCNCHCODK(item.IHCHOJFOAAJ, HOMJKCMHFCE.AMIMOHLAOML.ChapterCg))
			{
				JAPABJLBAJA.Add(item);
			}
		}
		FJNHIPFPBME();
		BLCBNKFKDDL();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		BLCBNKFKDDL();
	}

	public void IMEGMNLEKDE(LoopGridViewItem FJBGLHBOJJI)
	{
		EJCMCBBBHPK iMBDBDFDNLH = new EJCMCBBBHPK(FJBGLHBOJJI.HEBBAPGFALO);
		FJBGLHBOJJI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	public void FJNHIPFPBME()
	{
		MHCKECCEIAH.DCCGIKDBLPO(OMBLGEKENFA.gameObject).onClick = (GameObject x) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIArchivesCenterCGPanelV2);
		};
		MHCKECCEIAH.DCCGIKDBLPO(EOEFCKDNDBN.gameObject).onClick = (GameObject x) =>
		{
			_ = 3;
			/*Error near IL_0001: Unknown opcode: 0xEC*/;
		};
	}
}
