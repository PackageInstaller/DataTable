using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Audio.Component;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class RobotListFilter : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class EHIKCEOBAJJ
	{
		public int index;

		public RobotListFilter _003C_003E4__this;

		public EHIKCEOBAJJ()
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

		internal void KEIGCCLOLJM(bool value)
		{
			_003C_003E4__this.FHFFANLGPOJ(index, value);
		}
	}

	private GameObject IIGOJKDILBD;

	private GameObject MKEJGNEKIEE;

	private UIFadeOutHelper EFKKCJDPFEK;

	private Dictionary<int, Toggle> IGAHPKOLDNJ = new Dictionary<int, Toggle>();

	private Dictionary<int, Toggle> NNEKGHHOJPA = new Dictionary<int, Toggle>();

	private Dictionary<int, string> AMCFOFCEENA = new Dictionary<int, string>();

	private Dictionary<int, string> NCLPKPNLFEJ = new Dictionary<int, string>();

	private Dictionary<int, Toggle> GKJEKBNPOAK = new Dictionary<int, Toggle>();

	private List<int> PAJPOHODNEG = new List<int> { 1, 2, 3, 4 };

	private static int PLLHDKNHBGL = 0;

	private static int KOHGIJDNPJI = 0;

	private static int DCMHPJIHOIE = 0;

	private int MEOMBFFKGFB;

	private int OHFFFBGOJGG;

	private int AMIAPBFGKFN;

	private bool AEFGDHIPLCB;

	private Action IABDMLMIEPE;

	private Action KFOGENJJNJO;

	private Action OMBIDCBFHHL;

	private int IGMNAIEBBFL = 6;

	private UIAudioComponent KPEJEIECDCE;

	public static List<int> m_ShowElementList = new List<int> { -1, 0, 1, 2, 3, 4, 7 };

	public static bool DPLHANJFICF
	{
		get
		{
			if (PLLHDKNHBGL + KOHGIJDNPJI == 0)
			{
				return true;
			}
			return false;
		}
	}

	public static void BGDEGEFKNLC(int IMBDBDFDNLH)
	{
		PLLHDKNHBGL = IMBDBDFDNLH;
	}

	public static void CBJBPFGBMCH(int IMBDBDFDNLH)
	{
		DCMHPJIHOIE = IMBDBDFDNLH;
	}

	public void DBKBJOIINNL(List<Text> BBINMNFNICE)
	{
		int num = 0;
		foreach (Text item in BBINMNFNICE)
		{
			item.transform.parent.gameObject.SetActive(value: false);
		}
		foreach (KeyValuePair<int, Toggle> item2 in IGAHPKOLDNJ)
		{
			if (NEIGHNDNDKE(PLLHDKNHBGL, item2.Key))
			{
				string value = "";
				AMCFOFCEENA.TryGetValue(item2.Key, out value);
				BBINMNFNICE.get_Item(num).text = value;
				BBINMNFNICE.get_Item(num).transform.parent.gameObject.SetActive(value: true);
				num++;
			}
		}
		foreach (KeyValuePair<int, Toggle> item3 in NNEKGHHOJPA)
		{
			if (NEIGHNDNDKE(KOHGIJDNPJI, item3.Key))
			{
				string value2 = "";
				NCLPKPNLFEJ.TryGetValue(item3.Key, out value2);
				BBINMNFNICE.get_Item(num).text = value2;
				BBINMNFNICE.get_Item(num).transform.parent.gameObject.SetActive(value: true);
				num++;
			}
		}
	}

	public static bool NEIGHNDNDKE(int BCDLGENOHEG, int JFDBEBMJNEE)
	{
		return (BCDLGENOHEG & (1 << JFDBEBMJNEE)) != 0;
	}

	public static int LBIJHAFMGGC()
	{
		return DCMHPJIHOIE;
	}

	private void Awake()
	{
		IIGOJKDILBD = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("UICommonFramework/ComChrScreenItemV2.prefab", MOAEJIFDJCF: false);
		MKEJGNEKIEE = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("UICommonFramework/ComBtnScreenItemV2.prefab", MOAEJIFDJCF: false);
		EFKKCJDPFEK = transform.GetComponentInChildren<UIFadeOutHelper>();
		LuaBindingNew component = transform.GetComponent<LuaBindingNew>();
		RectTransform fDGMDFKJIAE = component.GMBACJEEACH<RectTransform>("mContentTrans");
		component.GMBACJEEACH<Button>("mConfirmBtn").onClick.AddListener(GBNMEDNDDCO);
		component.GMBACJEEACH<Button>("mResetBtn").onClick.AddListener(APGNPNOHENC);
		MHCKECCEIAH.LAHMENLJLNI(component.GMBACJEEACH<Transform>("mBtnRoot")).onClick.AddListener(MIJLHLPJHGP);
		component.GMBACJEEACH<Button>("mBackgroundBtn").onClick.AddListener(MIJLHLPJHGP);
		Transform nMMILDIJDLE = OOFNAPOKPOJ(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.FJHELPGOLFH(120189).NHIJNFCHPLL), fDGMDFKJIAE);
		IGAHPKOLDNJ.set_Item(0, ADHKKLOPDIM(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.FJHELPGOLFH(80044).NHIJNFCHPLL), nMMILDIJDLE, (bool IMBDBDFDNLH) =>
		{
			EJHHCALNJJC(0, IMBDBDFDNLH);
		}));
		AMCFOFCEENA.Add(0, JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.FJHELPGOLFH(80044).NHIJNFCHPLL));
		IGAHPKOLDNJ.set_Item(4, ADHKKLOPDIM(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.FJHELPGOLFH(120190).NHIJNFCHPLL), nMMILDIJDLE, (bool IMBDBDFDNLH) =>
		{
			EJHHCALNJJC(4, IMBDBDFDNLH);
		}));
		AMCFOFCEENA.Add(4, JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.FJHELPGOLFH(120190).NHIJNFCHPLL));
		IGAHPKOLDNJ.set_Item(5, ADHKKLOPDIM(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.FJHELPGOLFH(120191).NHIJNFCHPLL), nMMILDIJDLE, (bool IMBDBDFDNLH) =>
		{
			EJHHCALNJJC(5, IMBDBDFDNLH);
		}));
		AMCFOFCEENA.Add(5, JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.FJHELPGOLFH(120191).NHIJNFCHPLL));
		Transform nMMILDIJDLE2 = OOFNAPOKPOJ(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.FJHELPGOLFH(120188).NHIJNFCHPLL), fDGMDFKJIAE);
		NNEKGHHOJPA.set_Item(0, ADHKKLOPDIM(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.FJHELPGOLFH(80044).NHIJNFCHPLL), nMMILDIJDLE2, (bool IMBDBDFDNLH) =>
		{
			FHFFANLGPOJ(0, IMBDBDFDNLH);
		}));
		NCLPKPNLFEJ.Add(0, JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.FJHELPGOLFH(80044).NHIJNFCHPLL));
		for (int num = 0; num < PAJPOHODNEG.Count; num++)
		{
			EHIKCEOBAJJ CS_0024_003C_003E8__locals8 = new EHIKCEOBAJJ();
			CS_0024_003C_003E8__locals8._003C_003E4__this = this;
			CS_0024_003C_003E8__locals8.index = PAJPOHODNEG.get_Item(num);
			NNEKGHHOJPA.set_Item(CS_0024_003C_003E8__locals8.index, ADHKKLOPDIM(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.FJHELPGOLFH(120183 + CS_0024_003C_003E8__locals8.index).NHIJNFCHPLL), nMMILDIJDLE2, (bool value) =>
			{
				CS_0024_003C_003E8__locals8._003C_003E4__this.FHFFANLGPOJ(CS_0024_003C_003E8__locals8.index, value);
			}));
			NCLPKPNLFEJ.Add(CS_0024_003C_003E8__locals8.index, JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.FJHELPGOLFH(120183 + CS_0024_003C_003E8__locals8.index).NHIJNFCHPLL));
		}
		MEOMBFFKGFB = PLLHDKNHBGL;
		OHFFFBGOJGG = KOHGIJDNPJI;
		KPEJEIECDCE = transform.GetComponent<UIAudioComponent>();
	}

	public static void OCGBNEPLMLC()
	{
		PLLHDKNHBGL = 0;
		KOHGIJDNPJI = 0;
	}

	[CompilerGenerated]
	private void MCIMIDHMBDL(bool IMBDBDFDNLH)
	{
		EJHHCALNJJC(5, IMBDBDFDNLH);
	}

	public static void MOKJDJEMCMH(int IMBDBDFDNLH)
	{
		KOHGIJDNPJI = IMBDBDFDNLH;
	}

	[CompilerGenerated]
	private void PGPFLCHGGDP(bool IMBDBDFDNLH)
	{
		EJHHCALNJJC(4, IMBDBDFDNLH);
	}

	public void KMOBKFNJCGI(bool IMBDBDFDNLH)
	{
		AEFGDHIPLCB = IMBDBDFDNLH;
	}

	private void OnEnable()
	{
		if (PLLHDKNHBGL == 0)
		{
			EJHHCALNJJC(0, JNFINIOCLBP: true);
		}
		else
		{
			AFKLEACDDFO(IGAHPKOLDNJ.get_Item(0), IMBDBDFDNLH: false);
			AFKLEACDDFO(IGAHPKOLDNJ.get_Item(4), NEIGHNDNDKE(PLLHDKNHBGL, 4));
			AFKLEACDDFO(IGAHPKOLDNJ.get_Item(5), NEIGHNDNDKE(PLLHDKNHBGL, 5));
		}
		if (KOHGIJDNPJI == 0)
		{
			FHFFANLGPOJ(0, JNFINIOCLBP: true);
		}
		else
		{
			AFKLEACDDFO(NNEKGHHOJPA.get_Item(0), IMBDBDFDNLH: false);
			for (int i = 0; i < PAJPOHODNEG.Count; i++)
			{
				int num = PAJPOHODNEG.get_Item(i);
				AFKLEACDDFO(NNEKGHHOJPA.get_Item(num), NEIGHNDNDKE(KOHGIJDNPJI, num));
			}
		}
		if (KPEJEIECDCE != null)
		{
			KPEJEIECDCE.NDCNOHEOFCA(HCJBCKHMBFB.Show);
		}
		AEFGDHIPLCB = false;
		KFOGENJJNJO?.Invoke();
	}

	private void AFKLEACDDFO(Toggle BNPBMFCMPDL, bool IMBDBDFDNLH)
	{
		if (BNPBMFCMPDL.isOn != IMBDBDFDNLH)
		{
			BNPBMFCMPDL.isOn = IMBDBDFDNLH;
		}
	}

	private void MIJLHLPJHGP()
	{
		PLLHDKNHBGL = MEOMBFFKGFB;
		KOHGIJDNPJI = OHFFFBGOJGG;
		EFKKCJDPFEK.NLDOADIGHNG(() =>
		{
			if (gameObject != null)
			{
				OMBIDCBFHHL?.Invoke();
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(gameObject);
				KCNALCBOMGF.GECMKPDIOKH.JNIFOMPDPED = null;
			}
			Singleton<BOKKNKBDPAP>.Instance.FPNPPHIPMGF(JLDANEKNAAH: true);
		});
		AEFGDHIPLCB = false;
	}

	private void GBNMEDNDDCO()
	{
		if (AEFGDHIPLCB)
		{
			IABDMLMIEPE?.Invoke();
		}
		EFKKCJDPFEK.NLDOADIGHNG(() =>
		{
			if (gameObject != null)
			{
				OMBIDCBFHHL?.Invoke();
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(gameObject);
				KCNALCBOMGF.GECMKPDIOKH.JNIFOMPDPED = null;
			}
		});
		AEFGDHIPLCB = false;
	}

	private Transform OOFNAPOKPOJ(string LOFOELMBDBM, RectTransform FDGMDFKJIAE)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(IIGOJKDILBD, FDGMDFKJIAE, worldPositionStays: false);
		BJELBPNBMGF.HFDJAMHIMAA<Text>(gameObject.transform, "GrpTittle/GrpTittle/Text_Name").text = LOFOELMBDBM;
		return gameObject.transform.Find("GrpBtnList");
	}

	[CompilerGenerated]
	private void GDGKCDAEABN()
	{
		if (gameObject != null)
		{
			OMBIDCBFHHL?.Invoke();
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(gameObject);
			KCNALCBOMGF.GECMKPDIOKH.JNIFOMPDPED = null;
		}
	}

	[CompilerGenerated]
	private void IGBNIINHPME(bool IMBDBDFDNLH)
	{
		EJHHCALNJJC(0, IMBDBDFDNLH);
	}

	private void OnDisable()
	{
		if (KPEJEIECDCE != null)
		{
			KPEJEIECDCE.NDCNOHEOFCA(HCJBCKHMBFB.Hide);
		}
	}

	[CompilerGenerated]
	private void NAEFOBJHLPN(bool IMBDBDFDNLH)
	{
		FHFFANLGPOJ(0, IMBDBDFDNLH);
	}

	private void OnDestroy()
	{
	}

	public static bool IKFELELHHEO(int NLICOIEBJDC)
	{
		if (KOHGIJDNPJI != 0)
		{
			return NEIGHNDNDKE(KOHGIJDNPJI, NLICOIEBJDC);
		}
		return true;
	}

	public void ONAILFKOIPN(Action EKKHGACDHMG)
	{
		OMBIDCBFHHL = EKKHGACDHMG;
	}

	public void FHFFANLGPOJ(int IMBDBDFDNLH, bool JNFINIOCLBP)
	{
		EOGOLICEBPL();
		if (IMBDBDFDNLH == 0)
		{
			if (JNFINIOCLBP)
			{
				KOHGIJDNPJI = 0;
				for (int i = 0; i < PAJPOHODNEG.Count; i++)
				{
					int key = PAJPOHODNEG.get_Item(i);
					AFKLEACDDFO(NNEKGHHOJPA.get_Item(key), IMBDBDFDNLH: false);
				}
			}
		}
		else
		{
			BFGEOJCDCFD(ref KOHGIJDNPJI, IMBDBDFDNLH, JNFINIOCLBP);
			if (JNFINIOCLBP)
			{
				bool flag = true;
				for (int j = 0; j < PAJPOHODNEG.Count; j++)
				{
					int jFDBEBMJNEE = PAJPOHODNEG.get_Item(j);
					if (!NEIGHNDNDKE(KOHGIJDNPJI, jFDBEBMJNEE))
					{
						flag = false;
						break;
					}
				}
				if (flag)
				{
					KOHGIJDNPJI = 0;
				}
			}
		}
		AFKLEACDDFO(NNEKGHHOJPA.get_Item(0), KOHGIJDNPJI == 0);
	}

	public void APGNPNOHENC()
	{
		PLLHDKNHBGL = 0;
		KOHGIJDNPJI = 0;
		EJHHCALNJJC(0, JNFINIOCLBP: true);
		FHFFANLGPOJ(0, JNFINIOCLBP: true);
	}

	public static int EHJGHLOHAAP()
	{
		return PLLHDKNHBGL;
	}

	public static RobotListFilter GMBACJEEACH(GameObject LLJMDMEOLKJ, Action NLGHKEIMJDB, bool PDNLPMPHINF = false)
	{
		RobotListFilter robotListFilter = LLJMDMEOLKJ.GetComponent<RobotListFilter>();
		if (robotListFilter == null)
		{
			robotListFilter = LLJMDMEOLKJ.AddComponent<RobotListFilter>();
		}
		robotListFilter.IABDMLMIEPE = NLGHKEIMJDB;
		if (PDNLPMPHINF)
		{
			robotListFilter.KMOBKFNJCGI(IMBDBDFDNLH: true);
		}
		return robotListFilter;
	}

	[CompilerGenerated]
	private void OABACMBBOCK()
	{
		if (gameObject != null)
		{
			OMBIDCBFHHL?.Invoke();
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(gameObject);
			KCNALCBOMGF.GECMKPDIOKH.JNIFOMPDPED = null;
		}
		Singleton<BOKKNKBDPAP>.Instance.FPNPPHIPMGF(JLDANEKNAAH: true);
	}

	private Toggle ADHKKLOPDIM(string LOFOELMBDBM, Transform NMMILDIJDLE, UnityAction<bool> NLGHKEIMJDB, string HJANMMINPGN = null)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(MKEJGNEKIEE, NMMILDIJDLE, worldPositionStays: false);
		BJELBPNBMGF.HFDJAMHIMAA<Text>(gameObject.transform, "Root/GrpText/Text_Name").text = LOFOELMBDBM;
		Toggle component = gameObject.GetComponent<Toggle>();
		component.onValueChanged.AddListener(NLGHKEIMJDB);
		if (HJANMMINPGN != null)
		{
			gameObject.transform.Find("Root/GrpText/Trans_GrpElement").gameObject.SetActive(value: true);
			BJELBPNBMGF.HFDJAMHIMAA<Image>(gameObject.transform, "Root/GrpText/Trans_GrpElement/Img_Element").sprite = APCFNMEIDEM.FFHGFODGADD(HJANMMINPGN);
		}
		return component;
	}

	private void GLMIFBAMJDB(int IMBDBDFDNLH, bool JNFINIOCLBP)
	{
	}

	public void BPHBIAIINGJ(Action EKKHGACDHMG)
	{
		KFOGENJJNJO = EKKHGACDHMG;
	}

	private void EOGOLICEBPL()
	{
		_ = AEFGDHIPLCB;
		AEFGDHIPLCB = true;
	}

	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.Escape))
		{
			MIJLHLPJHGP();
		}
	}

	public static bool DBLJBCCAKIG(int FEEFMPNHIOM)
	{
		return true;
	}

	private void EJHHCALNJJC(int IMBDBDFDNLH, bool JNFINIOCLBP)
	{
		EOGOLICEBPL();
		if (IMBDBDFDNLH == 0)
		{
			if (JNFINIOCLBP)
			{
				PLLHDKNHBGL = 0;
				AFKLEACDDFO(IGAHPKOLDNJ.get_Item(4), IMBDBDFDNLH: false);
				AFKLEACDDFO(IGAHPKOLDNJ.get_Item(5), IMBDBDFDNLH: false);
			}
		}
		else
		{
			BFGEOJCDCFD(ref PLLHDKNHBGL, IMBDBDFDNLH, JNFINIOCLBP);
			if (JNFINIOCLBP && NEIGHNDNDKE(PLLHDKNHBGL, 4) && NEIGHNDNDKE(PLLHDKNHBGL, 5))
			{
				PLLHDKNHBGL = 0;
			}
		}
		AFKLEACDDFO(IGAHPKOLDNJ.get_Item(0), PLLHDKNHBGL == 0);
	}

	public static bool PHHLEFBDJLL(int LLHOLOLDGHL)
	{
		if (PLLHDKNHBGL != 0)
		{
			return NEIGHNDNDKE(PLLHDKNHBGL, LLHOLOLDGHL);
		}
		return true;
	}

	private unsafe void BFGEOJCDCFD(ref int BCDLGENOHEG, int JFDBEBMJNEE, bool IMBDBDFDNLH)
	{
		//IL_0018: Expected F4, but got I4
		//IL_000f: Invalid comparison between F8 and I4
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			if (/*Error near IL_0007: Stack underflow*/ > /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0009: Stack underflow*/ < /*Error near IL_0009: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_000b: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			*(_003F*)(nint)/*Error near IL_000c: Stack underflow*/ = /*Error near IL_000c: Stack underflow*/;
			*(_003F*)(nint)/*Error near IL_000d: Stack underflow*/ = /*Error near IL_000d: Stack underflow*/;
			if ((double)/*Error near IL_000e: Stack underflow*/ != 5.0)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0011: Invalid field token*/;
		}
		*(float*)(nint)/*Error near IL_0018: Stack underflow*/ = (int)/*Error near IL_0017: Stack underflow*/;
		*(_003F*)(nint)/*Error near IL_0019: Stack underflow*/ = /*Error near IL_0019: Stack underflow*/;
		_ = -(sbyte)/*Error near IL_001a: Stack underflow*/;
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public static int ONEOGOILPAH()
	{
		return KOHGIJDNPJI;
	}
}
