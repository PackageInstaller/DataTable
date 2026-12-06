using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public sealed class NPIJMCCNMIH : AKKFPAFPIJA
{
	private GameObject LDJLJEBKDNF;

	private Text GNOIJCFGHHH;

	private Text OBFGEECDDJO;

	private Image ANOCFAGKKFI;

	private void LPGJJLFBFHO(RectTransform NMMILDIJDLE)
	{
		LDJLJEBKDNF = new GameObject("PoiCountdownRoot", typeof(RectTransform), typeof(Image));
		RectTransform component = LDJLJEBKDNF.GetComponent<RectTransform>();
		component.SetParent(NMMILDIJDLE, worldPositionStays: false);
		component.anchorMin = new Vector2(0.5f, 1f);
		component.anchorMax = new Vector2(0.5f, 1f);
		component.pivot = new Vector2(0.5f, 1f);
		component.anchoredPosition = new Vector2(0f, -120f);
		component.sizeDelta = new Vector2(320f, 84f);
		LDJLJEBKDNF.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.65f);
		GNOIJCFGHHH = PKDAKJPLAOJ("PoiCountdownTitle", component, new Vector2(0f, -18f), 24);
		OBFGEECDDJO = PKDAKJPLAOJ("PoiCountdownTime", component, new Vector2(0f, -48f), 22);
		RectTransform nMMILDIJDLE = CEFGHGPBNJM(component);
		ANOCFAGKKFI = NPBNFAIIJIF(nMMILDIJDLE);
	}

	protected override void BNFHAFJAGEO(LuaBindingNew JFECKPKINIC)
	{
		LPGJJLFBFHO(JFECKPKINIC.gameObject.transform as RectTransform);
		FCHGPGONDMM(KGLHBNLBMMA: false);
	}

	public void FCHGPGONDMM(bool KGLHBNLBMMA)
	{
		LDJLJEBKDNF.SetActive(KGLHBNLBMMA);
	}

	public void BIFJGDAKDMK(float GOOLHNKABCB, float BGLGFIOOHLK)
	{
		OBFGEECDDJO.text = $"{Mathf.Max(0f, GOOLHNKABCB):F1}s";
		float fillAmount = ((BGLGFIOOHLK <= 0.01f) ? 0f : Mathf.Clamp01(GOOLHNKABCB / BGLGFIOOHLK));
		ANOCFAGKKFI.fillAmount = fillAmount;
	}

	public unsafe NPIJMCCNMIH()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
		*(_003F*)(nint)/*Error near IL_0004: Stack underflow*/ = /*Error near IL_0004: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public void OGGCIBGBFGL(string FGEANDDHBBM)
	{
		GNOIJCFGHHH.text = (string.IsNullOrEmpty(FGEANDDHBBM) ? "限时射击" : FGEANDDHBBM);
	}

	public override void EJLDJNIEGDA()
	{
		if (LDJLJEBKDNF != null)
		{
			Object.Destroy(LDJLJEBKDNF);
		}
	}

	private static Image NPBNFAIIJIF(RectTransform NMMILDIJDLE)
	{
		GameObject gameObject = new GameObject("PoiCountdownFill", typeof(RectTransform), typeof(Image));
		RectTransform component = gameObject.GetComponent<RectTransform>();
		component.SetParent(NMMILDIJDLE, worldPositionStays: false);
		component.anchorMin = Vector2.zero;
		component.anchorMax = Vector2.one;
		component.offsetMin = Vector2.zero;
		component.offsetMax = Vector2.zero;
		Image component2 = gameObject.GetComponent<Image>();
		component2.type = Image.Type.Filled;
		component2.fillMethod = Image.FillMethod.Horizontal;
		component2.fillOrigin = 0;
		component2.fillAmount = 1f;
		component2.color = new Color(1f, 0.72f, 0.1f, 0.95f);
		return component2;
	}

	private static RectTransform CEFGHGPBNJM(RectTransform NMMILDIJDLE)
	{
		GameObject gameObject = new GameObject("PoiCountdownProgress", typeof(RectTransform), typeof(Image));
		RectTransform component = gameObject.GetComponent<RectTransform>();
		component.SetParent(NMMILDIJDLE, worldPositionStays: false);
		component.anchorMin = new Vector2(0.5f, 0f);
		component.anchorMax = new Vector2(0.5f, 0f);
		component.pivot = new Vector2(0.5f, 0f);
		component.anchoredPosition = new Vector2(0f, 12f);
		component.sizeDelta = new Vector2(280f, 14f);
		gameObject.GetComponent<Image>().color = new Color(1f, 1f, 1f, 0.15f);
		return component;
	}

	private static Text PKDAKJPLAOJ(string LOFOELMBDBM, RectTransform NMMILDIJDLE, Vector2 OPADFCOKLIM, int JANPGDKKKIN)
	{
		GameObject gameObject = new GameObject(LOFOELMBDBM, typeof(RectTransform), typeof(Text));
		RectTransform component = gameObject.GetComponent<RectTransform>();
		component.SetParent(NMMILDIJDLE, worldPositionStays: false);
		component.anchorMin = new Vector2(0.5f, 1f);
		component.anchorMax = new Vector2(0.5f, 1f);
		component.pivot = new Vector2(0.5f, 1f);
		component.anchoredPosition = OPADFCOKLIM;
		component.sizeDelta = new Vector2(280f, 26f);
		Text component2 = gameObject.GetComponent<Text>();
		component2.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
		component2.alignment = TextAnchor.MiddleCenter;
		component2.fontSize = JANPGDKKKIN;
		component2.color = Color.white;
		return component2;
	}
}
