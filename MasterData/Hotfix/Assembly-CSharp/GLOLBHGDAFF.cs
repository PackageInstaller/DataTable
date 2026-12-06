using System.Runtime.CompilerServices;
using CommonFrameWork;
using UI.UIGizmos.uHyperTextExtensions;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GLOLBHGDAFF : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class IIAJLAGMLFG
	{
		public string GOLAOIABNFD;

		public string NGKDJOAJPGD;

		public IIAJLAGMLFG(string FGEANDDHBBM, string FCMKJABEDAA)
		{
			GOLAOIABNFD = FGEANDDHBBM;
			NGKDJOAJPGD = FCMKJABEDAA;
		}
	}

	private IIAJLAGMLFG CEKANOJKCOD;

	private LuaBindingNew EBPOFLJGDIC;

	private Button DFKHKPJCBEP;

	private Button GDAFPBPJKPG;

	private Text MDPHBEDHNFI;

	private UIRichText EGGFMCMCMOK;

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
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

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		DFKHKPJCBEP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BgClose");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		EGGFMCMCMOK = EBPOFLJGDIC.GMBACJEEACH<UIRichText>("mText_Content");
	}

	public GLOLBHGDAFF(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		if (BLBAOLKJKLI.CEGOMBCLFEM is IIAJLAGMLFG cEKANOJKCOD)
		{
			CEKANOJKCOD = cEKANOJKCOD;
		}
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = (GameObject BPHHALPPCME) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		};
		MHCKECCEIAH.DCCGIKDBLPO(DFKHKPJCBEP).onClick = (GameObject BPHHALPPCME) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		};
	}

	private void LBCCEJJHPBL()
	{
		MDPHBEDHNFI.text = CEKANOJKCOD?.GOLAOIABNFD;
		EGGFMCMCMOK.text = CEKANOJKCOD?.NGKDJOAJPGD;
	}

	[CompilerGenerated]
	private void CMJHBAFOFHF(GameObject BPHHALPPCME)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	public static void FJCKNDEFDKB(string FGEANDDHBBM, string FCMKJABEDAA, KOOODOBOGBA.OFPKOLFGBEM NCIOMIIICEK = KOOODOBOGBA.OFPKOLFGBEM.Default, bool GAMGJNIMBJF = false)
	{
		IIAJLAGMLFG lCHDHKPOFMB = new IIAJLAGMLFG(FGEANDDHBBM, FCMKJABEDAA);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(GAMGJNIMBJF ? LODPNJFOIBN.UIESComDescriptionDialog : LODPNJFOIBN.UIComDescriptionDialog, lCHDHKPOFMB, 0u, NCIOMIIICEK);
	}

	[CompilerGenerated]
	private void HGIAEHNKAIA(GameObject BPHHALPPCME)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		LBCCEJJHPBL();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}
}
