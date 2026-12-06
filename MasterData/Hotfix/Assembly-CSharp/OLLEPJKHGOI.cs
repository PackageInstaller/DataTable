using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;

public sealed class OLLEPJKHGOI : NHAGLADGJAC
{
	private const int HJHDFDLLLCG = 200;

	private const uint HHJHGBALMGD = 9999u;

	private static readonly Color OKICJNMCEFC = new Color(0.176f, 0.204f, 0.231f, 1f);

	private static readonly Color JEGEAEAKPIH = new Color(0.235f, 0.784f, 0.651f, 1f);

	private static readonly Color GIFFKHBNFLH = new Color(0.902f, 0.922f, 0.937f, 1f);

	private static readonly Color ANPBJNMKLBK = new Color(0.04f, 0.09f, 0.08f, 1f);

	private static uint NIDOFJBDPCB;

	private readonly List<NDMPBNOAJED> JNBEMFNKGBM = new List<NDMPBNOAJED>();

	private readonly List<NDMPBNOAJED> OLNMHFFOOLD = new List<NDMPBNOAJED>();

	private readonly List<DCELPPJBMDK> MEOCONNBMLK = new List<DCELPPJBMDK>();

	private RectTransform LIKGMGAEIJE;

	private GFButton BHDFGGIANDK;

	private RectTransform MADKEHEJJIN;

	private GFButton KMFEEGAKEGN;

	private InputField JDIAKDKLMDL;

	private InputField PMLCODOBALH;

	private GFButton KCLFOMCNPBG;

	private GFButton OJPBOKPNCFM;

	private GFButton GPFELPOGJKJ;

	private GFButton NMPEHPHEHDA;

	private GFButton DBOEAEPJKDP;

	private Text AHOPPECEAJH;

	private MGALAFOMOOP JCMPGFFGENB;

	private uint ABGELFNOPNJ;

	private DCELPPJBMDK ICEEOKIEEPA;

	private bool NADLOGOBHIB;

	private int INPLNGNHPMB;

	private void KMIKNHMCMLF(string EFAOABPGIJN)
	{
		BFIMKEGFBBE(IPDKKDPPKMG());
	}

	private static void JINLECPNJJO(NDMPBNOAJED AKOPIEPIMGE, bool ECACABAAFDJ)
	{
		AKOPIEPIMGE.NCOAPLKPHMA(ECACABAAFDJ ? JEGEAEAKPIH : OKICJNMCEFC, ECACABAAFDJ ? ANPBJNMKLBK : GIFFKHBNFLH);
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

	private uint IPDKKDPPKMG()
	{
		if (!uint.TryParse(PMLCODOBALH.text, out var result) || result == 0)
		{
			return 1u;
		}
		return result;
	}

	private unsafe void BPPJJHGHIME(NDMPBNOAJED AKOPIEPIMGE)
	{
		//IL_0021: Invalid comparison between Unknown and F8
		//IL_0004: Invalid comparison between Unknown and I4
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			if ((int)/*Error near IL_0006: Stack underflow*/ > (int)(*(uint*)8))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0008: Stack underflow*/ > /*Error near IL_0008: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = /*Error near IL_0009: Stack underflow*/& /*Error near IL_0009: Stack underflow*/;
			/*Error near IL_0009: Unknown opcode: 0xED*/;
		}
		if (/*Error near IL_001d: Stack underflow*/ <= /*Error near IL_001d: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_001f: Stack underflow*/ < /*Error near IL_001f: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((double)/*Error near IL_0023: Stack underflow*/ > *(double*)6)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0023: Read out of bounds.*/;
	}

	protected override void MHEEICBDOEE()
	{
		JPNOPOCODEK();
		JCMPGFFGENB.FKBEHNIDJED();
		MJJIMHBIOHL(JNBEMFNKGBM);
		MJJIMHBIOHL(OLNMHFFOOLD);
	}

	protected override void DNPIGGOHBAF()
	{
		LIKGMGAEIJE = IACIIGHNBGN.GMBACJEEACH<RectTransform>("mScrollContent_Category");
		BHDFGGIANDK = IACIIGHNBGN.GMBACJEEACH<GFButton>("mBtn_CategoryTemplete");
		MADKEHEJJIN = IACIIGHNBGN.GMBACJEEACH<RectTransform>("mScrollContent_Recent");
		KMFEEGAKEGN = IACIIGHNBGN.GMBACJEEACH<GFButton>("mBtn_RecentTemplete");
		JDIAKDKLMDL = IACIIGHNBGN.GMBACJEEACH<InputField>("mInput_Search");
		PMLCODOBALH = IACIIGHNBGN.GMBACJEEACH<InputField>("mInput_Count");
		KCLFOMCNPBG = IACIIGHNBGN.GMBACJEEACH<GFButton>("mBtn_Add");
		OJPBOKPNCFM = IACIIGHNBGN.GMBACJEEACH<GFButton>("mBtn_Minus");
		GPFELPOGJKJ = IACIIGHNBGN.GMBACJEEACH<GFButton>("mBtn_Plus");
		NMPEHPHEHDA = IACIIGHNBGN.GMBACJEEACH<GFButton>("mBtn_X10");
		DBOEAEPJKDP = IACIIGHNBGN.GMBACJEEACH<GFButton>("mBtn_X99");
		AHOPPECEAJH = IACIIGHNBGN.GMBACJEEACH<Text>("mText_Selected");
		RectTransform rectTransform = IACIIGHNBGN.GMBACJEEACH<RectTransform>("mScrollContent_Item");
		GFButton gFButton = IACIIGHNBGN.GMBACJEEACH<GFButton>("mBtn_ItemTemplete");
		JCMPGFFGENB = new MGALAFOMOOP(KMBGHNOLJBN(rectTransform), rectTransform, gFButton.gameObject, NIGAPDCMHBN.KDGBANBICHD, new Vector2(10f, 8f), new Vector4(10f, 10f, 10f, 10f), (DCELPPJBMDK item) => item.MOLMKCBPIAH, BPPJJHGHIME, (DCELPPJBMDK OIAPNLFMIFI) => OIAPNLFMIFI.BJHIGAPDGBP == ICEEOKIEEPA.BJHIGAPDGBP, JINLECPNJJO);
	}

	private void JEPKLEJDKKO(string KPCLALOPPDC)
	{
		NADLOGOBHIB = !string.IsNullOrWhiteSpace(KPCLALOPPDC);
		if (NADLOGOBHIB)
		{
			JCMPGFFGENB.PKBKGFGNFBL(OIKKNMIIFIO.GLDHGAINPAK(KPCLALOPPDC, 200, out INPLNGNHPMB));
		}
		else
		{
			INPLNGNHPMB = 0;
			JCMPGFFGENB.PKBKGFGNFBL(OIKKNMIIFIO.GCLMOCACKOK(ABGELFNOPNJ));
		}
		GAOBKOIBMIN();
	}

	private void IBGIJGCIONJ()
	{
		BFIMKEGFBBE(10u);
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
		KCLFOMCNPBG.onClick.RemoveListener(BBHMAKNGDHP);
		OJPBOKPNCFM.onClick.RemoveListener(LHHEOGDKFJF);
		GPFELPOGJKJ.onClick.RemoveListener(DMJCCMIGHEP);
		NMPEHPHEHDA.onClick.RemoveListener(IBGIJGCIONJ);
		DBOEAEPJKDP.onClick.RemoveListener(AMHNGBHKLDD);
		JDIAKDKLMDL.onValueChanged.RemoveListener(JEPKLEJDKKO);
		PMLCODOBALH.onEndEdit.RemoveListener(KMIKNHMCMLF);
	}

	private void POLBDIACEFC(NDMPBNOAJED AKOPIEPIMGE)
	{
		OCPGCDBEELL();
		JDIAKDKLMDL.SetTextWithoutNotify(string.Empty);
		NADLOGOBHIB = false;
		DLIOLDCKOLG(AKOPIEPIMGE.MDOEPDEILIN.BJHIGAPDGBP);
	}

	private void BBHMAKNGDHP()
	{
		OCPGCDBEELL();
		if (ICEEOKIEEPA.BJHIGAPDGBP == 0)
		{
			IMGJCKONECM.HDJFEHEIBIF("先在列表里选一个道具", arg2: false);
			return;
		}
		uint num = IPDKKDPPKMG();
		string obj = ((Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB is JDLIKLIDHNC) ? $"1#SendItem@{ICEEOKIEEPA.BJHIGAPDGBP}@{num}" : $"SendItem@{ICEEOKIEEPA.BJHIGAPDGBP}@{num}");
		NIGAPDCMHBN.EFDOMADBLFO(ICEEOKIEEPA.BJHIGAPDGBP);
		MNEFFHGAMBO();
		AHOPPECEAJH.text = $"已发送  {ICEEOKIEEPA.MOLMKCBPIAH}  ×{num}";
		IMGJCKONECM.DGFCIHCNDKP(obj);
	}

	private static NDMPBNOAJED DIHBJLNBPDF(List<NDMPBNOAJED> IINEHHIDJBB, int JFDBEBMJNEE, GameObject CHBEHMCJIID, Transform NMMILDIJDLE)
	{
		if (8 == 0)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0006: Unknown opcode: 0xE1*/;
	}

	private unsafe void DJCHLKLIPFH(NDMPBNOAJED AKOPIEPIMGE)
	{
		//IL_0021: Invalid comparison between Unknown and F8
		//IL_0004: Invalid comparison between Unknown and I4
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			if ((int)/*Error near IL_0006: Stack underflow*/ > (int)(*(uint*)8))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0008: Stack underflow*/ > /*Error near IL_0008: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = /*Error near IL_0009: Stack underflow*/& /*Error near IL_0009: Stack underflow*/;
			/*Error near IL_0009: Unknown opcode: 0xED*/;
		}
		if (/*Error near IL_001d: Stack underflow*/ <= /*Error near IL_001d: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_001f: Stack underflow*/ < /*Error near IL_001f: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((double)/*Error near IL_0023: Stack underflow*/ > *(double*)6)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0023: Read out of bounds.*/;
	}

	private void MNEFFHGAMBO()
	{
		MEOCONNBMLK.Clear();
		foreach (uint item in NIGAPDCMHBN.CJAMHDDPDFB())
		{
			if (OIKKNMIIFIO.IHHGPNKIAGO(item, out var OIAPNLFMIFI))
			{
				MEOCONNBMLK.Add(OIAPNLFMIFI);
			}
		}
		for (int i = 0; i < MEOCONNBMLK.Count; i++)
		{
			NDMPBNOAJED nDMPBNOAJED = DIHBJLNBPDF(OLNMHFFOOLD, i, KMFEEGAKEGN.gameObject, MADKEHEJJIN);
			nDMPBNOAJED.DNGOOEBKGBL(MEOCONNBMLK.get_Item(i), MEOCONNBMLK.get_Item(i).MOLMKCBPIAH, DJCHLKLIPFH);
			JINLECPNJJO(nDMPBNOAJED, ECACABAAFDJ: false);
		}
		PFNONIABIGC(OLNMHFFOOLD, MEOCONNBMLK.Count);
	}

	private void DMJCCMIGHEP()
	{
		BFIMKEGFBBE(IPDKKDPPKMG() + 1);
	}

	private void GAOBKOIBMIN()
	{
		string text = ((ICEEOKIEEPA.BJHIGAPDGBP == 0) ? "先选一个道具" : $"{ICEEOKIEEPA.MOLMKCBPIAH}  ×{IPDKKDPPKMG()}");
		if (!NADLOGOBHIB)
		{
			AHOPPECEAJH.text = text;
			return;
		}
		string text2 = ((INPLNGNHPMB > JCMPGFFGENB.PLOJGEPEHHL) ? $"匹配 {INPLNGNHPMB} 条（只显示前 {JCMPGFFGENB.PLOJGEPEHHL}）" : $"匹配 {INPLNGNHPMB} 条");
		AHOPPECEAJH.text = text2 + "  ·  " + text;
	}

	private void OCPGCDBEELL()
	{
		JDIAKDKLMDL.DeactivateInputField();
		PMLCODOBALH.DeactivateInputField();
	}

	protected override void CBNHIAGIGNK()
	{
		JPNOPOCODEK();
	}

	private void LHHEOGDKFJF()
	{
		BFIMKEGFBBE(IPDKKDPPKMG() - 1);
	}

	private void AMHNGBHKLDD()
	{
		BFIMKEGFBBE(99u);
	}

	private void DJPEPMBMDHG()
	{
		IReadOnlyList<DCELPPJBMDK> readOnlyList = OIKKNMIIFIO.BIPMHGJHNMN();
		for (int i = 0; i < readOnlyList.Count; i++)
		{
			NDMPBNOAJED nDMPBNOAJED = DIHBJLNBPDF(JNBEMFNKGBM, i, BHDFGGIANDK.gameObject, LIKGMGAEIJE);
			DCELPPJBMDK dMLAAAJAFLL = readOnlyList.get_Item(i);
			nDMPBNOAJED.DNGOOEBKGBL(dMLAAAJAFLL, $"{dMLAAAJAFLL.MOLMKCBPIAH} ({OIKKNMIIFIO.GCLMOCACKOK(dMLAAAJAFLL.BJHIGAPDGBP).Count})", POLBDIACEFC);
		}
		PFNONIABIGC(JNBEMFNKGBM, readOnlyList.Count);
	}

	private void FGJBANIBOHB()
	{
		KCLFOMCNPBG.onClick.AddListener(BBHMAKNGDHP);
		OJPBOKPNCFM.onClick.AddListener(LHHEOGDKFJF);
		GPFELPOGJKJ.onClick.AddListener(DMJCCMIGHEP);
		NMPEHPHEHDA.onClick.AddListener(IBGIJGCIONJ);
		DBOEAEPJKDP.onClick.AddListener(AMHNGBHKLDD);
		JDIAKDKLMDL.onValueChanged.AddListener(JEPKLEJDKKO);
		PMLCODOBALH.onEndEdit.AddListener(KMIKNHMCMLF);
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

	private void BFIMKEGFBBE(uint CCFNJIAIHMB)
	{
		CCFNJIAIHMB = (uint)Mathf.Clamp((int)CCFNJIAIHMB, 1, 9999);
		PMLCODOBALH.SetTextWithoutNotify(CCFNJIAIHMB.ToString());
		GAOBKOIBMIN();
	}

	protected override void OHFINPJHGHO()
	{
		FGJBANIBOHB();
		JCMPGFFGENB.ECJOFOGEHEK(NIGAPDCMHBN.KDGBANBICHD);
		DJPEPMBMDHG();
		MNEFFHGAMBO();
		JDIAKDKLMDL.SetTextWithoutNotify(string.Empty);
		NADLOGOBHIB = false;
		INPLNGNHPMB = 0;
		DLIOLDCKOLG((NIDOFJBDPCB != 0) ? NIDOFJBDPCB : AEMEPBBPBFD());
	}

	[CompilerGenerated]
	private bool PBFDBMMLDBJ(DCELPPJBMDK OIAPNLFMIFI)
	{
		return OIAPNLFMIFI.BJHIGAPDGBP == ICEEOKIEEPA.BJHIGAPDGBP;
	}

	private void DLIOLDCKOLG(uint DICKHFECHOP)
	{
		ABGELFNOPNJ = DICKHFECHOP;
		NIDOFJBDPCB = DICKHFECHOP;
		foreach (NDMPBNOAJED item in JNBEMFNKGBM)
		{
			JINLECPNJJO(item, item.MDOEPDEILIN.BJHIGAPDGBP == DICKHFECHOP);
		}
		JCMPGFFGENB.PKBKGFGNFBL(OIKKNMIIFIO.GCLMOCACKOK(DICKHFECHOP));
		GAOBKOIBMIN();
	}

	private static uint AEMEPBBPBFD()
	{
		IReadOnlyList<DCELPPJBMDK> readOnlyList = OIKKNMIIFIO.BIPMHGJHNMN();
		if (readOnlyList.Count <= 0)
		{
			return 0u;
		}
		return readOnlyList.get_Item(0).BJHIGAPDGBP;
	}
}
