using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KCHGOCKHJAE : EMFOCINJBFK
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

	private LuaBindingNew POMONKEEJHM;

	private LuaBindingNew HLJNIABKIAI;

	private LuaBindingNew NALCGOAKNOB;

	private LuaBindingNew KBJNNLPFNCN;

	private LuaBindingNew HMCLHJLPPKB;

	private LuaBindingNew BEHHACJBIPC;

	private LuaBindingNew MFHDDALNJJN;

	private LuaBindingNew COCMEKGIAFE;

	private LuaBindingNew KIIGFHKACEH;

	private LuaBindingNew FPANNEJFMBG;

	private LuaBindingNew AILHKKBNBHK;

	private LuaBindingNew HAMPEBOJCEM;

	private LuaBindingNew PJLAKFGIEGH;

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

	public override Dictionary<uint, GMGEMDBJHBG> KNCNMJPGKOJ()
	{
		return IIEGOFLLEDA;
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
		POMONKEEJHM = EBPOFLJGDIC.GMBACJEEACH<LuaBindingNew>("mBind_11001");
		HLJNIABKIAI = EBPOFLJGDIC.GMBACJEEACH<LuaBindingNew>("mBind_11002");
		NALCGOAKNOB = EBPOFLJGDIC.GMBACJEEACH<LuaBindingNew>("mBind_11003");
		KBJNNLPFNCN = EBPOFLJGDIC.GMBACJEEACH<LuaBindingNew>("mBind_11004");
		HMCLHJLPPKB = EBPOFLJGDIC.GMBACJEEACH<LuaBindingNew>("mBind_11005");
		BEHHACJBIPC = EBPOFLJGDIC.GMBACJEEACH<LuaBindingNew>("mBind_11006");
		MFHDDALNJJN = EBPOFLJGDIC.GMBACJEEACH<LuaBindingNew>("mBind_11007");
		COCMEKGIAFE = EBPOFLJGDIC.GMBACJEEACH<LuaBindingNew>("mBind_11008");
		KIIGFHKACEH = EBPOFLJGDIC.GMBACJEEACH<LuaBindingNew>("mBind_11009");
		FPANNEJFMBG = EBPOFLJGDIC.GMBACJEEACH<LuaBindingNew>("mBind_11010");
		AILHKKBNBHK = EBPOFLJGDIC.GMBACJEEACH<LuaBindingNew>("mBind_11011");
		HAMPEBOJCEM = EBPOFLJGDIC.GMBACJEEACH<LuaBindingNew>("mBind_11012");
		PJLAKFGIEGH = EBPOFLJGDIC.GMBACJEEACH<LuaBindingNew>("mBind_11013");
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

	protected override void GJMBAKBNCOK()
	{
		KPHBBGHKJFB();
		uint num = 0u;
		for (uint num2 = 11001u; num2 <= 11013; num2++)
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
		OKBOMDIKMNJ.text = $"<color=#ff5e41>{Singleton<BNBBMLJDNKF>.Instance.DDBFNFMKLKJ}</color>/{LKPKEOCIFAI.IHMIGPPBMCB.HFNCDDAMLPF}";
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

	public KCHGOCKHJAE(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		OEILEEOHFNO = 110u;
	}

	private static void KPHBBGHKJFB()
	{
		if (IIEGOFLLEDA == null)
		{
			IIEGOFLLEDA = new Dictionary<uint, GMGEMDBJHBG>();
			IIEGOFLLEDA.Add(11001u, new CCJFLMMKFBG(11001u, BPGMMFOBNJG: true));
			IIEGOFLLEDA.Add(11002u, new CCJFLMMKFBG(11002u, BPGMMFOBNJG: true));
			IIEGOFLLEDA.Add(11003u, new JFMLPLDMEEB(11003u));
			IIEGOFLLEDA.Add(11004u, new CCJFLMMKFBG(11004u, BPGMMFOBNJG: true));
			IIEGOFLLEDA.Add(11005u, new HMNGKBKGOBI(11005u));
			IIEGOFLLEDA.Add(11006u, new CCJFLMMKFBG(11006u));
			IIEGOFLLEDA.Add(11007u, new GMGEMDBJHBG(11007u));
			IIEGOFLLEDA.Add(11008u, new FGPEFMNGKGI(11008u));
			IIEGOFLLEDA.Add(11009u, new GMGEMDBJHBG(11009u));
			IIEGOFLLEDA.Add(11010u, new CCJFLMMKFBG(11010u, BPGMMFOBNJG: true));
			IIEGOFLLEDA.Add(11011u, new JKELKHLGNCJ(11011u));
			IIEGOFLLEDA.Add(11012u, new JKELKHLGNCJ(11012u));
			IIEGOFLLEDA.Add(11013u, new JKELKHLGNCJ(11013u));
		}
	}
}
