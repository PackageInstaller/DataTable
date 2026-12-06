using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FFMEGIEAMEN : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private IOIHDIPKIPK IEHJGDFOIFB;

	private LuaBindingNew EBPOFLJGDIC;

	private Button DFKHKPJCBEP;

	private Button OMFMGBIJFIM;

	private Image MFKJAPBBBAB;

	private Text DCLHIBHKHKB;

	private Text ALECGJNLLNK;

	private RectTransform OLLGELIGJID;

	private Text DEPENMNEINH;

	private RectTransform ICBEICABLIC;

	private Text NBALNGAPCIJ;

	private Text DCMBJCNLOPN;

	private Text POLLHGLNHMB;

	private Image GCLAMIDCKEG;

	private RectTransform MNIMDPJAEFF;

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		if (IEHJGDFOIFB != null)
		{
			FEJHIIBMOMM dataById = LKPKEOCIFAI.MJKMPFOLMJK.GetDataById(IEHJGDFOIFB.MMABGJHKGAM);
			Color color = MFKJAPBBBAB.color;
			MFKJAPBBBAB.color = HOMJKCMHFCE.BNKHNBLJLLJ((int)dataById.MFMILBNKCPM, color.a);
			DCLHIBHKHKB.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
			GCLAMIDCKEG.sprite = APCFNMEIDEM.NKNPPPJIJLH(dataById.HJANMMINPGN);
			MNIMDPJAEFF.KJKHOEOBEPE(IEHJGDFOIFB.JJDLDLICLJK != 0);
			ALECGJNLLNK.text = IEHJGDFOIFB.JJDLDLICLJK.ToString();
			OLLGELIGJID.KJKHOEOBEPE(IEHJGDFOIFB.MPHHMBBAMOB != 0);
			DEPENMNEINH.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(399281), IEHJGDFOIFB.MPHHMBBAMOB);
			ICBEICABLIC.KJKHOEOBEPE(IEHJGDFOIFB.LMGHFGLMMOA.Length > 0);
			NBALNGAPCIJ.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(399282), IEHJGDFOIFB.LMGHFGLMMOA);
			DCMBJCNLOPN.text = dataById.BFMLOLHOLPC.EFBNCCHMFCE;
			POLLHGLNHMB.text = dataById.LOLMNEAPMIO.EFBNCCHMFCE;
		}
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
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

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		DFKHKPJCBEP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BgClose");
		OMFMGBIJFIM = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnClose");
		MFKJAPBBBAB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_QualityLine");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		OLLGELIGJID = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Quantity");
		DEPENMNEINH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Des_Quantity");
		ICBEICABLIC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Get");
		NBALNGAPCIJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Des_Get");
		DCMBJCNLOPN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Desc");
		POLLHGLNHMB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Type");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		MNIMDPJAEFF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Num");
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	public FFMEGIEAMEN(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		IEHJGDFOIFB = BLBAOLKJKLI.CEGOMBCLFEM as IOIHDIPKIPK;
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MHCKECCEIAH.DCCGIKDBLPO(DFKHKPJCBEP).onClick = ELNDJNFKFON;
		MHCKECCEIAH.DCCGIKDBLPO(OMFMGBIJFIM).onClick = ELNDJNFKFON;
	}

	private void ELNDJNFKFON(GameObject PJIBLJBPEAO)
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
}
