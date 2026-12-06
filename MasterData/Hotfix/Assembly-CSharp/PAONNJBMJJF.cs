using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using GF2.UI;
using Google.Protobuf.Collections;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PAONNJBMJJF : JBLDELIMJME.GDKALPLFHLC
{
	private bool ODDFIFIFLPG;

	private JBLDELIMJME NENGOOHEDMN;

	private Dictionary<uint, List<BADCBGPKNCM>> ENAOMJABPIE = new Dictionary<uint, List<BADCBGPKNCM>>();

	private List<LLFBLMOBOCI> PNNMFMFBEMM = new List<LLFBLMOBOCI>();

	private IHIAJLDOBCM LJMJEEMMJKH;

	private List<uint> OJAILNKNNHM = new List<uint>();

	private AJKNCHEJGEA GBCHIFLOACF;

	private AJKNCHEJGEA LFJCBEKKDGD;

	private bool PBEAPMEMIBG;

	private bool DPAMLJDKCPD;

	private List<uint> JIIEGKHIANK = new List<uint>();

	public const int EDADNFIEAEI = 8000;

	private float HMLCNEAJDIL;

	private List<LMOJJGHCNMI> PKFFIKACAAH = new List<LMOJJGHCNMI>();

	private bool BIEDCEFJHGO = true;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text FAEABICIDCL;

	private RectTransform HEPOHJFLPAH;

	private RectTransform GNMDEMAPHGN;

	private Text EGJOMDNCFKA;

	private RectTransform HDNOCBKKKCH;

	private Button JGPJDMJFAPL;

	private RectTransform EHIFCOCPHIJ;

	private RectTransform JBJMAMHKIPB;

	private RectTransform FPGHAPFNIGC;

	private RectTransform PMNOEGCBHEC;

	private RectTransform NNMLFLOCBMN;

	private GFButton EACIIODMHKF;

	private HorizontalLayoutGroup ACPKELHDPCI;

	private CanvasGroup KPBFJPDCEGC;

	private SmoothMask FCJANFOJBDA;

	private RectTransform MKHIDAGGAKH;

	private Button KGBCMHPKFJI;

	private RectTransform IANNLOGBIBK;

	private Button JDCICFJHAKD;

	private ScrollListChild ALPDIHBMKBK;

	private AutoScrollFade DGCBHFJCAIB;

	private Dictionary<uint, List<BADCBGPKNCM>> EMMJHGPFEKE()
	{
		Dictionary<uint, List<BADCBGPKNCM>> dictionary = new Dictionary<uint, List<BADCBGPKNCM>>();
		foreach (BADCBGPKNCM item in Singleton<MGPGAIFINMN>.Instance.GGNKEKKJFPH())
		{
			if (item != null && item.LIBJHDKCLGM != null)
			{
				if (!dictionary.ContainsKey(item.LIBJHDKCLGM.BNGIJKJJHPO))
				{
					dictionary.Add(item.LIBJHDKCLGM.BNGIJKJJHPO, new List<BADCBGPKNCM> { item });
				}
				else
				{
					dictionary.get_Item(item.LIBJHDKCLGM.BNGIJKJJHPO).Add(item);
				}
			}
		}
		return dictionary;
	}

	private void KNDIBHFENNM()
	{
		IALFACCODCH();
		DMIPNJKDHOM();
		NDNIOEJBPLE();
	}

	private void DNBAFNLIGFB(int FBALCCPOKGO)
	{
		if (FBALCCPOKGO != -1000001)
		{
			return;
		}
		new PBAGCMJFFDJ(() =>
		{
			//IL_0002: Invalid comparison between Unknown and I
			//IL_000a: Invalid comparison between Unknown and F4
			if ((nint)/*Error near IL_0004: Stack underflow*/ > (nint)4)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0009: Stack underflow*/ == /*Error near IL_0009: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((float)/*Error near IL_000c: Stack underflow*/ <= ((float[])/*Error near IL_000a: Stack underflow*/)[/*Error near IL_000a: Stack underflow*/])
			{
				/*Error: Invalid branch target*/;
			}
			_ = null;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		});
		PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(() =>
		{
			if (Singleton<AccountNetCmdHandler>.Instance.EIHKBNCHOHM)
			{
				BKOCEAKNIHO.BBFMIHHBNBB lCHDHKPOFMB = new BKOCEAKNIHO.BBFMIHHBNBB
				{
					NCKJEFLCKJB = BKOCEAKNIHO.HJNNBCGFBMN.Settlement
				};
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIComCommanderLvUpPanelV2, lCHDHKPOFMB);
			}
		});
		Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
		OOBMAFNFHCM();
	}

	public void GCOIBHGFMOC()
	{
		if (GBCHIFLOACF != null)
		{
			GBCHIFLOACF.OFCHJEBIIKP();
			GBCHIFLOACF = null;
		}
		if (LFJCBEKKDGD != null)
		{
			LFJCBEKKDGD.OFCHJEBIIKP();
			LFJCBEKKDGD = null;
		}
		Singleton<MessageSystemEx>.Instance.RemoveListener(5000u, MFCDGMNBIBK);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1146u, FJGHCNEFELA);
		Singleton<MessageSystemEx>.Instance.RemoveListener(6012u, LFGIJAEJCLA);
		OJAILNKNNHM?.Clear();
		ENAOMJABPIE?.Clear();
		DPAMLJDKCPD = false;
		foreach (LMOJJGHCNMI item in PKFFIKACAAH)
		{
			item?.MHEEICBDOEE();
		}
		PKFFIKACAAH.Clear();
	}

	private void DMIPNJKDHOM()
	{
		if (PNNMFMFBEMM == null || PNNMFMFBEMM.Count == 0)
		{
			return;
		}
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < PNNMFMFBEMM.Count; i++)
		{
			LLFBLMOBOCI lLFBLMOBOCI = PNNMFMFBEMM.get_Item(i);
			if (lLFBLMOBOCI != null)
			{
				lLFBLMOBOCI.PKBKGFGNFBL(BMNKGGGECIE(), i);
				num2++;
				if (lLFBLMOBOCI.JLDANEKNAAH)
				{
					num++;
				}
			}
		}
		switch (num2)
		{
		case 0:
			break;
		case 1:
			FCJANFOJBDA.FillAmount = (float)num / (float)num2;
			break;
		default:
			FCJANFOJBDA.FillAmount = (float)(num - 1) / (float)(num2 - 1);
			break;
		}
	}

	private int IJCHOGECDAL()
	{
		return Singleton<MGPGAIFINMN>.Instance.CDAPILCINGO().Count;
	}

	public void FJCKNDEFDKB()
	{
		RectTransform component = ALPDIHBMKBK.GetComponent<RectTransform>();
		if (component != null)
		{
			FLDPHCBCHLC.HEJEFEKHGNE(component, 0f, 0f);
		}
		AGHHMENBCAK(IDJOLHPECMD: true);
		OOBMAFNFHCM();
		LJMJEEMMJKH?.LANGPACDPED();
	}

	private int AGLFPEOFPAP(out uint JHIGIKHAGEN)
	{
		JHIGIKHAGEN = 0u;
		if (ENAOMJABPIE == null)
		{
			return 0;
		}
		int num = 0;
		JHIGIKHAGEN = 0u;
		foreach (KeyValuePair<uint, List<BADCBGPKNCM>> item in ENAOMJABPIE)
		{
			List<BADCBGPKNCM> value = item.Value;
			if (value == null)
			{
				continue;
			}
			for (int i = 0; i < value.Count; i++)
			{
				if (value.get_Item(i) != null)
				{
					JHIGIKHAGEN++;
					if (value.get_Item(i).CEBFNMDHFAA)
					{
						num++;
					}
				}
			}
		}
		return num;
	}

	private void OOMEBPEKFPF(GameObject PJIBLJBPEAO)
	{
		List<CANGFAFCLFG> list = LKPKEOCIFAI.LJFCKJMFBGI.GetList();
		if (list != null && list.Count != 0)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIQuestRewardlDialog, BMNKGGGECIE());
		}
	}

	private List<LLFBLMOBOCI> ELHJNINADCI()
	{
		List<LLFBLMOBOCI> list = new List<LLFBLMOBOCI>();
		int hDMKLIHONJN = BMNKGGGECIE();
		int num = IJCHOGECDAL();
		switch (num)
		{
		case 5:
			ACPKELHDPCI.spacing = 0f;
			break;
		case 4:
			ACPKELHDPCI.spacing = 54f;
			break;
		default:
			LoggerHelper.Error($"[initAllRewardPoint] totalPointCount {num} invalid!");
			break;
		}
		List<RectTransform> list2 = new List<RectTransform> { EHIFCOCPHIJ, JBJMAMHKIPB, FPGHAPFNIGC, PMNOEGCBHEC, NNMLFLOCBMN };
		for (int i = 0; i < num && i < list2.Count; i++)
		{
			LLFBLMOBOCI lLFBLMOBOCI = new LLFBLMOBOCI(list2.get_Item(i));
			lLFBLMOBOCI.PKBKGFGNFBL(hDMKLIHONJN, i);
			lLFBLMOBOCI.FCHGPGONDMM(KGLHBNLBMMA: true);
			list.Add(lLFBLMOBOCI);
		}
		return list;
	}

	private void IALFACCODCH()
	{
		int num = BMNKGGGECIE();
		int num2 = (int)LKPKEOCIFAI.LJFCKJMFBGI.GetDataById(LKPKEOCIFAI.LJFCKJMFBGI.Count).DNKINNAGKKE;
		FAEABICIDCL.text = HOMJKCMHFCE.OEFJKLGKDEC(112013, num, num2);
		int num3 = AGLFPEOFPAP(out var JHIGIKHAGEN);
		EGJOMDNCFKA.text = HOMJKCMHFCE.OEFJKLGKDEC(112016, num3, JHIGIKHAGEN);
	}

	public void LCLBPPALKCI()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xFA*/;
	}

	private bool AGJBKFFHAMK()
	{
		MapField<uint, bool> mapField = Singleton<MGPGAIFINMN>.Instance.KCNNMBEJEDO();
		if (mapField == null || mapField.Count != 4)
		{
			return false;
		}
		foreach (KeyValuePair<uint, bool> item in mapField)
		{
			if (!item.Value)
			{
				return false;
			}
		}
		return true;
	}

	public void LKOLLIOIEBI()
	{
		if (Time.time - HMLCNEAJDIL > 1f)
		{
			HMLCNEAJDIL = Time.time;
			LJMJEEMMJKH?.LANGPACDPED();
		}
	}

	public uint LFKPMFPILNF()
	{
		return 1u;
	}

	[CompilerGenerated]
	private void HIFLLNDEOIN(int FBALCCPOKGO)
	{
		if (FBALCCPOKGO == -1000001)
		{
			ENFMHMAMMGL();
		}
	}

	private void FIDKPBOGKEO()
	{
		JIIEGKHIANK = new List<uint>();
		HNPDKPBBNJF.BOCNBCKMHOI(MKHIDAGGAKH, ECACABAAFDJ: false);
		ENAOMJABPIE = EMMJHGPFEKE();
		if (ENAOMJABPIE == null || ENAOMJABPIE.Count == 0)
		{
			return;
		}
		foreach (KeyValuePair<uint, List<BADCBGPKNCM>> item in ENAOMJABPIE)
		{
			List<BADCBGPKNCM> value = item.Value;
			if (value == null)
			{
				continue;
			}
			for (int i = 0; i < value.Count; i++)
			{
				BADCBGPKNCM bADCBGPKNCM = value.get_Item(i);
				if (bADCBGPKNCM != null && !bADCBGPKNCM.CEBFNMDHFAA && bADCBGPKNCM.PNPKGJGDIMB)
				{
					JIIEGKHIANK.Add(bADCBGPKNCM.BJHIGAPDGBP);
				}
			}
		}
		HNPDKPBBNJF.BOCNBCKMHOI(MKHIDAGGAKH, JIIEGKHIANK.Count > 0);
		List<NNAPDDLLBNP> list = LKPKEOCIFAI.EFAPJAPGKKA.GetList();
		for (int j = PKFFIKACAAH.Count; j < list.Count; j++)
		{
			PKFFIKACAAH.Add(new LMOJJGHCNMI(ALPDIHBMKBK.GHHMGPGKEBD()));
		}
		int k = 0;
		foreach (NNAPDDLLBNP item2 in list)
		{
			uint num = item2.BNGIJKJJHPO;
			if (ENAOMJABPIE.ContainsKey(num))
			{
				List<BADCBGPKNCM> list2 = ENAOMJABPIE.get_Item(num);
				if (list2 != null && list2.Count != 0)
				{
					LMOJJGHCNMI lMOJJGHCNMI = PKFFIKACAAH.get_Item(k++);
					lMOJJGHCNMI.AGHHMENBCAK(IDJOLHPECMD: true);
					lMOJJGHCNMI.PKBKGFGNFBL(num, list2, ENFMHMAMMGL, BIEDCEFJHGO);
				}
			}
		}
		for (BIEDCEFJHGO = false; k < PKFFIKACAAH.Count; k++)
		{
			PKFFIKACAAH.get_Item(k)?.AGHHMENBCAK(IDJOLHPECMD: false);
		}
	}

	private int BMNKGGGECIE()
	{
		return Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(8000u, 0L);
	}

	private void LEJHHDNCMEE(GameObject PJIBLJBPEAO)
	{
		uint num = 0u;
		List<uint> list = new List<uint>();
		int num2 = BMNKGGGECIE();
		List<CANGFAFCLFG> list2 = Singleton<MGPGAIFINMN>.Instance.CDAPILCINGO();
		for (int i = 0; i < list2.Count; i++)
		{
			CANGFAFCLFG cANGFAFCLFG = list2.get_Item(i);
			if (cANGFAFCLFG == null || num2 < cANGFAFCLFG.DNKINNAGKKE || Singleton<MGPGAIFINMN>.Instance.KFGPGBIBILG(cANGFAFCLFG.BJHIGAPDGBP))
			{
				continue;
			}
			CANGFAFCLFG dataById = LKPKEOCIFAI.LJFCKJMFBGI.GetDataById(cANGFAFCLFG.BJHIGAPDGBP);
			if (dataById == null)
			{
				continue;
			}
			foreach (KeyValuePair<uint, uint> item in dataById.BAAFFGEDLBK)
			{
				if (item.Key == 200)
				{
					num += item.Value;
				}
				if (Singleton<KPCJJPMADCP>.Instance.NIDEONHKDAO((int)item.Key, (int)item.Value))
				{
					return;
				}
			}
			list.Add(cANGFAFCLFG.BJHIGAPDGBP);
		}
		if (list.Count > 0)
		{
			uint level = Singleton<AccountNetCmdHandler>.Instance.GetLevel();
			uint kNPHHFFGIBK = Singleton<AccountNetCmdHandler>.Instance.KNPHHFFGIBK;
			uint num3 = 0u;
			if (level < LKPKEOCIFAI.HJEOEEHIBHG.BAOEPAKCDLP)
			{
				num3 = LKPKEOCIFAI.PCCIAPPBHLG.GetDataById(level + 1).LDGIGHCJCIM;
				PBEAPMEMIBG = kNPHHFFGIBK + num >= num3;
			}
			else
			{
				PBEAPMEMIBG = false;
			}
			DPAMLJDKCPD = true;
			Singleton<MGPGAIFINMN>.Instance.KAKCJILEFJA(list.ToArray(), (int FBALCCPOKGO) =>
			{
				DPAMLJDKCPD = false;
				DNBAFNLIGFB(FBALCCPOKGO);
				DGCBHFJCAIB.JIIOAIEHLDE();
			});
		}
	}

	private int OGNNMOPCAIN()
	{
		int num = 0;
		MapField<uint, bool> mapField = Singleton<MGPGAIFINMN>.Instance.KCNNMBEJEDO();
		if (mapField == null)
		{
			return num;
		}
		foreach (KeyValuePair<uint, bool> item in mapField)
		{
			if (item.Value)
			{
				num++;
			}
		}
		return num;
	}

	[CompilerGenerated]
	private void BBAHEKKLJDI(int FBALCCPOKGO)
	{
		DPAMLJDKCPD = false;
		DNBAFNLIGFB(FBALCCPOKGO);
		DGCBHFJCAIB.JIIOAIEHLDE();
	}

	public PAONNJBMJJF(Transform IIHMKDNGOAA, JBLDELIMJME NMMILDIJDLE)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(JGPJDMJFAPL).onClick = LEJHHDNCMEE;
		Transform transform = JGPJDMJFAPL.transform.Find("Root/GrpText/BtnKey_PS");
		if (transform != null)
		{
			EBPOFLJGDIC.PCADGMCDCHB(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Triangle, JGPJDMJFAPL, transform.GetComponent<RectTransform>());
		}
		if (JDCICFJHAKD != null)
		{
			Transform transform2 = JDCICFJHAKD.transform.Find("Root/GrpText/BtnKey_PS");
			if (transform2 != null)
			{
				EBPOFLJGDIC.PCADGMCDCHB(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_DPad_Left, JDCICFJHAKD, transform2.GetComponent<RectTransform>());
			}
		}
		MHCKECCEIAH.DCCGIKDBLPO(KGBCMHPKFJI).onClick = MDCJFFNAFCA;
		MHCKECCEIAH.DCCGIKDBLPO(EACIIODMHKF).onClick = OOMEBPEKFPF;
		Singleton<MessageSystemEx>.Instance.AddListener(5000u, MFCDGMNBIBK);
		Singleton<MessageSystemEx>.Instance.AddListener(1146u, FJGHCNEFELA);
		Singleton<MessageSystemEx>.Instance.AddListener(6012u, LFGIJAEJCLA);
		NENGOOHEDMN = NMMILDIJDLE;
		ENAOMJABPIE = EMMJHGPFEKE();
		PNNMFMFBEMM = ELHJNINADCI();
		LJMJEEMMJKH = new IHIAJLDOBCM(IANNLOGBIBK);
	}

	private void MDCJFFNAFCA(GameObject PJIBLJBPEAO)
	{
		if (JIIEGKHIANK == null || JIIEGKHIANK.Count == 0)
		{
			return;
		}
		Singleton<MGPGAIFINMN>.Instance.KHDBCLJDKGA(JIIEGKHIANK.ToArray(), (int FBALCCPOKGO) =>
		{
			if (FBALCCPOKGO == -1000001)
			{
				ENFMHMAMMGL();
			}
		});
	}

	[CompilerGenerated]
	private void GHAIEGHJDFF(object PJIBLJBPEAO)
	{
		EACIIODMHKF.interactable = true;
	}

	public void BNMIMODLHDJ()
	{
		AGHHMENBCAK(IDJOLHPECMD: false);
	}

	private void NDNIOEJBPLE()
	{
		HNPDKPBBNJF.BOCNBCKMHOI(HEPOHJFLPAH, ECACABAAFDJ: false);
		HNPDKPBBNJF.BOCNBCKMHOI(GNMDEMAPHGN, ECACABAAFDJ: false);
		HNPDKPBBNJF.BOCNBCKMHOI(JGPJDMJFAPL, ECACABAAFDJ: false);
		HNPDKPBBNJF.BOCNBCKMHOI(HDNOCBKKKCH, ECACABAAFDJ: false);
		bool flag = AGJBKFFHAMK();
		bool flag2 = NBNMBNKGGPI();
		if (flag)
		{
			HNPDKPBBNJF.BOCNBCKMHOI(GNMDEMAPHGN, ECACABAAFDJ: true);
		}
		else if (flag2)
		{
			HNPDKPBBNJF.BOCNBCKMHOI(JGPJDMJFAPL, ECACABAAFDJ: true);
			HNPDKPBBNJF.BOCNBCKMHOI(HDNOCBKKKCH, ECACABAAFDJ: true);
		}
		else
		{
			HNPDKPBBNJF.BOCNBCKMHOI(HEPOHJFLPAH, ECACABAAFDJ: true);
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void OOBMAFNFHCM()
	{
		NENGOOHEDMN?.OOBMAFNFHCM();
		FIDKPBOGKEO();
		KNDIBHFENNM();
	}

	public void PCDNAMDGCKH()
	{
		EACIIODMHKF.interactable = false;
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.4f, (object PJIBLJBPEAO) =>
		{
			EACIIODMHKF.interactable = true;
		});
		if (!PBEAPMEMIBG)
		{
			ODDFIFIFLPG = true;
		}
		else
		{
			PBEAPMEMIBG = false;
		}
	}

	private void FJGHCNEFELA(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (IHIJNGMLPPK != null && IHIJNGMLPPK.NGKDJOAJPGD != null && ODDFIFIFLPG)
		{
			switch ((int)IHIJNGMLPPK.NGKDJOAJPGD)
			{
			case 679:
				KNDIBHFENNM();
				break;
			default:
				OOBMAFNFHCM();
				break;
			case 562:
			case 648:
				break;
			}
			ODDFIFIFLPG = false;
		}
	}

	private void MFCDGMNBIBK(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (IHIJNGMLPPK != null && IHIJNGMLPPK.PGLIFEADPLM != null && (uint)IHIJNGMLPPK.PGLIFEADPLM == 8000)
		{
			KNDIBHFENNM();
		}
	}

	private bool NBNMBNKGGPI()
	{
		List<uint> list = new List<uint>();
		int num = BMNKGGGECIE();
		List<CANGFAFCLFG> list2 = Singleton<MGPGAIFINMN>.Instance.CDAPILCINGO();
		if (list2 == null)
		{
			return false;
		}
		for (int i = 0; i < list2.Count; i++)
		{
			CANGFAFCLFG cANGFAFCLFG = list2.get_Item(i);
			if (num >= cANGFAFCLFG.DNKINNAGKKE && !Singleton<MGPGAIFINMN>.Instance.KFGPGBIBILG(cANGFAFCLFG.BJHIGAPDGBP))
			{
				list.Add(cANGFAFCLFG.BJHIGAPDGBP);
			}
		}
		return list.Count > 0;
	}

	private void LFGIJAEJCLA(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xFA*/;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		FAEABICIDCL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_QuestProgress");
		HEPOHJFLPAH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_NotReceive");
		GNMDEMAPHGN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Received");
		EGJOMDNCFKA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TodayProgress");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		JGPJDMJFAPL = EBPOFLJGDIC.GMBACJEEACH<Button>("mContainer_ReceiveAll");
		EHIFCOCPHIJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Point1");
		JBJMAMHKIPB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Point2");
		FPGHAPFNIGC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Point3");
		PMNOEGCBHEC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Point4");
		NNMLFLOCBMN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Point5");
		EACIIODMHKF = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_LeftRewardIcon");
		ACPKELHDPCI = EBPOFLJGDIC.GMBACJEEACH<HorizontalLayoutGroup>("mLayout_Points");
		KPBFJPDCEGC = EBPOFLJGDIC.GMBACJEEACH<CanvasGroup>("mCanvasGroup");
		FCJANFOJBDA = EBPOFLJGDIC.GMBACJEEACH<SmoothMask>("mImage_PointProgress");
		MKHIDAGGAKH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpAction");
		KGBCMHPKFJI = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_ReceiveAll");
		IANNLOGBIBK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mGrpControlRoom");
		JDCICFJHAKD = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GotoCtrlRoom");
		ALPDIHBMKBK = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_QuestContent");
		DGCBHFJCAIB = EBPOFLJGDIC.GMBACJEEACH<AutoScrollFade>("mAutoScrollFade_Content");
	}

	public bool HCDKEKMLENA()
	{
		if (DPAMLJDKCPD)
		{
			return false;
		}
		if (Singleton<AccountNetCmdHandler>.Instance.MAACONMLGJM != 0)
		{
			return false;
		}
		KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = Singleton<KOOODOBOGBA>.Instance.MGCENNJICGN(KOOODOBOGBA.OFPKOLFGBEM.BattleUI) ?? Singleton<KOOODOBOGBA>.Instance.MGCENNJICGN();
		if (mCCHHLJGDBF != null && mCCHHLJGDBF.LLODOHKONNJ.NHKPCEKHMKG != NENGOOHEDMN.LLODOHKONNJ.NHKPCEKHMKG)
		{
			return false;
		}
		return true;
	}

	public void ENFMHMAMMGL()
	{
		PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(112018));
		OOBMAFNFHCM();
		Singleton<EEDEOLNDCFF>.Instance.KJHPHEEFAOK();
		DGCBHFJCAIB.JIIOAIEHLDE();
	}
}
