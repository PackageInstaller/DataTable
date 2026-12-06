using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using CriWare.CriMana;
using GF2.Message;
using LogEngine;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;
using Utage;
using XLua.LuaUiBind;

public class PBFFJGGCJIH
{
	public delegate void HLIFPPDDBBE();

	[CompilerGenerated]
	private sealed class HDDAGDHKGGB
	{
		public UIFadeOutHelper mUIFadeOutHelper_Root;

		public IONHDDLBOPP scene;

		internal void MJFBNKHDHAE()
		{
			mUIFadeOutHelper_Root.NLDOADIGHNG(UIFadeOutHelper.FadeOut, () =>
			{
				EFOAPBFGDCG.SetActive(value: false);
				OLBPLFNAEHA.EKELMLFAEFL();
			});
		}

		public HDDAGDHKGGB()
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

		internal void OIBHCANLEOK()
		{
			scene.ECACHAFPGOH = true;
			mUIFadeOutHelper_Root.NLDOADIGHNG(UIFadeOutHelper.FadeOut, () =>
			{
				PBIKIAHCHJG();
				AdvEngineController.IMEHFOJFKKB.OMAAAOABIMI();
			});
		}
	}

	[CompilerGenerated]
	private sealed class CLKJGAAEBGK
	{
		public bool needOpen;

		public HLIFPPDDBBE callback;

		public CLKJGAAEBGK()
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

		internal void MHANGNNNNIC()
		{
			if (needOpen)
			{
				HIPGLNDJLNB(NFLFKMMHGFE: true);
			}
			callback?.Invoke();
			Singleton<MessageSystemEx>.Instance.SendMessage(301052u, null);
		}
	}

	[CompilerGenerated]
	private sealed class MNCPBPEDFDJ
	{
		public GameObject playerObj;

		public GameObject skipObj;

		public GameObject AVGSkipDialog;

		internal void HIGDANAGBEO(object o)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(playerObj);
		}

		public MNCPBPEDFDJ()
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

		internal void NBKAJKAOKBB(object o)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(AVGSkipDialog);
		}

		internal void EMPDHJCGAIB(object o)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(skipObj);
		}
	}

	public static CriWareVideoPlayer OLBPLFNAEHA;

	private static GameObject NKJACBNILCE;

	private static GameObject NLPPKCMLAIN;

	private static GameObject EFOAPBFGDCG;

	private const string LJEDDFFDHIH = "UICommonFramework/VideoCanvas.prefab";

	private static Button GALDKBDKGOI = null;

	public static GameObject GLOCJONIEBP;

	public static CanvasGroup OLJPDOMIKKF;

	private static HLIFPPDDBBE JLFNPHFFEBK = null;

	private static bool KLEPLCOIOJD = false;

	private static Camera KHCMLHGBPPF = null;

	private static RectTransform EBGCMIBKMII = null;

	private static RectTransform OIKBHOOAIBL = null;

	private static Image OOGJKAKDPMM = null;

	private static Text GHJFLCFOBMN = null;

	private static GameObject HHAAINNAHLN = null;

	private static LuaBindingNew NMCHICMLCCF = null;

	private static Animator AGJAJPKEGOB = null;

	private static Transform DNAOOABMAGM = null;

	private static Image ALDPONLFDLD = null;

	private static Image HBBGMDAFLOM = null;

	private static Image MGBPOBECOPG = null;

	private static Image MCFBDCLNLCI = null;

	private static Image DEBLIPOCHID = null;

	private static Image MKMCPOMOOJM = null;

	private static bool KDBKFDLHFCH = false;

	public static float NACLNFILJGC = 0f;

	private static HashSet<Player> NMLBLNLFMKB = new HashSet<Player>();

	public static bool GCKEKIHDCJN => KDBKFDLHFCH;

	public static CanvasGroup IDGKBOKBBJC()
	{
		if (GLOCJONIEBP != null && OLJPDOMIKKF == null)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(Resources.Load<GameObject>("UI/BlackMask"), GLOCJONIEBP.transform, worldPositionStays: false);
			gameObject.name = "GlobalBlackMask";
			gameObject.GetComponent<Image>().raycastTarget = false;
			OLJPDOMIKKF = gameObject.GetComponent<CanvasGroup>();
			OLJPDOMIKKF.transform.SetParent(GLOCJONIEBP.transform);
			OLJPDOMIKKF.transform.localPosition = new Vector3(0f, 0f, 101f);
			OLJPDOMIKKF.alpha = 0f;
		}
		return OLJPDOMIKKF;
	}

	public static void LKCBHKKIPLI(Player FOKCCMBPPMC)
	{
		NMLBLNLFMKB?.Add(FOKCCMBPPMC);
	}

	public static void OAADBIOLOGM(bool AIHNDAKLADB)
	{
		LoggerHelper.Info("[CriWare Audio] MuteAllPlayer:" + AIHNDAKLADB);
		HashSet<Player> nMLBLNLFMKB = NMLBLNLFMKB;
		if (nMLBLNLFMKB == null || nMLBLNLFMKB.Count <= 0)
		{
			return;
		}
		float num = DOIAAKIFOEE.OHMCGEGGBBE;
		foreach (Player item in NMLBLNLFMKB)
		{
			item?.SetVolume(AIHNDAKLADB ? 0f : num);
		}
	}

	private static void JEEBEPBNKPH()
	{
		IONHDDLBOPP iONHDDLBOPP = Singleton<FBMILMFLJFI>.Instance.FCEJBCNIDFE<IONHDDLBOPP>();
		if (iONHDDLBOPP != null && (iONHDDLBOPP.NMHGBIHEKMN || !iONHDDLBOPP.PEJGINFAFPM))
		{
			iONHDDLBOPP.KFCKJCKGPOE = true;
			PBIKIAHCHJG();
		}
		else
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(1376u, null);
		}
	}

	public static void CCALOIAOLKO()
	{
		string s_CurBGMSheet = CriWareAudioController.s_CurBGMSheet;
		string s_CurBGMCue = CriWareAudioController.s_CurBGMCue;
		CriWareAudioController.s_CurBGMSheet = string.Empty;
		CriWareAudioController.s_CurBGMCue = string.Empty;
		CriWareAudioController.NBHMHMBKFDF(s_CurBGMSheet, s_CurBGMCue);
	}

	public static void EJNKPKMMPMK(Player FOKCCMBPPMC)
	{
		NMLBLNLFMKB?.Remove(FOKCCMBPPMC);
	}

	public static void LHLLJJPBAPF()
	{
		OFCHJEBIIKP();
		GCOIBHGFMOC();
	}

	private static void OFCHJEBIIKP()
	{
		if (OLBPLFNAEHA != null)
		{
			OLBPLFNAEHA.OFCHJEBIIKP();
			if (OOGJKAKDPMM != null)
			{
				OOGJKAKDPMM.enabled = false;
			}
		}
	}

	public static void OHMDMPIJIDM()
	{
		KLDOLOKIMNM();
		if (OLBPLFNAEHA == null)
		{
			NKJACBNILCE = Singleton<JIHMNDGPNMF>.Instance.ENHLIJIJOEI();
			NKJACBNILCE.transform.SetParent(GLOCJONIEBP.transform);
			NLPPKCMLAIN = Singleton<JIHMNDGPNMF>.Instance.EDLCGCOJHEO("Gashapon/GashaponSkipPanelV2.prefab");
			NLPPKCMLAIN.transform.SetParent(GLOCJONIEBP.transform, worldPositionStays: false);
			LuaBindingNew component = NLPPKCMLAIN.GetComponent<LuaBindingNew>();
			NLPPKCMLAIN.GetComponent<RectTransform>().localPosition = new Vector3(0f, 0f, 100f);
			IONHDDLBOPP iONHDDLBOPP = Singleton<FBMILMFLJFI>.Instance.FCEJBCNIDFE<IONHDDLBOPP>();
			if (iONHDDLBOPP != null)
			{
				EFOAPBFGDCG = Singleton<JIHMNDGPNMF>.Instance.EDLCGCOJHEO("AVG/AVGSkipDialog.prefab");
				EFOAPBFGDCG.transform.SetParent(GLOCJONIEBP.transform, worldPositionStays: false);
				JAFFCABNAIL dataById = LKPKEOCIFAI.OBNIFJJNHBG.GetDataById(iONHDDLBOPP.PGOIBKFGLIA);
				NGJJPBGCDEJ(dataById, iONHDDLBOPP);
				AdvInputMainPageCtrl advInputMainPageCtrl = NLPPKCMLAIN.GetComponent<AdvInputMainPageCtrl>();
				if (advInputMainPageCtrl == null)
				{
					advInputMainPageCtrl = NLPPKCMLAIN.AddComponent<AdvInputMainPageCtrl>();
					advInputMainPageCtrl.Init();
				}
				advInputMainPageCtrl.enabled = true;
				if (component != null)
				{
					Button aAKDAINNPBB = component.GMBACJEEACH<Button>("mBtn_IconSkip");
					Button aAKDAINNPBB2 = component.GMBACJEEACH<Button>("mBtn_BgSkip");
					Button button = component.GMBACJEEACH<Button>("mBtn_NormalSkip");
					Button button2 = component.GMBACJEEACH<Button>("mBtn_AllSkip");
					component.GMBACJEEACH<RectTransform>("mTrans_NextTips");
					HNPDKPBBNJF.EJIOKCJNFOL(aAKDAINNPBB, JLDANEKNAAH: false);
					if (NCLIFGJMABN.HMPIAHGAOHN())
					{
						HNPDKPBBNJF.EJIOKCJNFOL(aAKDAINNPBB2, JLDANEKNAAH: false);
					}
					HNPDKPBBNJF.EJIOKCJNFOL(button, JLDANEKNAAH: true);
					HNPDKPBBNJF.EJIOKCJNFOL(button2, JLDANEKNAAH: true);
					if (dataById != null)
					{
						if (dataById.OAGMJOBOMEP != 4 || !iONHDDLBOPP.LHLEIFMFIDM)
						{
							if ((dataById.OAGMJOBOMEP != 2 && dataById.OAGMJOBOMEP != 6) || !iONHDDLBOPP.LHLEIFMFIDM)
							{
								button.onClick.AddListener(JEEBEPBNKPH);
							}
							if (dataById.OAGMJOBOMEP > 1)
							{
								button2.onClick.AddListener(IDMLEHIADCA);
							}
						}
						if (iONHDDLBOPP.LHLEIFMFIDM)
						{
							HNPDKPBBNJF.EJIOKCJNFOL(button, dataById.OAGMJOBOMEP != 2 && dataById.OAGMJOBOMEP != 4 && dataById.OAGMJOBOMEP != 6);
						}
						HNPDKPBBNJF.EJIOKCJNFOL(button2, dataById.OAGMJOBOMEP > 1 && dataById.OAGMJOBOMEP != 4);
					}
					if (!iONHDDLBOPP.LHLEIFMFIDM)
					{
						HNPDKPBBNJF.EJIOKCJNFOL(button, JLDANEKNAAH: true);
					}
				}
				EFOAPBFGDCG.SetActive(value: false);
			}
			else
			{
				NKJACBNILCE.GGIKAPJFCNL<GFGamepadGuideMask>();
				AdvInputMainPageCtrl component2 = NLPPKCMLAIN.GetComponent<AdvInputMainPageCtrl>();
				if (component2 != null)
				{
					component2.enabled = false;
				}
				if (component != null)
				{
					component.GMBACJEEACH<Button>("mBtn_IconSkip")?.onClick.AddListener(PBIKIAHCHJG);
				}
			}
			NLPPKCMLAIN?.SetActive(value: false);
			AGJAJPKEGOB = NKJACBNILCE.GetComponent<Animator>();
			NMCHICMLCCF = NKJACBNILCE.GetComponent<LuaBindingNew>();
			RectTransform rectTransform = NMCHICMLCCF.GMBACJEEACH<RectTransform>("mTrans_Self");
			rectTransform.offsetMax = new Vector2(1f, 1f);
			rectTransform.offsetMin = new Vector2(0f, 0f);
			rectTransform.localScale = Vector3.one;
			rectTransform.sizeDelta = new Vector2(5f, 5f);
			rectTransform.localPosition = new Vector3(0f, 0f, 100f);
			rectTransform.anchoredPosition = Vector2.zero;
			OOGJKAKDPMM = NMCHICMLCCF.GMBACJEEACH<Image>("mImg_Video");
			OOGJKAKDPMM.color = Color.black;
			OLBPLFNAEHA = OOGJKAKDPMM.transform.GetComponent<CriWareVideoPlayer>();
			GALDKBDKGOI = OOGJKAKDPMM.transform.GetComponent<Button>();
			GALDKBDKGOI.onClick.AddListener(KNMMCEIJPLC);
			GALDKBDKGOI.gameObject.GGIKAPJFCNL<AdvGamepadInputListener>().Callback = KNMMCEIJPLC;
			if (OLBPLFNAEHA == null)
			{
				LoggerHelper.Error("未找到CriWareVideoPlayer组件！");
			}
			else
			{
				NKJACBNILCE.SetActive(value: true);
			}
		}
		else
		{
			NKJACBNILCE.SetActive(value: true);
		}
		if (NKJACBNILCE != null)
		{
			VideoPanelAspectRatioCtrl componentInChildren = NKJACBNILCE.GetComponentInChildren<VideoPanelAspectRatioCtrl>();
			if (componentInChildren != null && GLOCJONIEBP != null)
			{
				componentInChildren.referenceRectTrans = GLOCJONIEBP.transform as RectTransform;
			}
		}
		EBGCMIBKMII = NMCHICMLCCF.GMBACJEEACH<RectTransform>("mTrans_Self");
		GHJFLCFOBMN = NMCHICMLCCF.GMBACJEEACH<Text>("mText_Sub");
		OIKBHOOAIBL = GHJFLCFOBMN.GetComponent<RectTransform>();
		HHAAINNAHLN = NMCHICMLCCF.GMBACJEEACH<RectTransform>("mTrans_Bg")?.gameObject;
		DNAOOABMAGM = NMCHICMLCCF.GMBACJEEACH<RectTransform>("mTrans_GrpLogo");
		ALDPONLFDLD = NMCHICMLCCF.GMBACJEEACH<Image>("mImg_LogoCN");
		HBBGMDAFLOM = NMCHICMLCCF.GMBACJEEACH<Image>("mImg_LogoTC");
		MGBPOBECOPG = NMCHICMLCCF.GMBACJEEACH<Image>("mImg_LogoJP");
		MCFBDCLNLCI = NMCHICMLCCF.GMBACJEEACH<Image>("mImg_LogoKR");
		DEBLIPOCHID = NMCHICMLCCF.GMBACJEEACH<Image>("mImg_LogoUS");
		if (DNAOOABMAGM != null)
		{
			MKMCPOMOOJM = DNAOOABMAGM.transform.Find("Img_Logo_VN")?.GetComponent<Image>();
		}
		EOAONNJMMBI();
	}

	public static void LLCFHNLCHIG(string OICLNGFHCKK, DMOMGLOICFB PAPJDGEPNMB, HLIFPPDDBBE JJKNCOLEFOO = null, bool KDENJOBHODO = false, float GMLNMKJCLGK = 1f, bool IJNGEGFKAHO = true, int OBJOKKGJBEE = 0, int NAKHEGFMEOI = -1, uint[] BCFDNPMHKHE = null)
	{
		CLKJGAAEBGK CS_0024_003C_003E8__locals5 = new CLKJGAAEBGK();
		CS_0024_003C_003E8__locals5.needOpen = IJNGEGFKAHO;
		CS_0024_003C_003E8__locals5.callback = JJKNCOLEFOO;
		string empty = string.Empty;
		if (string.IsNullOrEmpty(PAPJDGEPNMB switch
		{
			DMOMGLOICFB.eVideoPath => FFHMEDHDOCG.HJOCGHEADNO(OICLNGFHCKK), 
			DMOMGLOICFB.eBattlePath => FFHMEDHDOCG.HJOCGHEADNO("Battle/" + OICLNGFHCKK), 
			DMOMGLOICFB.eAVGPath => FFHMEDHDOCG.HJOCGHEADNO(OICLNGFHCKK), 
			DMOMGLOICFB.GMPath => OICLNGFHCKK, 
			_ => throw new ArgumentOutOfRangeException("type", PAPJDGEPNMB, null), 
		}))
		{
			LoggerHelper.Error($"未找到视频，name:{OICLNGFHCKK} type:{PAPJDGEPNMB}");
			CS_0024_003C_003E8__locals5.callback?.Invoke();
			return;
		}
		if (OLBPLFNAEHA != null && OLBPLFNAEHA.GCKEKIHDCJN())
		{
			LoggerHelper.Info("[上一个视频还未结束]");
			return;
		}
		JLFNPHFFEBK = () =>
		{
			if (CS_0024_003C_003E8__locals5.needOpen)
			{
				HIPGLNDJLNB(NFLFKMMHGFE: true);
			}
			CS_0024_003C_003E8__locals5.callback?.Invoke();
			Singleton<MessageSystemEx>.Instance.SendMessage(301052u, null);
		};
		KLEPLCOIOJD = KDENJOBHODO;
		if (OLBPLFNAEHA == null)
		{
			OHMDMPIJIDM();
		}
		if (OLBPLFNAEHA != null)
		{
			switch (PAPJDGEPNMB)
			{
			case DMOMGLOICFB.eVideoPath:
				OLBPLFNAEHA.PKBKGFGNFBL(OICLNGFHCKK);
				break;
			case DMOMGLOICFB.eBattlePath:
				OLBPLFNAEHA.KCEDBBAGGEJ(OICLNGFHCKK);
				break;
			case DMOMGLOICFB.eAVGPath:
				OLBPLFNAEHA.PKBKGFGNFBL(OICLNGFHCKK);
				break;
			case DMOMGLOICFB.GMPath:
				OLBPLFNAEHA.FBNIEJHCNNE(OICLNGFHCKK);
				break;
			default:
				throw new ArgumentOutOfRangeException("type", PAPJDGEPNMB, null);
			}
			OLBPLFNAEHA.EFOFNHDAKPN(NAKHEGFMEOI);
			OLBPLFNAEHA.NGBCGJBPMBD = GHJFLCFOBMN;
			OLBPLFNAEHA.FJJGJFPOBAL = DNAOOABMAGM;
			OLBPLFNAEHA.IDNBPODFBDN = ALDPONLFDLD;
			OLBPLFNAEHA.GCLDFMJHMOP = HBBGMDAFLOM;
			OLBPLFNAEHA.ENJPCDDKOLI = MGBPOBECOPG;
			OLBPLFNAEHA.OKKCGJEJFJK = MCFBDCLNLCI;
			OLBPLFNAEHA.FCPBJHBFBOC = DEBLIPOCHID;
			OLBPLFNAEHA.CJEEGDLMOMK = MKMCPOMOOJM;
			OLBPLFNAEHA.PADJHECFOCO(GCOIBHGFMOC, GMLNMKJCLGK, OBJOKKGJBEE, BCFDNPMHKHE);
			KDBKFDLHFCH = true;
			KHCMLHGBPPF.gameObject.SetActive(value: true);
			LoggerHelper.Info("[播放视频" + OICLNGFHCKK + "]");
		}
	}

	public static void BFPFADJFOFD()
	{
		if (OLBPLFNAEHA != null)
		{
			OLBPLFNAEHA.FANBMNGPLKC();
		}
	}

	public static void NBMHLDPLBCH()
	{
		if (OLBPLFNAEHA != null)
		{
			OLBPLFNAEHA.EKELMLFAEFL();
		}
	}

	private static void GCOIBHGFMOC()
	{
		HLIFPPDDBBE jLFNPHFFEBK = JLFNPHFFEBK;
		JLFNPHFFEBK = null;
		CEDJIDCGGNN();
		KDBKFDLHFCH = false;
		KLEPLCOIOJD = false;
		if (KHCMLHGBPPF != null)
		{
			KHCMLHGBPPF.gameObject.SetActive(value: false);
		}
		jLFNPHFFEBK?.Invoke();
	}

	public static void HIPGLNDJLNB(bool NFLFKMMHGFE)
	{
		Volume[] array = Singleton<MBHDLHCPHHN>.Instance.BGACNEOLCLB();
		if (array != null)
		{
			for (int i = 0; i < array.Length && array[i].enabled != NFLFKMMHGFE; i++)
			{
				array[i].enabled = NFLFKMMHGFE;
			}
		}
	}

	private static void IDMLEHIADCA()
	{
		IONHDDLBOPP iONHDDLBOPP = Singleton<FBMILMFLJFI>.Instance.FCEJBCNIDFE<IONHDDLBOPP>();
		if (iONHDDLBOPP != null)
		{
			JAFFCABNAIL dataById = LKPKEOCIFAI.OBNIFJJNHBG.GetDataById(iONHDDLBOPP.PGOIBKFGLIA, ignoreEmpty: true);
			if (dataById != null && dataById.OAGMJOBOMEP != 5 && dataById.OAGMJOBOMEP != 6 && !string.IsNullOrEmpty(JPKBLHJDOAI.MEKONCAOKFG(dataById.FOLBFGGBDAM)))
			{
				EFOAPBFGDCG?.SetActive(value: true);
				return;
			}
			iONHDDLBOPP.ECACHAFPGOH = true;
		}
		Singleton<KOOODOBOGBA>.Instance.GHGKDHJCBGK(NMBFAHLNFFF: true);
		Singleton<MessageSystemEx>.Instance.SendMessage(1375u, null);
		Singleton<MessageSystemEx>.Instance.SendMessage(1376u, null);
		PBIKIAHCHJG();
		AdvEngineController.IMEHFOJFKKB?.OMAAAOABIMI();
		OLBPLFNAEHA?.FANBMNGPLKC();
	}

	private static void BKPGOFCJJFI()
	{
		UniversalAdditionalCameraData universalAdditionalCameraData = Camera.main.GetUniversalAdditionalCameraData();
		if (KHCMLHGBPPF != null)
		{
			if (universalAdditionalCameraData.cameraStack.Contains(KHCMLHGBPPF))
			{
				universalAdditionalCameraData.cameraStack.Remove(KHCMLHGBPPF);
			}
			universalAdditionalCameraData.cameraStack.Add(KHCMLHGBPPF);
		}
	}

	public static void PCOGGOMMCLJ()
	{
		CriWareAudioController.AHLADIMICNF();
	}

	public static void EFOFNHDAKPN(string OICLNGFHCKK)
	{
		string text = FFHMEDHDOCG.HJOCGHEADNO(OICLNGFHCKK);
		if (string.IsNullOrEmpty(text))
		{
			LoggerHelper.Error("未找到视频" + text);
			return;
		}
		if (OLBPLFNAEHA != null && OLBPLFNAEHA.GCKEKIHDCJN())
		{
			LoggerHelper.Info("[上一个视频还未结束]");
			return;
		}
		if (OLBPLFNAEHA == null)
		{
			OHMDMPIJIDM();
		}
		if (OLBPLFNAEHA != null)
		{
			OLBPLFNAEHA.PKBKGFGNFBL(OICLNGFHCKK);
			OLBPLFNAEHA.EFOFNHDAKPN();
		}
	}

	public static void AKPGFBCHOBE()
	{
		AGJAJPKEGOB?.SetBool("FadeOut", value: true);
	}

	private static void CEDJIDCGGNN()
	{
		if (!(OLBPLFNAEHA != null))
		{
			return;
		}
		MNCPBPEDFDJ CS_0024_003C_003E8__locals12 = new MNCPBPEDFDJ();
		CS_0024_003C_003E8__locals12.playerObj = NKJACBNILCE;
		if (CS_0024_003C_003E8__locals12.playerObj != null)
		{
			CS_0024_003C_003E8__locals12.playerObj.SetActive(value: false);
			Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.2f, (object o) =>
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(CS_0024_003C_003E8__locals12.playerObj);
			});
		}
		CS_0024_003C_003E8__locals12.skipObj = NLPPKCMLAIN;
		if (CS_0024_003C_003E8__locals12.skipObj != null)
		{
			CS_0024_003C_003E8__locals12.skipObj.SetActive(value: false);
			Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.2f, (object o) =>
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(CS_0024_003C_003E8__locals12.skipObj);
			});
		}
		CS_0024_003C_003E8__locals12.AVGSkipDialog = EFOAPBFGDCG;
		if (CS_0024_003C_003E8__locals12.AVGSkipDialog != null)
		{
			CS_0024_003C_003E8__locals12.AVGSkipDialog.SetActive(value: false);
			Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.2f, (object o) =>
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(CS_0024_003C_003E8__locals12.AVGSkipDialog);
			});
		}
		OLBPLFNAEHA = null;
	}

	private static void KNMMCEIJPLC()
	{
		if (KLEPLCOIOJD)
		{
			NLPPKCMLAIN?.SetActive(value: true);
		}
	}

	private static void EOAONNJMMBI()
	{
		float num = 1.7777778f;
		if ((float)Screen.width / (float)Screen.height <= num)
		{
			float num2 = LHNGKALMHLN.LMMECNLGAOD(EBGCMIBKMII);
			LHNGKALMHLN.PNKHBCMAHLG(EBGCMIBKMII, num2 * num);
		}
		else
		{
			Canvas component = GLOCJONIEBP.GetComponent<Canvas>();
			float kLCPEBDGJAM = component.pixelRect.height / component.scaleFactor;
			LHNGKALMHLN.PNKHBCMAHLG(EBGCMIBKMII, component.pixelRect.width / component.scaleFactor);
			float num3 = LHNGKALMHLN.IJDGAKAGOLI(EBGCMIBKMII);
			LHNGKALMHLN.BACAOAGGCMG(EBGCMIBKMII, num3 / num);
			_ = num3 / num;
			LHNGKALMHLN.BACAOAGGCMG(HHAAINNAHLN.GetComponent<RectTransform>(), kLCPEBDGJAM);
		}
		HHAAINNAHLN.SetActive(value: true);
	}

	public PBFFJGGCJIH()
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

	public static void PBIKIAHCHJG()
	{
		if (KLEPLCOIOJD)
		{
			OFCHJEBIIKP();
			GCOIBHGFMOC();
		}
	}

	public static void KLDOLOKIMNM()
	{
		if (GLOCJONIEBP != null)
		{
			return;
		}
		GameObject gameObject = Singleton<JIHMNDGPNMF>.Instance.EDLCGCOJHEO("UICommonFramework/VideoCanvas.prefab", MOAEJIFDJCF: false);
		if (gameObject != null)
		{
			GLOCJONIEBP = UnityEngine.Object.Instantiate(gameObject);
			GLOCJONIEBP.SetActive(value: true);
			GLOCJONIEBP.name = "VideoCanvas";
			UnityEngine.Object.DontDestroyOnLoad(GLOCJONIEBP);
			Canvas component = GLOCJONIEBP.GetComponent<Canvas>();
			if (component != null)
			{
				component.sortingOrder = 100;
				component.enabled = true;
			}
			CanvasScaler component2 = GLOCJONIEBP.GetComponent<CanvasScaler>();
			if (component2 != null)
			{
				component2.matchWidthOrHeight = 0f;
			}
			KHCMLHGBPPF = GLOCJONIEBP.transform.Find("VideoCamera").GetComponent<Camera>();
			if (KHCMLHGBPPF != null)
			{
				KHCMLHGBPPF.gameObject.SetActive(value: false);
			}
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(gameObject);
		}
	}

	private static void NGJJPBGCDEJ(JAFFCABNAIL DMLAAAJAFLL, IONHDDLBOPP NKLOIHCAJOG)
	{
		HDDAGDHKGGB CS_0024_003C_003E8__locals5 = new HDDAGDHKGGB();
		CS_0024_003C_003E8__locals5.scene = NKLOIHCAJOG;
		LuaBindingNew component = EFOAPBFGDCG.GetComponent<LuaBindingNew>();
		EFOAPBFGDCG.GetComponent<RectTransform>().localPosition = new Vector3(0f, 0f, 200f);
		Button button = component.GMBACJEEACH<Button>("mBtn_Cancel");
		Button button2 = component.GMBACJEEACH<Button>("mBtn_Confirm");
		Text text = component.GMBACJEEACH<Text>("mText_Title");
		Text text2 = component.GMBACJEEACH<Text>("mText_Content");
		CS_0024_003C_003E8__locals5.mUIFadeOutHelper_Root = component.GMBACJEEACH<UIFadeOutHelper>("mUIFadeOutHelper_Root");
		AdvUguiMessageWindowTMP component2 = EFOAPBFGDCG.GetComponent<AdvUguiMessageWindowTMP>();
		if (component2 != null)
		{
			component2.enabled = false;
		}
		button.onClick.AddListener(() =>
		{
			CS_0024_003C_003E8__locals5.mUIFadeOutHelper_Root.NLDOADIGHNG(UIFadeOutHelper.FadeOut, () =>
			{
				EFOAPBFGDCG.SetActive(value: false);
				OLBPLFNAEHA.EKELMLFAEFL();
			});
		});
		button2.onClick.AddListener(() =>
		{
			CS_0024_003C_003E8__locals5.scene.ECACHAFPGOH = true;
			CS_0024_003C_003E8__locals5.mUIFadeOutHelper_Root.NLDOADIGHNG(UIFadeOutHelper.FadeOut, () =>
			{
				PBIKIAHCHJG();
				AdvEngineController.IMEHFOJFKKB.OMAAAOABIMI();
			});
		});
		text.text = DMLAAAJAFLL?.LOFOELMBDBM.EFBNCCHMFCE;
		text2.text = DMLAAAJAFLL?.FOLBFGGBDAM.EFBNCCHMFCE;
	}
}
