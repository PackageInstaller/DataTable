using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace GF.DarKov.Guide;

public sealed class DarKovGuideCanvas : MonoBehaviour
{
	private struct KBECBMHIBOD
	{
		public object GIHKAGKCKEL;

		public float PHKAJCOCOMH;

		public Material IEDCOHHHLFK;

		public DGHCNMBKEDF GLELBIHCBFC;
	}

	private readonly List<Action> PJDMEECIEIP = new List<Action>();

	private readonly List<Action> HOKGBBLJGJE = new List<Action>();

	private readonly List<KBECBMHIBOD> CAGKHAEDOIF = new List<KBECBMHIBOD>(4);

	private Action<CCFPEKLEMFO, PointerEventData> FIMMGDNLHJB;

	private readonly List<DarKovGuideFadeOutFx> DFJDOJIKONM = new List<DarKovGuideFadeOutFx>(2);

	private Canvas NCJNIAKGDKG;

	private RectTransform JKGCGJEILDL;

	private RectTransform IGCMLFPNIFG;

	private DarKovGuideMaskGraphic OGAOHGBIIHH;

	private float CMCNHBLIHHG;

	private float PPFDJBEOEBM;

	private bool KGOGEOPBKBC;

	private bool AAADEEOLEGD;

	private bool PJNECMPCLNG;

	private bool DDGPOKJKPHO;

	[CompilerGenerated]
	private Action<bool> NDAFHLIDMJJ__BackingField;

	public Action<bool> EECPMNBLMPP
	{
		[CompilerGenerated]
		get
		{
			return NDAFHLIDMJJ__BackingField;
		}
		[CompilerGenerated]
		set
		{
			NDAFHLIDMJJ__BackingField = value;
		}
	}

	public RectTransform NGKDJOAJPGD => IGCMLFPNIFG;

	public RectTransform FHGMNJFEAMP
	{
		get
		{
			if (!(OGAOHGBIIHH != null))
			{
				return null;
			}
			return OGAOHGBIIHH.rectTransform;
		}
	}

	public DarKovGuideMaskGraphic GDICCENBCMF => OGAOHGBIIHH;

	public int LPPDPGOGGEF => PJDMEECIEIP.Count;

	public int HIBGOGALKCC => CAGKHAEDOIF.Count;

	public float PPELELDIEJD => CMCNHBLIHHG;

	public bool NDCNPBCFODN
	{
		get
		{
			if (!gameObject.activeInHierarchy)
			{
				return false;
			}
			if (!(CMCNHBLIHHG > 0f))
			{
				return MBFHEPEDGGM;
			}
			return true;
		}
	}

	public bool MBFHEPEDGGM
	{
		get
		{
			if (!gameObject.activeInHierarchy || OGAOHGBIIHH == null)
			{
				return false;
			}
			if (OGAOHGBIIHH.isActiveAndEnabled)
			{
				return OGAOHGBIIHH.raycastTarget;
			}
			return false;
		}
	}

	public static DarKovGuideCanvas CPHAJOBJLKL()
	{
		DarKovGuideCanvas darKovGuideCanvas = new GameObject("DarKovGuideCanvas", typeof(RectTransform)).AddComponent<DarKovGuideCanvas>();
		darKovGuideCanvas.LCDPGLOIAGK();
		return darKovGuideCanvas;
	}

	private void IPIECMDOHNP(int JFDBEBMJNEE)
	{
		if (!(OGAOHGBIIHH == null))
		{
			if (JFDBEBMJNEE < 0)
			{
				OGAOHGBIIHH.MIPBIMDNGOK(null);
				OGAOHGBIIHH.JHMAFMOFLIJ();
			}
			else
			{
				KBECBMHIBOD kBECBMHIBOD = CAGKHAEDOIF.get_Item(JFDBEBMJNEE);
				OGAOHGBIIHH.MIPBIMDNGOK(kBECBMHIBOD.IEDCOHHHLFK);
				OGAOHGBIIHH.FGKCKKDLHIC(in kBECBMHIBOD.GLELBIHCBFC);
			}
		}
	}

	internal void MBFNDPEFDLD()
	{
		AAADEEOLEGD = false;
		HOKGBBLJGJE.Clear();
		for (int i = 0; i < PJDMEECIEIP.Count; i++)
		{
			HOKGBBLJGJE.Add(PJDMEECIEIP.get_Item(i));
		}
		for (int j = 0; j < HOKGBBLJGJE.Count; j++)
		{
			try
			{
				HOKGBBLJGJE.get_Item(j)();
			}
			catch (Exception arg)
			{
				ICGIBJMKKJL.HCACLDKOOCC(string.Format("{0} click listener failed: {1}", "[DarKovGuide]", arg));
			}
			if (AAADEEOLEGD)
			{
				break;
			}
		}
		HOKGBBLJGJE.Clear();
		EECPMNBLMPP?.Invoke(AAADEEOLEGD);
	}

	private void EKFHBGMDMGL()
	{
		ICGIBJMKKJL.JDBICMFCDPD("[DarKovGuide] host ui group canvas unavailable, fallback to standalone canvas:" + $" group={KOOODOBOGBA.OFPKOLFGBEM.Tutorial} order={500}");
		UnityEngine.Object.DontDestroyOnLoad(gameObject);
		NCJNIAKGDKG = gameObject.AddComponent<Canvas>();
		NCJNIAKGDKG.renderMode = RenderMode.ScreenSpaceOverlay;
		NCJNIAKGDKG.sortingOrder = 500;
		CanvasScaler canvasScaler = gameObject.AddComponent<CanvasScaler>();
		canvasScaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
		canvasScaler.referenceResolution = new Vector2(1920f, 1080f);
		canvasScaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
		canvasScaler.matchWidthOrHeight = 0.5f;
		gameObject.AddComponent<GraphicRaycaster>();
	}

	private void HBDOKIEHPAP(RectTransform EIPIMJNNHOG)
	{
		JKGCGJEILDL.SetParent(EIPIMJNNHOG, worldPositionStays: false);
		CNGIIHMCKKL.CNKNDIFCNKF(JKGCGJEILDL);
		JKGCGJEILDL.localScale = Vector3.one;
		JKGCGJEILDL.SetAsLastSibling();
		gameObject.layer = EIPIMJNNHOG.gameObject.layer;
		DDGPOKJKPHO = true;
	}

	private void CGKCJAAOOHN()
	{
		for (int num = DFJDOJIKONM.Count - 1; num >= 0; num--)
		{
			DarKovGuideFadeOutFx darKovGuideFadeOutFx = DFJDOJIKONM.get_Item(num);
			if (darKovGuideFadeOutFx != null)
			{
				UnityEngine.Object.Destroy(darKovGuideFadeOutFx.gameObject);
			}
		}
		DFJDOJIKONM.Clear();
	}

	private void GHJHAHDHLDE()
	{
		if (!(OGAOHGBIIHH == null))
		{
			bool flag = PJNECMPCLNG || PJDMEECIEIP.Count > 0;
			OGAOHGBIIHH.raycastTarget = flag;
			BPLOIPFKKOA(flag);
			if (!OGAOHGBIIHH.gameObject.activeSelf)
			{
				OGAOHGBIIHH.gameObject.SetActive(value: true);
			}
		}
	}

	private static RectTransform IDGNAOLHDLF()
	{
		try
		{
			KOOODOBOGBA kOOODOBOGBA = Singleton<KOOODOBOGBA>.Instance;
			if (kOOODOBOGBA == null || kOOODOBOGBA.PKOABFKOMGC == null)
			{
				return null;
			}
			KOOODOBOGBA.CEPFGOGEGON cEPFGOGEGON = kOOODOBOGBA.NKLIIDBBFEL(KOOODOBOGBA.OFPKOLFGBEM.Tutorial);
			if (cEPFGOGEGON == null)
			{
				return null;
			}
			Canvas canvas = cEPFGOGEGON.NJGOAIEBIIC();
			if (canvas == null)
			{
				return null;
			}
			return canvas.transform as RectTransform;
		}
		catch (Exception arg)
		{
			ICGIBJMKKJL.JDBICMFCDPD("[DarKovGuide] resolve host ui group failed:" + $" group={KOOODOBOGBA.OFPKOLFGBEM.Tutorial} err={arg}");
			return null;
		}
	}

	private void Update()
	{
		if (OGAOHGBIIHH != null && !Mathf.Approximately(PPFDJBEOEBM, CMCNHBLIHHG))
		{
			PPFDJBEOEBM = Mathf.MoveTowards(PPFDJBEOEBM, CMCNHBLIHHG, Time.unscaledDeltaTime / 0.2f);
			BPLOIPFKKOA(PJNECMPCLNG || PJDMEECIEIP.Count > 0);
		}
		if (KGOGEOPBKBC && DFJDOJIKONM.Count == 0 && PPFDJBEOEBM <= 0.001f)
		{
			KGOGEOPBKBC = false;
			gameObject.SetActive(value: false);
		}
	}

	public void FPNPPHIPMGF(bool ECACABAAFDJ)
	{
		if (ECACABAAFDJ)
		{
			KGOGEOPBKBC = false;
			if (!gameObject.activeSelf)
			{
				CGKCJAAOOHN();
				gameObject.SetActive(value: true);
			}
			if (DDGPOKJKPHO)
			{
				JKGCGJEILDL.SetAsLastSibling();
			}
		}
		else if (gameObject.activeSelf && (DFJDOJIKONM.Count > 0 || PPFDJBEOEBM > 0.001f))
		{
			KGOGEOPBKBC = true;
		}
		else if (gameObject.activeSelf)
		{
			gameObject.SetActive(value: false);
		}
	}

	public void MAOICOIFFCL(Action<CCFPEKLEMFO, PointerEventData> FGNENDIPBHM)
	{
		if (FGNENDIPBHM != null && FIMMGDNLHJB == FGNENDIPBHM)
		{
			FIMMGDNLHJB = null;
		}
	}

	public void MJDEFGKCCOH()
	{
		if (CAGKHAEDOIF.Count != 0)
		{
			CAGKHAEDOIF.Clear();
			OKCBMFHDJHE();
		}
	}

	public void AJHHGNLJDNP(object AGFOOEIJDHF, float NCAKKBGLALN, Material GBHHJDCNCLH, in DGHCNMBKEDF JKDPOBFJOMH)
	{
		PEBPJBOHEBE(AGFOOEIJDHF, NCAKKBGLALN, GBHHJDCNCLH, in JKDPOBFJOMH);
	}

	public void KKJIBDODCOB()
	{
		AAADEEOLEGD = true;
	}

	public void NOOCIOPKIHB()
	{
		FIMMGDNLHJB = null;
	}

	public void KBCFDAKOHCJ(bool BCNIGBJPAIF)
	{
		if (PJNECMPCLNG != BCNIGBJPAIF)
		{
			PJNECMPCLNG = BCNIGBJPAIF;
			GHJHAHDHLDE();
		}
	}

	private void LCDPGLOIAGK()
	{
		JKGCGJEILDL = GetComponent<RectTransform>();
		RectTransform rectTransform = IDGNAOLHDLF();
		if (rectTransform != null)
		{
			HBDOKIEHPAP(rectTransform);
		}
		else
		{
			EKFHBGMDMGL();
		}
		RectTransform rectTransform2 = CNGIIHMCKKL.AFGIMAPGLEJ(JKGCGJEILDL, "Mask");
		OGAOHGBIIHH = rectTransform2.gameObject.AddComponent<DarKovGuideMaskGraphic>();
		OGAOHGBIIHH.color = Color.clear;
		OGAOHGBIIHH.raycastTarget = false;
		CNGIIHMCKKL.CNKNDIFCNKF(rectTransform2);
		rectTransform2.gameObject.AddComponent<DarKovGuideClickCatcher>().DNGOOEBKGBL(this);
		IGCMLFPNIFG = CNGIIHMCKKL.AFGIMAPGLEJ(JKGCGJEILDL, "Content");
		CNGIIHMCKKL.CNKNDIFCNKF(IGCMLFPNIFG);
		GHJHAHDHLDE();
	}

	public void ENKMJPOLGHA(GameObject IEELGIJIDAL)
	{
		if (!(IEELGIJIDAL == null))
		{
			if (!gameObject.activeInHierarchy)
			{
				UnityEngine.Object.Destroy(IEELGIJIDAL);
				return;
			}
			DarKovGuideFadeOutFx darKovGuideFadeOutFx = IEELGIJIDAL.AddComponent<DarKovGuideFadeOutFx>();
			darKovGuideFadeOutFx.DPKIFEBIKEK(this, 0.2f);
			DFJDOJIKONM.Add(darKovGuideFadeOutFx);
		}
	}

	public void FKBEHNIDJED()
	{
		PJDMEECIEIP.Clear();
		CAGKHAEDOIF.Clear();
		DFJDOJIKONM.Clear();
		FIMMGDNLHJB = null;
		EECPMNBLMPP = null;
		PJNECMPCLNG = false;
		CMCNHBLIHHG = 0f;
		PPFDJBEOEBM = 0f;
		KGOGEOPBKBC = false;
		if (gameObject != null)
		{
			UnityEngine.Object.Destroy(gameObject);
		}
	}

	private void PEBPJBOHEBE(object AGFOOEIJDHF, float NCAKKBGLALN, Material GBHHJDCNCLH, in DGHCNMBKEDF JKDPOBFJOMH)
	{
		if (AGFOOEIJDHF == null)
		{
			return;
		}
		KBECBMHIBOD FMDHHEJLPML = new KBECBMHIBOD
		{
			GIHKAGKCKEL = AGFOOEIJDHF,
			PHKAJCOCOMH = Mathf.Clamp01(NCAKKBGLALN),
			IEDCOHHHLFK = GBHHJDCNCLH,
			GLELBIHCBFC = JKDPOBFJOMH
		};
		for (int i = 0; i < CAGKHAEDOIF.Count; i++)
		{
			if (CAGKHAEDOIF.get_Item(i).GIHKAGKCKEL == AGFOOEIJDHF)
			{
				if (!LOIHMPBOEHI(CAGKHAEDOIF.get_Item(i), in FMDHHEJLPML))
				{
					CAGKHAEDOIF.set_Item(i, FMDHHEJLPML);
					OKCBMFHDJHE();
				}
				return;
			}
		}
		CAGKHAEDOIF.Add(FMDHHEJLPML);
		OKCBMFHDJHE();
	}

	public void KFEHMMKEJLO(Action FGNENDIPBHM)
	{
		if (FGNENDIPBHM != null && !PJDMEECIEIP.Contains(FGNENDIPBHM))
		{
			PJDMEECIEIP.Add(FGNENDIPBHM);
			GHJHAHDHLDE();
		}
	}

	private static bool LOIHMPBOEHI(in KBECBMHIBOD ACCGGGPIHAM, in KBECBMHIBOD FMDHHEJLPML)
	{
		if (!Mathf.Approximately(ACCGGGPIHAM.PHKAJCOCOMH, FMDHHEJLPML.PHKAJCOCOMH) || ACCGGGPIHAM.IEDCOHHHLFK != FMDHHEJLPML.IEDCOHHHLFK)
		{
			return false;
		}
		if (ACCGGGPIHAM.GLELBIHCBFC.CLMHKIKNFKA != FMDHHEJLPML.GLELBIHCBFC.CLMHKIKNFKA)
		{
			return false;
		}
		if (!ACCGGGPIHAM.GLELBIHCBFC.CLMHKIKNFKA)
		{
			return true;
		}
		if (ACCGGGPIHAM.GLELBIHCBFC.LLNFIDOBHCG == FMDHHEJLPML.GLELBIHCBFC.LLNFIDOBHCG && ACCGGGPIHAM.GLELBIHCBFC.DOIHBEDFAOC == FMDHHEJLPML.GLELBIHCBFC.DOIHBEDFAOC && ACCGGGPIHAM.GLELBIHCBFC.ONFJAIKAFNB == FMDHHEJLPML.GLELBIHCBFC.ONFJAIKAFNB && Mathf.Approximately(ACCGGGPIHAM.GLELBIHCBFC.HBGMFPIEBEO, FMDHHEJLPML.GLELBIHCBFC.HBGMFPIEBEO))
		{
			return Mathf.Approximately(ACCGGGPIHAM.GLELBIHCBFC.EIDIBPDDAPG, FMDHHEJLPML.GLELBIHCBFC.EIDIBPDDAPG);
		}
		return false;
	}

	internal void JABDDOIKCMA(CCFPEKLEMFO GEGHENLENEF, PointerEventData IKDKPBFGCLO)
	{
		if (FIMMGDNLHJB == null)
		{
			return;
		}
		try
		{
			FIMMGDNLHJB(GEGHENLENEF, IKDKPBFGCLO);
		}
		catch (Exception arg)
		{
			ICGIBJMKKJL.HCACLDKOOCC(string.Format("{0} drag listener failed phase={1}: {2}", "[DarKovGuide]", GEGHENLENEF, arg));
		}
	}

	public void LFAJHPMOEAG(object AGFOOEIJDHF, float NCAKKBGLALN)
	{
		PEBPJBOHEBE(AGFOOEIJDHF, NCAKKBGLALN, null, DGHCNMBKEDF.GBAGCEGMLIF);
	}

	public void JMDKDJCIDHK()
	{
		if (PJDMEECIEIP.Count != 0)
		{
			PJDMEECIEIP.Clear();
			GHJHAHDHLDE();
		}
	}

	public void AMBEJMCOPND(Action FGNENDIPBHM)
	{
		if (FGNENDIPBHM != null && PJDMEECIEIP.Remove(FGNENDIPBHM))
		{
			GHJHAHDHLDE();
		}
	}

	private void BPLOIPFKKOA(bool POAAELKFHKN)
	{
		OGAOHGBIIHH.color = new Color(0f, 0f, 0f, PPFDJBEOEBM);
		bool flag = POAAELKFHKN || PPFDJBEOEBM > 0.001f;
		if (OGAOHGBIIHH.enabled != flag)
		{
			OGAOHGBIIHH.enabled = flag;
		}
	}

	private void OKCBMFHDJHE()
	{
		float num = 0f;
		int jFDBEBMJNEE = -1;
		for (int i = 0; i < CAGKHAEDOIF.Count; i++)
		{
			KBECBMHIBOD kBECBMHIBOD = CAGKHAEDOIF.get_Item(i);
			if (kBECBMHIBOD.PHKAJCOCOMH > num)
			{
				num = kBECBMHIBOD.PHKAJCOCOMH;
			}
			if (kBECBMHIBOD.IEDCOHHHLFK != null)
			{
				jFDBEBMJNEE = i;
			}
		}
		CMCNHBLIHHG = num;
		IPIECMDOHNP(jFDBEBMJNEE);
		GHJHAHDHLDE();
	}

	public void FOBJCNDHLHH(object AGFOOEIJDHF)
	{
		if (AGFOOEIJDHF == null)
		{
			return;
		}
		for (int i = 0; i < CAGKHAEDOIF.Count; i++)
		{
			if (CAGKHAEDOIF.get_Item(i).GIHKAGKCKEL == AGFOOEIJDHF)
			{
				CAGKHAEDOIF.RemoveAt(i);
				OKCBMFHDJHE();
				break;
			}
		}
	}

	public void FGAOHEKFFOO(Action<CCFPEKLEMFO, PointerEventData> FGNENDIPBHM)
	{
		if (FGNENDIPBHM != null)
		{
			if (FIMMGDNLHJB != null && FIMMGDNLHJB != FGNENDIPBHM)
			{
				ICGIBJMKKJL.JDBICMFCDPD("[DarKovGuide] drag listener replaced(同一步不该有两个拖拽条件在挂监听)");
			}
			FIMMGDNLHJB = FGNENDIPBHM;
		}
	}

	internal void KBHDFJKDHPN(DarKovGuideFadeOutFx LPMJINJEHIA)
	{
		DFJDOJIKONM.Remove(LPMJINJEHIA);
	}
}
