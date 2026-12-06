using AVG3DSystem;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CFMGNEPEIPC : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private LuaBindingNew EBPOFLJGDIC;

	private GFButton IIONNEKIAOB;

	private GFButton KCJKGAOLOFC;

	private GFButton MNNHGIKKGJP;

	private GFButton HCABFINJLFN;

	private GFButton FGGHLNEHCHH;

	private ScrollListChild BKCKJPCDKPH;

	private ScrollListChild DABBENFJMMI;

	private ScrollListChild DEFANKOPGBF;

	private ScrollListChild LCILMDFHHKC;

	private ScrollListChild KOBAKNAJOHL;

	private ScrollListChild MFNFCEPKHEC;

	private ScrollListChild FAALMOIFKAC;

	private RectTransform NAHLIDPGGCC;

	private RectTransform KNOJBGGFKCC;

	private RectTransform ONIMNICLAAH;

	private Animator KNLOEPNJDIK;

	private RectTransform KNPGNGKDOJF;

	private RectTransform DCDAMMFCMNA;

	private TextMeshProUGUI DJNBMAOHKBN;

	private TextMeshProUGUI FKCONAFFFJM;

	private AVG3DUguiTextFadeTMP BLGONFFFIHF;

	private RectTransform OGMAMEIPADH;

	private RectTransform LBODJCLKOII;

	public CFMGNEPEIPC(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		NGHOELNANMG = false;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		IIONNEKIAOB = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ShowLog");
		KCJKGAOLOFC = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Visual");
		MNNHGIKKGJP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_AutoPlay");
		HCABFINJLFN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Skip");
		FGGHLNEHCHH = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_AllSkip");
		BKCKJPCDKPH = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_BtnTalk1");
		DABBENFJMMI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_BtnTalk2");
		DEFANKOPGBF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_BtnTalk3");
		LCILMDFHHKC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_BtnTalk4");
		KOBAKNAJOHL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_BtnTalk5");
		MFNFCEPKHEC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_BtnTalk6");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		NAHLIDPGGCC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Skip");
		KNOJBGGFKCC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_AllSkip");
		ONIMNICLAAH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpDialogue");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		KNPGNGKDOJF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnVisual");
		DCDAMMFCMNA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnShowLog");
		DJNBMAOHKBN = EBPOFLJGDIC.GMBACJEEACH<TextMeshProUGUI>("mTextMeshProUGUI_Text_Name");
		FKCONAFFFJM = EBPOFLJGDIC.GMBACJEEACH<TextMeshProUGUI>("mTextMeshProUGUI_Text_Content");
		BLGONFFFIHF = EBPOFLJGDIC.GMBACJEEACH<AVG3DUguiTextFadeTMP>("mAVG3DUguiTextFadeTMP_Text_Content");
		OGMAMEIPADH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTop");
		LBODJCLKOII = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpInteractiveList");
	}
}
