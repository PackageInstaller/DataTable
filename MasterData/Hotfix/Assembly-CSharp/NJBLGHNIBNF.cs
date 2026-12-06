using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;

public sealed class NJBLGHNIBNF : NHAGLADGJAC
{
	[CompilerGenerated]
	private sealed class CJIJPFABHDA
	{
		public NJBLGHNIBNF _003C_003E4__this;

		public string okText;

		public CJIJPFABHDA()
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

		internal void NAFJKIPAPMC(int code)
		{
			if (code != 0)
			{
				_003C_003E4__this.IMGJCKONECM.HDJFEHEIBIF($"拉取任务失败 code={code}", arg2: false);
				return;
			}
			if (!string.IsNullOrEmpty(okText))
			{
				_003C_003E4__this.IMGJCKONECM.HDJFEHEIBIF(okText, arg2: true);
			}
			_003C_003E4__this.OHOBKOFMNHJ();
		}
	}

	private const int HJHDFDLLLCG = 200;

	private static readonly Color OKICJNMCEFC = new Color(0.176f, 0.204f, 0.231f, 1f);

	private static readonly Color JEGEAEAKPIH = new Color(0.235f, 0.784f, 0.651f, 1f);

	private static readonly Color GIFFKHBNFLH = new Color(0.902f, 0.922f, 0.937f, 1f);

	private static readonly Color ANPBJNMKLBK = new Color(0.04f, 0.09f, 0.08f, 1f);

	private static uint NIDOFJBDPCB = 0u;

	private readonly List<NDMPBNOAJED> JNBEMFNKGBM = new List<NDMPBNOAJED>();

	private readonly List<DCELPPJBMDK> MEPLMLHKCEM = new List<DCELPPJBMDK>();

	private readonly List<DCELPPJBMDK> NMBKBGKFIPK = new List<DCELPPJBMDK>();

	private readonly List<DCELPPJBMDK> OCFCOHNPGOB = new List<DCELPPJBMDK>();

	private readonly List<int> KLDKJFCHMCD = new List<int>();

	private RectTransform LIKGMGAEIJE;

	private GFButton BHDFGGIANDK;

	private InputField JDIAKDKLMDL;

	private GFButton KLJNFGOLIOL;

	private GFButton IBKJPCOGLDF;

	private GFButton NOGOOJKDJIF;

	private GFButton GNNKLDGKNHM;

	private GFButton COLFKHBNPDE;

	private GFButton FHGOKLLADJO;

	private Text AHOPPECEAJH;

	private MGALAFOMOOP JCMPGFFGENB;

	private uint ABGELFNOPNJ;

	private DCELPPJBMDK FFFOBGBFOIM;

	private bool NADLOGOBHIB;

	private int INPLNGNHPMB;

	private void FLBBHOBFHII(NDMPBNOAJED AKOPIEPIMGE)
	{
		OCPGCDBEELL();
		FFFOBGBFOIM = AKOPIEPIMGE.MDOEPDEILIN;
		JCMPGFFGENB.PMEKPMGNLED();
		GAOBKOIBMIN();
	}

	private static uint AHHMFEFFFAM(DCELPPJBMDK JBMFNALODFH)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0002: ldarga 13 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	protected override void OHFINPJHGHO()
	{
		FGJBANIBOHB();
		JCMPGFFGENB.ECJOFOGEHEK(NIGAPDCMHBN.KDGBANBICHD);
		JDIAKDKLMDL.SetTextWithoutNotify(string.Empty);
		NADLOGOBHIB = false;
		INPLNGNHPMB = 0;
		DLIOLDCKOLG(NIDOFJBDPCB);
		if (NCDPLJNEBEK.ACICCCDGLIF())
		{
			OJDEMEAPKNE("已自动拉取任务列表");
		}
	}

	private void DJPEPMBMDHG()
	{
		NCDPLJNEBEK.BIPMHGJHNMN(MEPLMLHKCEM);
		for (int i = 0; i < MEPLMLHKCEM.Count; i++)
		{
			NDMPBNOAJED nDMPBNOAJED = DIHBJLNBPDF(JNBEMFNKGBM, i, BHDFGGIANDK.gameObject, LIKGMGAEIJE);
			DCELPPJBMDK dMLAAAJAFLL = MEPLMLHKCEM.get_Item(i);
			nDMPBNOAJED.DNGOOEBKGBL(dMLAAAJAFLL, $"{dMLAAAJAFLL.MOLMKCBPIAH} ({NCDPLJNEBEK.PAOIEOCAOPC(dMLAAAJAFLL.BJHIGAPDGBP)})", POLBDIACEFC);
			JINLECPNJJO(nDMPBNOAJED, dMLAAAJAFLL.BJHIGAPDGBP == ABGELFNOPNJ);
		}
		PFNONIABIGC(JNBEMFNKGBM, MEPLMLHKCEM.Count);
	}

	private void KGAEFEBNHNN()
	{
		OCPGCDBEELL();
		if (MLBOPBGLHCE(out var JIIPEPEMJPO))
		{
			IMGJCKONECM.DGFCIHCNDKP($"GMAddFinishQuest@{JIIPEPEMJPO}");
		}
	}

	private void LONPFMLMFBM()
	{
		OCPGCDBEELL();
		if (MLBOPBGLHCE(out var JIIPEPEMJPO))
		{
			IMGJCKONECM.DGFCIHCNDKP($"GMFinishQuest@{JIIPEPEMJPO}");
		}
	}

	private void BJBELOMKCFK()
	{
		OCPGCDBEELL();
		if (MLBOPBGLHCE(out var JIIPEPEMJPO))
		{
			if (!NCDPLJNEBEK.IHJJNKCGHEL(JIIPEPEMJPO, out var JBMFNALODFH))
			{
				IMGJCKONECM.HDJFEHEIBIF("列表里没有这条任务，先拉一次全量", arg2: false);
				return;
			}
			JBMFNALODFH.JLECCHDJNKL();
			IMGJCKONECM.HDJFEHEIBIF("已强刷 " + FFFOBGBFOIM.MOLMKCBPIAH + "，当前 " + NCDPLJNEBEK.ICBKIPKPJBP(JBMFNALODFH.BFNMHCFDELN), arg2: true);
			OHOBKOFMNHJ();
		}
	}

	public override void AICMOAGMDPG()
	{
		OJDEMEAPKNE(null);
	}

	private void BBAHFHJFANH()
	{
		if (NADLOGOBHIB)
		{
			NCDPLJNEBEK.GMGOGANGONB(0u, NMBKBGKFIPK);
			KLDKJFCHMCD.Clear();
			OHPKHDJMEGA.ALODDBLOHII(NMBKBGKFIPK, JDIAKDKLMDL.text, 200, AHHMFEFFFAM, MMILDENNEKC, KLDKJFCHMCD, out INPLNGNHPMB);
			OCFCOHNPGOB.Clear();
			foreach (int item in KLDKJFCHMCD)
			{
				OCFCOHNPGOB.Add(NMBKBGKFIPK.get_Item(item));
			}
			JCMPGFFGENB.PKBKGFGNFBL(OCFCOHNPGOB);
		}
		else
		{
			NCDPLJNEBEK.GMGOGANGONB(ABGELFNOPNJ, NMBKBGKFIPK);
			JCMPGFFGENB.PKBKGFGNFBL(NMBKBGKFIPK);
		}
		GAOBKOIBMIN();
	}

	private static void PFNONIABIGC(List<NDMPBNOAJED> IINEHHIDJBB, int CONEILLICCH)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 7 % 8.715538088312441E-144;
		/*Error near IL_000d: Unknown opcode: 0xEE*/;
	}

	private static string MMILDENNEKC(DCELPPJBMDK JBMFNALODFH)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Not a type handle*/;
	}

	private void GMHJBBJOCIA()
	{
		OCPGCDBEELL();
		IMGJCKONECM.DGFCIHCNDKP("GMClearQuest");
	}

	private void OHOBKOFMNHJ()
	{
		if (HOBCINKODPA)
		{
			DJPEPMBMDHG();
			BBAHFHJFANH();
			JCMPGFFGENB.PMEKPMGNLED();
		}
	}

	private void HGMHLFGGPOL()
	{
		OCPGCDBEELL();
		if (MLBOPBGLHCE(out var JIIPEPEMJPO))
		{
			IMGJCKONECM.DGFCIHCNDKP($"GMReceiveQuest@{JIIPEPEMJPO}");
		}
	}

	private void JIENEGMMIFG()
	{
		OCPGCDBEELL();
		OJDEMEAPKNE("已拉取全量任务");
	}

	private void OCPGCDBEELL()
	{
		JDIAKDKLMDL.DeactivateInputField();
	}

	private void DLIOLDCKOLG(uint DICKHFECHOP)
	{
		ABGELFNOPNJ = DICKHFECHOP;
		NIDOFJBDPCB = DICKHFECHOP;
		DJPEPMBMDHG();
		BBAHFHJFANH();
	}

	private void POLBDIACEFC(NDMPBNOAJED AKOPIEPIMGE)
	{
		OCPGCDBEELL();
		JDIAKDKLMDL.SetTextWithoutNotify(string.Empty);
		NADLOGOBHIB = false;
		INPLNGNHPMB = 0;
		DLIOLDCKOLG(AKOPIEPIMGE.MDOEPDEILIN.BJHIGAPDGBP);
	}

	private void FGJBANIBOHB()
	{
		KLJNFGOLIOL.onClick.AddListener(HGMHLFGGPOL);
		IBKJPCOGLDF.onClick.AddListener(LONPFMLMFBM);
		NOGOOJKDJIF.onClick.AddListener(JIENEGMMIFG);
		GNNKLDGKNHM.onClick.AddListener(BJBELOMKCFK);
		COLFKHBNPDE.onClick.AddListener(KGAEFEBNHNN);
		FHGOKLLADJO.onClick.AddListener(GMHJBBJOCIA);
		JDIAKDKLMDL.onValueChanged.AddListener(JEPKLEJDKKO);
	}

	protected override void CBNHIAGIGNK()
	{
		JPNOPOCODEK();
	}

	private static void MJJIMHBIOHL(List<NDMPBNOAJED> IINEHHIDJBB)
	{
		//Discarded unreachable code: IL_0007
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Read out of bounds.*/;
	}

	protected override void MHEEICBDOEE()
	{
		JPNOPOCODEK();
		JCMPGFFGENB.FKBEHNIDJED();
		MJJIMHBIOHL(JNBEMFNKGBM);
	}

	private static NDMPBNOAJED DIHBJLNBPDF(List<NDMPBNOAJED> IINEHHIDJBB, int JFDBEBMJNEE, GameObject CHBEHMCJIID, Transform NMMILDIJDLE)
	{
		if (8 == 0)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0006: Unknown opcode: 0xE1*/;
	}

	private void JEPKLEJDKKO(string KPCLALOPPDC)
	{
		NADLOGOBHIB = !string.IsNullOrWhiteSpace(KPCLALOPPDC);
		if (!NADLOGOBHIB)
		{
			INPLNGNHPMB = 0;
		}
		BBAHFHJFANH();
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

	private void JPNOPOCODEK()
	{
		KLJNFGOLIOL.onClick.RemoveListener(HGMHLFGGPOL);
		IBKJPCOGLDF.onClick.RemoveListener(LONPFMLMFBM);
		NOGOOJKDJIF.onClick.RemoveListener(JIENEGMMIFG);
		GNNKLDGKNHM.onClick.RemoveListener(BJBELOMKCFK);
		COLFKHBNPDE.onClick.RemoveListener(KGAEFEBNHNN);
		FHGOKLLADJO.onClick.RemoveListener(GMHJBBJOCIA);
		JDIAKDKLMDL.onValueChanged.RemoveListener(JEPKLEJDKKO);
	}

	protected override void DNPIGGOHBAF()
	{
		LIKGMGAEIJE = IACIIGHNBGN.GMBACJEEACH<RectTransform>("mScrollContent_QuestCategory");
		BHDFGGIANDK = IACIIGHNBGN.GMBACJEEACH<GFButton>("mBtn_QuestCategoryTemplete");
		JDIAKDKLMDL = IACIIGHNBGN.GMBACJEEACH<InputField>("mInput_QuestSearch");
		KLJNFGOLIOL = IACIIGHNBGN.GMBACJEEACH<GFButton>("mBtn_QuestAccept");
		IBKJPCOGLDF = IACIIGHNBGN.GMBACJEEACH<GFButton>("mBtn_QuestFinish");
		NOGOOJKDJIF = IACIIGHNBGN.GMBACJEEACH<GFButton>("mBtn_QuestPull");
		GNNKLDGKNHM = IACIIGHNBGN.GMBACJEEACH<GFButton>("mBtn_QuestRefresh");
		COLFKHBNPDE = IACIIGHNBGN.GMBACJEEACH<GFButton>("mBtn_QuestClearOne");
		FHGOKLLADJO = IACIIGHNBGN.GMBACJEEACH<GFButton>("mBtn_QuestClearAll");
		AHOPPECEAJH = IACIIGHNBGN.GMBACJEEACH<Text>("mText_QuestSelected");
		RectTransform rectTransform = IACIIGHNBGN.GMBACJEEACH<RectTransform>("mScrollContent_Quest");
		GFButton gFButton = IACIIGHNBGN.GMBACJEEACH<GFButton>("mBtn_QuestTemplete");
		JCMPGFFGENB = new MGALAFOMOOP(KMBGHNOLJBN(rectTransform), rectTransform, gFButton.gameObject, NIGAPDCMHBN.KDGBANBICHD, new Vector2(10f, 8f), new Vector4(10f, 10f, 10f, 10f), (DCELPPJBMDK quest) => quest.MOLMKCBPIAH, FLBBHOBFHII, (DCELPPJBMDK JBMFNALODFH) => JBMFNALODFH.BJHIGAPDGBP == FFFOBGBFOIM.BJHIGAPDGBP, JINLECPNJJO);
	}

	private bool MLBOPBGLHCE(out uint JIIPEPEMJPO)
	{
		JIIPEPEMJPO = FFFOBGBFOIM.BJHIGAPDGBP;
		if (JIIPEPEMJPO != 0)
		{
			return true;
		}
		IMGJCKONECM.HDJFEHEIBIF("先在列表里选一条任务", arg2: false);
		return false;
	}

	private static void JINLECPNJJO(NDMPBNOAJED AKOPIEPIMGE, bool ECACABAAFDJ)
	{
		AKOPIEPIMGE.NCOAPLKPHMA(ECACABAAFDJ ? JEGEAEAKPIH : OKICJNMCEFC, ECACABAAFDJ ? ANPBJNMKLBK : GIFFKHBNFLH);
	}

	[CompilerGenerated]
	private bool BKDBJALAELE(DCELPPJBMDK JBMFNALODFH)
	{
		return JBMFNALODFH.BJHIGAPDGBP == FFFOBGBFOIM.BJHIGAPDGBP;
	}

	private void OJDEMEAPKNE(string JEKLOEDMMMH)
	{
		CJIJPFABHDA CS_0024_003C_003E8__locals7 = new CJIJPFABHDA();
		CS_0024_003C_003E8__locals7._003C_003E4__this = this;
		CS_0024_003C_003E8__locals7.okText = JEKLOEDMMMH;
		if (Singleton<FOPPEEBGHKL>.Instance == null)
		{
			IMGJCKONECM.HDJFEHEIBIF("任务数据未初始化", arg2: false);
			return;
		}
		Singleton<FOPPEEBGHKL>.Instance.BJIDIKFBHHG((int code) =>
		{
			if (code != 0)
			{
				CS_0024_003C_003E8__locals7._003C_003E4__this.IMGJCKONECM.HDJFEHEIBIF($"拉取任务失败 code={code}", arg2: false);
			}
			else
			{
				if (!string.IsNullOrEmpty(CS_0024_003C_003E8__locals7.okText))
				{
					CS_0024_003C_003E8__locals7._003C_003E4__this.IMGJCKONECM.HDJFEHEIBIF(CS_0024_003C_003E8__locals7.okText, arg2: true);
				}
				CS_0024_003C_003E8__locals7._003C_003E4__this.OHOBKOFMNHJ();
			}
		});
	}

	private void GAOBKOIBMIN()
	{
		string text = ((FFFOBGBFOIM.BJHIGAPDGBP == 0) ? "先选一条任务" : FFFOBGBFOIM.MOLMKCBPIAH);
		if (!NADLOGOBHIB)
		{
			AHOPPECEAJH.text = text;
			return;
		}
		string text2 = ((INPLNGNHPMB > JCMPGFFGENB.PLOJGEPEHHL) ? $"匹配 {INPLNGNHPMB} 条（只显示前 {JCMPGFFGENB.PLOJGEPEHHL}）" : $"匹配 {INPLNGNHPMB} 条");
		AHOPPECEAJH.text = text2 + "  ·  " + text;
	}
}
