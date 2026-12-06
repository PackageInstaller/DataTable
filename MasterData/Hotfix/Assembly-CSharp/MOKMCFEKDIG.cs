using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;

public sealed class MOKMCFEKDIG : NHAGLADGJAC
{
	private const float LCANMEHMMHL = 0.5f;

	private const float IHCJJHICKAK = 104f;

	private const float OKBOFCCDCCB = 44f;

	private const float OKIJLIBKOKA = 60f;

	private const float BDNCFAOFMOE = 320f;

	private const int PDKAFKHPGHI = 16;

	private const int OGEJBHBEEEN = 12;

	private const float ICDFFHGEFFB = 10f;

	private const float GBNIPBGECOO = 10f;

	private static readonly float[] JNFBLMNHHFJ = new float[3] { 20f, 50f, 0f };

	private static readonly string[] FCDECCNPLKG = new string[3] { "20m", "50m", "全图" };

	private static readonly string[] JAOIJAMNIAO = new string[7] { "战斗单位", "角色", "敌人", "NPC", "交互物", "其他", "全部" };

	private static readonly GAOIAFMJJNA[][] PMBBPEHKGBK = new GAOIAFMJJNA[7][]
	{
		new GAOIAFMJJNA[3]
		{
			GAOIAFMJJNA.UnitCharacter,
			GAOIAFMJJNA.EnemyEntity,
			GAOIAFMJJNA.NpcEntity
		},
		new GAOIAFMJJNA[1],
		new GAOIAFMJJNA[1] { GAOIAFMJJNA.EnemyEntity },
		new GAOIAFMJJNA[1] { GAOIAFMJJNA.NpcEntity },
		new GAOIAFMJJNA[1] { GAOIAFMJJNA.InterationEntity },
		new GAOIAFMJJNA[5]
		{
			GAOIAFMJJNA.AreaEntity,
			GAOIAFMJJNA.SkillPointEntity,
			GAOIAFMJJNA.ShieldEntity,
			GAOIAFMJJNA.ProjectileEntity,
			GAOIAFMJJNA.CoverEntity
		},
		new GAOIAFMJJNA[9]
		{
			GAOIAFMJJNA.UnitCharacter,
			GAOIAFMJJNA.EnemyEntity,
			GAOIAFMJJNA.NpcEntity,
			GAOIAFMJJNA.InterationEntity,
			GAOIAFMJJNA.AreaEntity,
			GAOIAFMJJNA.SkillPointEntity,
			GAOIAFMJJNA.ShieldEntity,
			GAOIAFMJJNA.ProjectileEntity,
			GAOIAFMJJNA.CoverEntity
		}
	};

	private static readonly Color OKICJNMCEFC = new Color(0.176f, 0.204f, 0.231f, 1f);

	private static readonly Color JEGEAEAKPIH = new Color(0.235f, 0.784f, 0.651f, 1f);

	private static readonly Color GIFFKHBNFLH = new Color(0.902f, 0.922f, 0.937f, 1f);

	private static readonly Color ANPBJNMKLBK = new Color(0.04f, 0.09f, 0.08f, 1f);

	private static readonly Color EPJPMHCPJME = new Color(0.106f, 0.125f, 0.145f, 1f);

	private static readonly Color KEJJFNHBGJK = new Color(0.235f, 0.784f, 0.651f, 1f);

	private static readonly Color IKFGPBAACIL = new Color(0.45f, 0.16f, 0.15f, 1f);

	private readonly FOFIHNDFHHK KEJBNJMBLLK = new FOFIHNDFHHK();

	private readonly List<CBFPFHNCBAJ> MLDILCJDNON = new List<CBFPFHNCBAJ>();

	private readonly List<DCELPPJBMDK> KIFMMHABPEH = new List<DCELPPJBMDK>();

	private readonly List<HPHEAHAOKAF> LNNLKNCGLDP = new List<HPHEAHAOKAF>();

	private readonly List<DCELPPJBMDK> ALNMBFNBOGJ = new List<DCELPPJBMDK>();

	private readonly List<int> KLDKJFCHMCD = new List<int>();

	private MGALAFOMOOP BAFEMKKHEJD;

	private MGALAFOMOOP FBDGAFEIBBF;

	private ScrollRect ELNBGGIJDCP;

	private ScrollRect IHFLKLHMDDC;

	private InputField JDIAKDKLMDL;

	private GFButton KBLPPPPDPMI;

	private GFButton GKJODHJFGKI;

	private GFButton GNNKLDGKNHM;

	private GFButton BKEBEONLCMA;

	private GFButton FEPGIIKLINM;

	private Text EIOOLAHPEFF;

	private Text HICBKINNMIP;

	private Text EGMAMCIJIFF;

	private Text PIKNMANJCNK;

	private int OGBNCJNPPFB;

	private int MBNIFPEAMBL;

	private uint CAHBGMFAJJF;

	private int KBOJPHAOGOD;

	private bool BEFNCMKPFGA;

	private AJKNCHEJGEA GLELCBEGKOD;

	protected override void CBNHIAGIGNK()
	{
		JPNOPOCODEK();
		CHNPJPLKJKO();
	}

	private void CHNOHNPJNGJ()
	{
		BEFNCMKPFGA = !BEFNCMKPFGA;
		DPCKDHGKECG();
		if (BEFNCMKPFGA)
		{
			HFAKBAELDMB();
		}
		else
		{
			CHNPJPLKJKO();
		}
		EGJACJLPIGE(DMPECDGMLNL: false);
	}

	private void FGDGJHAHPKE(NDMPBNOAJED AKOPIEPIMGE)
	{
		JDIAKDKLMDL.DeactivateInputField();
		CAHBGMFAJJF = AKOPIEPIMGE.MDOEPDEILIN.BJHIGAPDGBP;
		BAFEMKKHEJD.PMEKPMGNLED();
		EGJACJLPIGE(DMPECDGMLNL: true);
	}

	public override void AICMOAGMDPG()
	{
		OFCLPOBHAFD();
		EGJACJLPIGE(DMPECDGMLNL: false);
	}

	private void PNEEFOMOPNH(NDMPBNOAJED AKOPIEPIMGE, bool AEGBDPPNNHC)
	{
		int num = (int)(AKOPIEPIMGE.MDOEPDEILIN.BJHIGAPDGBP - 1);
		switch ((num >= 0 && num < LNNLKNCGLDP.Count) ? LNNLKNCGLDP.get_Item(num).HPJHGCMDJAB : JFIMGIHHJJF.Normal)
		{
		case JFIMGIHHJJF.Header:
			AKOPIEPIMGE.NCOAPLKPHMA(EPJPMHCPJME, KEJJFNHBGJK);
			break;
		case JFIMGIHHJJF.Warn:
			AKOPIEPIMGE.NCOAPLKPHMA(IKFGPBAACIL, GIFFKHBNFLH);
			break;
		default:
			AKOPIEPIMGE.NCOAPLKPHMA(OKICJNMCEFC, GIFFKHBNFLH);
			break;
		}
	}

	private void ADBEDPFPPGB(int JJHIEGJDPCP)
	{
		KBOJPHAOGOD = JJHIEGJDPCP;
		OKJNEJIFNLO();
		EGJACJLPIGE(DMPECDGMLNL: true);
	}

	private void JPNOPOCODEK()
	{
		KBLPPPPDPMI.onClick.RemoveListener(GGFHDGOODFH);
		GKJODHJFGKI.onClick.RemoveListener(FPJJKHIGBDA);
		GNNKLDGKNHM.onClick.RemoveListener(BJBELOMKCFK);
		BKEBEONLCMA.onClick.RemoveListener(CHNOHNPJNGJ);
		FEPGIIKLINM.onClick.RemoveListener(KOOBOGIFGOL);
		JDIAKDKLMDL.onValueChanged.RemoveListener(JEPKLEJDKKO);
	}

	private void BGBPJDECMPH(NDMPBNOAJED AKOPIEPIMGE)
	{
		JDIAKDKLMDL.DeactivateInputField();
		int num = IKHNLIMMGIH(AKOPIEPIMGE);
		switch ((num >= 0) ? LNNLKNCGLDP.get_Item(num).BHHGAOODPKH : OPHDDOINONN.None)
		{
		case OPHDDOINONN.OpenSource:
			ADBEDPFPPGB(LNNLKNCGLDP.get_Item(num).OMLJOLDNBOE);
			break;
		case OPHDDOINONN.Back:
			ADBEDPFPPGB(0);
			break;
		case OPHDDOINONN.ToggleTrace:
			IKGPPCECNJF();
			break;
		default:
			COIELHJGFJF.CFNAOEAFCEB(AKOPIEPIMGE.MDOEPDEILIN.MOLMKCBPIAH);
			IMGJCKONECM.HDJFEHEIBIF("已复制：" + AKOPIEPIMGE.MDOEPDEILIN.MOLMKCBPIAH, arg2: true);
			break;
		}
	}

	private void HFAKBAELDMB()
	{
		CHNPJPLKJKO();
		GLELCBEGKOD = Singleton<GIFAMAJJIJH>.Instance.JGLPFCOJFHL(0.5f, CKJOGPDDPLI, null, 0);
	}

	private void EGJACJLPIGE(bool DMPECDGMLNL)
	{
		NOIBENINIII nOIBENINIII = FOFIHNDFHHK.JLMICOGNMBA(CAHBGMFAJJF);
		LNNLKNCGLDP.Clear();
		ALNMBFNBOGJ.Clear();
		if (nOIBENINIII == null)
		{
			Text pIKNMANJCNK = PIKNMANJCNK;
			string text;
			if (FOFIHNDFHHK.CAHMGKCBHIH == null)
			{
				text = "不在局内，没有可查看的单位";
			}
			else
			{
				text = ((CAHBGMFAJJF == 0) ? "选择左侧单位查看属性" : $"实例ID {CAHBGMFAJJF} 已不在（离开 AOI 或已销毁）");
			}
			pIKNMANJCNK.text = text;
			FBDGAFEIBBF.PKBKGFGNFBL(ALNMBFNBOGJ);
			return;
		}
		if (KBOJPHAOGOD != 0)
		{
			KEJBNJMBLLK.DFOONCLOKFM(nOIBENINIII, KBOJPHAOGOD, LNNLKNCGLDP);
		}
		else
		{
			KEJBNJMBLLK.JBGDPHPCAAL(nOIBENINIII, LNNLKNCGLDP);
		}
		for (int i = 0; i < LNNLKNCGLDP.Count; i++)
		{
			ALNMBFNBOGJ.Add(new DCELPPJBMDK((uint)(i + 1), LNNLKNCGLDP.get_Item(i).ODABMLGKIBL));
		}
		PIKNMANJCNK.text = KEJBNJMBLLK.BKJMCNHMDAA(nOIBENINIII) + ((KBOJPHAOGOD != 0) ? ("   · 来源 " + FOFIHNDFHHK.PCDPJBGNICD(KBOJPHAOGOD)) : string.Empty) + (BEFNCMKPFGA ? "   · 自动刷新中" : string.Empty);
		if (DMPECDGMLNL)
		{
			FBDGAFEIBBF.PKBKGFGNFBL(ALNMBFNBOGJ);
		}
		else
		{
			FBDGAFEIBBF.PIBBHIBHOGI(ALNMBFNBOGJ);
		}
	}

	private void OKJNEJIFNLO()
	{
		float a = ELNBGGIJDCP.viewport.rect.width - 20f;
		BAFEMKKHEJD.ECJOFOGEHEK(new Vector2(Mathf.Max(a, 1f), 104f));
		float num = IHFLKLHMDDC.viewport.rect.width - 20f;
		if (KBOJPHAOGOD != 0)
		{
			FBDGAFEIBBF.ECJOFOGEHEK(new Vector2(Mathf.Max(num, 1f), 60f));
			return;
		}
		int num2 = Mathf.Max(1, Mathf.FloorToInt((num + 10f) / 330f));
		float a2 = (num - 10f * (float)(num2 - 1)) / (float)num2 - 0.5f;
		FBDGAFEIBBF.ECJOFOGEHEK(new Vector2(Mathf.Max(a2, 1f), 44f));
	}

	private void IDBIAPGPHEA()
	{
		KIFMMHABPEH.Clear();
		string text = OHPKHDJMEGA.BDOIKGFFFLP(JDIAKDKLMDL.text);
		if (text.Length == 0)
		{
			foreach (CBFPFHNCBAJ item in MLDILCJDNON)
			{
				KIFMMHABPEH.Add(new DCELPPJBMDK(item.DECAHODEMEC, item.MJLOJFKOEED));
			}
		}
		else
		{
			KLDKJFCHMCD.Clear();
			OHPKHDJMEGA.ALODDBLOHII(MLDILCJDNON, text, int.MaxValue, CKNCIHJNHEE, EMIDJEOEDBN, KLDKJFCHMCD, out var _);
			foreach (int item2 in KLDKJFCHMCD)
			{
				KIFMMHABPEH.Add(new DCELPPJBMDK(MLDILCJDNON.get_Item(item2).DECAHODEMEC, MLDILCJDNON.get_Item(item2).MJLOJFKOEED));
			}
		}
		BAFEMKKHEJD.PKBKGFGNFBL(KIFMMHABPEH);
	}

	private void BJBELOMKCFK()
	{
		JDIAKDKLMDL.DeactivateInputField();
		OFCLPOBHAFD();
		EGJACJLPIGE(DMPECDGMLNL: false);
	}

	[CompilerGenerated]
	private bool LKIGFKNFCHH(DCELPPJBMDK AKOPIEPIMGE)
	{
		return AKOPIEPIMGE.BJHIGAPDGBP == CAHBGMFAJJF;
	}

	private void FPJJKHIGBDA()
	{
		MBNIFPEAMBL = (MBNIFPEAMBL + 1) % PMBBPEHKGBK.Length;
		NIGAPDCMHBN.CJADMCALCIA = MBNIFPEAMBL;
		DPCKDHGKECG();
		OFCLPOBHAFD();
	}

	protected override void MHEEICBDOEE()
	{
		JPNOPOCODEK();
		CHNPJPLKJKO();
		BAFEMKKHEJD.FKBEHNIDJED();
		FBDGAFEIBBF.FKBEHNIDJED();
	}

	private static string EMIDJEOEDBN(CBFPFHNCBAJ LHNLBNABPBD)
	{
		return LHNLBNABPBD.AJNEJGFMAND;
	}

	private void JEPKLEJDKKO(string KPCLALOPPDC)
	{
		IDBIAPGPHEA();
	}

	private void IKGPPCECNJF()
	{
	}

	protected override void DNPIGGOHBAF()
	{
		JDIAKDKLMDL = IACIIGHNBGN.GMBACJEEACH<InputField>("mInput_UnitSearch");
		KBLPPPPDPMI = IACIIGHNBGN.GMBACJEEACH<GFButton>("mBtn_AttrRange");
		GKJODHJFGKI = IACIIGHNBGN.GMBACJEEACH<GFButton>("mBtn_AttrType");
		GNNKLDGKNHM = IACIIGHNBGN.GMBACJEEACH<GFButton>("mBtn_AttrRefresh");
		BKEBEONLCMA = IACIIGHNBGN.GMBACJEEACH<GFButton>("mBtn_AttrAuto");
		FEPGIIKLINM = IACIIGHNBGN.GMBACJEEACH<GFButton>("mBtn_AttrCopy");
		PIKNMANJCNK = IACIIGHNBGN.GMBACJEEACH<Text>("mText_AttrSelected");
		EIOOLAHPEFF = KBLPPPPDPMI.GetComponentInChildren<Text>(includeInactive: true);
		HICBKINNMIP = GKJODHJFGKI.GetComponentInChildren<Text>(includeInactive: true);
		EGMAMCIJIFF = BKEBEONLCMA.GetComponentInChildren<Text>(includeInactive: true);
		RectTransform rectTransform = IACIIGHNBGN.GMBACJEEACH<RectTransform>("mScrollContent_Unit");
		GFButton gFButton = IACIIGHNBGN.GMBACJEEACH<GFButton>("mBtn_UnitTemplete");
		ELNBGGIJDCP = KMBGHNOLJBN(rectTransform);
		BAFEMKKHEJD = new MGALAFOMOOP(ELNBGGIJDCP, rectTransform, gFButton.gameObject, new Vector2(500f, 104f), new Vector2(0f, 6f), new Vector4(10f, 10f, 10f, 10f), (DCELPPJBMDK entry) => entry.MOLMKCBPIAH, FGDGJHAHPKE, (DCELPPJBMDK AKOPIEPIMGE) => AKOPIEPIMGE.BJHIGAPDGBP == CAHBGMFAJJF, GCOMPKDMNIF);
		RectTransform rectTransform2 = IACIIGHNBGN.GMBACJEEACH<RectTransform>("mScrollContent_Attr");
		GFButton gFButton2 = IACIIGHNBGN.GMBACJEEACH<GFButton>("mBtn_AttrTemplete");
		Text componentInChildren = gFButton2.GetComponentInChildren<Text>(includeInactive: true);
		if (componentInChildren != null)
		{
			componentInChildren.fontSize = 16;
			componentInChildren.resizeTextMaxSize = 16;
			componentInChildren.resizeTextMinSize = 12;
		}
		IHFLKLHMDDC = KMBGHNOLJBN(rectTransform2);
		FBDGAFEIBBF = new MGALAFOMOOP(IHFLKLHMDDC, rectTransform2, gFButton2.gameObject, new Vector2(320f, 44f), new Vector2(10f, 8f), new Vector4(10f, 10f, 10f, 10f), (DCELPPJBMDK entry) => entry.MOLMKCBPIAH, BGBPJDECMPH, (DCELPPJBMDK entry) =>
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}, PNEEFOMOPNH);
	}

	protected override void OHFINPJHGHO()
	{
		FGJBANIBOHB();
		OKJNEJIFNLO();
		JDIAKDKLMDL.SetTextWithoutNotify(string.Empty);
		OGBNCJNPPFB = Mathf.Clamp(NIGAPDCMHBN.ICHDPLKEGLP, 0, JNFBLMNHHFJ.Length - 1);
		MBNIFPEAMBL = Mathf.Clamp(NIGAPDCMHBN.CJADMCALCIA, 0, PMBBPEHKGBK.Length - 1);
		DPCKDHGKECG();
		OFCLPOBHAFD();
		EGJACJLPIGE(DMPECDGMLNL: true);
		if (BEFNCMKPFGA)
		{
			HFAKBAELDMB();
		}
	}

	private int IKHNLIMMGIH(NDMPBNOAJED AKOPIEPIMGE)
	{
		int num = (int)(AKOPIEPIMGE.MDOEPDEILIN.BJHIGAPDGBP - 1);
		if (num >= 0 && num < LNNLKNCGLDP.Count && LNNLKNCGLDP.get_Item(num).ODABMLGKIBL == AKOPIEPIMGE.MDOEPDEILIN.MOLMKCBPIAH)
		{
			return num;
		}
		for (int i = 0; i < LNNLKNCGLDP.Count; i++)
		{
			if (LNNLKNCGLDP.get_Item(i).ODABMLGKIBL == AKOPIEPIMGE.MDOEPDEILIN.MOLMKCBPIAH)
			{
				return i;
			}
		}
		return -1;
	}

	private void CHNPJPLKJKO()
	{
		if (GLELCBEGKOD != null)
		{
			GLELCBEGKOD.OFCHJEBIIKP();
			GLELCBEGKOD = null;
		}
	}

	private void OFCLPOBHAFD()
	{
		if (!KEJBNJMBLLK.AIBOGPJBJJP(PMBBPEHKGBK[MBNIFPEAMBL], JNFBLMNHHFJ[OGBNCJNPPFB], MLDILCJDNON))
		{
			KIFMMHABPEH.Clear();
			BAFEMKKHEJD.PKBKGFGNFBL(KIFMMHABPEH);
			return;
		}
		if (FOFIHNDFHHK.JLMICOGNMBA(CAHBGMFAJJF) == null)
		{
			CAHBGMFAJJF = ((MLDILCJDNON.Count > 0 && MLDILCJDNON.get_Item(0).GKIJJKCAKBM) ? MLDILCJDNON.get_Item(0).DECAHODEMEC : 0u);
		}
		IDBIAPGPHEA();
	}

	private static void GCOMPKDMNIF(NDMPBNOAJED AKOPIEPIMGE, bool ECACABAAFDJ)
	{
		AKOPIEPIMGE.NCOAPLKPHMA(ECACABAAFDJ ? JEGEAEAKPIH : OKICJNMCEFC, ECACABAAFDJ ? ANPBJNMKLBK : GIFFKHBNFLH);
	}

	private static uint CKNCIHJNHEE(CBFPFHNCBAJ LHNLBNABPBD)
	{
		return LHNLBNABPBD.DECAHODEMEC;
	}

	private void GGFHDGOODFH()
	{
		OGBNCJNPPFB = (OGBNCJNPPFB + 1) % JNFBLMNHHFJ.Length;
		NIGAPDCMHBN.ICHDPLKEGLP = OGBNCJNPPFB;
		DPCKDHGKECG();
		OFCLPOBHAFD();
	}

	private void CKJOGPDDPLI(object DMLAAAJAFLL)
	{
		if (MEEDMDMIPFM == null || !MEEDMDMIPFM.gameObject.activeInHierarchy)
		{
			CHNPJPLKJKO();
		}
		else
		{
			EGJACJLPIGE(DMPECDGMLNL: false);
		}
	}

	private static ScrollRect KMBGHNOLJBN(Transform NMHIDLMLBHE)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 2;
		/*Error near IL_0003: Invalid calli metadata token*/;
	}

	private void FGJBANIBOHB()
	{
		KBLPPPPDPMI.onClick.AddListener(GGFHDGOODFH);
		GKJODHJFGKI.onClick.AddListener(FPJJKHIGBDA);
		GNNKLDGKNHM.onClick.AddListener(BJBELOMKCFK);
		BKEBEONLCMA.onClick.AddListener(CHNOHNPJNGJ);
		FEPGIIKLINM.onClick.AddListener(KOOBOGIFGOL);
		JDIAKDKLMDL.onValueChanged.AddListener(JEPKLEJDKKO);
	}

	private void DPCKDHGKECG()
	{
		EIOOLAHPEFF.text = "范围 " + FCDECCNPLKG[OGBNCJNPPFB];
		HICBKINNMIP.text = JAOIJAMNIAO[MBNIFPEAMBL];
		EGMAMCIJIFF.text = (BEFNCMKPFGA ? "自动刷新 开" : "自动刷新 关");
	}

	private void KOOBOGIFGOL()
	{
		JDIAKDKLMDL.DeactivateInputField();
		NOIBENINIII nOIBENINIII = FOFIHNDFHHK.JLMICOGNMBA(CAHBGMFAJJF);
		if (nOIBENINIII == null)
		{
			IMGJCKONECM.HDJFEHEIBIF("没有选中的单位，无法复制快照", arg2: false);
			return;
		}
		EGJACJLPIGE(DMPECDGMLNL: false);
		StringBuilder stringBuilder = new StringBuilder(LNNLKNCGLDP.Count * 32);
		stringBuilder.Append(KEJBNJMBLLK.BKJMCNHMDAA(nOIBENINIII));
		foreach (HPHEAHAOKAF item in LNNLKNCGLDP)
		{
			if (item.BHHGAOODPKH != OPHDDOINONN.Back && item.BHHGAOODPKH != OPHDDOINONN.ToggleTrace)
			{
				stringBuilder.Append('\n').Append(item.ODABMLGKIBL);
			}
		}
		COIELHJGFJF.CFNAOEAFCEB(stringBuilder.ToString());
		IMGJCKONECM.HDJFEHEIBIF((KBOJPHAOGOD != 0) ? $"已复制属性来源：{FOFIHNDFHHK.PCDPJBGNICD(KBOJPHAOGOD)}（{LNNLKNCGLDP.Count} 行）" : $"已复制属性快照：{KEJBNJMBLLK.BKJMCNHMDAA(nOIBENINIII)}（{LNNLKNCGLDP.Count} 行）", arg2: true);
	}
}
