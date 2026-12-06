using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public sealed class MIHKNHPALMB : NHAGLADGJAC
{
	private const uint GLENEMEBBPL = 1u;

	private const uint IFJCLEEKKDP = 2u;

	private const uint IFGFMDKOFAC = 3u;

	private const uint LBFDEBPLMDC = 4u;

	private const uint JIMMAAPIHHO = 5u;

	private const uint JGFIFGOHNKB = 1000u;

	private static readonly Color OKICJNMCEFC = new Color(0.176f, 0.204f, 0.231f, 1f);

	private static readonly Color JEGEAEAKPIH = new Color(0.235f, 0.784f, 0.651f, 1f);

	private static readonly Color GIFFKHBNFLH = new Color(0.902f, 0.922f, 0.937f, 1f);

	private static readonly Color ANPBJNMKLBK = new Color(0.04f, 0.09f, 0.08f, 1f);

	private static uint CAIJNABLMOO = 1u;

	private readonly List<NDMPBNOAJED> BCFINDMBLAL = new List<NDMPBNOAJED>();

	private readonly List<DCELPPJBMDK> OLADIBPIOAB = new List<DCELPPJBMDK>();

	private readonly List<DCELPPJBMDK> ALJKPCGBFKH = new List<DCELPPJBMDK>();

	private readonly List<DCELPPJBMDK> OCFCOHNPGOB = new List<DCELPPJBMDK>();

	private readonly List<int> KLDKJFCHMCD = new List<int>();

	private RectTransform BEPCIFMCCGM;

	private GFButton IAICEBCCPHN;

	private InputField JDIAKDKLMDL;

	private GFButton PJAFGLGAINM;

	private GFButton IPEGNNHFIAM;

	private GFButton KAOFHHBPJGI;

	private GFButton JDAOMKNEFMD;

	private Text PIKNMANJCNK;

	private MGALAFOMOOP JCMPGFFGENB;

	private uint NELDDBKHPML;

	private bool NADLOGOBHIB;

	protected override void MHEEICBDOEE()
	{
		JPNOPOCODEK();
		JCMPGFFGENB.FKBEHNIDJED();
		foreach (NDMPBNOAJED item in BCFINDMBLAL)
		{
			item.BGEOHDGJPOC();
		}
		BCFINDMBLAL.Clear();
	}

	private void OOBMAFNFHCM(bool BLPBOJNOLBM)
	{
		FJNLHEJLBBN(ALJKPCGBFKH);
		FOLNLNJKBCA();
		bool flag = !NADLOGOBHIB && (NELDDBKHPML == 2 || NELDDBKHPML == 3);
		if (BLPBOJNOLBM | flag)
		{
			OCFCOHNPGOB.Clear();
			if (NADLOGOBHIB)
			{
				KLDKJFCHMCD.Clear();
				OHPKHDJMEGA.ALODDBLOHII(ALJKPCGBFKH, JDIAKDKLMDL.text, ALJKPCGBFKH.Count, GBOLNEJOOBG, DCBAKJLDFKD, KLDKJFCHMCD, out var _);
				foreach (int item in KLDKJFCHMCD)
				{
					OCFCOHNPGOB.Add(ALJKPCGBFKH.get_Item(item));
				}
			}
			else
			{
				foreach (DCELPPJBMDK item2 in ALJKPCGBFKH)
				{
					if (FBKDNCFHBOL(item2, NELDDBKHPML))
					{
						OCFCOHNPGOB.Add(item2);
					}
				}
			}
			JCMPGFFGENB.PKBKGFGNFBL(OCFCOHNPGOB);
		}
		else
		{
			JCMPGFFGENB.PMEKPMGNLED();
		}
		PPKLBOPIBJJ();
	}

	protected override void DNPIGGOHBAF()
	{
		BEPCIFMCCGM = IACIIGHNBGN.GMBACJEEACH<RectTransform>("mScrollContent_LogCategory");
		IAICEBCCPHN = IACIIGHNBGN.GMBACJEEACH<GFButton>("mBtn_LogCategoryTemplete");
		JDIAKDKLMDL = IACIIGHNBGN.GMBACJEEACH<InputField>("mInput_LogSearch");
		PJAFGLGAINM = IACIIGHNBGN.GMBACJEEACH<GFButton>("mBtn_LogAllOn");
		IPEGNNHFIAM = IACIIGHNBGN.GMBACJEEACH<GFButton>("mBtn_LogAllOff");
		KAOFHHBPJGI = IACIIGHNBGN.GMBACJEEACH<GFButton>("mBtn_LogListOn");
		JDAOMKNEFMD = IACIIGHNBGN.GMBACJEEACH<GFButton>("mBtn_LogListOff");
		PIKNMANJCNK = IACIIGHNBGN.GMBACJEEACH<Text>("mText_LogSelected");
		RectTransform rectTransform = IACIIGHNBGN.GMBACJEEACH<RectTransform>("mScrollContent_Log");
		GFButton gFButton = IACIIGHNBGN.GMBACJEEACH<GFButton>("mBtn_LogTemplete");
		JCMPGFFGENB = new MGALAFOMOOP(KMBGHNOLJBN(rectTransform), rectTransform, gFButton.gameObject, NIGAPDCMHBN.KDGBANBICHD, new Vector2(10f, 8f), new Vector4(10f, 10f, 10f, 10f), (DCELPPJBMDK entry) => entry.MOLMKCBPIAH, BENKNPPMJHG, DHEJFBDEJGI, JINLECPNJJO);
	}

	private void FJNLHEJLBBN(List<DCELPPJBMDK> PLDNADKNAIA)
	{
		PLDNADKNAIA.Clear();
		for (int i = 0; i < 33; i++)
		{
			PLDNADKNAIA.Add(new DCELPPJBMDK((uint)(i + 1), IAFIIOHONGP.IKJMFLBIDPO((PHKAHFNPBKO)i)));
		}
		IReadOnlyList<PJDBODEGLEI> readOnlyList = ENNDLHAAIPE.KHHBDHEBPDJ;
		for (int j = 0; j < readOnlyList.Count; j++)
		{
			if (!readOnlyList.get_Item(j).PAFCKLDINFA)
			{
				PLDNADKNAIA.Add(new DCELPPJBMDK((uint)(1000 + j), "[通道] " + readOnlyList.get_Item(j).MOLMKCBPIAH));
			}
		}
	}

	private static bool FGJJEFBJDID(DCELPPJBMDK AKOPIEPIMGE)
	{
		if (!MIJMDGCPHOE(AKOPIEPIMGE))
		{
			return AKOPIEPIMGE.BJHIGAPDGBP - 1 >= 21;
		}
		return false;
	}

	private void BENKNPPMJHG(NDMPBNOAJED OIAPNLFMIFI)
	{
		JDIAKDKLMDL.DeactivateInputField();
		DCELPPJBMDK aKOPIEPIMGE = OIAPNLFMIFI.MDOEPDEILIN;
		bool flag = !DHEJFBDEJGI(aKOPIEPIMGE);
		HKGJMHNBELA(aKOPIEPIMGE, flag);
		IMGJCKONECM.HDJFEHEIBIF(aKOPIEPIMGE.MOLMKCBPIAH + " 日志已" + (flag ? "开启" : "关闭"), arg2: true);
		OOBMAFNFHCM(BLPBOJNOLBM: false);
	}

	private void PGGIJONLCON()
	{
		IAFIIOHONGP.EKJECPDGCDC(BMOHPPJLGFH: false, GACOLJOMANG: true);
		IMGJCKONECM.HDJFEHEIBIF("功能日志与取证探针已全部关闭（调试通道未动）", arg2: true);
		OOBMAFNFHCM(BLPBOJNOLBM: false);
	}

	private void PPKLBOPIBJJ()
	{
		int num = 0;
		int num2 = 0;
		foreach (PJDBODEGLEI item in ENNDLHAAIPE.KHHBDHEBPDJ)
		{
			if (!item.PAFCKLDINFA)
			{
				num2++;
				if (item.DILFPGIMHLH.GMBACJEEACH())
				{
					num++;
				}
			}
		}
		PIKNMANJCNK.text = $"功能日志 开 {IAFIIOHONGP.EJNOIODOMGB()}/{33}  ·  " + $"调试通道 开 {num}/{num2}  ·  点格子即开关";
	}

	private static bool DHEJFBDEJGI(DCELPPJBMDK AKOPIEPIMGE)
	{
		if (MIJMDGCPHOE(AKOPIEPIMGE))
		{
			return ENNDLHAAIPE.KHHBDHEBPDJ.get_Item((int)(AKOPIEPIMGE.BJHIGAPDGBP - 1000)).DILFPGIMHLH.GMBACJEEACH();
		}
		return IAFIIOHONGP.FMHDOCKNKHF((PHKAHFNPBKO)(AKOPIEPIMGE.BJHIGAPDGBP - 1));
	}

	private static void HKGJMHNBELA(DCELPPJBMDK AKOPIEPIMGE, bool BMOHPPJLGFH)
	{
		if (MIJMDGCPHOE(AKOPIEPIMGE))
		{
			ENNDLHAAIPE.KHHBDHEBPDJ.get_Item((int)(AKOPIEPIMGE.BJHIGAPDGBP - 1000)).DILFPGIMHLH.FEFCMDCNIAL(BMOHPPJLGFH);
		}
		else
		{
			IAFIIOHONGP.FEFCMDCNIAL((PHKAHFNPBKO)(AKOPIEPIMGE.BJHIGAPDGBP - 1), BMOHPPJLGFH);
		}
	}

	private static string DCBAKJLDFKD(DCELPPJBMDK AKOPIEPIMGE)
	{
		if (!MIJMDGCPHOE(AKOPIEPIMGE))
		{
			return AKOPIEPIMGE.MOLMKCBPIAH + " " + (PHKAHFNPBKO)(AKOPIEPIMGE.BJHIGAPDGBP - 1)/*cast due to constrained. prefix*/;
		}
		return AKOPIEPIMGE.MOLMKCBPIAH;
	}

	private bool FBKDNCFHBOL(DCELPPJBMDK AKOPIEPIMGE, uint DONIJOKCEHD)
	{
		switch (DONIJOKCEHD)
		{
		case 2u:
			return DHEJFBDEJGI(AKOPIEPIMGE);
		case 3u:
			return !DHEJFBDEJGI(AKOPIEPIMGE);
		case 4u:
			return MIJMDGCPHOE(AKOPIEPIMGE);
		case 5u:
			return FGJJEFBJDID(AKOPIEPIMGE);
		default:
			if (!MIJMDGCPHOE(AKOPIEPIMGE))
			{
				return !FGJJEFBJDID(AKOPIEPIMGE);
			}
			return false;
		}
	}

	private void FGJBANIBOHB()
	{
		PJAFGLGAINM.onClick.AddListener(CGIPOOFGPBK);
		IPEGNNHFIAM.onClick.AddListener(PGGIJONLCON);
		KAOFHHBPJGI.onClick.AddListener(PDCBNGLJLCO);
		JDAOMKNEFMD.onClick.AddListener(EFGLCFBFLAE);
		JDIAKDKLMDL.onValueChanged.AddListener(JEPKLEJDKKO);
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

	private void PDCBNGLJLCO()
	{
		NGJGFGFDIOO(BMOHPPJLGFH: true);
	}

	private static bool MIJMDGCPHOE(DCELPPJBMDK AKOPIEPIMGE)
	{
		return AKOPIEPIMGE.BJHIGAPDGBP >= 1000;
	}

	private void NKILOPHLCAE(uint DONIJOKCEHD)
	{
		NELDDBKHPML = DONIJOKCEHD;
		CAIJNABLMOO = DONIJOKCEHD;
		OOBMAFNFHCM(BLPBOJNOLBM: true);
	}

	private void JEPKLEJDKKO(string KPCLALOPPDC)
	{
		NADLOGOBHIB = !string.IsNullOrWhiteSpace(KPCLALOPPDC);
		OOBMAFNFHCM(BLPBOJNOLBM: true);
	}

	private void JPNOPOCODEK()
	{
		PJAFGLGAINM.onClick.RemoveListener(CGIPOOFGPBK);
		IPEGNNHFIAM.onClick.RemoveListener(PGGIJONLCON);
		KAOFHHBPJGI.onClick.RemoveListener(PDCBNGLJLCO);
		JDAOMKNEFMD.onClick.RemoveListener(EFGLCFBFLAE);
		JDIAKDKLMDL.onValueChanged.RemoveListener(JEPKLEJDKKO);
	}

	private void BBKBICLPJMH(NDMPBNOAJED AKOPIEPIMGE)
	{
		JDIAKDKLMDL.DeactivateInputField();
		JDIAKDKLMDL.SetTextWithoutNotify(string.Empty);
		NADLOGOBHIB = false;
		NKILOPHLCAE(AKOPIEPIMGE.MDOEPDEILIN.BJHIGAPDGBP);
	}

	private void NGJGFGFDIOO(bool BMOHPPJLGFH)
	{
		JDIAKDKLMDL.DeactivateInputField();
		if (OCFCOHNPGOB.Count == 0)
		{
			IMGJCKONECM.HDJFEHEIBIF("当前列表是空的", arg2: false);
			return;
		}
		DCELPPJBMDK[] array = OCFCOHNPGOB.ToArray();
		DCELPPJBMDK[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			HKGJMHNBELA(array2[i], BMOHPPJLGFH);
		}
		IMGJCKONECM.HDJFEHEIBIF(string.Format("已{0}列表内 {1} 项", BMOHPPJLGFH ? "开启" : "关闭", array.Length), arg2: true);
		OOBMAFNFHCM(BLPBOJNOLBM: false);
	}

	private void FOLNLNJKBCA()
	{
		OLADIBPIOAB.Clear();
		OLADIBPIOAB.Add(new DCELPPJBMDK(1u, "功能日志"));
		OLADIBPIOAB.Add(new DCELPPJBMDK(5u, "取证探针"));
		OLADIBPIOAB.Add(new DCELPPJBMDK(2u, "已开启"));
		OLADIBPIOAB.Add(new DCELPPJBMDK(3u, "已关闭"));
		OLADIBPIOAB.Add(new DCELPPJBMDK(4u, "调试通道"));
		for (int i = 0; i < OLADIBPIOAB.Count; i++)
		{
			while (BCFINDMBLAL.Count <= i)
			{
				BCFINDMBLAL.Add(NDMPBNOAJED.CPHAJOBJLKL(IAICEBCCPHN.gameObject, BEPCIFMCCGM));
			}
			DCELPPJBMDK dMLAAAJAFLL = OLADIBPIOAB.get_Item(i);
			BCFINDMBLAL.get_Item(i).DNGOOEBKGBL(dMLAAAJAFLL, $"{dMLAAAJAFLL.MOLMKCBPIAH} ({EDNBCMMOHON(dMLAAAJAFLL.BJHIGAPDGBP)})", BBKBICLPJMH);
			JINLECPNJJO(BCFINDMBLAL.get_Item(i), dMLAAAJAFLL.BJHIGAPDGBP == NELDDBKHPML);
		}
	}

	private static uint GBOLNEJOOBG(DCELPPJBMDK AKOPIEPIMGE)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	protected override void OHFINPJHGHO()
	{
		FGJBANIBOHB();
		JCMPGFFGENB.ECJOFOGEHEK(NIGAPDCMHBN.KDGBANBICHD);
		JDIAKDKLMDL.SetTextWithoutNotify(string.Empty);
		NADLOGOBHIB = false;
		NKILOPHLCAE(CAIJNABLMOO);
	}

	protected override void CBNHIAGIGNK()
	{
		JPNOPOCODEK();
	}

	private int EDNBCMMOHON(uint DONIJOKCEHD)
	{
		int num = 0;
		foreach (DCELPPJBMDK item in ALJKPCGBFKH)
		{
			if (FBKDNCFHBOL(item, DONIJOKCEHD))
			{
				num++;
			}
		}
		return num;
	}

	private void CGIPOOFGPBK()
	{
		IAFIIOHONGP.EKJECPDGCDC(BMOHPPJLGFH: true, GACOLJOMANG: false);
		IMGJCKONECM.HDJFEHEIBIF("功能日志已全部开启（取证探针与调试通道未动）", arg2: true);
		OOBMAFNFHCM(BLPBOJNOLBM: false);
	}

	private void EFGLCFBFLAE()
	{
		NGJGFGFDIOO(BMOHPPJLGFH: false);
	}

	private static void JINLECPNJJO(NDMPBNOAJED AKOPIEPIMGE, bool ECACABAAFDJ)
	{
		AKOPIEPIMGE.NCOAPLKPHMA(ECACABAAFDJ ? JEGEAEAKPIH : OKICJNMCEFC, ECACABAAFDJ ? ANPBJNMKLBK : GIFFKHBNFLH);
	}
}
