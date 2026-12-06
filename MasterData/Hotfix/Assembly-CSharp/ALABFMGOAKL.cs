using UnityEngine;
using UnityEngine.UI;

internal sealed class ALABFMGOAKL
{
	private GameObject JKGCGJEILDL;

	private CanvasGroup FPONFEJOLFO;

	private float PAEKIIOAMHO;

	private float DBKKOHPFFGI;

	private float NNGMBEAHCCB;

	private float APMIMDDJENN;

	private bool CIAKIKCNICB;

	public float PHKAJCOCOMH
	{
		get
		{
			if (!(FPONFEJOLFO != null))
			{
				return 0f;
			}
			return FPONFEJOLFO.alpha;
		}
	}

	public bool LFCDCINBILJ => !CIAKIKCNICB;

	public void GCOIBHGFMOC()
	{
		CIAKIKCNICB = false;
		APMIMDDJENN = 0f;
		NNGMBEAHCCB = 0f;
		PAEKIIOAMHO = 0f;
		DBKKOHPFFGI = 0f;
		if (JKGCGJEILDL != null)
		{
			Object.Destroy(JKGCGJEILDL);
			JKGCGJEILDL = null;
			FPONFEJOLFO = null;
		}
	}

	public void HODFOHABHAM(float IEELGIJIDAL, float GBCDHGCNHLD)
	{
		LGBEEFBMIFF();
		IEELGIJIDAL = Mathf.Clamp01(IEELGIJIDAL);
		if (GBCDHGCNHLD <= 0f)
		{
			LAGBBMAFNCB(IEELGIJIDAL);
			return;
		}
		PAEKIIOAMHO = PHKAJCOCOMH;
		DBKKOHPFFGI = IEELGIJIDAL;
		NNGMBEAHCCB = GBCDHGCNHLD;
		APMIMDDJENN = 0f;
		CIAKIKCNICB = true;
		AMAIFFJNPBO(IEELGIJIDAL > 0f || PAEKIIOAMHO > 0f);
	}

	public void OKLKJLAPMGP(float MDIJHOFAPFM)
	{
		if (CIAKIKCNICB && !(FPONFEJOLFO == null))
		{
			APMIMDDJENN += MDIJHOFAPFM;
			float num = ((NNGMBEAHCCB > 0f) ? Mathf.Clamp01(APMIMDDJENN / NNGMBEAHCCB) : 1f);
			FPONFEJOLFO.alpha = Mathf.Lerp(PAEKIIOAMHO, DBKKOHPFFGI, num);
			if (!(num < 1f))
			{
				CIAKIKCNICB = false;
				AMAIFFJNPBO(DBKKOHPFFGI > 0f);
			}
		}
	}

	public ALABFMGOAKL()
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

	private void LGBEEFBMIFF()
	{
		if (!(JKGCGJEILDL != null))
		{
			JKGCGJEILDL = new GameObject("DarKovCutsceneFade");
			Object.DontDestroyOnLoad(JKGCGJEILDL);
			JKGCGJEILDL.hideFlags = HideFlags.HideAndDontSave;
			Canvas canvas = JKGCGJEILDL.AddComponent<Canvas>();
			canvas.renderMode = RenderMode.ScreenSpaceOverlay;
			canvas.sortingOrder = 8000;
			JKGCGJEILDL.AddComponent<CanvasScaler>();
			JKGCGJEILDL.AddComponent<GraphicRaycaster>();
			FPONFEJOLFO = JKGCGJEILDL.AddComponent<CanvasGroup>();
			FPONFEJOLFO.alpha = 0f;
			FPONFEJOLFO.blocksRaycasts = false;
			FPONFEJOLFO.interactable = false;
			GameObject gameObject = new GameObject("Mask");
			gameObject.transform.SetParent(JKGCGJEILDL.transform, worldPositionStays: false);
			Image image = gameObject.AddComponent<Image>();
			image.color = Color.black;
			RectTransform rectTransform = image.rectTransform;
			rectTransform.anchorMin = Vector2.zero;
			rectTransform.anchorMax = Vector2.one;
			rectTransform.offsetMin = Vector2.zero;
			rectTransform.offsetMax = Vector2.zero;
		}
	}

	private void AMAIFFJNPBO(bool POAAELKFHKN)
	{
		if (FPONFEJOLFO != null)
		{
			FPONFEJOLFO.blocksRaycasts = POAAELKFHKN;
		}
	}

	public void LAGBBMAFNCB(float NCAKKBGLALN)
	{
		LGBEEFBMIFF();
		NCAKKBGLALN = Mathf.Clamp01(NCAKKBGLALN);
		CIAKIKCNICB = false;
		PAEKIIOAMHO = NCAKKBGLALN;
		DBKKOHPFFGI = NCAKKBGLALN;
		APMIMDDJENN = 0f;
		NNGMBEAHCCB = 0f;
		if (FPONFEJOLFO != null)
		{
			FPONFEJOLFO.alpha = NCAKKBGLALN;
		}
		AMAIFFJNPBO(NCAKKBGLALN > 0f);
	}
}
