using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CommonFrameWork;
using LogEngine;
using StaticTable;
using UnityEngine;
using UnityEngine.UI;

public class MessageBox
{
	public enum MNHIMMPCGOE
	{
		eNone = 0,
		eWarnImage = 1,
		eMidBtn = 2,
		eGotoBtn = 4
	}

	private class FICLPBAALDE
	{
		public string FGEANDDHBBM;

		public string FCMKJABEDAA;

		public object BLBAOLKJKLI;

		public MessageBoxAction GJLMBIAACPN;

		public MessageBoxAction BJCDOJOJFDD;

		public FICLPBAALDE(string MPNIJEAILEM, string IGCMLFPNIFG, string FLEHHFLDHHN, string IJDAIOCJHPM, MNHIMMPCGOE BEIECECNJPI, object LOCOPFKAMLB, MessageBoxAction PFEHEFGFNIJ, MessageBoxAction FKIBOEJDIPM)
		{
			CEPPPPGCPDB(MPNIJEAILEM, IGCMLFPNIFG, FLEHHFLDHHN, IJDAIOCJHPM, BEIECECNJPI, LOCOPFKAMLB, PFEHEFGFNIJ, FKIBOEJDIPM);
		}

		private void CEPPPPGCPDB(string MPNIJEAILEM, string IGCMLFPNIFG, string FLEHHFLDHHN, string IJDAIOCJHPM, MNHIMMPCGOE BEIECECNJPI, object LOCOPFKAMLB, MessageBoxAction PFEHEFGFNIJ, MessageBoxAction FKIBOEJDIPM)
		{
			FGEANDDHBBM = MPNIJEAILEM;
			FCMKJABEDAA = IGCMLFPNIFG;
			BLBAOLKJKLI = LOCOPFKAMLB;
			GJLMBIAACPN = PFEHEFGFNIJ;
			BJCDOJOJFDD = FKIBOEJDIPM;
		}
	}

	[CompilerGenerated]
	private sealed class OJDJNOMFFKO
	{
		public MessageBoxAction confirm;

		public object param;

		public MessageBoxAction cancel;

		internal void ANCCNAKBLCN()
		{
			confirm?.Invoke(param);
			MGNDAKJCJCL.SetActive(value: false);
		}

		public OJDJNOMFFKO()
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

		internal void JCHDNLJGIMA()
		{
			if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xC0*/;
		}

		internal void BACHGIJPFIB()
		{
			if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xC0*/;
		}
	}

	[CompilerGenerated]
	private sealed class GOBFJFGNEJA
	{
		public Animator animator;

		public MessageBoxAction cancel;

		public object param;

		public MessageBoxAction confirm;

		internal unsafe void PJPNKEICPOB(GameObject go)
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				_ = *(int*)(nint)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Unknown opcode: 0xF6*/;
			}
			/*Error near IL_0013: Unknown opcode: 0xC4*/;
		}

		internal unsafe void NOIKGGEGIGK(GameObject go)
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				_ = *(int*)(nint)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Unknown opcode: 0xF6*/;
			}
			/*Error near IL_0013: Unknown opcode: 0xC4*/;
		}

		public GOBFJFGNEJA()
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

		internal void OPGLONCLGHH()
		{
			AHINAJKGMLO.GetComponent<GraphicRaycaster>().enabled = false;
			animator.SetTrigger("ComDialog_FadeOut");
			LJEFNMPCFPK = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.33f, (object data) =>
			{
				AHINAJKGMLO.SetActive(value: false);
				LJEFNMPCFPK = null;
			});
		}

		internal void AIFAMOOHKJE(GameObject go)
		{
			OPGLONCLGHH();
			confirm?.Invoke(param);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct JPAKGKNPKNM
	{
		public Animator animator;
	}

	[CompilerGenerated]
	private sealed class AKIEHMPBICD
	{
		public Action onClosed;

		internal void KDHCNKNHMPE(object obj)
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xCC*/;
		}

		public AKIEHMPBICD()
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

		internal void OMLLOFKPIPC(object obj)
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xCC*/;
		}
	}

	[CompilerGenerated]
	private sealed class EKLCFOCGILF
	{
		public string saveKey;

		public string saveValue;

		internal void AHIBKKDANLI()
		{
			PlayerPrefs.SetString(saveKey, saveValue);
		}

		public EKLCFOCGILF()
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
	}

	[CompilerGenerated]
	private sealed class AKGCGIGMFPN
	{
		public GraphicRaycaster raycaster;

		public AKGCGIGMFPN()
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

		internal void GOMNDEGAEFM(object o)
		{
			if (raycaster != null)
			{
				raycaster.enabled = true;
			}
			if (EJGEPDMIPPI())
			{
				IGBMCGNJLLI.gameObject.SetActive(value: false);
				IGBMCGNJLLI.gameObject.SetActive(value: true);
				FJCKNDEFDKB(KIHAPBCGDIF());
				return;
			}
			if (IGBMCGNJLLI != null)
			{
				IGBMCGNJLLI.transform.SetParent(null);
				IGBMCGNJLLI.gameObject.SetActive(value: false);
			}
			JOABGHELGEJ = null;
			OOJOMHPJFKF = null;
			AJPEPFHABLL = null;
		}
	}

	public const int AKMMNBOPPLL = 0;

	private static Queue<FICLPBAALDE> EJNMIILJKDG = new Queue<FICLPBAALDE>();

	private static GameObject IGBMCGNJLLI;

	private static NAIFFOOKIGF JHCEICKGPPH;

	private static MessageBoxAction JOABGHELGEJ;

	private static MessageBoxAction OOJOMHPJFKF;

	private static object AJPEPFHABLL;

	private static GameObject MGNDAKJCJCL;

	private static MIMEFFHOMFO LEPKECBAOOJ;

	private static GameObject AHINAJKGMLO;

	private static AJKNCHEJGEA LJEFNMPCFPK;

	public static void IDEHOODMEJI(string JJHIEGJDPCP, string FCMKJABEDAA, Action EKKHGACDHMG, Action EPBNMMAHFHB = null, bool GAMGJNIMBJF = false)
	{
		EKLCFOCGILF CS_0024_003C_003E8__locals6 = new EKLCFOCGILF();
		CS_0024_003C_003E8__locals6.saveValue = LIAPBCFDLCM();
		CS_0024_003C_003E8__locals6.saveKey = PIJJJKMCLNF(JJHIEGJDPCP);
		if (GDEKMDCEAML(CS_0024_003C_003E8__locals6.saveKey, CS_0024_003C_003E8__locals6.saveValue))
		{
			EKKHGACDHMG?.Invoke();
			return;
		}
		JBJDAHEKFPF.GEAMGMBIHOP lCHDHKPOFMB = new JBJDAHEKFPF.GEAMGMBIHOP(FCMKJABEDAA, null, EKKHGACDHMG, EPBNMMAHFHB, EIEFPGOLEPL: true, null, 64, KOOODOBOGBA.OFPKOLFGBEM.Default, null, () =>
		{
			PlayerPrefs.SetString(CS_0024_003C_003E8__locals6.saveKey, CS_0024_003C_003E8__locals6.saveValue);
		});
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(GAMGJNIMBJF ? LODPNJFOIBN.UIESComTodayTipsDialog : LODPNJFOIBN.UIComTodayTipsDialog, lCHDHKPOFMB);
	}

	public static void JOLABLNNLPK()
	{
		if (OOJOMHPJFKF != null)
		{
			OOJOMHPJFKF(AJPEPFHABLL);
		}
		GGMBBFPLMHH();
		if (EJGEPDMIPPI())
		{
			FJCKNDEFDKB(KIHAPBCGDIF());
		}
	}

	public static void ShowMidBtn(string title, string content, MessageBoxAction confirm = null, bool isForceShow = false, bool isEs = false)
	{
		FJCKNDEFDKB(title, content, null, null, MNHIMMPCGOE.eMidBtn, null, confirm, null, KOOODOBOGBA.OFPKOLFGBEM.Default, BOGGAFBDAMH: isForceShow, DFHEHBDENEA: isEs ? LODPNJFOIBN.UIESComDialog : LODPNJFOIBN.MessageBox1);
	}

	public static string PIJJJKMCLNF(string JJHIEGJDPCP)
	{
		//IL_0007: Invalid comparison between Unknown and I4
		if (/*Error near IL_0005: Stack underflow*/ >= /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0009: Stack underflow*/ < 86)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000e: Stack underflow*/ == /*Error near IL_000e: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0010: Stack underflow*/ <= /*Error near IL_0010: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 7;
		/*Error near IL_0011: Unknown opcode: 0xF3*/;
	}

	public static void FJCKNDEFDKB(string FGEANDDHBBM, string FCMKJABEDAA, MNHIMMPCGOE LIGNEHLDCCF, object BLBAOLKJKLI = null, MessageBoxAction GJLMBIAACPN = null, MessageBoxAction BJCDOJOJFDD = null, int KKOECHAFOHI = 0)
	{
		FJCKNDEFDKB(FGEANDDHBBM, FCMKJABEDAA, null, null, LIGNEHLDCCF, BLBAOLKJKLI, GJLMBIAACPN, BJCDOJOJFDD);
	}

	public static void FJCKNDEFDKB(string FGEANDDHBBM, string FCMKJABEDAA, object BLBAOLKJKLI, MessageBoxAction GJLMBIAACPN, bool ONFDAMPJGNA, KOOODOBOGBA.OFPKOLFGBEM NCIOMIIICEK, bool AMCPJADIKIH = false)
	{
		FJCKNDEFDKB(KOOODOBOGBA.CEPFGOGEGON.FOLBOJEEELJ.MBHMHOMOJKJ.NMHGHBDPPMJ(FGEANDDHBBM, FCMKJABEDAA, BLBAOLKJKLI, GJLMBIAACPN, ONFDAMPJGNA), NCIOMIIICEK, AMCPJADIKIH);
	}

	private static void NEIKODJJAHH(int KKOECHAFOHI, int OEDHDOMEKDI = 100)
	{
		if (Singleton<POIKMNKBCAF>.Instance.LMJOHLCNKHD && OEDHDOMEKDI > 1000)
		{
			if (PDOCNHDPILG.NPPKNPJMJNP == null)
			{
				PDOCNHDPILG.IFAHFLNJCLO();
			}
			IGBMCGNJLLI.transform.SetParent(PDOCNHDPILG.NPPKNPJMJNP.transform, worldPositionStays: false);
		}
		else
		{
			IGBMCGNJLLI.transform.SetParent(Singleton<KOOODOBOGBA>.Instance.LCLMCDEGNKG);
		}
		IGBMCGNJLLI.gameObject.SetActive(value: true);
		JHCEICKGPPH.EFPEFLMBJKD.anchorMin = Vector2.zero;
		JHCEICKGPPH.EFPEFLMBJKD.anchorMax = Vector2.one;
		JHCEICKGPPH.EFPEFLMBJKD.pivot = 0.5f * Vector2.one;
		JHCEICKGPPH.EFPEFLMBJKD.localScale = Vector3.one;
		JHCEICKGPPH.EFPEFLMBJKD.localPosition = new Vector3(0f, 0f, KKOECHAFOHI);
		JHCEICKGPPH.EFPEFLMBJKD.anchoredPosition = Vector2.zero;
		JHCEICKGPPH.EFPEFLMBJKD.offsetMin = Vector2.zero;
		JHCEICKGPPH.EFPEFLMBJKD.offsetMax = Vector2.zero;
		if (JHCEICKGPPH.LNHKMAFGDEK != null)
		{
			MHCKECCEIAH.CCMCPMDPPFB(JHCEICKGPPH.LNHKMAFGDEK);
		}
	}

	public static void FJCKNDEFDKB(string FGEANDDHBBM, string FCMKJABEDAA, string IPAJCGCGKEC, string EPNFJDAGIMO, MessageBoxAction GJLMBIAACPN, int KKOECHAFOHI = 0)
	{
		FJCKNDEFDKB(FGEANDDHBBM, FCMKJABEDAA, IPAJCGCGKEC, EPNFJDAGIMO, MNHIMMPCGOE.eNone, null, GJLMBIAACPN, null, KOOODOBOGBA.OFPKOLFGBEM.Default, LODPNJFOIBN.MessageBox1, false);
	}

	private static bool GDEKMDCEAML(string DAGKDNMBOKK, string FEKDBLLCBHK)
	{
		//IL_0003: Invalid comparison between Unknown and I
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0008: Stack underflow*// /*Error near IL_0008: Stack underflow*/;
		_ = 1;
		/*Error near IL_0009: Invalid branch target*/;
	}

	public static void FJCKNDEFDKB(string FCMKJABEDAA, MessageBoxAction GJLMBIAACPN = null, MessageBoxAction BJCDOJOJFDD = null, int KKOECHAFOHI = 0, int OEDHDOMEKDI = 100, KOOODOBOGBA.OFPKOLFGBEM NCIOMIIICEK = KOOODOBOGBA.OFPKOLFGBEM.Default)
	{
		FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(208), FCMKJABEDAA, null, null, MNHIMMPCGOE.eNone, null, GJLMBIAACPN, BJCDOJOJFDD, NCIOMIIICEK);
	}

	public static void GDIJNFPJOMH(string FGEANDDHBBM, string FCMKJABEDAA, KOOODOBOGBA.OFPKOLFGBEM NCIOMIIICEK = KOOODOBOGBA.OFPKOLFGBEM.Default, bool GAMGJNIMBJF = false)
	{
		GLOLBHGDAFF.FJCKNDEFDKB(FGEANDDHBBM, FCMKJABEDAA, NCIOMIIICEK, GAMGJNIMBJF);
	}

	private static void GGMBBFPLMHH()
	{
		if (JHCEICKGPPH is GNHOCDIHHHF gNHOCDIHHHF)
		{
			AKGCGIGMFPN CS_0024_003C_003E8__locals5 = new AKGCGIGMFPN();
			if (LJEFNMPCFPK != null && !LJEFNMPCFPK.LLLONELJNAG)
			{
				LJEFNMPCFPK.OFCHJEBIIKP();
			}
			gNHOCDIHHHF.JODIKCJCEIP.SetBool("ComDialog_FadeOut", value: true);
			CS_0024_003C_003E8__locals5.raycaster = gNHOCDIHHHF.EFPEFLMBJKD.GetComponent<GraphicRaycaster>();
			if (CS_0024_003C_003E8__locals5.raycaster != null)
			{
				CS_0024_003C_003E8__locals5.raycaster.enabled = false;
			}
			LJEFNMPCFPK = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.3f, (object o) =>
			{
				if (CS_0024_003C_003E8__locals5.raycaster != null)
				{
					CS_0024_003C_003E8__locals5.raycaster.enabled = true;
				}
				if (EJGEPDMIPPI())
				{
					IGBMCGNJLLI.gameObject.SetActive(value: false);
					IGBMCGNJLLI.gameObject.SetActive(value: true);
					FJCKNDEFDKB(KIHAPBCGDIF());
				}
				else
				{
					if (IGBMCGNJLLI != null)
					{
						IGBMCGNJLLI.transform.SetParent(null);
						IGBMCGNJLLI.gameObject.SetActive(value: false);
					}
					JOABGHELGEJ = null;
					OOJOMHPJFKF = null;
					AJPEPFHABLL = null;
				}
			});
		}
		else
		{
			IGBMCGNJLLI.transform.SetParent(null);
			IGBMCGNJLLI.gameObject.SetActive(value: false);
			JOABGHELGEJ = null;
			OOJOMHPJFKF = null;
			AJPEPFHABLL = null;
		}
	}

	[CompilerGenerated]
	internal static void HHFNAPLGNCC(ref JPAKGKNPKNM P_0)
	{
		AHINAJKGMLO.GetComponent<GraphicRaycaster>().enabled = false;
		P_0.animator?.SetTrigger("ComDialog_FadeOut");
		LJEFNMPCFPK = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.33f, (object data) =>
		{
			AHINAJKGMLO.SetActive(value: false);
		});
	}

	public static void FJCKNDEFDKB(string FGEANDDHBBM, string FCMKJABEDAA, bool NLCODEJNECC, MNHIMMPCGOE LIGNEHLDCCF, object BLBAOLKJKLI = null, MessageBoxAction GJLMBIAACPN = null, MessageBoxAction BJCDOJOJFDD = null, KOOODOBOGBA.OFPKOLFGBEM NCIOMIIICEK = KOOODOBOGBA.OFPKOLFGBEM.Default)
	{
		FJCKNDEFDKB(KOOODOBOGBA.CEPFGOGEGON.FOLBOJEEELJ.MBHMHOMOJKJ.NMHGHBDPPMJ(FGEANDDHBBM, FCMKJABEDAA, NLCODEJNECC, LIGNEHLDCCF, BLBAOLKJKLI, GJLMBIAACPN, BJCDOJOJFDD), NCIOMIIICEK);
	}

	private static string LIAPBCFDLCM()
	{
		DateTime dateTime = DKPKAKAEJLO.ODOGCFLNIEM(DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
		return $"{dateTime.Year}_{dateTime.Month}_{dateTime.Day}";
	}

	public static void FJCKNDEFDKB(string FGEANDDHBBM, string FCMKJABEDAA, bool ONFDAMPJGNA, object BLBAOLKJKLI = null, MessageBoxAction GJLMBIAACPN = null, MessageBoxAction BJCDOJOJFDD = null, int KKOECHAFOHI = 0, int OEDHDOMEKDI = 100)
	{
		FJCKNDEFDKB(FGEANDDHBBM, FCMKJABEDAA, ONFDAMPJGNA, MNHIMMPCGOE.eNone, BLBAOLKJKLI, GJLMBIAACPN, BJCDOJOJFDD);
	}

	private static void BPCBNHFGCLI(string FGEANDDHBBM, string FCMKJABEDAA, string KJAICMGBEOB, bool FJCKBLKMOHG = true, object BLBAOLKJKLI = null, MessageBoxAction GJLMBIAACPN = null, MessageBoxAction BJCDOJOJFDD = null)
	{
		OHEBCOCDCAG.EFOKEBCMIPC eFOKEBCMIPC = new OHEBCOCDCAG.EFOKEBCMIPC
		{
			CEGOMBCLFEM = BLBAOLKJKLI,
			GOLAOIABNFD = FGEANDDHBBM,
			NGKDJOAJPGD = FCMKJABEDAA,
			EKOAAIONCOB = KJAICMGBEOB,
			PNBKEKBEALL = GJLMBIAACPN,
			FLKHFKCODLD = BJCDOJOJFDD,
			NIFPGJBJCHO = FJCKBLKMOHG
		};
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.VoiceDownloadDialog, eFOKEBCMIPC, 0u, KOOODOBOGBA.OFPKOLFGBEM.SystemInfo);
	}

	private static void CACPPCMDBFO(int OEDHDOMEKDI)
	{
		if (IGBMCGNJLLI == null)
		{
			string text = "ComDialogV2.prefab";
			GameObject gameObject = Singleton<JIHMNDGPNMF>.Instance.EDLCGCOJHEO("UICommonFramework/" + text, MOAEJIFDJCF: false);
			if (gameObject == null)
			{
				LoggerHelper.Error("找不到messagebox资源！");
				return;
			}
			IGBMCGNJLLI = UnityEngine.Object.Instantiate(gameObject);
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(gameObject);
			UnityEngine.Object.DontDestroyOnLoad(IGBMCGNJLLI);
			JHCEICKGPPH = new GNHOCDIHHHF(IGBMCGNJLLI);
		}
	}

	private static void FJCKNDEFDKB(FICLPBAALDE CBJNHMPKKCN, int KKOECHAFOHI = 0)
	{
		JHCEICKGPPH.FGEANDDHBBM.text = CBJNHMPKKCN.FGEANDDHBBM;
		JHCEICKGPPH.FCMKJABEDAA.text = CBJNHMPKKCN.FCMKJABEDAA;
		JOABGHELGEJ = CBJNHMPKKCN.GJLMBIAACPN;
		OOJOMHPJFKF = CBJNHMPKKCN.BJCDOJOJFDD;
		AJPEPFHABLL = CBJNHMPKKCN.BLBAOLKJKLI;
		NEIKODJJAHH(KKOECHAFOHI);
	}

	public static void FJCKNDEFDKB(string FGEANDDHBBM, string FCMKJABEDAA, object BLBAOLKJKLI, MessageBoxAction GJLMBIAACPN, KOOODOBOGBA.OFPKOLFGBEM NCIOMIIICEK)
	{
		FJCKNDEFDKB(KOOODOBOGBA.CEPFGOGEGON.FOLBOJEEELJ.MBHMHOMOJKJ.NMHGHBDPPMJ(FGEANDDHBBM, FCMKJABEDAA, BLBAOLKJKLI, GJLMBIAACPN), NCIOMIIICEK);
	}

	public MessageBox()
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

	private static void HGFLPDABPAB(bool KACPKCJKEIC)
	{
		if (IGBMCGNJLLI == null)
		{
			GameObject gameObject = Resources.Load("InnerRes/HotUpdateComDialogV2") as GameObject;
			if (gameObject == null)
			{
				LoggerHelper.Error("找不到HotUpdateComDialogV2资源！");
				return;
			}
			IGBMCGNJLLI = UnityEngine.Object.Instantiate(gameObject);
			UnityEngine.Object.DontDestroyOnLoad(IGBMCGNJLLI);
			JHCEICKGPPH = new MIMEFFHOMFO(IGBMCGNJLLI);
			JHCEICKGPPH.LAFKKELAGDP.onClick.AddListener(HOLNGGADBOO);
			JHCEICKGPPH.NFMCFCNNHEJ.onClick.AddListener(JOLABLNNLPK);
		}
		JHCEICKGPPH.NFMCFCNNHEJ.transform.parent.gameObject.SetActive(KACPKCJKEIC);
	}

	public static void FJCKNDEFDKB(string FGEANDDHBBM, string FCMKJABEDAA, string IPAJCGCGKEC, string EPNFJDAGIMO, MNHIMMPCGOE LIGNEHLDCCF, object BLBAOLKJKLI = null, MessageBoxAction GJLMBIAACPN = null, MessageBoxAction BJCDOJOJFDD = null, KOOODOBOGBA.OFPKOLFGBEM NCIOMIIICEK = KOOODOBOGBA.OFPKOLFGBEM.Default, LODPNJFOIBN DFHEHBDENEA = LODPNJFOIBN.MessageBox1, bool BOGGAFBDAMH = false)
	{
		FJCKNDEFDKB(KOOODOBOGBA.CEPFGOGEGON.FOLBOJEEELJ.MBHMHOMOJKJ.NMHGHBDPPMJ(FGEANDDHBBM, FCMKJABEDAA, IPAJCGCGKEC, EPNFJDAGIMO, LIGNEHLDCCF, BLBAOLKJKLI, GJLMBIAACPN, BJCDOJOJFDD), NCIOMIIICEK, BOGGAFBDAMH, DFHEHBDENEA);
	}

	public static void BGEOHDGJPOC()
	{
		if (IGBMCGNJLLI != null)
		{
			UnityEngine.Object.Destroy(IGBMCGNJLLI);
		}
		IGBMCGNJLLI = null;
	}

	public unsafe static void ShowTopMessageBoxEx(string title, string content, object param = null, MessageBoxAction confirm = null, MessageBoxAction cancel = null, int zPos = -100, bool showCancelButton = true, bool showCloseButton = true, string textConfirm = "")
	{
		GOBFJFGNEJA CS_0024_003C_003E8__locals8 = new GOBFJFGNEJA();
		CS_0024_003C_003E8__locals8.cancel = cancel;
		CS_0024_003C_003E8__locals8.param = param;
		CS_0024_003C_003E8__locals8.confirm = confirm;
		if (AHINAJKGMLO == null)
		{
			GameObject gameObject = Resources.Load("InnerRes/HotUpdateComDialogV2") as GameObject;
			if (gameObject == null)
			{
				LoggerHelper.Error("找不到HotUpdateComDialogV2资源！");
				return;
			}
			AHINAJKGMLO = UnityEngine.Object.Instantiate(gameObject);
			Canvas canvas = AHINAJKGMLO.AddComponent<Canvas>();
			canvas.renderMode = RenderMode.ScreenSpaceOverlay;
			canvas.sortingOrder = 300;
			CanvasScaler canvasScaler = AHINAJKGMLO.AddComponent<CanvasScaler>();
			canvasScaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
			canvasScaler.referenceResolution = new Vector2(1280f, 720f);
			canvasScaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
			canvasScaler.referencePixelsPerUnit = 100f;
			AHINAJKGMLO.AddComponent<GraphicRaycaster>();
			AHINAJKGMLO.AddComponent<UICanvasAdapter>();
			UnityEngine.Object.DontDestroyOnLoad(AHINAJKGMLO);
			AHINAJKGMLO.name = "TopMessageBox";
			AHINAJKGMLO.transform.Find("Root/GrpDialog/GrpAction/Trans_BtnCancel/Btn_Cancel/Root/GrpText/Text_Name").GetComponent<Text>().text = LanguageDataManager.Instance.GetLanguageStringContent(11L);
		}
		AHINAJKGMLO.transform.Find("Root/GrpDialog/GrpAction/BtnConfirm/Btn_Confirm/Root/GrpText/Text_Name").GetComponent<Text>().text = (string.IsNullOrEmpty(textConfirm) ? LanguageDataManager.Instance.GetLanguageStringContent(12L) : textConfirm);
		if (LJEFNMPCFPK != null)
		{
			LJEFNMPCFPK.OFCHJEBIIKP();
			LJEFNMPCFPK = null;
		}
		Canvas component = AHINAJKGMLO.GetComponent<Canvas>();
		if (component != null)
		{
			component.sortingOrder = 300;
		}
		AHINAJKGMLO.GetComponent<GraphicRaycaster>().enabled = true;
		CS_0024_003C_003E8__locals8.animator = AHINAJKGMLO.transform.Find("Root").GetComponent<Animator>();
		CS_0024_003C_003E8__locals8.animator.Rebind();
		Button component2 = AHINAJKGMLO.transform.Find("Root/GrpDialog/GrpAction/Trans_BtnCancel/Btn_Cancel").GetComponent<Button>();
		MHCKECCEIAH.DCCGIKDBLPO(component2.gameObject).onClick = (GameObject go) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				_ = *(int*)(nint)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Unknown opcode: 0xF6*/;
			}
			/*Error near IL_0013: Unknown opcode: 0xC4*/;
		};
		MHCKECCEIAH.DCCGIKDBLPO(AHINAJKGMLO.transform.Find("Root/GrpDialog/GrpAction/BtnConfirm/Btn_Confirm").GetComponent<Button>().gameObject).onClick = (GameObject go) =>
		{
			CS_0024_003C_003E8__locals8.OPGLONCLGHH();
			CS_0024_003C_003E8__locals8.confirm?.Invoke(CS_0024_003C_003E8__locals8.param);
		};
		Button component3 = AHINAJKGMLO.transform.Find("Root/GrpDialog/GrpTop/GrpClose/Btn_Close").GetComponent<Button>();
		MHCKECCEIAH.DCCGIKDBLPO(component3.gameObject).onClick = (GameObject go) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				_ = *(int*)(nint)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Unknown opcode: 0xF6*/;
			}
			/*Error near IL_0013: Unknown opcode: 0xC4*/;
		};
		AHINAJKGMLO.transform.Find("Root/GrpDialog/GrpTop/GrpText/TitleText").GetComponent<Text>().text = title;
		AHINAJKGMLO.transform.Find("Root/GrpDialog/GrpCenter/GrpText/Text_Content").GetComponent<Text>().text = content;
		component3.transform.parent.gameObject.SetActive(showCloseButton);
		component2.transform.parent.gameObject.SetActive(showCancelButton);
		AHINAJKGMLO.SetActive(value: true);
		AHINAJKGMLO.GGIKAPJFCNL<GFInputMask>();
		if (KBEBLHEANKM.JMCMDBIOGOP())
		{
			HotUpdateComDialogV2_Gamepad hotUpdateComDialogV2_Gamepad = AHINAJKGMLO.GGIKAPJFCNL<HotUpdateComDialogV2_Gamepad>();
			hotUpdateComDialogV2_Gamepad.COLDJCAAFOG();
			hotUpdateComDialogV2_Gamepad.PKFKKACKIDL(showCloseButton);
		}
	}

	public static void ShowTopMessageBox(string title, string content, object param = null, MessageBoxAction confirm = null, MessageBoxAction cancel = null, int zPos = -100, bool showCancelButton = true)
	{
		ShowTopMessageBoxEx(title, content, param, confirm, cancel, zPos, showCancelButton, showCancelButton);
	}

	public static void CEBEEOFFCCD(string JJHIEGJDPCP, string FCMKJABEDAA, Action EKKHGACDHMG, Action EPBNMMAHFHB = null, bool GAMGJNIMBJF = false)
	{
		string fEKDBLLCBHK = LIAPBCFDLCM();
		string dAGKDNMBOKK = PIJJJKMCLNF(JJHIEGJDPCP);
		if (GDEKMDCEAML(dAGKDNMBOKK, fEKDBLLCBHK))
		{
			EKKHGACDHMG?.Invoke();
			return;
		}
		JBJDAHEKFPF.GEAMGMBIHOP lCHDHKPOFMB = new JBJDAHEKFPF.GEAMGMBIHOP(FCMKJABEDAA, dAGKDNMBOKK, EKKHGACDHMG, EPBNMMAHFHB, EIEFPGOLEPL: true, fEKDBLLCBHK, 64);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(GAMGJNIMBJF ? LODPNJFOIBN.UIESComTodayTipsDialog : LODPNJFOIBN.UIComTodayTipsDialog, lCHDHKPOFMB);
	}

	public static bool NFPCBJLKFBL()
	{
		if (IGBMCGNJLLI != null)
		{
			return IGBMCGNJLLI.activeInHierarchy;
		}
		return false;
	}

	public static void FJCKNDEFDKB(string FGEANDDHBBM, string FCMKJABEDAA, object BLBAOLKJKLI, MessageBoxAction GJLMBIAACPN, MessageBoxAction BJCDOJOJFDD, KOOODOBOGBA.OFPKOLFGBEM NCIOMIIICEK, bool BOGGAFBDAMH = false, LODPNJFOIBN DFHEHBDENEA = LODPNJFOIBN.MessageBox1)
	{
		FJCKNDEFDKB(KOOODOBOGBA.CEPFGOGEGON.FOLBOJEEELJ.MBHMHOMOJKJ.NMHGHBDPPMJ(FGEANDDHBBM, FCMKJABEDAA, BLBAOLKJKLI, GJLMBIAACPN, BJCDOJOJFDD), NCIOMIIICEK, BOGGAFBDAMH, DFHEHBDENEA);
	}

	public static void FJCKNDEFDKB(string FGEANDDHBBM, string FCMKJABEDAA, string IPAJCGCGKEC, string EPNFJDAGIMO, object BLBAOLKJKLI = null, MessageBoxAction GJLMBIAACPN = null, MessageBoxAction BJCDOJOJFDD = null, int KKOECHAFOHI = 0)
	{
		FJCKNDEFDKB(FGEANDDHBBM, FCMKJABEDAA, IPAJCGCGKEC, EPNFJDAGIMO, MNHIMMPCGOE.eNone, BLBAOLKJKLI, GJLMBIAACPN, BJCDOJOJFDD);
	}

	public static void DIMKFNBFIAD(string FGEANDDHBBM, string FCMKJABEDAA, object BLBAOLKJKLI = null, MessageBoxAction GJLMBIAACPN = null, MessageBoxAction BJCDOJOJFDD = null, int KKOECHAFOHI = -100, bool KACPKCJKEIC = true)
	{
		OJDJNOMFFKO CS_0024_003C_003E8__locals5 = new OJDJNOMFFKO();
		CS_0024_003C_003E8__locals5.confirm = GJLMBIAACPN;
		CS_0024_003C_003E8__locals5.param = BLBAOLKJKLI;
		CS_0024_003C_003E8__locals5.cancel = BJCDOJOJFDD;
		if (MGNDAKJCJCL == null)
		{
			GameObject gameObject = Resources.Load("InnerRes/HotUpdateComDialogV2") as GameObject;
			if (gameObject == null)
			{
				LoggerHelper.Error("找不到HotUpdateComDialogV2资源！");
				return;
			}
			MGNDAKJCJCL = UnityEngine.Object.Instantiate(gameObject);
			Canvas canvas = MGNDAKJCJCL.AddComponent<Canvas>();
			canvas.renderMode = RenderMode.ScreenSpaceOverlay;
			canvas.sortingOrder = 300;
			CanvasScaler canvasScaler = MGNDAKJCJCL.AddComponent<CanvasScaler>();
			canvasScaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
			canvasScaler.referenceResolution = new Vector2(1280f, 720f);
			canvasScaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
			canvasScaler.referencePixelsPerUnit = 100f;
			MGNDAKJCJCL.AddComponent<GraphicRaycaster>();
			MGNDAKJCJCL.AddComponent<UICanvasAdapter>();
			UnityEngine.Object.DontDestroyOnLoad(MGNDAKJCJCL);
			LEPKECBAOOJ = new MIMEFFHOMFO(MGNDAKJCJCL);
			LEPKECBAOOJ.LAFKKELAGDP.onClick.AddListener(() =>
			{
				CS_0024_003C_003E8__locals5.confirm?.Invoke(CS_0024_003C_003E8__locals5.param);
				MGNDAKJCJCL.SetActive(value: false);
			});
			LEPKECBAOOJ.NFMCFCNNHEJ.onClick.AddListener(() =>
			{
				if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xC0*/;
			});
			LEPKECBAOOJ.EGDALGOCDPP.onClick.AddListener(() =>
			{
				if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xC0*/;
			});
			LEPKECBAOOJ.FABBDANKDNG.text = LanguageDataManager.Instance.GetLanguageStringContent(12L);
			LEPKECBAOOJ.CFAPJIEOAIL.text = LanguageDataManager.Instance.GetLanguageStringContent(11L);
		}
		MGNDAKJCJCL.SetActive(value: true);
		LEPKECBAOOJ.NFMCFCNNHEJ.transform.parent.gameObject.SetActive(KACPKCJKEIC);
		LEPKECBAOOJ.EGDALGOCDPP.transform.parent.gameObject.SetActive(KACPKCJKEIC);
		LEPKECBAOOJ.FCMKJABEDAA.text = FCMKJABEDAA;
		LEPKECBAOOJ.FGEANDDHBBM.text = FGEANDDHBBM;
		if (LEPKECBAOOJ.EDDGHMEEFIJ != null)
		{
			LEPKECBAOOJ.FMNPIBMJGPF();
			LEPKECBAOOJ.EDDGHMEEFIJ.PKFKKACKIDL(KACPKCJKEIC);
		}
	}

	public static void HOLNGGADBOO()
	{
		if (JOABGHELGEJ != null)
		{
			JOABGHELGEJ(AJPEPFHABLL);
		}
		GGMBBFPLMHH();
		if (EJGEPDMIPPI())
		{
			FJCKNDEFDKB(KIHAPBCGDIF());
		}
	}

	public static void FJCKNDEFDKB(string FGEANDDHBBM, string FCMKJABEDAA, object BLBAOLKJKLI = null, MessageBoxAction GJLMBIAACPN = null, MessageBoxAction BJCDOJOJFDD = null, int KKOECHAFOHI = 0, int OEDHDOMEKDI = 100, KOOODOBOGBA.OFPKOLFGBEM NCIOMIIICEK = KOOODOBOGBA.OFPKOLFGBEM.Default, bool GAMGJNIMBJF = false)
	{
		FJCKNDEFDKB(FGEANDDHBBM, FCMKJABEDAA, null, null, MNHIMMPCGOE.eNone, BLBAOLKJKLI, GJLMBIAACPN, BJCDOJOJFDD, NCIOMIIICEK, GAMGJNIMBJF ? LODPNJFOIBN.UIESComDialog : LODPNJFOIBN.MessageBox1);
	}

	public static void BPCBNHFGCLI(string FGEANDDHBBM, string FCMKJABEDAA, object BLBAOLKJKLI = null, MessageBoxAction GJLMBIAACPN = null, MessageBoxAction BJCDOJOJFDD = null)
	{
		BPCBNHFGCLI(FGEANDDHBBM, FCMKJABEDAA, null, FJCKBLKMOHG: true, BLBAOLKJKLI, GJLMBIAACPN, BJCDOJOJFDD);
	}

	private static void FJCKNDEFDKB(KOOODOBOGBA.CEPFGOGEGON.FOLBOJEEELJ.MBHMHOMOJKJ DMLAAAJAFLL, KOOODOBOGBA.OFPKOLFGBEM NCIOMIIICEK, bool BOGGAFBDAMH = false, LODPNJFOIBN DFHEHBDENEA = LODPNJFOIBN.MessageBox1)
	{
		if (string.IsNullOrEmpty(DMLAAAJAFLL.NGKDJOAJPGD))
		{
			LoggerHelper.Error("不允许出现 内容文本 为Null 的MessageBox");
		}
		if (BOGGAFBDAMH && Singleton<KOOODOBOGBA>.Instance.IPKNLKNMNGD((int)DFHEHBDENEA, NCIOMIIICEK))
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG((int)DFHEHBDENEA, NCIOMIIICEK);
		}
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(DFHEHBDENEA, DMLAAAJAFLL, 0u, NCIOMIIICEK);
	}

	public static void FJCKNDEFDKB(string FGEANDDHBBM, string FCMKJABEDAA, MNHIMMPCGOE LIGNEHLDCCF, MessageBoxAction GJLMBIAACPN, MessageBoxAction BJCDOJOJFDD, object BLBAOLKJKLI, KOOODOBOGBA.OFPKOLFGBEM NCIOMIIICEK)
	{
		FJCKNDEFDKB(FGEANDDHBBM, FCMKJABEDAA, null, null, LIGNEHLDCCF, BLBAOLKJKLI, GJLMBIAACPN, BJCDOJOJFDD, NCIOMIIICEK);
	}

	public static void ShowMidBtn(string title, string content, string confirmstr, string cancelstr, MessageBoxAction confirm, bool isForceShow = false, bool isEs = false)
	{
		FJCKNDEFDKB(title, content, confirmstr, cancelstr, MNHIMMPCGOE.eMidBtn, null, confirm, null, KOOODOBOGBA.OFPKOLFGBEM.Default, BOGGAFBDAMH: isForceShow, DFHEHBDENEA: isEs ? LODPNJFOIBN.UIESComDialog : LODPNJFOIBN.MessageBox1);
	}

	public static void DAMHDGAOLMP(string FGEANDDHBBM, string FCMKJABEDAA, object BLBAOLKJKLI, MessageBoxAction GJLMBIAACPN, MessageBoxAction BJCDOJOJFDD, KOOODOBOGBA.OFPKOLFGBEM NCIOMIIICEK)
	{
		FJCKNDEFDKB(KOOODOBOGBA.CEPFGOGEGON.FOLBOJEEELJ.MBHMHOMOJKJ.NMHGHBDPPMJ(FGEANDDHBBM, FCMKJABEDAA, BLBAOLKJKLI, GJLMBIAACPN, BJCDOJOJFDD), NCIOMIIICEK);
	}

	public static void KAPHBNJOPJF()
	{
		if (!(AHINAJKGMLO == null) && AHINAJKGMLO.activeSelf)
		{
			AHINAJKGMLO.GetComponent<GraphicRaycaster>().enabled = true;
			if (LJEFNMPCFPK != null)
			{
				LJEFNMPCFPK.OFCHJEBIIKP();
				LJEFNMPCFPK = null;
			}
			JPAKGKNPKNM jPAKGKNPKNM = default;
			jPAKGKNPKNM.animator = AHINAJKGMLO.transform.Find("Root").GetComponent<Animator>();
			HHFNAPLGNCC(ref jPAKGKNPKNM);
		}
	}

	private static void GOOAPDGHNNC(FICLPBAALDE CBJNHMPKKCN)
	{
		EJNMIILJKDG.Enqueue(CBJNHMPKKCN);
	}

	private static FICLPBAALDE KIHAPBCGDIF()
	{
		return EJNMIILJKDG.Dequeue();
	}

	private static bool EJGEPDMIPPI()
	{
		return EJNMIILJKDG.Count > 0;
	}

	public static bool GDEKMDCEAML(string JJHIEGJDPCP)
	{
		string fEKDBLLCBHK = LIAPBCFDLCM();
		return GDEKMDCEAML(PIJJJKMCLNF(JJHIEGJDPCP), fEKDBLLCBHK);
	}

	public static void ENGADFKMDHK(KOOODOBOGBA.OFPKOLFGBEM NCIOMIIICEK = KOOODOBOGBA.OFPKOLFGBEM.Default, LODPNJFOIBN DFHEHBDENEA = LODPNJFOIBN.MessageBox1)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(DFHEHBDENEA, NCIOMIIICEK);
	}

	public static void BPCBNHFGCLI(string FGEANDDHBBM, string FCMKJABEDAA, string KJAICMGBEOB, object BLBAOLKJKLI = null, MessageBoxAction GJLMBIAACPN = null, MessageBoxAction BJCDOJOJFDD = null)
	{
		BPCBNHFGCLI(FGEANDDHBBM, FCMKJABEDAA, KJAICMGBEOB, FJCKBLKMOHG: false, BLBAOLKJKLI, GJLMBIAACPN, BJCDOJOJFDD);
	}

	public static void DIONNNOHNPO(string FGEANDDHBBM, string FCMKJABEDAA, MessageBoxAction GJLMBIAACPN = null, MessageBoxAction BJCDOJOJFDD = null, MessageBoxAction DCMFMMPBBHK = null, string ANDIBPAPCOP = null, string DJPEMAKFHAK = null, Sprite FAJEJFNLIAM = null, Sprite JOAJDJJFJNL = null, KOOODOBOGBA.OFPKOLFGBEM NCIOMIIICEK = KOOODOBOGBA.OFPKOLFGBEM.Default)
	{
		FJCKNDEFDKB(KOOODOBOGBA.CEPFGOGEGON.FOLBOJEEELJ.MBHMHOMOJKJ.NMHGHBDPPMJ(FGEANDDHBBM, FCMKJABEDAA, GJLMBIAACPN, BJCDOJOJFDD, DCMFMMPBBHK, ANDIBPAPCOP, DJPEMAKFHAK, FAJEJFNLIAM, JOAJDJJFJNL), NCIOMIIICEK);
	}

	public static void BOMHDLMBMBC(string FCMKJABEDAA, Action LBICNHFEIDA)
	{
		AKIEHMPBICD CS_0024_003C_003E8__locals1 = new AKIEHMPBICD();
		CS_0024_003C_003E8__locals1.onClosed = LBICNHFEIDA;
		FJCKNDEFDKB((LKPKEOCIFAI.GJBEGBIIAGH == null) ? HOMJKCMHFCE.OEFJKLGKDEC(208) : HOMJKCMHFCE.OEFJKLGKDEC(64), FCMKJABEDAA, null, (object obj) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xCC*/;
		}, (object obj) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xCC*/;
		}, KOOODOBOGBA.OFPKOLFGBEM.SystemInfo);
	}

	public static void ShowForceUpdateMessageBox(object param = null, MessageBoxAction confirm = null, MessageBoxAction cancel = null, int zPos = -100, bool showCancelButton = true)
	{
		if (KBEBLHEANKM.LHPJEEKKJCE())
		{
			ShowTopMessageBox(LanguageDataManager.Instance.GetLanguageStringContent(13L), LanguageDataManager.Instance.GetLanguageStringContent(152L), param, confirm, cancel, zPos, showCancelButton);
		}
		else
		{
			ShowTopMessageBox(LanguageDataManager.Instance.GetLanguageStringContent(13L), LanguageDataManager.Instance.GetLanguageStringContent(10L), param, confirm, cancel, zPos, showCancelButton);
		}
	}

	public static void MLHFPCCOMFM(string FGEANDDHBBM, string FCMKJABEDAA, object BLBAOLKJKLI, KOOODOBOGBA.OFPKOLFGBEM NCIOMIIICEK, LODPNJFOIBN DFHEHBDENEA = LODPNJFOIBN.MessageBox1)
	{
		FJCKNDEFDKB(KOOODOBOGBA.CEPFGOGEGON.FOLBOJEEELJ.MBHMHOMOJKJ.JIBPFIGNDNM(FGEANDDHBBM, FCMKJABEDAA, BLBAOLKJKLI), NCIOMIIICEK, BOGGAFBDAMH: true, DFHEHBDENEA);
	}

	public static void KMAIKLFCPGD(string FCMKJABEDAA, MessageBoxAction GJLMBIAACPN = null, MessageBoxAction BJCDOJOJFDD = null, MNHIMMPCGOE GGFCEAFMGGP = MNHIMMPCGOE.eNone, int OEDHDOMEKDI = 100, KOOODOBOGBA.OFPKOLFGBEM NCIOMIIICEK = KOOODOBOGBA.OFPKOLFGBEM.Default)
	{
		FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(208), FCMKJABEDAA, null, null, GGFCEAFMGGP, null, GJLMBIAACPN, BJCDOJOJFDD, NCIOMIIICEK);
	}
}
