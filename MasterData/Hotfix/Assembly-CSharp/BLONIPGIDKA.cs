using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using GF.DarKov.Guide;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public sealed class BLONIPGIDKA
{
	private const string MPFIOIMBNNH = "AlbumStaging";

	private readonly List<GameObject> JBANPLNIEFF = new List<GameObject>();

	private GameObject HIBKCGELMJI;

	private LuaBindingNew LHEBNPAEMOH;

	private RawImage HEILJAOLGDE;

	[CompilerGenerated]
	private RectTransform EIJPCJIILFC__BackingField;

	[CompilerGenerated]
	private Text KENPPKJMGEA__BackingField;

	[CompilerGenerated]
	private Text NAPBFBAKJEF__BackingField;

	[CompilerGenerated]
	private Image OIMILBCLNDC__BackingField;

	[CompilerGenerated]
	private RectTransform LGNGCLFPDFM__BackingField;

	[CompilerGenerated]
	private RectTransform KDNNECIALNL__BackingField;

	[CompilerGenerated]
	private ScrollListChild OGPKNMALAGK__BackingField;

	[CompilerGenerated]
	private Button DBNEPIMOBGA__BackingField;

	[CompilerGenerated]
	private Button IDEHHHHICMB__BackingField;

	[CompilerGenerated]
	private Button DNEAPPEIKON__BackingField;

	[CompilerGenerated]
	private Animator MGHIKCCHLGE__BackingField;

	[CompilerGenerated]
	private ScrollRect BGGJOKBCDJA__BackingField;

	public RectTransform MEEDMDMIPFM
	{
		[CompilerGenerated]
		get
		{
			return EIJPCJIILFC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			EIJPCJIILFC__BackingField = value;
		}
	}

	public Text KJHDCBDGHLN
	{
		[CompilerGenerated]
		get
		{
			return KENPPKJMGEA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KENPPKJMGEA__BackingField = value;
		}
	}

	public Text IDBHMFEEAAF
	{
		[CompilerGenerated]
		get
		{
			return NAPBFBAKJEF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NAPBFBAKJEF__BackingField = value;
		}
	}

	public Image NPLDFKPBIBA
	{
		[CompilerGenerated]
		get
		{
			return OIMILBCLNDC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OIMILBCLNDC__BackingField = value;
		}
	}

	public RectTransform NOIIOADNKBO
	{
		[CompilerGenerated]
		get
		{
			return LGNGCLFPDFM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LGNGCLFPDFM__BackingField = value;
		}
	}

	public RectTransform PBOCEKMBOBJ
	{
		[CompilerGenerated]
		get
		{
			return KDNNECIALNL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KDNNECIALNL__BackingField = value;
		}
	}

	public ScrollListChild ODHINIJHALB
	{
		[CompilerGenerated]
		get
		{
			return OGPKNMALAGK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OGPKNMALAGK__BackingField = value;
		}
	}

	public Button OGGJCIOFPHK
	{
		[CompilerGenerated]
		get
		{
			return DBNEPIMOBGA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DBNEPIMOBGA__BackingField = value;
		}
	}

	public Button BNFCFLKDEGN
	{
		[CompilerGenerated]
		get
		{
			return IDEHHHHICMB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IDEHHHHICMB__BackingField = value;
		}
	}

	public Button LAJIBPFOJIJ
	{
		[CompilerGenerated]
		get
		{
			return DNEAPPEIKON__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DNEAPPEIKON__BackingField = value;
		}
	}

	public Animator HOBEMOAPPDO
	{
		[CompilerGenerated]
		get
		{
			return MGHIKCCHLGE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MGHIKCCHLGE__BackingField = value;
		}
	}

	public ScrollRect DKBLHDOFDKF
	{
		[CompilerGenerated]
		get
		{
			return BGGJOKBCDJA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BGGJOKBCDJA__BackingField = value;
		}
	}

	public bool AFFJPPPMDLD => HIBKCGELMJI != null;

	private bool AJCOOPAFANM()
	{
		try
		{
			LHEBNPAEMOH = HIBKCGELMJI.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
			HOBEMOAPPDO = JLMICOGNMBA<Animator>("mAnimator", "Root");
			KJHDCBDGHLN = JLMICOGNMBA<Text>("mText_GuideText", "Text_Guide");
			IDBHMFEEAAF = JLMICOGNMBA<Text>("mText_Name", "Text_Name");
			NPLDFKPBIBA = JLMICOGNMBA<Image>("mImage_GuideImage", "Img_GuidePic");
			NOIIOADNKBO = JLMICOGNMBA<RectTransform>("mTrans_PicRoot", "GrpGuidePic");
			PBOCEKMBOBJ = JLMICOGNMBA<RectTransform>("mTrans_VideoRoot", "GrpVideo");
			ODHINIJHALB = JLMICOGNMBA<ScrollListChild>("mProgressBarLayout", "GrpIndicator");
			OGGJCIOFPHK = JLMICOGNMBA<Button>("mBtn_PreviousPageBtn", "Btn_Left");
			BNFCFLKDEGN = JLMICOGNMBA<Button>("mBtn_NextPageBtn", "Btn_Right");
			LAJIBPFOJIJ = JLMICOGNMBA<Button>("mBtn_FinishBtn", "Btn_Close");
			ScrollRect scrollRect = ((KJHDCBDGHLN != null) ? KJHDCBDGHLN.GetComponentInParent<ScrollRect>() : null);
			DKBLHDOFDKF = ((scrollRect != null && scrollRect.transform.IsChildOf(HIBKCGELMJI.transform)) ? scrollRect : null);
		}
		catch (Exception arg)
		{
			ICGIBJMKKJL.HCACLDKOOCC(string.Format("{0} album prefab bind failed: {1}", "[DarKovGuide]", arg));
			return false;
		}
		if (KJHDCBDGHLN != null && NPLDFKPBIBA != null)
		{
			return true;
		}
		if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Guide))
		{
			ICGIBJMKKJL.JDBICMFCDPD("[DarKovGuide] album prefab parts missing" + $" text={KJHDCBDGHLN != null} image={NPLDFKPBIBA != null}");
		}
		return false;
	}

	private static GameObject JMNEMOBDLJN()
	{
		string text = "Assets/_UI/UICommonFramework/ComGuideDialogV2.prefab";
		try
		{
			GameObject gameObject = PBBDCHLHEGL.EOOJPPCBNLE<GameObject>(text);
			if (gameObject == null && IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Guide))
			{
				ICGIBJMKKJL.JDBICMFCDPD("[DarKovGuide] album prefab missing path=" + text);
			}
			return gameObject;
		}
		catch (Exception arg)
		{
			ICGIBJMKKJL.HCACLDKOOCC(string.Format("{0} album prefab load failed path={1} err={2}", "[DarKovGuide]", text, arg));
			return null;
		}
	}

	private void KCLEOEEGIFE(int OGHBDGPNPJM)
	{
		JBANPLNIEFF.Clear();
		if (ODHINIJHALB == null)
		{
			return;
		}
		if (OGHBDGPNPJM <= 1)
		{
			FPNPPHIPMGF(ODHINIJHALB, ECACABAAFDJ: false);
			return;
		}
		for (int i = 0; i < OGHBDGPNPJM; i++)
		{
			Transform transform = ODHINIJHALB.GHHMGPGKEBD();
			Transform transform2 = ((transform != null) ? transform.Find("GrpState/Trans_On") : null);
			JBANPLNIEFF.Add((transform2 != null) ? transform2.gameObject : null);
		}
	}

	private bool GGICELGPIPK(Transform NMHIDLMLBHE)
	{
		if ((!(OGGJCIOFPHK != null) || !NMHIDLMLBHE.IsChildOf(OGGJCIOFPHK.transform)) && (!(BNFCFLKDEGN != null) || !NMHIDLMLBHE.IsChildOf(BNFCFLKDEGN.transform)))
		{
			if (LAJIBPFOJIJ != null)
			{
				return NMHIDLMLBHE.IsChildOf(LAJIBPFOJIJ.transform);
			}
			return false;
		}
		return true;
	}

	public void HCAPFIKDBGJ(int JFDBEBMJNEE, int OGHBDGPNPJM, GJPJLHKCKFK LHKIBIICEFP, Sprite IFECOKPIPNB)
	{
		if (!(HIBKCGELMJI == null) && LHKIBIICEFP != null)
		{
			for (int i = 0; i < JBANPLNIEFF.Count; i++)
			{
				FPNPPHIPMGF(JBANPLNIEFF.get_Item(i), i == JFDBEBMJNEE);
			}
			if (IDBHMFEEAAF != null)
			{
				IDBHMFEEAAF.text = LHKIBIICEFP.GOLAOIABNFD ?? string.Empty;
			}
			if (KJHDCBDGHLN != null)
			{
				KJHDCBDGHLN.text = LHKIBIICEFP.ODABMLGKIBL ?? string.Empty;
			}
			if (DKBLHDOFDKF != null)
			{
				DKBLHDOFDKF.StopMovement();
				DKBLHDOFDKF.verticalNormalizedPosition = 1f;
			}
			FPNPPHIPMGF(NOIIOADNKBO, ECACABAAFDJ: true);
			if (NPLDFKPBIBA != null)
			{
				NPLDFKPBIBA.sprite = IFECOKPIPNB;
				NPLDFKPBIBA.enabled = IFECOKPIPNB != null;
			}
			bool flag = JFDBEBMJNEE >= OGHBDGPNPJM - 1;
			FPNPPHIPMGF(OGGJCIOFPHK, JFDBEBMJNEE > 0);
			FPNPPHIPMGF(BNFCFLKDEGN, !flag);
			FPNPPHIPMGF(LAJIBPFOJIJ, flag);
		}
	}

	private void DDJJGOJEPEK()
	{
		RawImage rawImage = HEILJAOLGDE;
		if (rawImage == null)
		{
			Transform transform = CNGIIHMCKKL.JICBBPKPFFC(HIBKCGELMJI.transform, "ImgGlass");
			rawImage = ((transform != null) ? transform.GetComponent<RawImage>() : null);
		}
		FPNPPHIPMGF(rawImage, ECACABAAFDJ: false);
		FPNPPHIPMGF(NOIIOADNKBO, ECACABAAFDJ: false);
		FPNPPHIPMGF(PBOCEKMBOBJ, ECACABAAFDJ: false);
	}

	public bool LCDPGLOIAGK(RectTransform NMMILDIJDLE, int OGHBDGPNPJM, Action HDBBEMFDDCG)
	{
		if (HIBKCGELMJI != null)
		{
			FKBEHNIDJED();
		}
		if (NMMILDIJDLE == null || OGHBDGPNPJM <= 0)
		{
			return false;
		}
		GameObject gameObject = JMNEMOBDLJN();
		if (gameObject == null)
		{
			return false;
		}
		if (!NALMNFKJGKE(gameObject, NMMILDIJDLE))
		{
			FKBEHNIDJED();
			return false;
		}
		MEEDMDMIPFM = HIBKCGELMJI.transform as RectTransform;
		if (MEEDMDMIPFM == null)
		{
			FKBEHNIDJED();
			return false;
		}
		CNGIIHMCKKL.CNKNDIFCNKF(MEEDMDMIPFM);
		if (!AJCOOPAFANM())
		{
			FKBEHNIDJED();
			return false;
		}
		DDJJGOJEPEK();
		KCLEOEEGIFE(OGHBDGPNPJM);
		AMAIFFJNPBO(HDBBEMFDDCG);
		return true;
	}

	public void FKBEHNIDJED()
	{
		if (HIBKCGELMJI != null)
		{
			UnityEngine.Object.Destroy(HIBKCGELMJI);
		}
		HIBKCGELMJI = null;
		LHEBNPAEMOH = null;
		HEILJAOLGDE = null;
		JBANPLNIEFF.Clear();
		MEEDMDMIPFM = null;
		KJHDCBDGHLN = null;
		IDBHMFEEAAF = null;
		NPLDFKPBIBA = null;
		NOIIOADNKBO = null;
		PBOCEKMBOBJ = null;
		ODHINIJHALB = null;
		OGGJCIOFPHK = null;
		BNFCFLKDEGN = null;
		LAJIBPFOJIJ = null;
		HOBEMOAPPDO = null;
		DKBLHDOFDKF = null;
	}

	private bool NALMNFKJGKE(GameObject JOKHGFMKLHL, RectTransform NMMILDIJDLE)
	{
		GameObject gameObject = null;
		try
		{
			gameObject = new GameObject("AlbumStaging", typeof(RectTransform));
			gameObject.SetActive(value: false);
			gameObject.transform.SetParent(NMMILDIJDLE, worldPositionStays: false);
			HIBKCGELMJI = UnityEngine.Object.Instantiate(JOKHGFMKLHL, gameObject.transform, worldPositionStays: false);
			if (HIBKCGELMJI == null)
			{
				return false;
			}
			GrabScreen[] componentsInChildren = HIBKCGELMJI.GetComponentsInChildren<GrabScreen>(includeInactive: true);
			foreach (GrabScreen grabScreen in componentsInChildren)
			{
				if (!(grabScreen == null))
				{
					if (HEILJAOLGDE == null)
					{
						HEILJAOLGDE = grabScreen.BackgroundRawImage;
					}
					UnityEngine.Object.DestroyImmediate(grabScreen);
				}
			}
			Animator[] componentsInChildren2 = HIBKCGELMJI.GetComponentsInChildren<Animator>(includeInactive: true);
			for (int j = 0; j < componentsInChildren2.Length; j++)
			{
				if (componentsInChildren2[j] != null)
				{
					componentsInChildren2[j].updateMode = AnimatorUpdateMode.UnscaledTime;
				}
			}
			HIBKCGELMJI.transform.SetParent(NMMILDIJDLE, worldPositionStays: false);
			return true;
		}
		catch (Exception arg)
		{
			ICGIBJMKKJL.HCACLDKOOCC(string.Format("{0} album prefab instantiate failed: {1}", "[DarKovGuide]", arg));
			return false;
		}
		finally
		{
			if (gameObject != null)
			{
				UnityEngine.Object.Destroy(gameObject);
			}
		}
	}

	private T JLMICOGNMBA<T>(string BOMHHCJPABE, string IDCDGIOHPGO) where T : Component
	{
		T val = null;
		if (LHEBNPAEMOH != null)
		{
			val = LHEBNPAEMOH.GMBACJEEACH<T>(BOMHHCJPABE);
		}
		if (val != null)
		{
			return val;
		}
		if (string.IsNullOrEmpty(IDCDGIOHPGO))
		{
			return null;
		}
		Transform transform = CNGIIHMCKKL.JICBBPKPFFC(HIBKCGELMJI.transform, IDCDGIOHPGO);
		if (transform == null)
		{
			return null;
		}
		return transform.GetComponent<T>();
	}

	private void AMAIFFJNPBO(Action HDBBEMFDDCG)
	{
		Transform transform = null;
		Transform iIHMKDNGOAA = null;
		Transform iIHMKDNGOAA2 = null;
		if (DKBLHDOFDKF != null)
		{
			transform = ((DKBLHDOFDKF.viewport != null) ? DKBLHDOFDKF.viewport : DKBLHDOFDKF.transform);
			iIHMKDNGOAA = ((DKBLHDOFDKF.verticalScrollbar != null) ? DKBLHDOFDKF.verticalScrollbar.transform : null);
			iIHMKDNGOAA2 = ((DKBLHDOFDKF.horizontalScrollbar != null) ? DKBLHDOFDKF.horizontalScrollbar.transform : null);
		}
		Graphic[] componentsInChildren = MEEDMDMIPFM.GetComponentsInChildren<Graphic>(includeInactive: true);
		foreach (Graphic graphic in componentsInChildren)
		{
			if (!(graphic == null) && !GGICELGPIPK(graphic.transform) && !KCJLNFHAPLE(graphic.transform, transform) && !KCJLNFHAPLE(graphic.transform, iIHMKDNGOAA) && !KCJLNFHAPLE(graphic.transform, iIHMKDNGOAA2))
			{
				graphic.raycastTarget = false;
			}
		}
		if (transform != null)
		{
			transform.gameObject.AddComponent<DarKovGuideAlbumTapRelay>().DNGOOEBKGBL(HDBBEMFDDCG);
		}
	}

	private static bool KCJLNFHAPLE(Transform NMHIDLMLBHE, Transform IIHMKDNGOAA)
	{
		if (IIHMKDNGOAA != null)
		{
			return NMHIDLMLBHE.IsChildOf(IIHMKDNGOAA);
		}
		return false;
	}

	private static void FPNPPHIPMGF(Component BHKDNMIMMFI, bool ECACABAAFDJ)
	{
		if (BHKDNMIMMFI != null)
		{
			FPNPPHIPMGF(BHKDNMIMMFI.gameObject, ECACABAAFDJ);
		}
	}

	private static void FPNPPHIPMGF(GameObject PJIBLJBPEAO, bool ECACABAAFDJ)
	{
		if (PJIBLJBPEAO != null && PJIBLJBPEAO.activeSelf != ECACABAAFDJ)
		{
			PJIBLJBPEAO.SetActive(ECACABAAFDJ);
		}
	}
}
