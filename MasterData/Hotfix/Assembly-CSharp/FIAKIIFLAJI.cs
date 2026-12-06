using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FIAKIIFLAJI : EMFOCINJBFK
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

	private LuaBindingNew GDMIDHCKFGC;

	private LuaBindingNew IAJHOMBEFAF;

	private LuaBindingNew FKCFGGCDBJH;

	private LuaBindingNew JIGECJPMAJL;

	private LuaBindingNew BIDOGGKNBMM;

	private LuaBindingNew HAAFJIDOKGO;

	private LuaBindingNew JFFADBKJOAB;

	private LuaBindingNew PKKELEKABPI;

	private LuaBindingNew FALFIHJANBE;

	private LuaBindingNew DHOLBHHLKIE;

	private LuaBindingNew EBPNHOJMKGF;

	private LuaBindingNew CFENPCNHJKD;

	private LuaBindingNew AFKEJFBICHJ;

	private LuaBindingNew EAOHBGJBKNJ;

	private LuaBindingNew PPHBDECBOKP;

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
		GDMIDHCKFGC = EBPOFLJGDIC.GMBACJEEACH<LuaBindingNew>("mBind_11301");
		IAJHOMBEFAF = EBPOFLJGDIC.GMBACJEEACH<LuaBindingNew>("mBind_11303");
		FKCFGGCDBJH = EBPOFLJGDIC.GMBACJEEACH<LuaBindingNew>("mBind_11302");
		JIGECJPMAJL = EBPOFLJGDIC.GMBACJEEACH<LuaBindingNew>("mBind_11304");
		BIDOGGKNBMM = EBPOFLJGDIC.GMBACJEEACH<LuaBindingNew>("mBind_11305");
		HAAFJIDOKGO = EBPOFLJGDIC.GMBACJEEACH<LuaBindingNew>("mBind_11306");
		JFFADBKJOAB = EBPOFLJGDIC.GMBACJEEACH<LuaBindingNew>("mBind_11307");
		PKKELEKABPI = EBPOFLJGDIC.GMBACJEEACH<LuaBindingNew>("mBind_11308");
		FALFIHJANBE = EBPOFLJGDIC.GMBACJEEACH<LuaBindingNew>("mBind_11309");
		DHOLBHHLKIE = EBPOFLJGDIC.GMBACJEEACH<LuaBindingNew>("mBind_11310");
		EBPNHOJMKGF = EBPOFLJGDIC.GMBACJEEACH<LuaBindingNew>("mBind_11311");
		CFENPCNHJKD = EBPOFLJGDIC.GMBACJEEACH<LuaBindingNew>("mBind_11312");
		AFKEJFBICHJ = EBPOFLJGDIC.GMBACJEEACH<LuaBindingNew>("mBind_11313");
		EAOHBGJBKNJ = EBPOFLJGDIC.GMBACJEEACH<LuaBindingNew>("mBind_11314");
		PPHBDECBOKP = EBPOFLJGDIC.GMBACJEEACH<LuaBindingNew>("mBind_11315");
	}

	protected override void GJMBAKBNCOK()
	{
		KPHBBGHKJFB();
		uint num = 0u;
		for (uint num2 = 11301u; num2 <= 11315; num2++)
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

	public FIAKIIFLAJI(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		OEILEEOHFNO = 113u;
	}

	private static void KPHBBGHKJFB()
	{
		if (IIEGOFLLEDA == null)
		{
			IIEGOFLLEDA = new Dictionary<uint, GMGEMDBJHBG>();
			IIEGOFLLEDA.Add(11301u, new CCJFLMMKFBG(11301u, BPGMMFOBNJG: true));
			IIEGOFLLEDA.Add(11302u, new CCJFLMMKFBG(11302u, BPGMMFOBNJG: true));
			IIEGOFLLEDA.Add(11303u, new JFMLPLDMEEB(11303u));
			IIEGOFLLEDA.Add(11304u, new CCJFLMMKFBG(11304u, BPGMMFOBNJG: true));
			IIEGOFLLEDA.Add(11305u, new FGPEFMNGKGI(11305u));
			IIEGOFLLEDA.Add(11306u, new CCJFLMMKFBG(11306u, BPGMMFOBNJG: true));
			IIEGOFLLEDA.Add(11307u, new EONNKIDADAH(11307u));
			IIEGOFLLEDA.Add(11308u, new EONNKIDADAH(11308u));
			IIEGOFLLEDA.Add(11309u, new JKELKHLGNCJ(11309u));
			IIEGOFLLEDA.Add(11310u, new JKELKHLGNCJ(11310u));
			IIEGOFLLEDA.Add(11311u, new CCJFLMMKFBG(11311u, BPGMMFOBNJG: true));
			IIEGOFLLEDA.Add(11312u, new CCJFLMMKFBG(11312u, BPGMMFOBNJG: true));
			IIEGOFLLEDA.Add(11313u, new HMNGKBKGOBI(11313u, 5u, "mica_h5_groza_vs_ots14_web_url"));
			IIEGOFLLEDA.Add(11314u, new CCJFLMMKFBG(11314u, BPGMMFOBNJG: true));
			IIEGOFLLEDA.Add(11315u, new CCJFLMMKFBG(11315u, BPGMMFOBNJG: true));
		}
	}

	public override Dictionary<uint, GMGEMDBJHBG> KNCNMJPGKOJ()
	{
		return IIEGOFLLEDA;
	}
}
