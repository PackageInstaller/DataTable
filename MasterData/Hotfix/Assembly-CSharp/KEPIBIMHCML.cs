using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class KEPIBIMHCML
{
	private enum ILKALJAADHC
	{
		Left,
		Down,
		Right,
		Up
	}

	public class AKALGKLJLEO
	{
		[CompilerGenerated]
		private IBLDPOHLPNP BGPIJPNFOOH__BackingField;

		[CompilerGenerated]
		private Vector2 FMIGJJIAICE__BackingField;

		[CompilerGenerated]
		private Vector2 LOAGOLMELJJ__BackingField;

		[CompilerGenerated]
		private int OMPBHFAFGFB__BackingField;

		[CompilerGenerated]
		private int EANKMBDEFIH__BackingField;

		[CompilerGenerated]
		private bool IFLPGPOBFHO__BackingField;

		[CompilerGenerated]
		private List<Vector4> BENCPDLPFIA__BackingField;

		[CompilerGenerated]
		private RectTransform BOIBOINOOFK__BackingField;

		[CompilerGenerated]
		private StickerWall GMGCIFBDEKL__BackingField;

		[CompilerGenerated]
		private Action<Transform> APKOHPLDNEC__BackingField;

		public IBLDPOHLPNP GPMOMHMKOAA
		{
			[CompilerGenerated]
			get
			{
				return BGPIJPNFOOH__BackingField;
			}
			[CompilerGenerated]
			set
			{
				BGPIJPNFOOH__BackingField = value;
			}
		}

		public Vector2 BGEJNLCOECM
		{
			[CompilerGenerated]
			get
			{
				return FMIGJJIAICE__BackingField;
			}
			[CompilerGenerated]
			set
			{
				FMIGJJIAICE__BackingField = value;
			}
		}

		public Vector2 BDLCFMBLHMN
		{
			[CompilerGenerated]
			get
			{
				return LOAGOLMELJJ__BackingField;
			}
			[CompilerGenerated]
			set
			{
				LOAGOLMELJJ__BackingField = value;
			}
		}

		public int HBGMFPIEBEO
		{
			[CompilerGenerated]
			get
			{
				return OMPBHFAFGFB__BackingField;
			}
			[CompilerGenerated]
			set
			{
				OMPBHFAFGFB__BackingField = value;
			}
		}

		public int EIDIBPDDAPG
		{
			[CompilerGenerated]
			get
			{
				return EANKMBDEFIH__BackingField;
			}
			[CompilerGenerated]
			set
			{
				EANKMBDEFIH__BackingField = value;
			}
		}

		public bool FBEGCMMLNEF
		{
			[CompilerGenerated]
			get
			{
				return IFLPGPOBFHO__BackingField;
			}
			[CompilerGenerated]
			set
			{
				IFLPGPOBFHO__BackingField = value;
			}
		}

		public List<Vector4> JLJKNOEBJDD
		{
			[CompilerGenerated]
			get
			{
				return BENCPDLPFIA__BackingField;
			}
			[CompilerGenerated]
			set
			{
				BENCPDLPFIA__BackingField = value;
			}
		}

		public RectTransform HEAHOBHLNAP
		{
			[CompilerGenerated]
			get
			{
				return BOIBOINOOFK__BackingField;
			}
			[CompilerGenerated]
			set
			{
				BOIBOINOOFK__BackingField = value;
			}
		}

		public StickerWall OINIGOKEKHL
		{
			[CompilerGenerated]
			get
			{
				return GMGCIFBDEKL__BackingField;
			}
			[CompilerGenerated]
			set
			{
				GMGCIFBDEKL__BackingField = value;
			}
		}

		public Action<Transform> GKBBHMFOLNH
		{
			[CompilerGenerated]
			get
			{
				return APKOHPLDNEC__BackingField;
			}
			[CompilerGenerated]
			set
			{
				APKOHPLDNEC__BackingField = value;
			}
		}

		public AKALGKLJLEO()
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

	private readonly Vector2 EEKJDMBFNGK;

	private readonly Vector2 CHPINOELJOK;

	private readonly int FAMOEBKFMIF;

	private readonly int EIHNINPMFAJ;

	private bool KCGAMAGILMP;

	private StickerWall GJFAMFFNEFE;

	private RectTransform KDBFOPILAGM;

	[CompilerGenerated]
	private StickerClickDragItem DGJGMIFKFDE__BackingField;

	[CompilerGenerated]
	private LobbyTouchPad GPOLDEMAAIG__BackingField;

	private Stack<StickerClickDragItem> EENAHGCAPMB = new Stack<StickerClickDragItem>();

	private readonly List<int> IDFOCGBAMBA = new List<int>();

	private IBLDPOHLPNP PEAOMIAIDGO;

	private LGBNLLLNHFI ABHOBJLOBJN;

	private Vector3 KMNIIDMKDME;

	private IDEHOABKLNI FMOGOADGAGB;

	private Action<List<int>, bool> FNBDIAGJHFO;

	private Action<StickerClickDragItem> EMFBKANMKMB;

	private Func<int, EPFKIBBIEGH> OBNHGHEIHDD;

	private Func<int, uint> GLEDPEHMEKJ;

	private Camera BPHPJHHCJBA;

	[CompilerGenerated]
	private bool LGOOIMBHLNC__BackingField;

	[CompilerGenerated]
	private bool GACKIGILFOK__BackingField = true;

	private List<int> ALJNMCJHJFL = new List<int>();

	private readonly HashSet<uint> MMCFKPOFKNN = new HashSet<uint>();

	private readonly RaycastHit[] BLPLCHDGCKA = new RaycastHit[3];

	private Vector2 DIDPDBDHJFJ = new Vector2(124f, 124f);

	public Vector2 PLCBPNIOECB = new Vector2(1280f, 720f);

	private StickerClickDragItem PMEADNENLKA
	{
		[CompilerGenerated]
		get
		{
			return DGJGMIFKFDE__BackingField;
		}
		[CompilerGenerated]
		set
		{
			DGJGMIFKFDE__BackingField = value;
		}
	}

	private LobbyTouchPad EBKBJFPAMNB
	{
		[CompilerGenerated]
		get
		{
			return GPOLDEMAAIG__BackingField;
		}
		[CompilerGenerated]
		set
		{
			GPOLDEMAAIG__BackingField = value;
		}
	}

	public bool KIBOPFOIGMA
	{
		[CompilerGenerated]
		get
		{
			return LGOOIMBHLNC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LGOOIMBHLNC__BackingField = value;
		}
	}

	public bool MDJHNFDFDJD
	{
		[CompilerGenerated]
		get
		{
			return GACKIGILFOK__BackingField;
		}
		[CompilerGenerated]
		set
		{
			GACKIGILFOK__BackingField = value;
		}
	}

	public void ECDMOIJILLJ(StickerClickDragItem OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI == null)
		{
			return;
		}
		if (OIAPNLFMIFI.BKEDOBFKPHP && CKGOHEAIACG.FFFFOCIJAFN(OIAPNLFMIFI.IKFKMEDHPLI.PAPJDGEPNMB))
		{
			if (OIAPNLFMIFI.OKLIOBFOMNI)
			{
				Singleton<EFGLCGLPMEC>.Instance.DDMDDJAJIKN(OIAPNLFMIFI.GCOIMLPPGIH, OIAPNLFMIFI.FHIOIPCEOKC);
			}
			else
			{
				Singleton<EFGLCGLPMEC>.Instance.DDMDDJAJIKN(OIAPNLFMIFI.EEIHHPDOLBF);
			}
		}
		EENAHGCAPMB.BPHECINOEEH(OIAPNLFMIFI);
		GJFAMFFNEFE.AJHJEOPAFJD(OIAPNLFMIFI);
		BKFAADMNDOC();
	}

	public List<int> GGDMELOKNON(List<int> ABDKGCIHPBL, uint FGCMPAFPBJP, uint KLCPEBDGJAM)
	{
		return ABHOBJLOBJN.PGMNLMEMBFG(ABDKGCIHPBL, FGCMPAFPBJP, KLCPEBDGJAM);
	}

	private void IIENPFFHKPB(uint JKGKBGCPPDN, uint KLCPEBDGJAM)
	{
		float num = EEKJDMBFNGK.x * 3f + CHPINOELJOK.x * 2f;
		float num2 = EEKJDMBFNGK.x * (float)JKGKBGCPPDN + CHPINOELJOK.x * (float)(JKGKBGCPPDN - 1);
		float num3 = EEKJDMBFNGK.y * (float)KLCPEBDGJAM + CHPINOELJOK.y * (float)(KLCPEBDGJAM - 1);
		Vector2 vector = new Vector2(num2 / num * DIDPDBDHJFJ.x, num3 / num * DIDPDBDHJFJ.y);
		CanvasScaler componentInParent = PEAOMIAIDGO.IIOABMACGMK.GetComponentInParent<CanvasScaler>();
		float num4 = ELBNFKCLOPH(componentInParent);
		PEAOMIAIDGO.IIOABMACGMK.localScale = Vector3.one / num4;
		PEAOMIAIDGO.IIOABMACGMK.AJCPPGBMDJO().sizeDelta = vector * FMOGOADGAGB.MMKHDCDGAFJ();
	}

	private void OJFFGLICJNG(PointerEventData DMLAAAJAFLL, Vector3 GPAMMKPMLML)
	{
		if (!MDJHNFDFDJD)
		{
			return;
		}
		FMOGOADGAGB.KOLCBCMFNIL(EKPLKIGMJEJ: false);
		if (GFInput.touchCount >= 2)
		{
			return;
		}
		Ray ray = Camera.main.ScreenPointToRay(GPAMMKPMLML);
		Array.Clear(BLPLCHDGCKA, 0, BLPLCHDGCKA.Length);
		EBKBJFPAMNB = null;
		Physics.RaycastNonAlloc(ray, BLPLCHDGCKA, 1000f, (1 << KBEBLHEANKM.KPDAGMPMJAM) | (1 << KBEBLHEANKM.FPNKAKCJJOI));
		if (DMLAAAJAFLL.selectedObject != null)
		{
			StickerClickDragItem component = DMLAAAJAFLL.selectedObject.transform.GetComponent<StickerClickDragItem>();
			if (component != null)
			{
				if (!EAOAKNABEEA(component))
				{
					PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(CKGOHEAIACG.HDEIANKJOOA(component.IKFKMEDHPLI.PAPJDGEPNMB)));
					BKFAADMNDOC();
					return;
				}
				FMOGOADGAGB.KOLCBCMFNIL(EKPLKIGMJEJ: true);
				PMEADNENLKA = OOOHECLGIAG(component);
				ABDEDGLFGDJ(PMEADNENLKA, PCGHBCONJFN: false);
				PMEADNENLKA.KJKHOEOBEPE(JLDANEKNAAH: false);
				return;
			}
		}
		RaycastHit[] bLPLCHDGCKA = BLPLCHDGCKA;
		for (int i = 0; i < bLPLCHDGCKA.Length; i++)
		{
			RaycastHit raycastHit = bLPLCHDGCKA[i];
			if (raycastHit.transform != null && PMEADNENLKA != null)
			{
				StickerClickDragItem componentInParent = raycastHit.transform.GetComponentInParent<StickerClickDragItem>();
				if (componentInParent != null && componentInParent.FHIOIPCEOKC == PMEADNENLKA.FHIOIPCEOKC)
				{
					FMOGOADGAGB.KOLCBCMFNIL(EKPLKIGMJEJ: true);
					return;
				}
			}
		}
		EBKBJFPAMNB = KDBFOPILAGM.GetComponent<LobbyTouchPad>();
		BKFAADMNDOC();
	}

	private float ELBNFKCLOPH(CanvasScaler NAOFFJMBLPH)
	{
		if (NAOFFJMBLPH == null)
		{
			return 1f;
		}
		Canvas component = NAOFFJMBLPH.GetComponent<Canvas>();
		if (component == null)
		{
			return 1f;
		}
		float num = KJELDEFANIC(component, NAOFFJMBLPH, PLCBPNIOECB.x, PLCBPNIOECB.y, PLCBPNIOECB);
		return KJELDEFANIC(component, NAOFFJMBLPH, Screen.width, Screen.height, NAOFFJMBLPH.referenceResolution) / num;
	}

	private StickerClickDragItem OOOHECLGIAG(StickerClickDragItem NFKHJLMDJOF)
	{
		if (NFKHJLMDJOF != null)
		{
			if (!NFKHJLMDJOF.BKEDOBFKPHP)
			{
				uint fODFCDFMHCG = (NFKHJLMDJOF.OKLIOBFOMNI ? NFKHJLMDJOF.FHIOIPCEOKC : 0u);
				NFKHJLMDJOF = GJFAMFFNEFE.PFLJANHLFAG(NFKHJLMDJOF.IKFKMEDHPLI, KCGAMAGILMP, ILGNDEALOFO: true, fODFCDFMHCG);
			}
			return NFKHJLMDJOF;
		}
		return null;
	}

	public void IPAOFNFIJCD(StickerClickDragItem OIAPNLFMIFI)
	{
		StickerClickDragItem stickerClickDragItem = null;
		if (!OIAPNLFMIFI.BKEDOBFKPHP)
		{
			if (EENAHGCAPMB.Count > 0)
			{
				stickerClickDragItem = EENAHGCAPMB.Peek();
			}
		}
		else
		{
			stickerClickDragItem = OIAPNLFMIFI;
		}
		if (EENAHGCAPMB == null)
		{
			ECDMOIJILLJ(OIAPNLFMIFI);
			return;
		}
		List<int> iHMOBEAKNFI = GJFAMFFNEFE.JNJGIJOGCCP(stickerClickDragItem.transform.localPosition, OIAPNLFMIFI);
		List<int> list = JJJCKEMBHEO(iHMOBEAKNFI, PMEADNENLKA.KIOGICOKJEK);
		if (list.Count == 0)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(801813));
			return;
		}
		PMEADNENLKA = GJFAMFFNEFE.PFLJANHLFAG(OIAPNLFMIFI, KCGAMAGILMP);
		PMEADNENLKA.MCLOAIMNGJG();
		Vector3 localPosition = GJFAMFFNEFE.CMBOJGCHEPD(list);
		PMEADNENLKA.transform.localPosition = localPosition;
		ABDEDGLFGDJ(PMEADNENLKA, PCGHBCONJFN: true);
		FNBDIAGJHFO?.Invoke(list, arg2: true);
		if (!CPLNFMGKLKP(OIAPNLFMIFI.gameObject, Camera.main))
		{
			FMOGOADGAGB.CEDGMMGKKFF(OIAPNLFMIFI.transform);
			LANGMLAEKCF();
		}
	}

	private void DIMGOAMAOJD(List<int> GMBBJIGDKEA)
	{
		Vector3 localPosition = GJFAMFFNEFE.CMBOJGCHEPD(GMBBJIGDKEA);
		PMEADNENLKA.transform.localPosition = localPosition;
		PMEADNENLKA.KJKHOEOBEPE(JLDANEKNAAH: true);
		ABDEDGLFGDJ(PMEADNENLKA, PCGHBCONJFN: true);
		if (!PMEADNENLKA.BKEDOBFKPHP && CKGOHEAIACG.FFFFOCIJAFN(PMEADNENLKA.IKFKMEDHPLI.PAPJDGEPNMB))
		{
			if (PMEADNENLKA.OKLIOBFOMNI)
			{
				Singleton<EFGLCGLPMEC>.Instance.JOIJPDBHEMC(PMEADNENLKA.GCOIMLPPGIH, PMEADNENLKA.FHIOIPCEOKC);
			}
			else
			{
				Singleton<EFGLCGLPMEC>.Instance.JOIJPDBHEMC(PMEADNENLKA.EEIHHPDOLBF);
			}
		}
		FNBDIAGJHFO?.Invoke(GMBBJIGDKEA, arg2: true);
		PMEADNENLKA.MCLOAIMNGJG();
		OBBKCNNKGAB();
	}

	private void OBBKCNNKGAB()
	{
		if (PMEADNENLKA != null)
		{
			int siblingIndex = PMEADNENLKA.transform.GetSiblingIndex();
			PMEADNENLKA.transform.localPosition = PMEADNENLKA.transform.localPosition.NPJBGKIHKBB(StickerWall._dragItemPosZStart + (float)siblingIndex * StickerWall._dragItemPosZSpace);
		}
	}

	public void GCOIBHGFMOC()
	{
		MDJHNFDFDJD = false;
	}

	private void MHFAEFGINLG(PointerEventData DMLAAAJAFLL, Vector3 GPAMMKPMLML)
	{
		if (!MDJHNFDFDJD)
		{
			return;
		}
		if (GFInput.touchCount >= 2)
		{
			BKFAADMNDOC();
			return;
		}
		if (PMEADNENLKA != null && DMLAAAJAFLL.selectedObject != null)
		{
			StickerClickDragItem component = DMLAAAJAFLL.selectedObject.transform.GetComponent<StickerClickDragItem>();
			if (component != null && !component.BKEDOBFKPHP)
			{
				OJOJMMIGJFB(component);
				return;
			}
		}
		RaycastHit[] bLPLCHDGCKA = BLPLCHDGCKA;
		for (int i = 0; i < bLPLCHDGCKA.Length; i++)
		{
			RaycastHit raycastHit = bLPLCHDGCKA[i];
			if (raycastHit.transform != null)
			{
				StickerClickDragItem componentInParent = raycastHit.transform.GetComponentInParent<StickerClickDragItem>();
				if (componentInParent != null && Vector3.Distance(DMLAAAJAFLL.pressPosition, DMLAAAJAFLL.position) < 1f)
				{
					ABDEDGLFGDJ(componentInParent, PCGHBCONJFN: true);
					break;
				}
			}
		}
	}

	private bool BDAAGDJAHKE(List<int> CJGGMGEDAPJ, uint JKGKBGCPPDN, uint KLCPEBDGJAM)
	{
		if (CJGGMGEDAPJ.Count != JKGKBGCPPDN * KLCPEBDGJAM)
		{
			return false;
		}
		foreach (int item in CJGGMGEDAPJ)
		{
			EPFKIBBIEGH ePFKIBBIEGH = OBNHGHEIHDD(item);
			if (ePFKIBBIEGH == EPFKIBBIEGH.Conflict && GLEDPEHMEKJ(item) != PMEADNENLKA.FHIOIPCEOKC)
			{
				return false;
			}
			if (ePFKIBBIEGH == EPFKIBBIEGH.Ban && GLEDPEHMEKJ(item) != PMEADNENLKA.FHIOIPCEOKC)
			{
				return false;
			}
			if (ePFKIBBIEGH == EPFKIBBIEGH.Occupied && GLEDPEHMEKJ(item) != PMEADNENLKA.FHIOIPCEOKC)
			{
				return false;
			}
		}
		return true;
	}

	public void POJBKOAOGJB()
	{
		bool flag = KIBOPFOIGMA;
		KIBOPFOIGMA = false;
		FMOGOADGAGB.KOLCBCMFNIL(EKPLKIGMJEJ: false);
		EBKBJFPAMNB = null;
		if (PMEADNENLKA != null)
		{
			if (!PMEADNENLKA.BKEDOBFKPHP)
			{
				FNBDIAGJHFO?.Invoke(new List<int>(), arg2: true);
				ECDMOIJILLJ(PMEADNENLKA);
			}
			else if (flag)
			{
				GLPOHFJHCKB(new List<int>());
			}
		}
		IDFOCGBAMBA.Clear();
		BKFAADMNDOC();
	}

	public void AGKCMHGFOHA(float LLKOLAIIBDB, StickerClickDragItem OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI != null)
		{
			OIAPNLFMIFI.LDDAGPILMGO(LLKOLAIIBDB);
		}
	}

	private Vector3 KDLJBOAALLO(Vector3 OPADFCOKLIM)
	{
		if (Physics.RaycastNonAlloc(Camera.main.ScreenPointToRay(OPADFCOKLIM), BLPLCHDGCKA, 1000f, 1 << KBEBLHEANKM.EPIMNDFOBJG) == 0)
		{
			return Vector3.zero;
		}
		return BLPLCHDGCKA[0].point;
	}

	private bool EAOAKNABEEA(StickerClickDragItem KNHOBHKONFC)
	{
		if (!Singleton<EFGLCGLPMEC>.Instance.FKOBAHKLGFP)
		{
			return false;
		}
		if (!KNHOBHKONFC.BKEDOBFKPHP && KNHOBHKONFC.IKFKMEDHPLI.PAPJDGEPNMB == 2)
		{
			int num = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(KNHOBHKONFC.IKFKMEDHPLI.IGODHGLMPKI, 0L);
			if (KNHOBHKONFC.OKLIOBFOMNI)
			{
				num = 1;
			}
			int num2 = Singleton<EFGLCGLPMEC>.Instance.HGFNDKCDHOL(KNHOBHKONFC.IKFKMEDHPLI.HGPIFEECAEE, KNHOBHKONFC.OKLIOBFOMNI ? KNHOBHKONFC.FHIOIPCEOKC : 0u);
			return num > num2;
		}
		if (!KNHOBHKONFC.BKEDOBFKPHP && KNHOBHKONFC.IKFKMEDHPLI.PAPJDGEPNMB == 3)
		{
			int num3 = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(KNHOBHKONFC.IKFKMEDHPLI.CICBJAGANKJ, 0L);
			int num4 = Singleton<EFGLCGLPMEC>.Instance.HGFNDKCDHOL(KNHOBHKONFC.IKFKMEDHPLI.HGPIFEECAEE);
			return num3 > num4;
		}
		return true;
	}

	private void OnDrag(PointerEventData DMLAAAJAFLL, Vector3 GPAMMKPMLML)
	{
		if (!MDJHNFDFDJD || !KIBOPFOIGMA || GFInput.touchCount >= 2 || EBKBJFPAMNB != null || PMEADNENLKA == null)
		{
			return;
		}
		PEAOMIAIDGO.AGHHMENBCAK(IDJOLHPECMD: true);
		PMEADNENLKA.KJKHOEOBEPE(JLDANEKNAAH: true);
		Vector3 position = KDLJBOAALLO(GPAMMKPMLML);
		PMEADNENLKA.transform.position = position;
		PMEADNENLKA.transform.localPosition = PMEADNENLKA.transform.localPosition.NPJBGKIHKBB(0.2f);
		LANGMLAEKCF();
		PEAOMIAIDGO.AMCIGPCBILG(MIDDKNKLIJC: true);
		List<int> list = GJFAMFFNEFE.JNJGIJOGCCP(PMEADNENLKA.transform.localPosition, PMEADNENLKA);
		if (list.Count == 0)
		{
			FNBDIAGJHFO?.Invoke(list, arg2: false);
			return;
		}
		if (list.Count != IDFOCGBAMBA.Count)
		{
			FNBDIAGJHFO?.Invoke(list, arg2: false);
		}
		foreach (int item in list)
		{
			if (!IDFOCGBAMBA.Contains(item))
			{
				FNBDIAGJHFO?.Invoke(list, arg2: false);
				break;
			}
		}
		IDFOCGBAMBA.Clear();
		IDFOCGBAMBA.AddRange(list);
	}

	public static bool CPLNFMGKLKP(GameObject BPNAMLNEDMJ, Camera NBKOHMKKJII)
	{
		if (BPNAMLNEDMJ == null || NBKOHMKKJII == null)
		{
			return false;
		}
		Renderer componentInChildren = BPNAMLNEDMJ.GetComponentInChildren<Renderer>();
		if (componentInChildren == null)
		{
			return false;
		}
		return GeometryUtility.TestPlanesAABB(GeometryUtility.CalculateFrustumPlanes(NBKOHMKKJII), componentInChildren.bounds);
	}

	private void CJFFHFJDNJJ()
	{
		if (MDJHNFDFDJD)
		{
			POJBKOAOGJB();
		}
	}

	public void LNHFOPEHOLL(float LLKOLAIIBDB, StickerClickDragItem OIAPNLFMIFI, List<int> GMBBJIGDKEA)
	{
		OIAPNLFMIFI.EOOHPGIEAPG(LLKOLAIIBDB);
		IIENPFFHKPB(OIAPNLFMIFI.KIOGICOKJEK, OIAPNLFMIFI.OKDGMCINKEF);
		Vector3 localPosition = GJFAMFFNEFE.CMBOJGCHEPD(GMBBJIGDKEA);
		PMEADNENLKA.transform.localPosition = localPosition;
		ABDEDGLFGDJ(PMEADNENLKA, PCGHBCONJFN: true);
	}

	private void DIHJNMIPNJM(PointerEventData DMLAAAJAFLL, Vector3 GPAMMKPMLML)
	{
		if (!MDJHNFDFDJD || !KIBOPFOIGMA)
		{
			return;
		}
		KIBOPFOIGMA = false;
		FMOGOADGAGB.KOLCBCMFNIL(EKPLKIGMJEJ: false);
		EBKBJFPAMNB = null;
		if (PMEADNENLKA == null)
		{
			return;
		}
		bool flag = EAOAKNABEEA(PMEADNENLKA);
		List<int> list = GJFAMFFNEFE.JNJGIJOGCCP(PMEADNENLKA.transform.localPosition, PMEADNENLKA);
		if (flag && list.Count > 0 && BDAAGDJAHKE(list, PMEADNENLKA.KIOGICOKJEK, PMEADNENLKA.OKDGMCINKEF))
		{
			DIMGOAMAOJD(list);
			return;
		}
		if (PMEADNENLKA.BKEDOBFKPHP)
		{
			if (FILALIMGNEO(list))
			{
				DLMDKLNPFKG(list);
			}
			else
			{
				GLPOHFJHCKB(list);
			}
			return;
		}
		if (!flag)
		{
			ICGIBJMKKJL.HCACLDKOOCC("没有道具");
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(CKGOHEAIACG.HDEIANKJOOA(PMEADNENLKA.IKFKMEDHPLI.PAPJDGEPNMB)));
		}
		FNBDIAGJHFO?.Invoke(new List<int>(), arg2: true);
		ECDMOIJILLJ(PMEADNENLKA);
	}

	public KEPIBIMHCML(AKALGKLJLEO OHOBGIGFMNL, IDEHOABKLNI IKHJIKDELOK)
	{
		KDBFOPILAGM = OHOBGIGFMNL.HEAHOBHLNAP;
		EEKJDMBFNGK = OHOBGIGFMNL.BGEJNLCOECM;
		CHPINOELJOK = OHOBGIGFMNL.BDLCFMBLHMN;
		FAMOEBKFMIF = OHOBGIGFMNL.HBGMFPIEBEO;
		EIHNINPMFAJ = OHOBGIGFMNL.EIDIBPDDAPG;
		KCGAMAGILMP = OHOBGIGFMNL.FBEGCMMLNEF;
		PEAOMIAIDGO = OHOBGIGFMNL.GPMOMHMKOAA;
		GJFAMFFNEFE = OHOBGIGFMNL.OINIGOKEKHL;
		FMOGOADGAGB = IKHJIKDELOK;
		BPHPJHHCJBA = KDBFOPILAGM.GetComponentInParent<Canvas>().worldCamera;
		if (ALJNMCJHJFL.Count == 0)
		{
			for (int i = 0; i < EIHNINPMFAJ; i++)
			{
				for (int j = 0; j < FAMOEBKFMIF; j++)
				{
					ALJNMCJHJFL.Add(i * FAMOEBKFMIF + j);
				}
			}
		}
		JMIONBPPCPP(IKHJIKDELOK);
	}

	public void BKFAADMNDOC()
	{
		PMEADNENLKA = null;
		EMFBKANMKMB?.Invoke(null);
		PEAOMIAIDGO?.AMCIGPCBILG();
		PEAOMIAIDGO?.AGHHMENBCAK(IDJOLHPECMD: false);
	}

	private void ABDEDGLFGDJ(StickerClickDragItem LLHNKPIPAOL, bool PCGHBCONJFN)
	{
		PMEADNENLKA = LLHNKPIPAOL;
		EMFBKANMKMB?.Invoke(PMEADNENLKA);
		LANGMLAEKCF();
		IIENPFFHKPB(PMEADNENLKA.KIOGICOKJEK, PMEADNENLKA.OKDGMCINKEF);
		if (EENAHGCAPMB.Contains(PMEADNENLKA))
		{
			EENAHGCAPMB.BPHECINOEEH(PMEADNENLKA);
		}
		EENAHGCAPMB.Push(PMEADNENLKA);
		PEAOMIAIDGO.AGHHMENBCAK(PCGHBCONJFN);
		if (PCGHBCONJFN)
		{
			PEAOMIAIDGO.KCNDDCGBCNK(PMEADNENLKA.IKFKMEDHPLI);
		}
		else
		{
			PEAOMIAIDGO.AMCIGPCBILG();
		}
	}

	private List<int> JJJCKEMBHEO(List<int> IHMOBEAKNFI, uint KFMMJOPGGOG, ILKALJAADHC MAFGBGEHLBJ = ILKALJAADHC.Right, bool MGMDEMPIMOJ = false)
	{
		int num = IHMOBEAKNFI.First();
		Vector2 hAACCAHJKFH = new Vector2(num / FAMOEBKFMIF, num % FAMOEBKFMIF);
		uint hMOOJCDFDGD = (uint)Mathf.Sqrt(IHMOBEAKNFI.Count);
		switch (MAFGBGEHLBJ)
		{
		case ILKALJAADHC.Left:
		{
			List<int> list = ABHOBJLOBJN.AFBNDPFANGP(hAACCAHJKFH, hMOOJCDFDGD, KFMMJOPGGOG, MGMDEMPIMOJ);
			if (list.Count == 0)
			{
				return JJJCKEMBHEO(IHMOBEAKNFI, KFMMJOPGGOG, ILKALJAADHC.Up, MGMDEMPIMOJ);
			}
			return list;
		}
		case ILKALJAADHC.Down:
		{
			List<int> list = ABHOBJLOBJN.KABMBGDPIAA(hAACCAHJKFH, hMOOJCDFDGD, KFMMJOPGGOG, MGMDEMPIMOJ);
			if (list.Count == 0)
			{
				return JJJCKEMBHEO(IHMOBEAKNFI, KFMMJOPGGOG, ILKALJAADHC.Left, MGMDEMPIMOJ);
			}
			return list;
		}
		case ILKALJAADHC.Right:
		{
			List<int> list = ABHOBJLOBJN.GDPIANMOMPL(hAACCAHJKFH, hMOOJCDFDGD, KFMMJOPGGOG, MGMDEMPIMOJ);
			if (list.Count == 0)
			{
				return JJJCKEMBHEO(IHMOBEAKNFI, KFMMJOPGGOG, ILKALJAADHC.Down, MGMDEMPIMOJ);
			}
			return list;
		}
		case ILKALJAADHC.Up:
		{
			List<int> list = ABHOBJLOBJN.OIIKNIOCOEI(hAACCAHJKFH, hMOOJCDFDGD, KFMMJOPGGOG, MGMDEMPIMOJ);
			_ = list.Count;
			return list;
		}
		default:
			return null;
		}
	}

	private float KJELDEFANIC(Canvas JAOOCHFJHGJ, CanvasScaler NAOFFJMBLPH, float FGFJOLCACLE, float IPOKJLIHCIO, Vector2 OLPFNENJJLB)
	{
		Camera worldCamera = JAOOCHFJHGJ.worldCamera;
		float x = OLPFNENJJLB.x;
		float y = OLPFNENJJLB.y;
		float matchWidthOrHeight = NAOFFJMBLPH.matchWidthOrHeight;
		float planeDistance = JAOOCHFJHGJ.planeDistance;
		float num = Mathf.Tan(worldCamera.fieldOfView * 0.5f * ((float)Math.PI / 180f));
		float num2 = 2f * num * planeDistance;
		float num3 = FGFJOLCACLE / IPOKJLIHCIO;
		float a = num2 * num3 / x;
		float b = num2 / y;
		return Mathf.Lerp(a, b, matchWidthOrHeight);
	}

	private void OJOJMMIGJFB(StickerClickDragItem NOCNDONHKDD)
	{
		List<int> list = ABHOBJLOBJN.FONCGEAMOCC(ALJNMCJHJFL, (int)NOCNDONHKDD.KIOGICOKJEK, (int)NOCNDONHKDD.OKDGMCINKEF, MGMDEMPIMOJ: false);
		if (PMEADNENLKA == null)
		{
			return;
		}
		bool flag = EAOAKNABEEA(PMEADNENLKA);
		if (list.Count == 0 || !flag)
		{
			if (list.Count == 0)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(801813));
			}
			else
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(CKGOHEAIACG.HDEIANKJOOA(PMEADNENLKA.IKFKMEDHPLI.PAPJDGEPNMB)));
			}
			if (PMEADNENLKA != null)
			{
				ECDMOIJILLJ(PMEADNENLKA);
			}
		}
		else
		{
			DIMGOAMAOJD(list);
			if (!CPLNFMGKLKP(PMEADNENLKA.gameObject, Camera.main))
			{
				FMOGOADGAGB.CEDGMMGKKFF(PMEADNENLKA.transform);
				LANGMLAEKCF();
			}
		}
	}

	private void LANGMLAEKCF()
	{
		Vector3 vector = Camera.main.WorldToScreenPoint(PMEADNENLKA.transform.position);
		RectTransformUtility.ScreenPointToLocalPointInRectangle(KDBFOPILAGM, vector, BPHPJHHCJBA, out var localPoint);
		Vector3 position = KDBFOPILAGM.TransformPoint(localPoint);
		PEAOMIAIDGO.IIOABMACGMK.position = position;
	}

	private void JMIONBPPCPP(IDEHOABKLNI IKHJIKDELOK)
	{
		FNBDIAGJHFO = IKHJIKDELOK.JHOCKKGGJHB;
		EMFBKANMKMB = IKHJIKDELOK.CKIFFKJBKHI;
		OBNHGHEIHDD = IKHJIKDELOK.LNNOAFIDNEL;
		ABHOBJLOBJN = new LGBNLLLNHFI(FAMOEBKFMIF, EIHNINPMFAJ, IKHJIKDELOK.LNNOAFIDNEL);
		GLEDPEHMEKJ = IKHJIKDELOK.FKJPOBHCLGH;
	}

	private bool FILALIMGNEO(List<int> GMBBJIGDKEA)
	{
		MMCFKPOFKNN.Clear();
		if (PMEADNENLKA.IKFKMEDHPLI.PAPJDGEPNMB == 2)
		{
			return false;
		}
		foreach (int item in GMBBJIGDKEA)
		{
			uint num = GLEDPEHMEKJ(item);
			if (num != 0)
			{
				MMCFKPOFKNN.Add(num);
			}
		}
		if (MMCFKPOFKNN.Count != 1)
		{
			return false;
		}
		StickerClickDragItem stickerClickDragItem = GJFAMFFNEFE.NEPICPPLLFL(MMCFKPOFKNN.First());
		if (stickerClickDragItem != null)
		{
			return stickerClickDragItem.KIOGICOKJEK == PMEADNENLKA.KIOGICOKJEK;
		}
		return false;
	}

	private void GLPOHFJHCKB(List<int> GMBBJIGDKEA)
	{
		if (GMBBJIGDKEA != null)
		{
			EMFBKANMKMB?.Invoke(PMEADNENLKA);
			PMEADNENLKA.transform.position = KMNIIDMKDME;
			GMBBJIGDKEA = GJFAMFFNEFE.JNJGIJOGCCP(PMEADNENLKA.transform.localPosition, PMEADNENLKA);
			FNBDIAGJHFO?.Invoke(GMBBJIGDKEA, arg2: true);
			LANGMLAEKCF();
			PEAOMIAIDGO.AGHHMENBCAK(IDJOLHPECMD: true);
			PEAOMIAIDGO.KCNDDCGBCNK(PMEADNENLKA.IKFKMEDHPLI);
			OBBKCNNKGAB();
		}
	}

	private void BONEDDNPILJ(PointerEventData DMLAAAJAFLL, Vector3 OEEPKDMMFMA)
	{
		if (!MDJHNFDFDJD || GFInput.touchCount >= 2)
		{
			return;
		}
		KIBOPFOIGMA = true;
		FMOGOADGAGB.KOLCBCMFNIL(EKPLKIGMJEJ: true);
		if (EBKBJFPAMNB != null)
		{
			FMOGOADGAGB.KOLCBCMFNIL(EKPLKIGMJEJ: false);
		}
		else if (!(PMEADNENLKA == null))
		{
			KMNIIDMKDME = PMEADNENLKA.transform.position;
			if (PMEADNENLKA.BKEDOBFKPHP)
			{
				PEAOMIAIDGO.AGHHMENBCAK(IDJOLHPECMD: true);
			}
			PEAOMIAIDGO.AMCIGPCBILG(MIDDKNKLIJC: true);
		}
	}

	public void NAANBCEJJOI()
	{
		PMEADNENLKA = null;
		EENAHGCAPMB.Clear();
		GJFAMFFNEFE.LKAOLHKLGCB();
	}

	public void ADJNHKNABFA(Transform IIPBKOPNJCI)
	{
		StickerDragHelper stickerDragHelper = StickerDragHelper.GMBACJEEACH(IIPBKOPNJCI.gameObject);
		if (IIPBKOPNJCI == KDBFOPILAGM && IIPBKOPNJCI.GetComponent<LobbyTouchPad>() == null)
		{
			IIPBKOPNJCI.gameObject.AddComponent<LobbyTouchPad>();
		}
		stickerDragHelper.FreeDrag = false;
		stickerDragHelper.JCAKONIBKAK = IIPBKOPNJCI != KDBFOPILAGM;
		stickerDragHelper.onBeginDrag = BONEDDNPILJ;
		stickerDragHelper.onDrag = OnDrag;
		stickerDragHelper.onEndDrag = DIHJNMIPNJM;
		stickerDragHelper.onCancelDrag = CJFFHFJDNJJ;
		stickerDragHelper.onMousePointerDown = OJFFGLICJNG;
		stickerDragHelper.onMouseClick = MHFAEFGINLG;
	}

	private void DLMDKLNPFKG(List<int> GMBBJIGDKEA)
	{
		if (GMBBJIGDKEA != null)
		{
			StickerClickDragItem stickerClickDragItem = GJFAMFFNEFE.NEPICPPLLFL(MMCFKPOFKNN.First());
			Vector3 position = stickerClickDragItem.transform.position;
			if (stickerClickDragItem != null)
			{
				EMFBKANMKMB?.Invoke(stickerClickDragItem);
				stickerClickDragItem.transform.position = KMNIIDMKDME;
				FNBDIAGJHFO?.Invoke(GMBBJIGDKEA, arg2: false);
				GMBBJIGDKEA = GJFAMFFNEFE.JNJGIJOGCCP(stickerClickDragItem.transform.localPosition, stickerClickDragItem);
				FNBDIAGJHFO?.Invoke(GMBBJIGDKEA, arg2: true);
				KMNIIDMKDME = position;
			}
			GLPOHFJHCKB(GMBBJIGDKEA);
		}
	}
}
