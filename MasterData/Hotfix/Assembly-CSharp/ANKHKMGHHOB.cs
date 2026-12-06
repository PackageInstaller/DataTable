using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;

public static class ANKHKMGHHOB
{
	public enum JJPPFNCJNIA
	{
		Storage,
		Quest,
		Common,
		RepairSuccess,
		Compare
	}

	public class HAMFMEHIKFN
	{
		public Transform NGIAFEBEBLH;

		public NJEDNGHNLKB ICEEOKIEEPA;

		public int FNABKCDNAAD;

		public HJIDLMLOJGF BLPHELPGJIA;

		public bool PNPCMCMCBEJ;

		public float JCJJLNCJPBK;

		public HAMFMEHIKFN()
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

	private static ScrollListChild BNOPLPPELDK;

	private static ScrollListChild OLFODPKFLCK;

	private static JJPPFNCJNIA LEPHBKOPPBO;

	private static Transform PLKMEDALMCG;

	public static HAMFMEHIKFN LNEOFMABEAM;

	private const string OGPKNJJKMAN = "ES/Props/ESPropsItem.prefab";

	private const string JKDAANMMGEM = "ESPropsItem";

	private static CBCLKFGOEII APNEHHDNHJH;

	private static DPGGMDJGCNH FIDJJGNNCHJ;

	private static GameObject HFFNEAIIELI;

	private static Canvas JBFHBPDKADP;

	private static Canvas FJDGEOHJNOA;

	[CompilerGenerated]
	private static Transform GJBPAADDPHI__BackingField;

	public static Transform DIMJIHKDHNO
	{
		[CompilerGenerated]
		get
		{
			return GJBPAADDPHI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GJBPAADDPHI__BackingField = value;
		}
	}

	public static void LMDHJMPJMGJ()
	{
		DPGGMDJGCNH.NGNBONFJDOP.ONEPOFDOPDA(FIDJJGNNCHJ);
		CBCLKFGOEII.BFKCFDMPDIA.ONEPOFDOPDA();
	}

	private static void LHDJEGBKJIN(uint FMHCPAGHDFD, Func<BCIDMEPMAIE, uint> JKHGACPNEMP)
	{
		if (FMHCPAGHDFD == 0 || JKHGACPNEMP == null)
		{
			return;
		}
		BCIDMEPMAIE dataById = LKPKEOCIFAI.FILDPFFGOPC.GetDataById(FMHCPAGHDFD, ignoreEmpty: true);
		if (dataById != null)
		{
			uint num = JKHGACPNEMP(dataById);
			if (num != 0)
			{
				CGBMGEDJEOK.GIHGGCIHBLK((int)num);
			}
		}
	}

	public static void INOHKOKCDFB(Transform IIOABMACGMK, JJPPFNCJNIA GDKMOCDCIAP, ScrollListChild KKNLGNNGOJA, Transform KFBGCANHFKF = null)
	{
		BNOPLPPELDK = ILIOKAIFBCJ(IIOABMACGMK);
		OLFODPKFLCK = KKNLGNNGOJA;
		LEPHBKOPPBO = GDKMOCDCIAP;
		PLKMEDALMCG = KFBGCANHFKF;
	}

	public static void IPONLHLDGPD(uint FMHCPAGHDFD)
	{
		LHDJEGBKJIN(FMHCPAGHDFD, (BCIDMEPMAIE cfg) => cfg.JPMMILICPHG);
	}

	private static int HGICLGBIBGO(Transform FHJLFIAIPJI)
	{
		int num = 0;
		Canvas componentInParent = FHJLFIAIPJI.GetComponentInParent<Canvas>();
		if (componentInParent != null)
		{
			num = componentInParent.rootCanvas.sortingOrder;
		}
		Canvas[] componentsInChildren = FHJLFIAIPJI.GetComponentsInChildren<Canvas>(includeInactive: false);
		foreach (Canvas canvas in componentsInChildren)
		{
			if (!(canvas == null) && (!(HFFNEAIIELI != null) || !(canvas.gameObject == HFFNEAIIELI)) && (!(JBFHBPDKADP != null) || !(canvas == JBFHBPDKADP)) && (canvas.overrideSorting || canvas.isRootCanvas) && canvas.sortingOrder > num)
			{
				num = canvas.sortingOrder;
			}
		}
		return num;
	}

	public static void MLBDIJOEAFN(uint FMHCPAGHDFD)
	{
		LHDJEGBKJIN(FMHCPAGHDFD, (BCIDMEPMAIE cfg) => cfg.NFBBBBHICIN);
	}

	public static void ONCMPCMKHKE()
	{
		DPGGMDJGCNH.NGNBONFJDOP.AAEBMKKMFAG();
		CBCLKFGOEII.BFKCFDMPDIA.AAEBMKKMFAG();
		APNEHHDNHJH?.OBBAHOMKLNP();
		FIDJJGNNCHJ?.AGHHMENBCAK(IDJOLHPECMD: false);
		APNEHHDNHJH = null;
		FIDJJGNNCHJ = null;
		LAHMHDINGOE();
		AMAJMCGADIJ();
	}

	private static void LGOKCEAAEEB(Transform JIFFJKLOPGP, int CJGPGBEDFBF)
	{
		Canvas canvas = JIFFJKLOPGP.GetComponent<Canvas>();
		if (canvas == null)
		{
			canvas = JIFFJKLOPGP.gameObject.AddComponent<Canvas>();
		}
		canvas.overrideSorting = true;
		canvas.sortingOrder = CJGPGBEDFBF;
		JIFFJKLOPGP.gameObject.GGIKAPJFCNL<GraphicRaycaster>();
		JBFHBPDKADP = canvas;
	}

	public static void FOFEFOGPLAP(uint FMHCPAGHDFD)
	{
		LHDJEGBKJIN(FMHCPAGHDFD, (BCIDMEPMAIE cfg) => cfg.ONBLMBBMPLD);
	}

	public static void AMAJMCGADIJ()
	{
		KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = ((Singleton<KOOODOBOGBA>.Instance != null) ? Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL() : null);
		DIMJIHKDHNO = ((mCCHHLJGDBF != null && mCCHHLJGDBF.MLLNNPOCEDM != null) ? mCCHHLJGDBF.MLLNNPOCEDM.transform : null);
		HFAMHCDKDCD();
		if (APNEHHDNHJH != null && APNEHHDNHJH.IIOABMACGMK == null)
		{
			APNEHHDNHJH = null;
		}
		Transform transform = ((APNEHHDNHJH != null) ? APNEHHDNHJH.IIOABMACGMK : null);
		KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF2 = ((Singleton<KOOODOBOGBA>.Instance != null) ? Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL() : null);
		if (APNEHHDNHJH != null && APNEHHDNHJH.CLBCBMHCDLA() && LEPHBKOPPBO != JJPPFNCJNIA.Compare && mCCHHLJGDBF2 != null && mCCHHLJGDBF2.MLLNNPOCEDM != null && mCCHHLJGDBF2.LLODOHKONNJ.CCPPPGHAEBJ != typeof(BMPCFFFHKGM) && transform != null && transform.gameObject.activeInHierarchy && transform.IsChildOf(mCCHHLJGDBF2.MLLNNPOCEDM.transform))
		{
			LPOBAKNPLIF(mCCHHLJGDBF2.MLLNNPOCEDM.transform, transform);
		}
	}

	public static void BNDMOMPFKNB(uint FMHCPAGHDFD)
	{
		LHDJEGBKJIN(FMHCPAGHDFD, (BCIDMEPMAIE cfg) => cfg.LPCPGKDEKFB);
	}

	public static void CFJINNKOLEE(uint FMHCPAGHDFD)
	{
		LHDJEGBKJIN(FMHCPAGHDFD, (BCIDMEPMAIE cfg) => cfg.DPNNLHEOGGL);
	}

	public static void JBJIFDFCKBA(uint FMHCPAGHDFD)
	{
		LHDJEGBKJIN(FMHCPAGHDFD, (BCIDMEPMAIE cfg) => cfg.HOPHEDCGGAK);
	}

	public static bool KCEEHPEACBD()
	{
		return BNOPLPPELDK != null;
	}

	private static void LPOBAKNPLIF(Transform FHJLFIAIPJI, Transform JIFFJKLOPGP)
	{
		if (HFFNEAIIELI == null)
		{
			GameObject gameObject = new GameObject("ESDetailOutsideBlocker", typeof(RectTransform));
			Image image = gameObject.AddComponent<Image>();
			image.color = new Color(0f, 0f, 0f, 0f);
			image.raycastTarget = true;
			CanvasGroup canvasGroup = gameObject.AddComponent<CanvasGroup>();
			canvasGroup.ignoreParentGroups = true;
			canvasGroup.blocksRaycasts = true;
			HFFNEAIIELI = gameObject;
		}
		RectTransform rectTransform = (RectTransform)HFFNEAIIELI.transform;
		rectTransform.SetParent(FHJLFIAIPJI, worldPositionStays: false);
		rectTransform.anchorMin = Vector2.zero;
		rectTransform.anchorMax = Vector2.one;
		rectTransform.offsetMin = Vector2.zero;
		rectTransform.offsetMax = Vector2.zero;
		rectTransform.localScale = Vector3.one;
		rectTransform.SetAsLastSibling();
		HFFNEAIIELI.SetActive(value: true);
		int num = HGICLGBIBGO(FHJLFIAIPJI);
		FJDGEOHJNOA = HFFNEAIIELI.GGIKAPJFCNL<Canvas>();
		FJDGEOHJNOA.overrideSorting = true;
		FJDGEOHJNOA.sortingOrder = num + 1;
		HFFNEAIIELI.GGIKAPJFCNL<GraphicRaycaster>();
		LGOKCEAAEEB(JIFFJKLOPGP, num + 2);
	}

	public static void MPPHCNHDIFH(Transform NGIAFEBEBLH, uint KOKKEMABOMA, int CCFNJIAIHMB = 0)
	{
		if (NGIAFEBEBLH == null || KOKKEMABOMA == 0)
		{
			return;
		}
		JJPPFNCJNIA lEPHBKOPPBO = LEPHBKOPPBO;
		LEPHBKOPPBO = JJPPFNCJNIA.Common;
		try
		{
			HPLJKFPDDLE(new HAMFMEHIKFN
			{
				NGIAFEBEBLH = NGIAFEBEBLH,
				ICEEOKIEEPA = new NJEDNGHNLKB
				{
					LPPNHNIELOA = KOKKEMABOMA,
					PLOJGEPEHHL = CCFNJIAIHMB
				}
			});
		}
		finally
		{
			LEPHBKOPPBO = lEPHBKOPPBO;
		}
	}

	public static void ILNFJEDMEOL(uint FMHCPAGHDFD)
	{
		LHDJEGBKJIN(FMHCPAGHDFD, (BCIDMEPMAIE cfg) => cfg.FJEDODFHKPJ);
	}

	public static bool BDHCINAJDOI(RectTransform ODKMBEEDKME)
	{
		if (RectTransformUtility.ScreenPointToLocalPointInRectangle(ODKMBEEDKME, Input.mousePosition, Singleton<KOOODOBOGBA>.Instance.MGMHNNGBGMA, out var localPoint) && ODKMBEEDKME.rect.Contains(localPoint))
		{
			return true;
		}
		return false;
	}

	public static void LAHMHDINGOE()
	{
		LNEOFMABEAM = null;
	}

	private static void HFAMHCDKDCD()
	{
		if (HFFNEAIIELI != null)
		{
			HFFNEAIIELI.SetActive(value: false);
		}
		if (JBFHBPDKADP != null)
		{
			JBFHBPDKADP.overrideSorting = false;
			JBFHBPDKADP = null;
		}
	}

	public static void HPLJKFPDDLE(HAMFMEHIKFN OIAPNLFMIFI)
	{
		if (BNOPLPPELDK == null)
		{
			LoggerHelper.Error("currentSLCforDetail is null, please execute SetEsItemDetailContext first");
			return;
		}
		LNEOFMABEAM = OIAPNLFMIFI;
		if (OIAPNLFMIFI == null || OIAPNLFMIFI.NGIAFEBEBLH == null)
		{
			LoggerHelper.Error("SelectItemParam is null or selectedTrans is null");
			return;
		}
		try
		{
			if (BNOPLPPELDK.transform.childCount == 0)
			{
				BNOPLPPELDK.GHHMGPGKEBD();
			}
			CBCLKFGOEII cBCLKFGOEII = new CBCLKFGOEII(BNOPLPPELDK.transform.GetChild(0));
			DPGGMDJGCNH dPGGMDJGCNH = null;
			bool flag = MHJIIPMGNOD.KKGLIFKBFLI() == 1 && OLFODPKFLCK != null && GameRoot.Instance.AdapterPlatform == JNPNBDMGFKB.JEJPLLIPMBJ.Mobile && LEPHBKOPPBO != JJPPFNCJNIA.Common && !OIAPNLFMIFI.PNPCMCMCBEJ;
			bool flag2 = OLFODPKFLCK != null && OLFODPKFLCK.transform.childCount > 0 && OLFODPKFLCK.transform.GetChild(0).gameObject.activeSelf;
			bool flag3 = flag & flag2;
			if ((bool)OLFODPKFLCK)
			{
				if (OLFODPKFLCK.transform.childCount == 0)
				{
					OLFODPKFLCK.GHHMGPGKEBD();
				}
				dPGGMDJGCNH = new DPGGMDJGCNH(OLFODPKFLCK.transform.GetChild(0));
				if (dPGGMDJGCNH != null)
				{
					OLFODPKFLCK.EJIOKCJNFOL(JMIBAFKJDJF: true);
					if (flag3)
					{
						dPGGMDJGCNH.BFGDLCJNHGK(OIAPNLFMIFI.ICEEOKIEEPA, OIAPNLFMIFI.BLPHELPGJIA, (uint)OIAPNLFMIFI.FNABKCDNAAD, LEPHBKOPPBO, cBCLKFGOEII);
					}
					else
					{
						dPGGMDJGCNH.AGHHMENBCAK(flag);
						dPGGMDJGCNH.PKBKGFGNFBL(OIAPNLFMIFI.ICEEOKIEEPA, OIAPNLFMIFI.BLPHELPGJIA, (uint)OIAPNLFMIFI.FNABKCDNAAD, LEPHBKOPPBO, cBCLKFGOEII);
					}
				}
			}
			APNEHHDNHJH = cBCLKFGOEII;
			FIDJJGNNCHJ = dPGGMDJGCNH;
			if (cBCLKFGOEII != null)
			{
				BNOPLPPELDK.EJIOKCJNFOL(JMIBAFKJDJF: true);
				cBCLKFGOEII.AGHHMENBCAK(IDJOLHPECMD: true);
				Transform kIIMLDBHIII = ((PLKMEDALMCG != null) ? PLKMEDALMCG : OIAPNLFMIFI.NGIAFEBEBLH);
				cBCLKFGOEII.PKBKGFGNFBL(OIAPNLFMIFI.ICEEOKIEEPA, OIAPNLFMIFI.BLPHELPGJIA, (uint)OIAPNLFMIFI.FNABKCDNAAD, LEPHBKOPPBO, kIIMLDBHIII, IBKGIMEHCIL: false, dPGGMDJGCNH, OIAPNLFMIFI.PNPCMCMCBEJ);
				cBCLKFGOEII.AGHHMENBCAK(!flag);
			}
			DPGGMDJGCNH.NGNBONFJDOP.AAEBMKKMFAG();
			CBCLKFGOEII.BFKCFDMPDIA.AAEBMKKMFAG();
			AMAJMCGADIJ();
			Singleton<MessageSystemEx>.Instance.SendMessage(43001u, null);
		}
		catch (Exception arg)
		{
			LoggerHelper.Error($"SelectItem failed, exception: {arg}");
		}
	}

	public static ScrollListChild ILIOKAIFBCJ(Transform NMMILDIJDLE)
	{
		if (NMMILDIJDLE == null)
		{
			return null;
		}
		for (int i = 0; i < NMMILDIJDLE.childCount; i++)
		{
			Transform child = NMMILDIJDLE.GetChild(i);
			if (!(child.name != "ESPropsItem"))
			{
				ScrollListChild component = child.GetComponent<ScrollListChild>();
				if (component != null)
				{
					return component;
				}
			}
		}
		GameObject gameObject = Singleton<JIHMNDGPNMF>.Instance.DJHPNDJKPND("ES/Props/ESPropsItem.prefab", NMMILDIJDLE);
		if (gameObject == null)
		{
			return null;
		}
		gameObject.name = "ESPropsItem";
		gameObject.transform.SetAsLastSibling();
		return gameObject.GetComponent<ScrollListChild>();
	}

	public static DPGGMDJGCNH MDAEBJLIMNH()
	{
		return FIDJJGNNCHJ;
	}
}
