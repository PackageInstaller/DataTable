using System;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OJGDMLOLNAN : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class JBCALEINIFK
	{
		public string GOLAOIABNFD;

		public string NGKDJOAJPGD;

		public string BAMDAJDHFPC;

		public string JJHILCHPNAK;

		public uint EOBMMOOJGNG;

		public Action HMICNONLKOM;

		public Action KLOMACNFILM;

		public JBCALEINIFK(string FGEANDDHBBM, string FCMKJABEDAA, string IDHNGINGKFM, string ONNDKJCODMM, uint DKIBFPLNBEC, Action HOGJIIKOOPL, Action GGCJOHPPGBP)
		{
			GOLAOIABNFD = FGEANDDHBBM;
			NGKDJOAJPGD = FCMKJABEDAA;
			BAMDAJDHFPC = IDHNGINGKFM;
			JJHILCHPNAK = ONNDKJCODMM;
			EOBMMOOJGNG = DKIBFPLNBEC;
			HMICNONLKOM = HOGJIIKOOPL;
			KLOMACNFILM = GGCJOHPPGBP;
		}
	}

	private string FGEANDDHBBM;

	private string FCMKJABEDAA;

	private string IDHNGINGKFM;

	private string ONNDKJCODMM;

	private uint DKIBFPLNBEC;

	private Action HOGJIIKOOPL;

	private Action GGCJOHPPGBP;

	private LuaBindingNew EBPOFLJGDIC;

	private Text LDIMAGLOLCN;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private Button AHPKDCHMMLK;

	private Button GGPMFIEAIDD;

	private RectTransform INDJIGPILHB;

	private ScrollListChild CAGOOGALKNF;

	private ScrollListChild KOAOKFEEHHA;

	private Text KBOMLNAKKAE;

	private Text NNEEANDHHMG;

	private void DHKANLEIBBF(GameObject PJIBLJBPEAO)
	{
		OBBAHOMKLNP();
		HOGJIIKOOPL?.Invoke();
	}

	public OJGDMLOLNAN(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		if (MMCIMBBDCPD.CEGOMBCLFEM is JBCALEINIFK jBCALEINIFK)
		{
			FGEANDDHBBM = jBCALEINIFK.GOLAOIABNFD;
			FCMKJABEDAA = jBCALEINIFK.NGKDJOAJPGD;
			IDHNGINGKFM = jBCALEINIFK.BAMDAJDHFPC;
			ONNDKJCODMM = jBCALEINIFK.JJHILCHPNAK;
			DKIBFPLNBEC = jBCALEINIFK.EOBMMOOJGNG;
			HOGJIIKOOPL = jBCALEINIFK.HMICNONLKOM;
			GGCJOHPPGBP = jBCALEINIFK.KLOMACNFILM;
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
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

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(AHPKDCHMMLK).onClick = DHKANLEIBBF;
		MHCKECCEIAH.DCCGIKDBLPO(GGPMFIEAIDD).onClick = BAKJLBOOAIM;
		KBOMLNAKKAE.text = FGEANDDHBBM;
		NNEEANDHHMG.text = FCMKJABEDAA;
		LuaBindingNew component = AHPKDCHMMLK.GetComponent<LuaBindingNew>();
		LuaBindingNew component2 = GGPMFIEAIDD.GetComponent<LuaBindingNew>();
		component.GMBACJEEACH<Text>("mText_Name").text = IDHNGINGKFM;
		component2.GMBACJEEACH<Text>("mText_Name").text = ONNDKJCODMM;
		CLHCJFDJOKG cLHCJFDJOKG = new CLHCJFDJOKG(KOAOKFEEHHA.transform);
		cLHCJFDJOKG.PKBKGFGNFBL(DKIBFPLNBEC);
		cLHCJFDJOKG.HIKNKDMICKJ(JIFBELEBMFM: true);
	}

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

	private void BAKJLBOOAIM(GameObject PJIBLJBPEAO)
	{
		OBBAHOMKLNP();
		GGCJOHPPGBP?.Invoke();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		AHPKDCHMMLK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnConfirm");
		GGPMFIEAIDD = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBuy");
		INDJIGPILHB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_GrpBg");
		CAGOOGALKNF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpCurrency");
		KOAOKFEEHHA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpItem");
		KBOMLNAKKAE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TitleText");
		NNEEANDHHMG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextInfo");
	}
}
