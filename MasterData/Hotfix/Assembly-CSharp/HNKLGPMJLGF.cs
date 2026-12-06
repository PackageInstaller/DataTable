using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

internal sealed class HNKLGPMJLGF
{
	private readonly RectTransform JKGCGJEILDL;

	private readonly Text CANLNAKPCAN;

	public HNKLGPMJLGF(RectTransform IIHMKDNGOAA)
	{
		JKGCGJEILDL = IIHMKDNGOAA;
		if (JKGCGJEILDL != null)
		{
			JKGCGJEILDL.localEulerAngles = new Vector3(0f, 0f, -45f);
		}
		LuaBindingNew luaBindingNew = ((IIHMKDNGOAA != null) ? IIHMKDNGOAA.GetComponent<LuaBindingNew>() : null);
		CANLNAKPCAN = ((luaBindingNew != null) ? luaBindingNew.GMBACJEEACH<Text>("mText_Name") : null);
		if (CANLNAKPCAN != null)
		{
			CANLNAKPCAN.raycastTarget = false;
		}
		CanvasGroup canvasGroup = ((IIHMKDNGOAA != null) ? IIHMKDNGOAA.GetComponent<CanvasGroup>() : null);
		if (canvasGroup != null)
		{
			canvasGroup.interactable = false;
			canvasGroup.blocksRaycasts = false;
		}
	}

	public void FEENCLBGFPF(float NLEPJEHDPIN)
	{
		if (JKGCGJEILDL != null)
		{
			JKGCGJEILDL.localScale = Vector3.one * NLEPJEHDPIN;
		}
	}

	public void IKFEKJOELCN(Vector2 OPADFCOKLIM)
	{
		if (JKGCGJEILDL != null)
		{
			JKGCGJEILDL.anchoredPosition = OPADFCOKLIM;
		}
	}

	public void MHCBHMHCEJC(string IMBDBDFDNLH)
	{
		if (CANLNAKPCAN != null)
		{
			CANLNAKPCAN.text = IMBDBDFDNLH ?? string.Empty;
		}
	}

	public void FCHGPGONDMM(bool KGLHBNLBMMA)
	{
		JKGCGJEILDL?.gameObject.JMHGAPHAOEO(KGLHBNLBMMA);
	}
}
