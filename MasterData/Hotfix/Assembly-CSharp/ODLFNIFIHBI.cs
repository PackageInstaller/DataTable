using System.Collections.Generic;
using CommonFrameWork;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class ODLFNIFIHBI : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private DDGLJAGIPOG JKFAANKGPAN;

	private Dictionary<uint, MPENDCGOILA> JAOIFIJLELF = new Dictionary<uint, MPENDCGOILA>();

	private LuaBindingNew EBPOFLJGDIC;

	private Text KBOMLNAKKAE;

	private Text LDIMAGLOLCN;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private RectTransform INDJIGPILHB;

	private ScrollListChild FAALMOIFKAC;

	private RectTransform EOLEPGLMBEN;

	private Text GAOKJFNMCKA;

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		if (MMCIMBBDCPD.CEGOMBCLFEM != null)
		{
			JKFAANKGPAN = MMCIMBBDCPD.CEGOMBCLFEM as DDGLJAGIPOG;
		}
		else
		{
			LoggerHelper.Error("UISimCombatTeachingChapterRewardDialog UIParam.UserData is null");
		}
		GDAFPBPJKPG.onClick.AddListener(PMFPKGHKKNI);
		MDOKDHOMPNJ.onClick.AddListener(PMFPKGHKKNI);
		KBOMLNAKKAE.text = HOMJKCMHFCE.OEFJKLGKDEC(290602);
		GAOKJFNMCKA.text = HOMJKCMHFCE.OEFJKLGKDEC(103046);
		BGLOMPPCOBC();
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
		GDAFPBPJKPG.onClick.RemoveListener(PMFPKGHKKNI);
		MDOKDHOMPNJ.onClick.RemoveListener(PMFPKGHKKNI);
		foreach (KeyValuePair<uint, MPENDCGOILA> item in JAOIFIJLELF)
		{
			item.Value.MHEEICBDOEE();
		}
		JAOIFIJLELF.Clear();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		KBOMLNAKKAE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TitleText");
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		INDJIGPILHB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_GrpBg");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		EOLEPGLMBEN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpHave");
		GAOKJFNMCKA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text1");
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	public ODLFNIFIHBI(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
	}

	private void BGLOMPPCOBC()
	{
		GIGHHLGHCEA dataById = LKPKEOCIFAI.PLDIPLFPECF.GetDataById(JKFAANKGPAN.BJHIGAPDGBP);
		uint num = 0u;
		foreach (KeyValuePair<uint, uint> item in dataById.AFMEPJCNMBN)
		{
			MPENDCGOILA mPENDCGOILA = new MPENDCGOILA(FAALMOIFKAC.GHHMGPGKEBD());
			mPENDCGOILA.PKBKGFGNFBL(item, JKFAANKGPAN);
			JAOIFIJLELF.set_Item(num, mPENDCGOILA);
			num++;
		}
	}

	private void PMFPKGHKKNI()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
	}
}
