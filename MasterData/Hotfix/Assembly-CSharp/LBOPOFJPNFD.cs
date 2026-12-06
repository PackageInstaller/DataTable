using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using GF.DarKov;
using SuperScrollView;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using XLua.LuaUiBind;

public sealed class LBOPOFJPNFD
{
	private enum FGKAJCIHKFA
	{
		None,
		Pressed,
		Scrolling,
		Dragging
	}

	[CompilerGenerated]
	private sealed class MDEHHKIFLLB
	{
		public LBOPOFJPNFD _003C_003E4__this;

		public BGCIKDPDGNB dragContext;

		public Action<bool> setSourceVisible;

		public MDEHHKIFLLB()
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
	private sealed class LNGLPJPAEIF
	{
		public GameObject inputRoot;

		public MDEHHKIFLLB CS_0024_003C_003E8__locals1;

		internal void GJJDGADKMDA(bool visible)
		{
			if (inputRoot != null && CS_0024_003C_003E8__locals1._003C_003E4__this.LCKMNDKNJFL(inputRoot) == CS_0024_003C_003E8__locals1.dragContext)
			{
				CS_0024_003C_003E8__locals1.setSourceVisible?.Invoke(visible);
			}
		}

		public LNGLPJPAEIF()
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

	private readonly Transform CJAIAKFMEHM;

	private readonly OJKKPCOHKNI AOHOAILJIPK;

	private readonly IPFHPBIEPHF FLEJMPOIHHA;

	private readonly GFOLAMNMNNN IAAOGPLAJAC;

	private readonly PBIJIHAGHLO GENDIPEEMBM;

	private readonly LBCIOAKBDAJ JIGBHLMOIPM;

	private readonly Action<EADFMPPKFAD, List<EKOFJMJNECE>> CMENCNDLEEF;

	private readonly Action<EKOFJMJNECE, bool> CLDCHHGKHNE;

	private readonly Action<List<AEMMAGNNCEO>> GAFECPHMBAN;

	private readonly Func<bool> CDJHBFJBHFD;

	private readonly Func<BGCIKDPDGNB, bool> IOCNLEOMMPF;

	private EADFMPPKFAD DALILJHBGPN;

	private bool OJOABKFDHAJ;

	private readonly List<AEMMAGNNCEO> NACDGDKGJCH = new List<AEMMAGNNCEO>();

	private readonly List<EKOFJMJNECE> MBLBKBKIGGH = new List<EKOFJMJNECE>();

	private readonly List<PBMIIPFMOBO> OOFBELLPPEK = new List<PBMIIPFMOBO>();

	private readonly List<AEMMAGNNCEO> NNLMMNLEADH = new List<AEMMAGNNCEO>();

	private EADFMPPKFAD JGPAKFEOOLO;

	private BGCIKDPDGNB BCBEECABLGG;

	private GameObject BMBLNBBEOFC;

	private RectTransform OBMAGPKMFIE;

	private PBMIIPFMOBO JMLIHBMIMNM;

	private EKOFJMJNECE KIALLCMNPHE = EKOFJMJNECE.GBAGCEGMLIF;

	private POEKHHPIFHJ AADDHFKJKPL;

	private ScrollRect CAAAHKKJPHJ;

	private GameObject JNICBDIOPDH;

	private GameObject NKFFAPLDMNL;

	private readonly List<RaycastResult> PAFEPPJFBLD = new List<RaycastResult>();

	private bool HKGIFNEKMEG;

	private int KBJPGCLEJKL;

	private FGKAJCIHKFA NFEDOPMKEIB;

	private GameObject LLDPPMPEOMO;

	private BGCIKDPDGNB AHBDEINIOHA;

	private PointerEventData FFNMPBABFBP;

	private Vector2 FONLDPGJLCA;

	private Vector2 HMMMPANIBHE;

	private float OEPNACGGCHE;

	private bool HADJLHKKCEB;

	private bool OHJELFALMCK;

	private bool DHBGMBGIDMP;

	private BagItemInputHandler LIEGMHFOLBG;

	private BagInteractionTuning CKHFFDJOHEH => FNKNLBNHOAO.HGOOFJBILMJ;

	public event Action<bool> GNGJECFEKEO;

	public event Action<EADFMPPKFAD> EEBNBHAKNDH;

	public event Action<Vector2, Camera> EJHOHKGJKOB;

	public event Action<EKOFJMJNECE> KABHMNEOJEC;

	public event Action<EADFMPPKFAD, EKOFJMJNECE> EJBIOOEPHDH;

	public event Action CEMIHDNAOKB;

	internal LBOPOFJPNFD(Transform FHJLFIAIPJI, OJKKPCOHKNI MGEJPOBJEFE, GFOLAMNMNNN AJBEPPEMDPB, IPFHPBIEPHF MGHCNDKKANL, PBIJIHAGHLO FOKCEJJOIHP, LBCIOAKBDAJ FLEJNAOLANE, Action<EADFMPPKFAD, List<EKOFJMJNECE>> GDJKJCDNMEL = null, Action<EKOFJMJNECE, bool> BCGGFJLBOPI = null, Action<List<AEMMAGNNCEO>> LLBFHCOOBEM = null, Func<bool> MDHHNCCAFPC = null, Func<BGCIKDPDGNB, bool> PBCFEBNLFFA = null)
	{
		CJAIAKFMEHM = FHJLFIAIPJI;
		AOHOAILJIPK = MGEJPOBJEFE;
		IAAOGPLAJAC = AJBEPPEMDPB;
		FLEJMPOIHHA = MGHCNDKKANL;
		GENDIPEEMBM = FOKCEJJOIHP;
		JIGBHLMOIPM = FLEJNAOLANE;
		CMENCNDLEEF = GDJKJCDNMEL;
		CLDCHHGKHNE = BCGGFJLBOPI;
		GAFECPHMBAN = LLBFHCOOBEM;
		CDJHBFJBHFD = MDHHNCCAFPC;
		IOCNLEOMMPF = PBCFEBNLFFA;
		Application.focusChanged += ILLFEOLKPON;
	}

	private void EPKGLJCGIFI(bool ECACABAAFDJ)
	{
		if (!ECACABAAFDJ)
		{
			if (NKFFAPLDMNL != null)
			{
				NKFFAPLDMNL.SetActive(value: false);
			}
			return;
		}
		if (NKFFAPLDMNL == null)
		{
			if (CJAIAKFMEHM == null)
			{
				return;
			}
			NKFFAPLDMNL = new GameObject("BagDragRaycastBlocker", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(BagDragOverlayMarker), typeof(BagDragScrollHandler));
			RectTransform component = NKFFAPLDMNL.GetComponent<RectTransform>();
			component.SetParent(CJAIAKFMEHM, worldPositionStays: false);
			component.anchorMin = Vector2.zero;
			component.anchorMax = Vector2.one;
			component.offsetMin = Vector2.zero;
			component.offsetMax = Vector2.zero;
			component.localScale = Vector3.one;
			Image component2 = NKFFAPLDMNL.GetComponent<Image>();
			component2.color = Color.clear;
			component2.raycastTarget = true;
			component2.maskable = false;
			EventTriggerListener.GMBACJEEACH(NKFFAPLDMNL).onDown = (GameObject NAPOICNDPCB) =>
			{
				KPGNPMFHDLM();
			};
			NKFFAPLDMNL.GetComponent<BagDragScrollHandler>().ScrollRequested = EGNLNAKIPOA;
		}
		NKFFAPLDMNL.SetActive(value: true);
		NKFFAPLDMNL.transform.SetAsLastSibling();
	}

	private void AJIEIDLICOF(GameObject CEJGAEIIGFI, PointerEventData IKDKPBFGCLO)
	{
		HKKFFGDLGJD();
		if (IKDKPBFGCLO != null && LKDBNAFIPBA(CEJGAEIIGFI, out var DGDEAALIDFK))
		{
			CAAAHKKJPHJ = DGDEAALIDFK;
			JNICBDIOPDH = CEJGAEIIGFI;
			ExecuteEvents.Execute(DGDEAALIDFK.gameObject, IKDKPBFGCLO, ExecuteEvents.initializePotentialDrag);
			ExecuteEvents.Execute(DGDEAALIDFK.gameObject, IKDKPBFGCLO, ExecuteEvents.beginDragHandler);
			JJFLEDNKOBH(CEJGAEIIGFI, IKDKPBFGCLO);
		}
	}

	private bool MIPPACAHPLK(BGCIKDPDGNB EOGMPOAMPEK)
	{
		if (IAAOGPLAJAC != null)
		{
			return IAAOGPLAJAC.MIPPACAHPLK(EOGMPOAMPEK);
		}
		return false;
	}

	private bool OIIIDPGKLAL()
	{
		if (JIGBHLMOIPM != null && JKJPIGNMGBG() && JMLIHBMIMNM != null && JMLIHBMIMNM.ENADOCEEBKN == AEMMAGNNCEO.Discard && KIALLCMNPHE.ENADOCEEBKN == AEMMAGNNCEO.Discard)
		{
			return JMLIHBMIMNM.BHOMIPGMDAI(KIALLCMNPHE, JGPAKFEOOLO);
		}
		return false;
	}

	private static BGCIKDPDGNB JPBEMPIAFIG(HIHIFAFGBPG OEDJAIAEONJ, AEMMAGNNCEO IMJEPJKHLDA, Action<bool> KBABNGFNGEN, int FBGBLGMJDKI, MEIPFEEBMBE ABPIIJDOEPO, LCBANOFJPJE EECFEOEKDHI, Transform GGNIFGAIGBJ, Action MKGKKJDCGHO, bool PCHMPJJHGJI)
	{
		return new BGCIKDPDGNB
		{
			HLBEMDFFEFE = OEDJAIAEONJ,
			FOGGPDJOKBP = IMJEPJKHLDA,
			ALDJLCIHILA = FBGBLGMJDKI,
			BCMMAKBMAKL = ABPIIJDOEPO,
			MKFFCONPOEJ = EECFEOEKDHI,
			EAEBBJEFJKP = GGNIFGAIGBJ,
			BIFAOBCNKPO = KBABNGFNGEN,
			NKDIBENGAEM = MKGKKJDCGHO,
			CIJPHBGNFKC = PCHMPJJHGJI
		};
	}

	public void HGFDPDNEPPB(LKBDNFLEOMD HFNFOEKEPCP, HIHIFAFGBPG OEDJAIAEONJ, int BGDOLMNJGOA, LCBANOFJPJE KMGKMBGJOCK, Action<bool> KBABNGFNGEN)
	{
		if (HFNFOEKEPCP != null)
		{
			BGCIKDPDGNB eOGMPOAMPEK = JPBEMPIAFIG(OEDJAIAEONJ, AEMMAGNNCEO.WeaponPlugin, KBABNGFNGEN, BGDOLMNJGOA, MEIPFEEBMBE.None, KMGKMBGJOCK, HFNFOEKEPCP.ELBHMEOONGG(), HFNFOEKEPCP.OAPEBNKPMFN, PCHMPJJHGJI: false);
			HFNFOEKEPCP.OHHNGGFHFCB(this, eOGMPOAMPEK, DJLABBHNINN, LFLKACCCKIB, JHHCGIMHDII, EHKBKNBCPFK, OLIILABLADD);
		}
	}

	private static bool LKDBNAFIPBA(GameObject CEJGAEIIGFI, out ScrollRect DGDEAALIDFK)
	{
		DGDEAALIDFK = ((CEJGAEIIGFI != null) ? CEJGAEIIGFI.GetComponentInParent<ScrollRect>() : null);
		if (DGDEAALIDFK != null && DGDEAALIDFK.IsActive())
		{
			if (!DGDEAALIDFK.horizontal)
			{
				return DGDEAALIDFK.vertical;
			}
			return true;
		}
		return false;
	}

	private void EGNLNAKIPOA(PointerEventData IKDKPBFGCLO)
	{
		if (IKDKPBFGCLO != null && JKJPIGNMGBG() && GameRoot.Instance.AdapterPlatform == JNPNBDMGFKB.JEJPLLIPMBJ.PC)
		{
			ScrollRect scrollRect = IBLFAEBCELM(IKDKPBFGCLO);
			if (!(scrollRect == null))
			{
				scrollRect.OnScroll(IKDKPBFGCLO);
				HMMMPANIBHE = IKDKPBFGCLO.position;
				HKGIFNEKMEG = true;
				KBJPGCLEJKL = Time.frameCount;
			}
		}
	}

	private void FBCNJIHPIKA(PointerEventData IKDKPBFGCLO)
	{
		if (!HADJLHKKCEB && AHBDEINIOHA != null && (!DHBGMBGIDMP || KAJGCLGFAFP()) && Time.unscaledTime - OEPNACGGCHE < CKHFFDJOHEH.LongPressLockDuration && HEALFENHHCB())
		{
			AHBDEINIOHA.NKDIBENGAEM?.Invoke();
		}
	}

	private void NNOFAGIGNKJ()
	{
		JIOEEGPIGEM(null, EKOFJMJNECE.GBAGCEGMLIF);
	}

	private void ILLFEOLKPON(bool KFOLAJBBDIA)
	{
		if (!KFOLAJBBDIA)
		{
			KPGNPMFHDLM();
		}
	}

	private bool AKEIBLCGKHH(BGCIKDPDGNB EOGMPOAMPEK, out int FBGBLGMJDKI, out HIHIFAFGBPG OEDJAIAEONJ)
	{
		FBGBLGMJDKI = -1;
		OEDJAIAEONJ = HIHIFAFGBPG.KCACOICILOO;
		if (IAAOGPLAJAC != null)
		{
			return IAAOGPLAJAC.AKEIBLCGKHH(EOGMPOAMPEK, out FBGBLGMJDKI, out OEDJAIAEONJ);
		}
		return false;
	}

	private void OLIILABLADD(object NAPOICNDPCB, GameObject CEJGAEIIGFI, PointerEventData IKDKPBFGCLO)
	{
		if (!(LLDPPMPEOMO != CEJGAEIIGFI))
		{
			KABCEKHOHLA(IKDKPBFGCLO);
			if (CDOCBBJECKM(CEJGAEIIGFI, IKDKPBFGCLO))
			{
				CFDNGJNGOPI();
				return;
			}
			MPCBJHAEHEP(CEJGAEIIGFI, IKDKPBFGCLO);
			CFDNGJNGOPI();
		}
	}

	private void NGPMIKFIOBB()
	{
		for (int i = 0; i < MBLBKBKIGGH.Count; i++)
		{
			CLDCHHGKHNE?.Invoke(MBLBKBKIGGH.get_Item(i), arg2: false);
		}
		MBLBKBKIGGH.Clear();
		if (JKJPIGNMGBG())
		{
			CMENCNDLEEF?.Invoke(JGPAKFEOOLO, MBLBKBKIGGH);
		}
	}

	private bool HCCIDCIJEMF()
	{
		if (JMLIHBMIMNM != null)
		{
			return KIALLCMNPHE.ENADOCEEBKN != AEMMAGNNCEO.None;
		}
		return false;
	}

	private void FDHIHEOBOLK()
	{
		if (!HADJLHKKCEB)
		{
			HADJLHKKCEB = true;
			CEMIHDNAOKB?.Invoke();
		}
	}

	private void MPCBJHAEHEP(GameObject CEJGAEIIGFI, PointerEventData IKDKPBFGCLO)
	{
		if (LLDPPMPEOMO != CEJGAEIIGFI)
		{
			return;
		}
		if (NFEDOPMKEIB != FGKAJCIHKFA.Dragging || !JKJPIGNMGBG())
		{
			OHBCDECKGNP(KNKLFKGNFDM: true);
			JDIMNBKFELM();
			return;
		}
		if (LIEGMHFOLBG != null && CEJGAEIIGFI == LIEGMHFOLBG.gameObject && (!AKEIBLCGKHH(BCBEECABLGG, out var FBGBLGMJDKI, out var OEDJAIAEONJ) || FBGBLGMJDKI != JGPAKFEOOLO.ALDJLCIHILA || OEDJAIAEONJ.FJLPDJOIEAI != JGPAKFEOOLO.HLBEMDFFEFE.FJLPDJOIEAI))
		{
			KPGNPMFHDLM();
			return;
		}
		if (IKDKPBFGCLO != null)
		{
			HMMMPANIBHE = IKDKPBFGCLO.position;
			GCNBNHODEKI(IKDKPBFGCLO.position, IKDKPBFGCLO.pressEventCamera);
		}
		bool flag = HCCIDCIJEMF() && (KIALLCMNPHE.DMPHBCMIKDG >= 0 || JMLIHBMIMNM.MNMMJMMCOEL);
		bool flag2 = flag && JMLIHBMIMNM.BHOMIPGMDAI(KIALLCMNPHE, JGPAKFEOOLO);
		bool flag3 = ((!flag) ? (FLEJMPOIHHA != null && FLEJMPOIHHA(KIALLCMNPHE, JGPAKFEOOLO)) : (flag2 && JMLIHBMIMNM.HBKOIIKDMNH(KIALLCMNPHE, JGPAKFEOOLO)));
		if (!flag3 && (!flag || !flag2))
		{
			EJBIOOEPHDH?.Invoke(JGPAKFEOOLO, KIALLCMNPHE);
		}
		if (!flag3)
		{
			HCCIDCIJEMF();
		}
		LDJOGEMJAII(flag3);
		JDIMNBKFELM();
	}

	private static bool KIMOGBNEEKE(EKOFJMJNECE MDANKFBCFDK, EKOFJMJNECE KOKKONFAHHP)
	{
		if (MDANKFBCFDK.ENADOCEEBKN == KOKKONFAHHP.ENADOCEEBKN && MDANKFBCFDK.DMPHBCMIKDG == KOKKONFAHHP.DMPHBCMIKDG && MDANKFBCFDK.BCMMAKBMAKL == KOKKONFAHHP.BCMMAKBMAKL)
		{
			return MDANKFBCFDK.MKFFCONPOEJ == KOKKONFAHHP.MKFFCONPOEJ;
		}
		return false;
	}

	private void EHKBKNBCPFK(object NAPOICNDPCB, GameObject CEJGAEIIGFI, PointerEventData IKDKPBFGCLO)
	{
		if (LLDPPMPEOMO != CEJGAEIIGFI)
		{
			return;
		}
		KABCEKHOHLA(IKDKPBFGCLO);
		if (PIKAHNBMCEK(CEJGAEIIGFI, IKDKPBFGCLO))
		{
			return;
		}
		if (NFEDOPMKEIB == FGKAJCIHKFA.Pressed)
		{
			if (!EMHHJFHPDKE(CEJGAEIIGFI, IKDKPBFGCLO))
			{
				HEOIJBNBLJG(CEJGAEIIGFI, IKDKPBFGCLO);
			}
		}
		else if (NFEDOPMKEIB == FGKAJCIHKFA.Dragging && JKJPIGNMGBG())
		{
			GLPIAHLMEAD(IKDKPBFGCLO.position, IKDKPBFGCLO.pressEventCamera);
		}
	}

	private bool EMHHJFHPDKE(GameObject CEJGAEIIGFI, PointerEventData IKDKPBFGCLO)
	{
		if (NFEDOPMKEIB != FGKAJCIHKFA.Pressed || GBIIIMKFOPI(CEJGAEIIGFI))
		{
			return false;
		}
		return IOMKENLEELG(CEJGAEIIGFI, IKDKPBFGCLO);
	}

	public void DBDFAKMEICC(LKBDNFLEOMD HFNFOEKEPCP, HIHIFAFGBPG OEDJAIAEONJ, AEMMAGNNCEO IMJEPJKHLDA, Action<bool> KBABNGFNGEN, int FBGBLGMJDKI = -1, MEIPFEEBMBE ABPIIJDOEPO = MEIPFEEBMBE.None)
	{
		MDEHHKIFLLB mDEHHKIFLLB = new MDEHHKIFLLB();
		mDEHHKIFLLB._003C_003E4__this = this;
		mDEHHKIFLLB.setSourceVisible = KBABNGFNGEN;
		if (HFNFOEKEPCP == null)
		{
			return;
		}
		mDEHHKIFLLB.dragContext = JPBEMPIAFIG(OEDJAIAEONJ, IMJEPJKHLDA, mDEHHKIFLLB.setSourceVisible, FBGBLGMJDKI, ABPIIJDOEPO, LCBANOFJPJE.None, HFNFOEKEPCP.ELBHMEOONGG(), HFNFOEKEPCP.OAPEBNKPMFN, PCHMPJJHGJI: false);
		if (IMJEPJKHLDA == AEMMAGNNCEO.MainBag)
		{
			LNGLPJPAEIF CS_0024_003C_003E8__locals8 = new LNGLPJPAEIF();
			CS_0024_003C_003E8__locals8.CS_0024_003C_003E8__locals1 = mDEHHKIFLLB;
			CS_0024_003C_003E8__locals8.inputRoot = HFNFOEKEPCP.FDKJEJEPPAC();
			CS_0024_003C_003E8__locals8.CS_0024_003C_003E8__locals1.dragContext.BIFAOBCNKPO = (bool visible) =>
			{
				if (CS_0024_003C_003E8__locals8.inputRoot != null && CS_0024_003C_003E8__locals8.CS_0024_003C_003E8__locals1._003C_003E4__this.LCKMNDKNJFL(CS_0024_003C_003E8__locals8.inputRoot) == CS_0024_003C_003E8__locals8.CS_0024_003C_003E8__locals1.dragContext)
				{
					CS_0024_003C_003E8__locals8.CS_0024_003C_003E8__locals1.setSourceVisible?.Invoke(visible);
				}
			};
		}
		HFNFOEKEPCP.OHHNGGFHFCB(this, mDEHHKIFLLB.dragContext, DJLABBHNINN, LFLKACCCKIB, JHHCGIMHDII, EHKBKNBCPFK, OLIILABLADD);
	}

	private void LFLKACCCKIB(object NAPOICNDPCB, GameObject CEJGAEIIGFI, PointerEventData IKDKPBFGCLO)
	{
		if (LLDPPMPEOMO != CEJGAEIIGFI)
		{
			return;
		}
		if (!KAJGCLGFAFP())
		{
			KPGNPMFHDLM();
			return;
		}
		KABCEKHOHLA(IKDKPBFGCLO);
		switch (NFEDOPMKEIB)
		{
		case FGKAJCIHKFA.Pressed:
			if (Time.unscaledTime - OEPNACGGCHE >= CKHFFDJOHEH.LongPressLockDuration)
			{
				MLPJAOCDAHD(CEJGAEIIGFI, IKDKPBFGCLO);
				MPCBJHAEHEP(LLDPPMPEOMO, IKDKPBFGCLO);
			}
			else
			{
				FBCNJIHPIKA(IKDKPBFGCLO);
			}
			CFDNGJNGOPI();
			break;
		case FGKAJCIHKFA.Scrolling:
			CDOCBBJECKM(CEJGAEIIGFI, IKDKPBFGCLO);
			CFDNGJNGOPI();
			break;
		case FGKAJCIHKFA.Dragging:
			MPCBJHAEHEP(CEJGAEIIGFI, IKDKPBFGCLO);
			CFDNGJNGOPI();
			break;
		}
	}

	private void GNBABIFEGJK()
	{
		if (!(NKFFAPLDMNL == null))
		{
			NKFFAPLDMNL.SetActive(value: false);
			NKFFAPLDMNL.GetComponent<BagDragScrollHandler>().ScrollRequested = null;
			UnityEngine.Object.Destroy(NKFFAPLDMNL);
			NKFFAPLDMNL = null;
		}
	}

	private void JHHCGIMHDII(object NAPOICNDPCB, GameObject CEJGAEIIGFI, PointerEventData IKDKPBFGCLO)
	{
		if (!(LLDPPMPEOMO != CEJGAEIIGFI) && LCKMNDKNJFL(CEJGAEIIGFI) != null)
		{
			KABCEKHOHLA(IKDKPBFGCLO);
			if (NFEDOPMKEIB == FGKAJCIHKFA.Pressed && !EMHHJFHPDKE(CEJGAEIIGFI, IKDKPBFGCLO))
			{
				HEOIJBNBLJG(CEJGAEIIGFI, IKDKPBFGCLO);
			}
		}
	}

	private static bool GBIIIMKFOPI(GameObject CEJGAEIIGFI)
	{
		ScrollRect DGDEAALIDFK;
		return LKDBNAFIPBA(CEJGAEIIGFI, out DGDEAALIDFK);
	}

	private void GCEKPFAMKMK(Vector2 HOCCILHDMBC, Camera PKONBMECNDM)
	{
		if (!(BMBLNBBEOFC?.transform is RectTransform rectTransform))
		{
			if (BMBLNBBEOFC != null)
			{
				BMBLNBBEOFC.transform.position = HOCCILHDMBC;
			}
			return;
		}
		RectTransform rectTransform2 = rectTransform.parent as RectTransform;
		Vector2 localPoint;
		if (rectTransform2 == null)
		{
			rectTransform.position = HOCCILHDMBC;
		}
		else if (RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform2, HOCCILHDMBC, PKONBMECNDM, out localPoint))
		{
			rectTransform.anchoredPosition = localPoint;
		}
	}

	[CompilerGenerated]
	private void MGPHFGJKOCB(GameObject NAPOICNDPCB)
	{
		KPGNPMFHDLM();
	}

	public LBOPOFJPNFD(Transform FHJLFIAIPJI, OJKKPCOHKNI MGEJPOBJEFE, GFOLAMNMNNN AJBEPPEMDPB = null, IPFHPBIEPHF MGHCNDKKANL = null)
		: this(FHJLFIAIPJI, MGEJPOBJEFE, AJBEPPEMDPB, MGHCNDKKANL, null, null)
	{
	}

	private void GCNBNHODEKI(Vector2 HOCCILHDMBC, Camera PKONBMECNDM)
	{
		if (KBJPGCLEJKL < Time.frameCount)
		{
			HKGIFNEKMEG = false;
		}
		EJHOHKGJKOB?.Invoke(HOCCILHDMBC, PKONBMECNDM);
		if (!JKJPIGNMGBG())
		{
			NNOFAGIGNKJ();
			return;
		}
		EKOFJMJNECE IEELGIJIDAL = EKOFJMJNECE.GBAGCEGMLIF;
		NNLMMNLEADH.Clear();
		for (int i = 0; i < OOFBELLPPEK.Count; i++)
		{
			PBMIIPFMOBO pBMIIPFMOBO = OOFBELLPPEK.get_Item(i);
			if (pBMIIPFMOBO.BFMBAACDBDE(JGPAKFEOOLO))
			{
				NNLMMNLEADH.Add(pBMIIPFMOBO.ENADOCEEBKN);
			}
		}
		PBMIIPFMOBO mKEOJELDMHD = ((NNLMMNLEADH.Count > 0 && AOHOAILJIPK != null && AOHOAILJIPK(NNLMMNLEADH, HOCCILHDMBC, PKONBMECNDM, JGPAKFEOOLO, out IEELGIJIDAL)) ? BBIJBKFFKII(IEELGIJIDAL.ENADOCEEBKN) : null);
		JIOEEGPIGEM(mKEOJELDMHD, IEELGIJIDAL);
		HALHJHFHHMB(PKONBMECNDM);
	}

	private ScrollRect IBLFAEBCELM(PointerEventData IKDKPBFGCLO)
	{
		if (EventSystem.current == null || CJAIAKFMEHM == null)
		{
			return null;
		}
		EventSystem.current.RaycastAll(IKDKPBFGCLO, PAFEPPJFBLD);
		ScrollRect scrollRect = null;
		for (int i = 0; i < PAFEPPJFBLD.Count; i++)
		{
			GameObject gameObject = PAFEPPJFBLD.get_Item(i).gameObject;
			if (gameObject == null || gameObject.GetComponentInParent<BagDragOverlayMarker>() != null)
			{
				continue;
			}
			if (gameObject.transform.IsChildOf(CJAIAKFMEHM))
			{
				scrollRect = NCGOPKDBLGJ.DGOCNHCLOMA(gameObject.transform);
				if (scrollRect != null && (!scrollRect.transform.IsChildOf(CJAIAKFMEHM) || !scrollRect.IsActive() || (!scrollRect.horizontal && !scrollRect.vertical)))
				{
					scrollRect = null;
				}
			}
			break;
		}
		PAFEPPJFBLD.Clear();
		return scrollRect;
	}

	private void JDIMNBKFELM()
	{
		HGHECIDACGC();
		if (BMBLNBBEOFC != null)
		{
			BMBLNBBEOFC.SetActive(value: false);
		}
	}

	private bool HEOIJBNBLJG(GameObject CEJGAEIIGFI, PointerEventData IKDKPBFGCLO)
	{
		if (NFEDOPMKEIB != FGKAJCIHKFA.Pressed)
		{
			return false;
		}
		if (GameRoot.Instance.AdapterPlatform == JNPNBDMGFKB.JEJPLLIPMBJ.PC || (AHBDEINIOHA != null && AHBDEINIOHA.CIJPHBGNFKC))
		{
			return IOMKENLEELG(CEJGAEIIGFI, IKDKPBFGCLO);
		}
		if (!GBIIIMKFOPI(CEJGAEIIGFI))
		{
			if (HMMMPANIBHE != FONLDPGJLCA)
			{
				return EMHHJFHPDKE(CEJGAEIIGFI, IKDKPBFGCLO);
			}
			return false;
		}
		Vector2 vector = HMMMPANIBHE - FONLDPGJLCA;
		float num = Mathf.Abs(vector.x);
		float num2 = Mathf.Abs(vector.y);
		float gestureDirectionThresholdPx = CKHFFDJOHEH.GestureDirectionThresholdPx;
		bool flag = num > gestureDirectionThresholdPx;
		bool flag2 = num2 > gestureDirectionThresholdPx;
		if (!flag && !flag2)
		{
			return false;
		}
		if ((flag & flag2) && num == num2)
		{
			return false;
		}
		FDHIHEOBOLK();
		if (IKDKPBFGCLO != null)
		{
			IKDKPBFGCLO.position = HMMMPANIBHE;
		}
		if (flag && (!flag2 || num > num2))
		{
			if (!BMGKNCEPJIK(CEJGAEIIGFI, IKDKPBFGCLO))
			{
				NFEDOPMKEIB = FGKAJCIHKFA.Dragging;
			}
		}
		else
		{
			OHBCDECKGNP(KNKLFKGNFDM: true);
			AJIEIDLICOF(CEJGAEIIGFI, IKDKPBFGCLO);
			NFEDOPMKEIB = FGKAJCIHKFA.Scrolling;
		}
		return true;
	}

	private bool IOMKENLEELG(GameObject CEJGAEIIGFI, PointerEventData IKDKPBFGCLO)
	{
		if (NFEDOPMKEIB != FGKAJCIHKFA.Pressed)
		{
			return false;
		}
		if (HEALFENHHCB())
		{
			return false;
		}
		FDHIHEOBOLK();
		if (IKDKPBFGCLO != null)
		{
			IKDKPBFGCLO.position = HMMMPANIBHE;
		}
		if (!BMGKNCEPJIK(CEJGAEIIGFI, IKDKPBFGCLO))
		{
			NFEDOPMKEIB = FGKAJCIHKFA.Dragging;
		}
		return true;
	}

	private void HGHECIDACGC()
	{
		JIGBHLMOIPM?.MONIIICMEDE(KGLHBNLBMMA: false);
	}

	public void FKBEHNIDJED()
	{
		Application.focusChanged -= ILLFEOLKPON;
		KPGNPMFHDLM();
		JIGBHLMOIPM?.NEEDCEGDPKF();
		CNBBMDADCDI();
		GNBABIFEGJK();
		OOFBELLPPEK.Clear();
		if (LIEGMHFOLBG != null)
		{
			UnityEngine.Object.Destroy(LIEGMHFOLBG.gameObject);
		}
		LIEGMHFOLBG = null;
	}

	private void CFDNGJNGOPI()
	{
		if (NFEDOPMKEIB == FGKAJCIHKFA.Scrolling)
		{
			if (DHBGMBGIDMP && CAAAHKKJPHJ != null && FFNMPBABFBP != null)
			{
				CAAAHKKJPHJ.OnEndDrag(FFNMPBABFBP);
			}
			HKKFFGDLGJD();
		}
		DHBGMBGIDMP = false;
		NFEDOPMKEIB = FGKAJCIHKFA.None;
		LLDPPMPEOMO = null;
		AHBDEINIOHA = null;
		FFNMPBABFBP = null;
		FONLDPGJLCA = Vector2.zero;
		HMMMPANIBHE = Vector2.zero;
		OEPNACGGCHE = 0f;
		HADJLHKKCEB = false;
		LIEGMHFOLBG?.NIJCKENBIHJ();
	}

	private void JJFLEDNKOBH(GameObject IMJEPJKHLDA, PointerEventData IKDKPBFGCLO)
	{
		if (IKDKPBFGCLO != null && AHBDEINIOHA != null && AHBDEINIOHA.FOGGPDJOKBP == AEMMAGNNCEO.MainBag && !(IMJEPJKHLDA == null) && !(IMJEPJKHLDA.GetComponentInParent<LoopGridViewItem>() == null))
		{
			if (LIEGMHFOLBG == null)
			{
				GameObject gameObject = new GameObject("BackpackGestureReceiver", typeof(RectTransform), typeof(BagItemInputHandler));
				gameObject.transform.SetParent(CJAIAKFMEHM, worldPositionStays: false);
				LIEGMHFOLBG = gameObject.GetComponent<BagItemInputHandler>();
			}
			LIEGMHFOLBG.NPDMGKJOMDO(this, AHBDEINIOHA, DJLABBHNINN, LFLKACCCKIB, JHHCGIMHDII, EHKBKNBCPFK, OLIILABLADD);
			GameObject gameObject2 = LIEGMHFOLBG.gameObject;
			if (JNICBDIOPDH == IMJEPJKHLDA)
			{
				JNICBDIOPDH = gameObject2;
			}
			LLDPPMPEOMO = gameObject2;
			IKDKPBFGCLO.pointerDrag = gameObject2;
			IKDKPBFGCLO.pointerPress = gameObject2;
			IKDKPBFGCLO.eligibleForClick = false;
		}
	}

	private void GLPIAHLMEAD(Vector2 HOCCILHDMBC, Camera PKONBMECNDM)
	{
		if (!JKJPIGNMGBG())
		{
			NNOFAGIGNKJ();
			return;
		}
		GCEKPFAMKMK(HOCCILHDMBC, PKONBMECNDM);
		GCNBNHODEKI(HOCCILHDMBC, PKONBMECNDM);
	}

	private bool CDOCBBJECKM(GameObject CEJGAEIIGFI, PointerEventData IKDKPBFGCLO)
	{
		if (CAAAHKKJPHJ == null || JNICBDIOPDH != CEJGAEIIGFI)
		{
			return false;
		}
		ScrollRect cAAAHKKJPHJ = CAAAHKKJPHJ;
		HKKFFGDLGJD();
		ExecuteEvents.Execute(cAAAHKKJPHJ.gameObject, IKDKPBFGCLO, ExecuteEvents.endDragHandler);
		return true;
	}

	private bool BMGKNCEPJIK(GameObject CEJGAEIIGFI, PointerEventData IKDKPBFGCLO)
	{
		if (DHBGMBGIDMP && !KAJGCLGFAFP())
		{
			return false;
		}
		BGCIKDPDGNB bGCIKDPDGNB = LCKMNDKNJFL(CEJGAEIIGFI);
		if (bGCIKDPDGNB == null || IKDKPBFGCLO == null || bGCIKDPDGNB != AHBDEINIOHA)
		{
			return false;
		}
		FDHIHEOBOLK();
		if (!MIPPACAHPLK(bGCIKDPDGNB))
		{
			return false;
		}
		if (!AKEIBLCGKHH(bGCIKDPDGNB, out var FBGBLGMJDKI, out var OEDJAIAEONJ))
		{
			return false;
		}
		GameObject gameObject = PIAIAJEOOAB(bGCIKDPDGNB.EAEBBJEFJKP);
		if (gameObject == null)
		{
			return false;
		}
		HKKFFGDLGJD();
		OHBCDECKGNP(KNKLFKGNFDM: true);
		OHJELFALMCK = bGCIKDPDGNB.FOGGPDJOKBP == AEMMAGNNCEO.TempBag && CEJGAEIIGFI.GetComponentInParent<BagVirtualSlotItem>() != null;
		BCBEECABLGG = bGCIKDPDGNB;
		JGPAKFEOOLO = new EADFMPPKFAD(OEDJAIAEONJ, bGCIKDPDGNB.FOGGPDJOKBP, FBGBLGMJDKI, gameObject.transform, null, bGCIKDPDGNB.BCMMAKBMAKL, bGCIKDPDGNB.MKFFCONPOEJ);
		bGCIKDPDGNB.BIFAOBCNKPO?.Invoke(obj: true);
		EPKGLJCGIFI(ECACABAAFDJ: true);
		gameObject.transform.SetAsLastSibling();
		NFEDOPMKEIB = FGKAJCIHKFA.Dragging;
		JJFLEDNKOBH(CEJGAEIIGFI, IKDKPBFGCLO);
		EEBNBHAKNDH?.Invoke(JGPAKFEOOLO);
		GNGJECFEKEO?.Invoke(obj: true);
		GCEKPFAMKMK(IKDKPBFGCLO.position, IKDKPBFGCLO.pressEventCamera);
		GCNBNHODEKI(IKDKPBFGCLO.position, IKDKPBFGCLO.pressEventCamera);
		GENDIPEEMBM?.FPAPOHKMACF(OBKKFMJNPNJ.Drag, OEDJAIAEONJ.KOKKEMABOMA);
		return true;
	}

	public void Update()
	{
		if (DHBGMBGIDMP && NFEDOPMKEIB == FGKAJCIHKFA.Scrolling && !KAJGCLGFAFP())
		{
			HDBPLLKPLKG();
		}
		else if (DHBGMBGIDMP && NFEDOPMKEIB == FGKAJCIHKFA.Pressed && !KAJGCLGFAFP())
		{
			KPGNPMFHDLM();
		}
		else if (NFEDOPMKEIB != FGKAJCIHKFA.None && !KAJGCLGFAFP())
		{
			if (OHJELFALMCK && JKJPIGNMGBG())
			{
				if (BCBEECABLGG != null)
				{
					BCBEECABLGG.BIFAOBCNKPO = null;
				}
				HDBPLLKPLKG();
			}
			else
			{
				KPGNPMFHDLM();
			}
		}
		else if (JKJPIGNMGBG())
		{
			if (HKGIFNEKMEG)
			{
				GCNBNHODEKI(HMMMPANIBHE, FFNMPBABFBP?.pressEventCamera);
			}
			else
			{
				JIOEEGPIGEM(JMLIHBMIMNM, KIALLCMNPHE);
			}
		}
		else
		{
			if (NFEDOPMKEIB != FGKAJCIHKFA.Pressed || LLDPPMPEOMO == null)
			{
				return;
			}
			if (NHIIMGBMKAN(out var OPADFCOKLIM))
			{
				HMMMPANIBHE = OPADFCOKLIM;
				if (HEOIJBNBLJG(LLDPPMPEOMO, FFNMPBABFBP))
				{
					return;
				}
			}
			if (Time.unscaledTime - OEPNACGGCHE >= CKHFFDJOHEH.LongPressLockDuration)
			{
				MLPJAOCDAHD(LLDPPMPEOMO, FFNMPBABFBP);
			}
		}
	}

	private PBMIIPFMOBO BBIJBKFFKII(AEMMAGNNCEO NAALIKDNMLM)
	{
		for (int i = 0; i < OOFBELLPPEK.Count; i++)
		{
			if (OOFBELLPPEK.get_Item(i).ENADOCEEBKN == NAALIKDNMLM)
			{
				return OOFBELLPPEK.get_Item(i);
			}
		}
		return null;
	}

	private void JIOEEGPIGEM(PBMIIPFMOBO MKEOJELDMHD, EKOFJMJNECE IEELGIJIDAL)
	{
		EKOFJMJNECE eKOFJMJNECE = ((MKEOJELDMHD == null) ? EKOFJMJNECE.GBAGCEGMLIF : IEELGIJIDAL);
		bool num = JMLIHBMIMNM != MKEOJELDMHD || !KIMOGBNEEKE(KIALLCMNPHE, eKOFJMJNECE);
		POEKHHPIFHJ pOEKHHPIFHJ = MKEOJELDMHD?.OKAHJHFFPIK(eKOFJMJNECE) ?? POEKHHPIFHJ.GBAGCEGMLIF;
		if (num || !AADDHFKJKPL.MFOOJCIBHGK(pOEKHHPIFHJ))
		{
			AADDHFKJKPL.KHHAIAPMDAF(IDJOLHPECMD: false, JIKPIJPINNL: false);
		}
		AADDHFKJKPL = pOEKHHPIFHJ;
		JMLIHBMIMNM = MKEOJELDMHD;
		KIALLCMNPHE = eKOFJMJNECE;
		bool flag = CDJHBFJBHFD == null || CDJHBFJBHFD();
		if (((!OJOABKFDHAJ || DALILJHBGPN != JGPAKFEOOLO) | flag) || !JKJPIGNMGBG())
		{
			NGPMIKFIOBB();
			MLBKGGJPNKA();
			DALILJHBGPN = JGPAKFEOOLO;
			OJOABKFDHAJ = JKJPIGNMGBG();
		}
		OJEMEGJGAJG();
		GAFECPHMBAN?.Invoke(NACDGDKGJCH);
		if (JMLIHBMIMNM != null)
		{
			bool jIKPIJPINNL = JMLIHBMIMNM.GDEHKCOKOFM(KIALLCMNPHE, JGPAKFEOOLO);
			AADDHFKJKPL.KHHAIAPMDAF(IDJOLHPECMD: true, jIKPIJPINNL);
		}
		if (!OIIIDPGKLAL())
		{
			HGHECIDACGC();
		}
		if (num)
		{
			KABHMNEOJEC?.Invoke(KIALLCMNPHE);
		}
	}

	public void EFKBLGNEGBN(PBMIIPFMOBO MKEOJELDMHD)
	{
		if (MKEOJELDMHD == null)
		{
			return;
		}
		OJOABKFDHAJ = false;
		for (int i = 0; i < OOFBELLPPEK.Count; i++)
		{
			if (OOFBELLPPEK.get_Item(i).ENADOCEEBKN == MKEOJELDMHD.ENADOCEEBKN)
			{
				OOFBELLPPEK.set_Item(i, MKEOJELDMHD);
				return;
			}
		}
		OOFBELLPPEK.Add(MKEOJELDMHD);
	}

	public void DBDFAKMEICC(KBJEBDBCNOF HFNFOEKEPCP, HIHIFAFGBPG OEDJAIAEONJ, AEMMAGNNCEO IMJEPJKHLDA, Action<bool> KBABNGFNGEN, int FBGBLGMJDKI = -1, MEIPFEEBMBE ABPIIJDOEPO = MEIPFEEBMBE.None)
	{
		if (HFNFOEKEPCP != null)
		{
			BGCIKDPDGNB eOGMPOAMPEK = JPBEMPIAFIG(OEDJAIAEONJ, IMJEPJKHLDA, KBABNGFNGEN, FBGBLGMJDKI, ABPIIJDOEPO, LCBANOFJPJE.None, HFNFOEKEPCP.ELBHMEOONGG(), HFNFOEKEPCP.OAPEBNKPMFN, IMJEPJKHLDA == AEMMAGNNCEO.QuickBar);
			HFNFOEKEPCP.OHHNGGFHFCB(this, eOGMPOAMPEK, DJLABBHNINN, LFLKACCCKIB, JHHCGIMHDII, EHKBKNBCPFK, OLIILABLADD);
		}
	}

	private bool JKJPIGNMGBG()
	{
		if (JGPAKFEOOLO != null)
		{
			return JGPAKFEOOLO.JKJPIGNMGBG;
		}
		return false;
	}

	private GameObject PIAIAJEOOAB(Transform OFMLLOIPFCD)
	{
		if (OFMLLOIPFCD == null)
		{
			return null;
		}
		CNBBMDADCDI();
		BMBLNBBEOFC = UnityEngine.Object.Instantiate(OFMLLOIPFCD.gameObject, CJAIAKFMEHM, worldPositionStays: false);
		BMBLNBBEOFC.AddComponent<BagDragOverlayMarker>();
		BMBLNBBEOFC.SetActive(value: true);
		BMBLNBBEOFC.transform.localScale = Vector3.one;
		BMBLNBBEOFC.transform.localRotation = Quaternion.identity;
		BMBLNBBEOFC.transform.SetAsLastSibling();
		RectTransform rectTransform = (OBMAGPKMFIE = BMBLNBBEOFC.GetComponent<RectTransform>());
		if (rectTransform != null)
		{
			Vector2 sizeDelta = Vector2.zero;
			if (OFMLLOIPFCD is RectTransform { rect: var rect })
			{
				sizeDelta = rect.size;
			}
			rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
			rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
			rectTransform.pivot = new Vector2(0.5f, 0.5f);
			rectTransform.sizeDelta = sizeDelta;
			rectTransform.anchoredPosition = Vector2.zero;
			rectTransform.localScale = Vector3.one * 1.2f;
		}
		LuaBindingNew component = BMBLNBBEOFC.GetComponent<LuaBindingNew>();
		if (component != null)
		{
			BMBLNBBEOFC.transform.IDHJKFFKNME(JLDANEKNAAH: false);
			Transform transform = component.GMBACJEEACH<Transform>("mImg_Icon");
			if (transform != null)
			{
				transform.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: true);
				OBMAGPKMFIE = (transform as RectTransform) ?? (transform.parent as RectTransform);
			}
			else
			{
				Image image = component.GMBACJEEACH<Image>("mImg_Icon");
				image.KJKHOEOBEPE(JLDANEKNAAH: true);
				if (image != null)
				{
					OBMAGPKMFIE = image.rectTransform;
				}
			}
		}
		Graphic[] componentsInChildren = BMBLNBBEOFC.GetComponentsInChildren<Graphic>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].raycastTarget = false;
		}
		return BMBLNBBEOFC;
	}

	private void MLBKGGJPNKA()
	{
		NACDGDKGJCH.Clear();
		if (!JKJPIGNMGBG())
		{
			return;
		}
		for (int i = 0; i < OOFBELLPPEK.Count; i++)
		{
			PBMIIPFMOBO pBMIIPFMOBO = OOFBELLPPEK.get_Item(i);
			EKOFJMJNECE iEELGIJIDAL = EKOFJMJNECE.GBAGCEGMLIF;
			iEELGIJIDAL.ENADOCEEBKN = pBMIIPFMOBO.ENADOCEEBKN;
			if (pBMIIPFMOBO.BFMBAACDBDE(JGPAKFEOOLO) && pBMIIPFMOBO.GDEHKCOKOFM(iEELGIJIDAL, JGPAKFEOOLO))
			{
				NACDGDKGJCH.Add(pBMIIPFMOBO.ENADOCEEBKN);
			}
		}
		for (int j = 0; j < MBLBKBKIGGH.Count; j++)
		{
			AEMMAGNNCEO item = MBLBKBKIGGH.get_Item(j).ENADOCEEBKN;
			if (!NACDGDKGJCH.Contains(item))
			{
				NACDGDKGJCH.Add(item);
			}
		}
	}

	public void KPGNPMFHDLM()
	{
		CFDNGJNGOPI();
		HKKFFGDLGJD();
		OHBCDECKGNP(KNKLFKGNFDM: true);
		JDIMNBKFELM();
		EPKGLJCGIFI(ECACABAAFDJ: false);
	}

	private void KABCEKHOHLA(PointerEventData IKDKPBFGCLO)
	{
		if (IKDKPBFGCLO != null)
		{
			FFNMPBABFBP = IKDKPBFGCLO;
			HMMMPANIBHE = IKDKPBFGCLO.position;
		}
	}

	private void DJLABBHNINN(object NAPOICNDPCB, GameObject CEJGAEIIGFI, PointerEventData IKDKPBFGCLO)
	{
		BGCIKDPDGNB bGCIKDPDGNB = LCKMNDKNJFL(CEJGAEIIGFI);
		if (bGCIKDPDGNB == null || (bGCIKDPDGNB.CIJPHBGNFKC && (IKDKPBFGCLO == null || IKDKPBFGCLO.button != PointerEventData.InputButton.Left)))
		{
			return;
		}
		KPGNPMFHDLM();
		if (IKDKPBFGCLO != null && IKDKPBFGCLO.button == PointerEventData.InputButton.Left)
		{
			Func<BGCIKDPDGNB, bool> iOCNLEOMMPF = IOCNLEOMMPF;
			if (iOCNLEOMMPF != null && iOCNLEOMMPF(bGCIKDPDGNB))
			{
				return;
			}
		}
		NFEDOPMKEIB = FGKAJCIHKFA.Pressed;
		DHBGMBGIDMP = bGCIKDPDGNB.FOGGPDJOKBP == AEMMAGNNCEO.TempBag && CEJGAEIIGFI.GetComponentInParent<BagVirtualSlotItem>() != null;
		LLDPPMPEOMO = CEJGAEIIGFI;
		AHBDEINIOHA = bGCIKDPDGNB;
		FFNMPBABFBP = IKDKPBFGCLO;
		FONLDPGJLCA = IKDKPBFGCLO?.position ?? Vector2.zero;
		HMMMPANIBHE = FONLDPGJLCA;
		OEPNACGGCHE = Time.unscaledTime;
		HADJLHKKCEB = false;
	}

	public void FGIIDOKMBAE(GameObject OBHKBNCMLKP, Transform EEPEIMPOHHN, BGCIKDPDGNB LBAGFFMFJLC)
	{
		if (!(OBHKBNCMLKP == null) && LBAGFFMFJLC != null)
		{
			LBAGFFMFJLC.EAEBBJEFJKP = EEPEIMPOHHN;
			BagItemInputHandler bagItemInputHandler = OBHKBNCMLKP.GetComponent<BagItemInputHandler>();
			if (bagItemInputHandler == null)
			{
				bagItemInputHandler = OBHKBNCMLKP.AddComponent<BagItemInputHandler>();
			}
			bagItemInputHandler.NPDMGKJOMDO(this, LBAGFFMFJLC, DJLABBHNINN, LFLKACCCKIB, JHHCGIMHDII, EHKBKNBCPFK, OLIILABLADD);
		}
	}

	private BGCIKDPDGNB LCKMNDKNJFL(GameObject CEJGAEIIGFI)
	{
		if (CEJGAEIIGFI == null)
		{
			return null;
		}
		if (CEJGAEIIGFI.GetComponent<BagItemInputHandler>()?.KNJKDOKBBCM is BGCIKDPDGNB result)
		{
			return result;
		}
		return CEJGAEIIGFI.GetComponent<EventTriggerListener>()?.paramData as BGCIKDPDGNB;
	}

	private void MLPJAOCDAHD(GameObject CEJGAEIIGFI, PointerEventData IKDKPBFGCLO)
	{
		if (NFEDOPMKEIB == FGKAJCIHKFA.Pressed && HEALFENHHCB())
		{
			FDHIHEOBOLK();
			if (IKDKPBFGCLO != null)
			{
				IKDKPBFGCLO.position = HMMMPANIBHE;
			}
			if (!BMGKNCEPJIK(CEJGAEIIGFI, IKDKPBFGCLO))
			{
				NFEDOPMKEIB = FGKAJCIHKFA.Dragging;
			}
		}
	}

	private void HDBPLLKPLKG()
	{
		PointerEventData fFNMPBABFBP = FFNMPBABFBP;
		if (fFNMPBABFBP == null)
		{
			KPGNPMFHDLM();
			return;
		}
		bool flag = false;
		bool flag2 = false;
		if (fFNMPBABFBP.pointerId >= 0)
		{
			flag2 = true;
			for (int i = 0; i < Input.touchCount; i++)
			{
				Touch touch = Input.GetTouch(i);
				if (touch.fingerId == fFNMPBABFBP.pointerId)
				{
					fFNMPBABFBP.position = touch.position;
					flag = touch.phase != TouchPhase.Ended && touch.phase != TouchPhase.Canceled;
					flag2 = touch.phase == TouchPhase.Canceled;
					break;
				}
			}
		}
		else
		{
			fFNMPBABFBP.position = Input.mousePosition;
			flag = Input.GetMouseButton((int)fFNMPBABFBP.button);
		}
		if (flag2)
		{
			KPGNPMFHDLM();
		}
		else if (NFEDOPMKEIB == FGKAJCIHKFA.Scrolling)
		{
			PIKAHNBMCEK(LLDPPMPEOMO, fFNMPBABFBP);
			if (!flag)
			{
				CDOCBBJECKM(LLDPPMPEOMO, fFNMPBABFBP);
				CFDNGJNGOPI();
			}
		}
		else
		{
			GLPIAHLMEAD(fFNMPBABFBP.position, fFNMPBABFBP.pressEventCamera);
			if (!flag)
			{
				MPCBJHAEHEP(LLDPPMPEOMO, fFNMPBABFBP);
				CFDNGJNGOPI();
			}
		}
	}

	private void HKKFFGDLGJD()
	{
		CAAAHKKJPHJ = null;
		JNICBDIOPDH = null;
	}

	private bool KAJGCLGFAFP()
	{
		if (LLDPPMPEOMO == null || !LLDPPMPEOMO.activeInHierarchy || AHBDEINIOHA == null)
		{
			return false;
		}
		return LCKMNDKNJFL(LLDPPMPEOMO) == AHBDEINIOHA;
	}

	private void OJEMEGJGAJG()
	{
		bool flag = AADDHFKJKPL.AFFJPPPMDLD && KIALLCMNPHE.DMPHBCMIKDG >= 0 && (KIALLCMNPHE.ENADOCEEBKN == AEMMAGNNCEO.Weapon || KIALLCMNPHE.ENADOCEEBKN == AEMMAGNNCEO.WeaponPlugin);
		for (int i = 0; i < MBLBKBKIGGH.Count; i++)
		{
			EKOFJMJNECE eKOFJMJNECE = MBLBKBKIGGH.get_Item(i);
			if (flag || !AADDHFKJKPL.AFFJPPPMDLD || !KIMOGBNEEKE(eKOFJMJNECE, KIALLCMNPHE))
			{
				bool flag2 = flag && eKOFJMJNECE.DMPHBCMIKDG == KIALLCMNPHE.DMPHBCMIKDG && (eKOFJMJNECE.ENADOCEEBKN == AEMMAGNNCEO.Weapon || eKOFJMJNECE.ENADOCEEBKN == AEMMAGNNCEO.WeaponPlugin);
				CLDCHHGKHNE?.Invoke(eKOFJMJNECE, !flag2);
			}
		}
	}

	private bool NHIIMGBMKAN(out Vector2 OPADFCOKLIM)
	{
		if (FFNMPBABFBP != null && FFNMPBABFBP.pointerId >= 0)
		{
			for (int i = 0; i < Input.touchCount; i++)
			{
				Touch touch = Input.GetTouch(i);
				if (touch.fingerId == FFNMPBABFBP.pointerId)
				{
					OPADFCOKLIM = touch.position;
					return true;
				}
			}
		}
		if (Input.mousePresent)
		{
			OPADFCOKLIM = Input.mousePosition;
			return true;
		}
		OPADFCOKLIM = HMMMPANIBHE;
		return false;
	}

	private void CNBBMDADCDI()
	{
		if (!(BMBLNBBEOFC == null))
		{
			BMBLNBBEOFC.SetActive(value: false);
			UnityEngine.Object.Destroy(BMBLNBBEOFC);
			BMBLNBBEOFC = null;
			OBMAGPKMFIE = null;
		}
	}

	private bool PIKAHNBMCEK(GameObject CEJGAEIIGFI, PointerEventData IKDKPBFGCLO)
	{
		if (CAAAHKKJPHJ == null || JNICBDIOPDH != CEJGAEIIGFI)
		{
			return false;
		}
		ExecuteEvents.Execute(CAAAHKKJPHJ.gameObject, IKDKPBFGCLO, ExecuteEvents.dragHandler);
		return true;
	}

	private void LDJOGEMJAII(bool DMABCFMOFHP)
	{
		HKGIFNEKMEG = false;
		if (OHJELFALMCK && !KAJGCLGFAFP() && BCBEECABLGG != null)
		{
			BCBEECABLGG.BIFAOBCNKPO = null;
		}
		OHJELFALMCK = false;
		bool flag = JMLIHBMIMNM != null && JMLIHBMIMNM.JMKGEOBCBIA;
		BCBEECABLGG?.BIFAOBCNKPO?.Invoke(!DMABCFMOFHP | flag);
		if (DMABCFMOFHP && !flag)
		{
			BCBEECABLGG?.BIFAOBCNKPO?.Invoke(obj: true);
		}
		JGPAKFEOOLO?.FIKBFIPGNJJ(DMABCFMOFHP);
		JGPAKFEOOLO = null;
		BCBEECABLGG = null;
		JIGBHLMOIPM?.NEEDCEGDPKF();
		NNOFAGIGNKJ();
		EPKGLJCGIFI(ECACABAAFDJ: false);
		GNGJECFEKEO?.Invoke(obj: false);
	}

	private void OHBCDECKGNP(bool KNKLFKGNFDM)
	{
		HKGIFNEKMEG = false;
		if (OHJELFALMCK && !KAJGCLGFAFP() && BCBEECABLGG != null)
		{
			BCBEECABLGG.BIFAOBCNKPO = null;
		}
		OHJELFALMCK = false;
		HKKFFGDLGJD();
		bool flag = JGPAKFEOOLO != null;
		if (flag)
		{
			BCBEECABLGG?.BIFAOBCNKPO?.Invoke(KNKLFKGNFDM);
			JGPAKFEOOLO.FIKBFIPGNJJ(DMABCFMOFHP: false);
		}
		JGPAKFEOOLO = null;
		BCBEECABLGG = null;
		JIGBHLMOIPM?.NEEDCEGDPKF();
		NNOFAGIGNKJ();
		EPKGLJCGIFI(ECACABAAFDJ: false);
		if (flag)
		{
			GNGJECFEKEO?.Invoke(obj: false);
		}
	}

	private bool HEALFENHHCB()
	{
		Vector2 vector = HMMMPANIBHE - FONLDPGJLCA;
		float gestureDirectionThresholdPx = CKHFFDJOHEH.GestureDirectionThresholdPx;
		if (Mathf.Abs(vector.x) <= gestureDirectionThresholdPx)
		{
			return Mathf.Abs(vector.y) <= gestureDirectionThresholdPx;
		}
		return false;
	}

	private void HALHJHFHHMB(Camera PKONBMECNDM)
	{
		RectTransform rectTransform = ((OBMAGPKMFIE != null) ? OBMAGPKMFIE : (BMBLNBBEOFC?.transform as RectTransform));
		if (!OIIIDPGKLAL() || rectTransform == null)
		{
			HGHECIDACGC();
			return;
		}
		JIGBHLMOIPM.NLEABILDHJK(rectTransform, PKONBMECNDM);
		JIGBHLMOIPM.MONIIICMEDE(KGLHBNLBMMA: true);
	}
}
