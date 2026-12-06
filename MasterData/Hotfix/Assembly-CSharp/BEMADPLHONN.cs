using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BEMADPLHONN : EMFOCINJBFK
{
	protected static Dictionary<uint, GMGEMDBJHBG> IIEGOFLLEDA;

	private List<BKBKLNCKDAK> LAAGMKNMGDF;

	private LuaBindingNew EBPOFLJGDIC;

	private Button NLHEFBAELJH;

	private GFButton FCMNOBCFLKI;

	private RectTransform EBGDOPCBJEK;

	private Text IPKKMCNEFKN;

	private Text EGIKCFCIMBD;

	private RectTransform NKIPNGIMNAI;

	private RectTransform ENBLCMDFKPD;

	private RectTransform HCLKAEMHKOC;

	private ScrollRect HMDEBOJDEPN;

	private RectTransform HFGHFMJGDEH;

	private ScrollListChild GLNEMIKNAMH;

	private ScrollListChild IDJJPKJFNEP;

	private ScrollListChild KIGCJNENBGM;

	private RectTransform GBHNIGDIFJE;

	private RectTransform MFJFMNPODGO;

	private Text OKBOMDIKMNJ;

	private SmoothMask GLHDCHJCONI;

	private GFButton AICMNJHAJBN;

	private RectTransform EKDMGAAMGJB;

	private LuaBindingNew FFHJGOELPEO;

	private LuaBindingNew JLHIBKGEBIF;

	private LuaBindingNew DKECALDIKHN;

	private LuaBindingNew DAHNOIHGOFN;

	private LuaBindingNew HFDHHODFPOK;

	private LuaBindingNew GFJJPBONCJK;

	private LuaBindingNew JGEFOKOMGNA;

	private LuaBindingNew JJBDBLJINAB;

	private LuaBindingNew IBDKAEOPLNL;

	private LuaBindingNew JHKLJNKJALO;

	private LuaBindingNew MACEGKOOHBD;

	private LuaBindingNew CAIANNFMDIA;

	private LuaBindingNew LKJBINPJKCA;

	private LuaBindingNew AOPFKOJFPCK;

	private static void KPHBBGHKJFB()
	{
		if (IIEGOFLLEDA == null)
		{
			IIEGOFLLEDA = new Dictionary<uint, GMGEMDBJHBG>();
			IIEGOFLLEDA.Add(11401u, new CCJFLMMKFBG(11401u, BPGMMFOBNJG: true));
			IIEGOFLLEDA.Add(11402u, new CCJFLMMKFBG(11402u, BPGMMFOBNJG: true));
			IIEGOFLLEDA.Add(11403u, new JFMLPLDMEEB(11403u));
			IIEGOFLLEDA.Add(11404u, new CCJFLMMKFBG(11404u, BPGMMFOBNJG: true));
			IIEGOFLLEDA.Add(11405u, new CCJFLMMKFBG(11405u, BPGMMFOBNJG: true));
			IIEGOFLLEDA.Add(11406u, new CCJFLMMKFBG(11406u, BPGMMFOBNJG: true));
			IIEGOFLLEDA.Add(11407u, new CCJFLMMKFBG(11407u));
			IIEGOFLLEDA.Add(11408u, new HMNGKBKGOBI(11408u, 4u, "commander_can_fly_api_url"));
			IIEGOFLLEDA.Add(11409u, new EONNKIDADAH(11409u));
			IIEGOFLLEDA.Add(11410u, new CCJFLMMKFBG(11410u, BPGMMFOBNJG: true));
			IIEGOFLLEDA.Add(11411u, new FGPEFMNGKGI(11411u));
			IIEGOFLLEDA.Add(11412u, new EONNKIDADAH(11412u));
			IIEGOFLLEDA.Add(11413u, new JKELKHLGNCJ(11413u));
			IIEGOFLLEDA.Add(11414u, new JKELKHLGNCJ(11414u));
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MHCKECCEIAH.DCCGIKDBLPO(AICMNJHAJBN).onClick = GMGEMDBJHBG.FIHEHCJBOBF;
		UIRedPointWatcher.FNHOIPPPNIL(EKDMGAAMGJB, "Main/LobbyDailyQuest");
		LAAGMKNMGDF = new List<BKBKLNCKDAK>(5);
		LAAGMKNMGDF.Add(new ADIIOJADGJB(GBHNIGDIFJE));
		LAAGMKNMGDF.Add(new ADIIOJADGJB(MFJFMNPODGO));
		LAAGMKNMGDF.Add(new NDOLCPFPHPP(GLNEMIKNAMH.JBJILGPFMHJ()));
		LAAGMKNMGDF.Add(new NDOLCPFPHPP(IDJJPKJFNEP.JBJILGPFMHJ()));
		LAAGMKNMGDF.Add(new NDOLCPFPHPP(KIGCJNENBGM.JBJILGPFMHJ()));
	}

	public static bool HIIEBPJCGFN()
	{
		KPHBBGHKJFB();
		foreach (KeyValuePair<uint, GMGEMDBJHBG> iIEGOFLLEDum in IIEGOFLLEDA)
		{
			if (iIEGOFLLEDum.Value.HIIEBPJCGFN())
			{
				return true;
			}
		}
		return false;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		FCMNOBCFLKI = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Check");
		EBGDOPCBJEK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_OnCheck");
		IPKKMCNEFKN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TimeOpen");
		EGIKCFCIMBD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TimeClose");
		NKIPNGIMNAI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPointL");
		ENBLCMDFKPD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPointR");
		HCLKAEMHKOC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpHint");
		HMDEBOJDEPN = EBPOFLJGDIC.GMBACJEEACH<ScrollRect>("mScrollRect_GrpContentList");
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content");
		GLNEMIKNAMH = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpDot3");
		IDJJPKJFNEP = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpDot4");
		KIGCJNENBGM = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpDot5");
		GBHNIGDIFJE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Dot1");
		MFJFMNPODGO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Dot2");
		OKBOMDIKMNJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_WeekProcess");
		GLHDCHJCONI = EBPOFLJGDIC.GMBACJEEACH<SmoothMask>("mSlide_WeekProcess");
		AICMNJHAJBN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_WeeklyReward");
		EKDMGAAMGJB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_WeekProcessRedPoint");
		FFHJGOELPEO = EBPOFLJGDIC.GMBACJEEACH<LuaBindingNew>("mBind_11401");
		JLHIBKGEBIF = EBPOFLJGDIC.GMBACJEEACH<LuaBindingNew>("mBind_11403");
		DKECALDIKHN = EBPOFLJGDIC.GMBACJEEACH<LuaBindingNew>("mBind_11402");
		DAHNOIHGOFN = EBPOFLJGDIC.GMBACJEEACH<LuaBindingNew>("mBind_11404");
		HFDHHODFPOK = EBPOFLJGDIC.GMBACJEEACH<LuaBindingNew>("mBind_11405");
		GFJJPBONCJK = EBPOFLJGDIC.GMBACJEEACH<LuaBindingNew>("mBind_11406");
		JGEFOKOMGNA = EBPOFLJGDIC.GMBACJEEACH<LuaBindingNew>("mBind_11409");
		JJBDBLJINAB = EBPOFLJGDIC.GMBACJEEACH<LuaBindingNew>("mBind_11410");
		IBDKAEOPLNL = EBPOFLJGDIC.GMBACJEEACH<LuaBindingNew>("mBind_11411");
		JHKLJNKJALO = EBPOFLJGDIC.GMBACJEEACH<LuaBindingNew>("mBind_11412");
		MACEGKOOHBD = EBPOFLJGDIC.GMBACJEEACH<LuaBindingNew>("mBind_11413");
		CAIANNFMDIA = EBPOFLJGDIC.GMBACJEEACH<LuaBindingNew>("mBind_11408");
		LKJBINPJKCA = EBPOFLJGDIC.GMBACJEEACH<LuaBindingNew>("mBind_11414");
		AOPFKOJFPCK = EBPOFLJGDIC.GMBACJEEACH<LuaBindingNew>("mBind_11407");
	}

	protected override void GJMBAKBNCOK()
	{
		KPHBBGHKJFB();
		uint num = 0u;
		for (uint num2 = 11401u; num2 <= 11414; num2++)
		{
			LuaBindingNew pEGKPGKABMP = EBPOFLJGDIC.GMBACJEEACH<LuaBindingNew>($"mBind_{num2}");
			if (IIEGOFLLEDA.get_Item(num2).IOOIJIKCDLO(pEGKPGKABMP) && num == 0)
			{
				num = num2;
			}
		}
		if (num != 0)
		{
			GameObject gameObject = IIEGOFLLEDA.get_Item(num).MJLBLFMILPK()?.gameObject;
			if (gameObject != null)
			{
				Vector3 vector = HFGHFMJGDEH.InverseTransformPoint(gameObject.transform.position);
				Vector2 anchoredPosition = HFGHFMJGDEH.anchoredPosition;
				anchoredPosition.x = EANLGNOHIBE.GetComponent<RectTransform>().rect.width / 2f - vector.x;
				anchoredPosition.x = Mathf.Min(anchoredPosition.x, 0f);
				anchoredPosition.x = Mathf.Max(anchoredPosition.x, EANLGNOHIBE.GetComponent<RectTransform>().rect.width - HFGHFMJGDEH.rect.width);
				HFGHFMJGDEH.anchoredPosition = anchoredPosition;
			}
		}
		OKBOMDIKMNJ.text = string.Format(LKPKEOCIFAI.FJHELPGOLFH(260841).NHIJNFCHPLL.EFBNCCHMFCE, Singleton<BNBBMLJDNKF>.Instance.DDBFNFMKLKJ, LKPKEOCIFAI.IHMIGPPBMCB.HFNCDDAMLPF);
		float fillAmount = 0f;
		if (LKPKEOCIFAI.IHMIGPPBMCB.HFNCDDAMLPF != 0)
		{
			fillAmount = (float)Singleton<BNBBMLJDNKF>.Instance.DDBFNFMKLKJ * 1f / (float)LKPKEOCIFAI.IHMIGPPBMCB.HFNCDDAMLPF;
		}
		GLHDCHJCONI.FillAmount = fillAmount;
		for (int i = 0; i < LAAGMKNMGDF.Count; i++)
		{
			OJCKAPJJMJO dataByIndex = LKPKEOCIFAI.NICFBNOONBK.GetDataByIndex(i);
			LAAGMKNMGDF.get_Item(i).PKBKGFGNFBL(dataByIndex);
		}
	}

	public BEMADPLHONN(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		OEILEEOHFNO = 114u;
	}

	public override Dictionary<uint, GMGEMDBJHBG> KNCNMJPGKOJ()
	{
		return IIEGOFLLEDA;
	}
}
