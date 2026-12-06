using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KLKNMBIGBJA : EMFOCINJBFK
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

	private LuaBindingNew AOJPECNCKGN;

	private LuaBindingNew OJKDCPOAABD;

	private LuaBindingNew OPPJJIGCLOF;

	private LuaBindingNew EKFGGDGLCLN;

	private LuaBindingNew KOIGNMPONDA;

	private LuaBindingNew GGBONIFEODJ;

	private LuaBindingNew IOPICPJGPJK;

	private LuaBindingNew LICMFLMFJHD;

	private LuaBindingNew GBKPJCLFOPA;

	private LuaBindingNew LJAOIJKBHEE;

	private LuaBindingNew OKENCLPDJCC;

	private LuaBindingNew DLFKKAGJCLP;

	private LuaBindingNew ODNPOLKIAOF;

	private LuaBindingNew JMOGBJOKHGN;

	public override Dictionary<uint, GMGEMDBJHBG> KNCNMJPGKOJ()
	{
		return IIEGOFLLEDA;
	}

	public KLKNMBIGBJA(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		OEILEEOHFNO = 112u;
	}

	private static void KPHBBGHKJFB()
	{
		if (IIEGOFLLEDA == null)
		{
			IIEGOFLLEDA = new Dictionary<uint, GMGEMDBJHBG>();
			IIEGOFLLEDA.Add(11201u, new CCJFLMMKFBG(11201u, BPGMMFOBNJG: true));
			IIEGOFLLEDA.Add(11202u, new HJIEOJHEEMO(11202u));
			IIEGOFLLEDA.Add(11203u, new JFMLPLDMEEB(11203u));
			IIEGOFLLEDA.Add(11204u, new CCJFLMMKFBG(11204u));
			IIEGOFLLEDA.Add(11205u, new CCJFLMMKFBG(11205u));
			IIEGOFLLEDA.Add(11206u, new GMGEMDBJHBG(11206u));
			IIEGOFLLEDA.Add(11207u, new CCJFLMMKFBG(11207u));
			IIEGOFLLEDA.Add(11208u, new FGPEFMNGKGI(11208u));
			IIEGOFLLEDA.Add(11209u, new GMGEMDBJHBG(11209u));
			IIEGOFLLEDA.Add(11210u, new JKELKHLGNCJ(11210u));
			IIEGOFLLEDA.Add(11211u, new JKELKHLGNCJ(11211u));
			IIEGOFLLEDA.Add(11212u, new HMNGKBKGOBI(11212u, 5u, "mica_h5_elmo_rebuild_api_url"));
			IIEGOFLLEDA.Add(11213u, new CCJFLMMKFBG(11213u, BPGMMFOBNJG: true));
			IIEGOFLLEDA.Add(11214u, new CCJFLMMKFBG(11214u, BPGMMFOBNJG: true));
			IIEGOFLLEDA.Add(11215u, new CCJFLMMKFBG(11215u, BPGMMFOBNJG: true));
			IIEGOFLLEDA.Add(11216u, new FJGKPIHPEPB(11216u));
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

	protected override void GJMBAKBNCOK()
	{
		KPHBBGHKJFB();
		uint num = 0u;
		for (uint num2 = 11201u; num2 <= 11216; num2++)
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
		AOJPECNCKGN = EBPOFLJGDIC.GMBACJEEACH<LuaBindingNew>("mBind_11101");
		OJKDCPOAABD = EBPOFLJGDIC.GMBACJEEACH<LuaBindingNew>("mBind_11102");
		OPPJJIGCLOF = EBPOFLJGDIC.GMBACJEEACH<LuaBindingNew>("mBind_11103");
		EKFGGDGLCLN = EBPOFLJGDIC.GMBACJEEACH<LuaBindingNew>("mBind_11104");
		KOIGNMPONDA = EBPOFLJGDIC.GMBACJEEACH<LuaBindingNew>("mBind_11105");
		GGBONIFEODJ = EBPOFLJGDIC.GMBACJEEACH<LuaBindingNew>("mBind_11106");
		IOPICPJGPJK = EBPOFLJGDIC.GMBACJEEACH<LuaBindingNew>("mBind_11107");
		LICMFLMFJHD = EBPOFLJGDIC.GMBACJEEACH<LuaBindingNew>("mBind_11108");
		GBKPJCLFOPA = EBPOFLJGDIC.GMBACJEEACH<LuaBindingNew>("mBind_11109");
		LJAOIJKBHEE = EBPOFLJGDIC.GMBACJEEACH<LuaBindingNew>("mBind_11110");
		OKENCLPDJCC = EBPOFLJGDIC.GMBACJEEACH<LuaBindingNew>("mBind_11111");
		DLFKKAGJCLP = EBPOFLJGDIC.GMBACJEEACH<LuaBindingNew>("mBind_11113");
		ODNPOLKIAOF = EBPOFLJGDIC.GMBACJEEACH<LuaBindingNew>("mBind_11116");
		JMOGBJOKHGN = EBPOFLJGDIC.GMBACJEEACH<LuaBindingNew>("mBind_11117");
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
}
