using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PDHMPLFNFPJ : HPEMNPEKEHP
{
	public new Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text EANMNJCIKNF;

	private UICountdown AEAEMNGPIFA;

	private Button MFOACPGPPMN;

	private RectTransform HFGHFMJGDEH;

	private RectTransform ODEIELMOHKJ;

	private Text AJKEHEMABPP;

	private ScrollListChild OLELLMBHFGI;

	private Button JEPLCIEJPFF;

	private RectTransform JEEEKEMGOOE;

	private Image LCHBCFFMCDK;

	private Image JGBDEDKNOMH;

	private RectTransform EICGIGEAOEM;

	public PDHMPLFNFPJ(Transform IIHMKDNGOAA)
		: base(IIHMKDNGOAA)
	{
		JCONCDCJEBL = "Activity/Lobby/Party3/Img_ActivityLobbyParty3_Num{0}";
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	protected override void AGIGMAGLPOC()
	{
		base.AGIGMAGLPOC();
		EICGIGEAOEM.KJKHOEOBEPE(ODEIELMOHKJ.gameObject.activeSelf);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		EANMNJCIKNF = EBPOFLJGDIC.GMBACJEEACH<Text>("mTextFit_Info");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<UICountdown>("mText_Time");
		MFOACPGPPMN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Goto");
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content");
		ODEIELMOHKJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PartyInfo");
		AJKEHEMABPP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_PartyQuestion");
		OLELLMBHFGI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSLC_PartyAnswers");
		JEPLCIEJPFF = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Record");
		JEEEKEMGOOE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Des");
		LCHBCFFMCDK = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage_TenD");
		JGBDEDKNOMH = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage_OneD");
		EICGIGEAOEM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PlayerInfoMask");
	}
}
