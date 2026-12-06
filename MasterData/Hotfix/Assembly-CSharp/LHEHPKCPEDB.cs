using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LHEHPKCPEDB : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private MBODMMLLPAP HINBFAIAKCA;

	private AMOLJFDNBBA JOLOLDJJFLE;

	private List<OHMGIJNGAAA> HFEFEINFMKI = new List<OHMGIJNGAAA>();

	private LuaBindingNew EBPOFLJGDIC;

	private Text LDIMAGLOLCN;

	private Text DCLHIBHKHKB;

	private Text BALPIFAECBK;

	private Text PKFKHBDEMNG;

	private Text NHPFLPCEEAA;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private RectTransform INDJIGPILHB;

	private ScrollListChild CAGOOGALKNF;

	private RectTransform HFGHFMJGDEH;

	private LuaBindingNew IFJOBKNLOLB;

	private Image JDBFAIJKGCM;

	private void FPACMHCIAJP(GameObject PJIBLJBPEAO)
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

	private void JOPOBCPDHCB()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = FPACMHCIAJP;
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = FPACMHCIAJP;
	}

	public LHEHPKCPEDB(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
	}

	private void HEGOGHKPHMJ()
	{
		uint num = HINBFAIAKCA.AHKECFPCJMB;
		uint num2 = Singleton<BGOLELMCJCK>.Instance.MHGAHHKJAFJ;
		List<BAIKBMBFLNB> list = new List<BAIKBMBFLNB>();
		MEPCGBPLBCN dataById = LKPKEOCIFAI.EMGNJCGAOEH.GetDataById(num2);
		if (dataById == null)
		{
			return;
		}
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			uint num3 = dataById.BJHIGAPDGBP[i];
			BAIKBMBFLNB dataById2 = LKPKEOCIFAI.BNHLMENJBNG.GetDataById(num3);
			if (dataById2.PAPJDGEPNMB == num)
			{
				list.Add(dataById2);
			}
		}
		for (int j = 0; j < list.Count; j++)
		{
			OHMGIJNGAAA oHMGIJNGAAA = new OHMGIJNGAAA(Object.Instantiate(IFJOBKNLOLB.transform, HFGHFMJGDEH));
			oHMGIJNGAAA.PKBKGFGNFBL(list.get_Item(j));
			oHMGIJNGAAA.AGHHMENBCAK(IDJOLHPECMD: true);
			HFEFEINFMKI.Add(oHMGIJNGAAA);
		}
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

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		JOPOBCPDHCB();
		HINBFAIAKCA = Singleton<BGOLELMCJCK>.Instance.EDCBMGDOMME;
		CIBHKKGJLFC();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		for (int i = 0; i < HFEFEINFMKI.Count; i++)
		{
			HFEFEINFMKI.get_Item(i).MHEEICBDOEE();
		}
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

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		BALPIFAECBK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Des");
		PKFKHBDEMNG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name_1");
		NHPFLPCEEAA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Des_1");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		INDJIGPILHB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_GrpBg");
		CAGOOGALKNF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpCurrency");
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content");
		IFJOBKNLOLB = EBPOFLJGDIC.GMBACJEEACH<LuaBindingNew>("mGrpBuff_LuaBind");
		JDBFAIJKGCM = EBPOFLJGDIC.GMBACJEEACH<Image>("mIcon_BuffWeek");
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void CIBHKKGJLFC()
	{
		JOLOLDJJFLE = LKPKEOCIFAI.NFIPDEKIKMN.GetDataById(HINBFAIAKCA.CPDJOLKJDGL);
		DCLHIBHKHKB.text = JOLOLDJJFLE.LOFOELMBDBM.EFBNCCHMFCE;
		Text bALPIFAECBK = BALPIFAECBK;
		string text = (BALPIFAECBK.text = Singleton<BGOLELMCJCK>.Instance.EFNLGEADBIC(HINBFAIAKCA.CPDJOLKJDGL));
		bALPIFAECBK.text = text;
		JDBFAIJKGCM.sprite = APCFNMEIDEM.EDNEPIAHFOO(JOLOLDJJFLE.POCDOGDOJGI);
		IFJOBKNLOLB.KJKHOEOBEPE(JLDANEKNAAH: false);
		HEGOGHKPHMJ();
	}
}
