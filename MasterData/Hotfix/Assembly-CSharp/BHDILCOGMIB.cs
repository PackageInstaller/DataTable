using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BHDILCOGMIB : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class KDAJHLLHCCA
	{
		public uint MHNEDBJJAJC;

		public KDAJHLLHCCA()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	private KDAJHLLHCCA IJFKOGJDBAA;

	private FHCOGMKFCOD DICHDEEKDBB;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text GAPBBEOBNKF;

	private Text BALPIFAECBK;

	private Text EFOJHGKKOLG;

	private Text PKFKHBDEMNG;

	private Text JNIFLDMOINM;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private RectTransform INDJIGPILHB;

	private ScrollListChild FAALMOIFKAC;

	private ScrollListChild EMDFAECEFCL;

	private Image JLAOPHIJGLJ;

	private RectTransform NPOPPGGECIO;

	private RectTransform OBPELMIHDDE;

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		DICHDEEKDBB = LKPKEOCIFAI.KBIPJHOOKDL.GetDataById(IJFKOGJDBAA.MHNEDBJJAJC);
	}

	public BHDILCOGMIB(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		if (BLBAOLKJKLI.CEGOMBCLFEM is KDAJHLLHCCA iJFKOGJDBAA)
		{
			IJFKOGJDBAA = iJFKOGJDBAA;
			return;
		}
		IJFKOGJDBAA = new KDAJHLLHCCA();
		IJFKOGJDBAA.MHNEDBJJAJC = 1047u;
		Debug.LogError("UIESComEnemyInfoDialog参数错误，检查传入id");
	}

	private void DLOFEACKEEJ()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = PMFPKGHKKNI;
	}

	private void BNCJLBGGHLE()
	{
		FAALMOIFKAC.PNIJEOPHBEE();
		foreach (JKFIBNPHCOI item in Singleton<FOPPEEBGHKL>.Instance.CFFMNHGFLJH)
		{
			new DEKABKOBFIC(FAALMOIFKAC.DADLGCOOECC()).PKBKGFGNFBL(DICHDEEKDBB, item);
		}
	}

	private void BCDPPEMEKBP()
	{
		DCLHIBHKHKB.text = DICHDEEKDBB.LOFOELMBDBM.EFBNCCHMFCE;
		GAPBBEOBNKF.text = $"Lv.{DICHDEEKDBB.JJDBINEHHEK}";
		JLAOPHIJGLJ.sprite = APCFNMEIDEM.BFPDFLJOIIE("Monster", DICHDEEKDBB.GECJANICDID);
		BALPIFAECBK.KJKHOEOBEPE(JLDANEKNAAH: false);
		NPOPPGGECIO.KJKHOEOBEPE(JLDANEKNAAH: false);
		OBPELMIHDDE.KJKHOEOBEPE(JLDANEKNAAH: false);
		BNCJLBGGHLE();
		JAOPCCKMEMB();
	}

	private void JAOPCCKMEMB()
	{
		EMDFAECEFCL.PNIJEOPHBEE();
		foreach (uint item in DICHDEEKDBB.AFOODPIFHKD)
		{
			new FEOJKHANBDB(EMDFAECEFCL.DADLGCOOECC()).PKBKGFGNFBL(item);
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		GAPBBEOBNKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv");
		BALPIFAECBK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Des");
		EFOJHGKKOLG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Element");
		PKFKHBDEMNG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name_1");
		JNIFLDMOINM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Description");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		INDJIGPILHB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_GrpBg");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		EMDFAECEFCL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content_1");
		JLAOPHIJGLJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Avatar");
		NPOPPGGECIO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mGrpElement");
		OBPELMIHDDE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mSkillGrpText");
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		BCDPPEMEKBP();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		DLOFEACKEEJ();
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

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}
}
