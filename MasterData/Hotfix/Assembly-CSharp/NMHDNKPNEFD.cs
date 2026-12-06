using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NMHDNKPNEFD : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private GCHALHNLMBC MDDIBFHAFPK;

	private ACOFFKBMENI APPPNMOIMFH;

	private LuaBindingNew EBPOFLJGDIC;

	private Button OMBLGEKENFA;

	private Button EOEFCKDNDBN;

	private ScrollListChild LLBNOABKOLN;

	private ScrollListChild GMGEGMJBIFB;

	private GFButton HILCJOFGADC;

	private Button HJKGEEEEEBD;

	private Button JKHELMAJPMP;

	private ScrollListChild JMANIGDOEOI;

	private ScrollListChild OHOLHOLGEDN;

	protected override async void HEIOIBOCHLK()
	{
		MDDIBFHAFPK.PHDODLPGOMD();
	}

	private void BOOFDLBIJJB(DNJBEJGCEKM DKMPBDOFJNA)
	{
		MDDIBFHAFPK.OPKEEBGFJPB();
		APPPNMOIMFH.BFGDLCJNHGK();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		OMBLGEKENFA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Back");
		EOEFCKDNDBN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Home");
		LLBNOABKOLN = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_BaseTalent");
		GMGEGMJBIFB = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_SeasonTalent");
		HILCJOFGADC = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Reset");
		HJKGEEEEEBD = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBaseTalent");
		JKHELMAJPMP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnMapTalent");
		JMANIGDOEOI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_TalentInfo");
		OHOLHOLGEDN = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_ChangeMap");
	}

	protected override void ALOHINJCNFG()
	{
		//IL_0004: Invalid comparison between Unknown and F4
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*OpCode not supported: DebugBreak*/;
		if ((float)/*Error near IL_0006: Stack underflow*/ > ((float[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ > /*Error near IL_0008: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0008: Unknown opcode: 0xC4*/;
	}

	public NMHDNKPNEFD(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
	{
		//IL_000e: Invalid comparison between I4 and F8
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (3.0 > -4.181865092658723E-162)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0012: Stack underflow*/ != /*Error near IL_0012: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		switch ((int)/*Error near IL_0018: Stack underflow*/)
		{
		default:
			/*Error: End of method reached without returning.*/;
		}
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	[CompilerGenerated]
	private void HGIAEHNKAIA(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private void GAEDOLCOOKD(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESOutsideTalentResetDialog, GCHALHNLMBC.CDDKDKDHOIF.EGKGCKCLHHJ);
	}

	protected override void FALCDMCOLAO()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(43005u, BOOFDLBIJJB);
		Singleton<MessageSystemEx>.Instance.RemoveListener(43003u, BOOFDLBIJJB);
		base.FALCDMCOLAO();
		MDDIBFHAFPK.KOGPBNFAJAA();
		APPPNMOIMFH.PKBKGFGNFBL(0u);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		GMGEGMJBIFB.KJKHOEOBEPE(JLDANEKNAAH: false);
		HJKGEEEEEBD.KJKHOEOBEPE(JLDANEKNAAH: false);
		JKHELMAJPMP.KJKHOEOBEPE(JLDANEKNAAH: false);
		OHOLHOLGEDN.KJKHOEOBEPE(JLDANEKNAAH: false);
		MDDIBFHAFPK = new GCHALHNLMBC(LLBNOABKOLN.GHHMGPGKEBD(), this);
		APPPNMOIMFH = new ACOFFKBMENI(JMANIGDOEOI.GHHMGPGKEBD());
		JMANIGDOEOI.KJKHOEOBEPE(JLDANEKNAAH: false);
		MHCKECCEIAH.DCCGIKDBLPO(OMBLGEKENFA).onClick = (GameObject PJIBLJBPEAO) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		};
		MHCKECCEIAH.DCCGIKDBLPO(EOEFCKDNDBN).onClick = (GameObject go) =>
		{
			_ = 3;
			/*Error near IL_0001: Unknown opcode: 0xEC*/;
		};
		LLBNOABKOLN.KJKHOEOBEPE(JLDANEKNAAH: true);
		Singleton<MessageSystemEx>.Instance.AddListener(43005u, BOOFDLBIJJB);
		Singleton<MessageSystemEx>.Instance.AddListener(43003u, BOOFDLBIJJB);
		MHCKECCEIAH.DCCGIKDBLPO(HILCJOFGADC).onClick = GAEDOLCOOKD;
	}

	protected override void HEKGDJBHLCE()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Invalid comparison between Unknown and F8
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((double)/*Error near IL_0006: Stack underflow*/ > ((double[])/*Error near IL_0004: Stack underflow*/)[checked(/*Error near IL_0003: Stack underflow*/ - /*Error near IL_0003: Stack underflow*/)])
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ > /*Error near IL_0008: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0008: Unknown opcode: 0xC4*/;
	}

	public void LPIEOEAHMAG(uint EGKGCKCLHHJ)
	{
		if (EGKGCKCLHHJ != 0)
		{
			JMANIGDOEOI.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		APPPNMOIMFH.PKBKGFGNFBL(EGKGCKCLHHJ);
	}

	protected override void LKOLLIOIEBI()
	{
		MDDIBFHAFPK.LKOLLIOIEBI();
		base.LKOLLIOIEBI();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}
}
