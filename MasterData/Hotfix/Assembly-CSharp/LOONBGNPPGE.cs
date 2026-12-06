using UnityEngine;
using UnityEngine.UI;

public static class LOONBGNPPGE
{
	private const float IDFOIEGPFHN = 20f;

	private const float FGKIEKEEJNG = 0.11f;

	private const float ONEMLOJBMOL = 5f;

	private static void MOPFJEHNDDE(ScrollRect DGDEAALIDFK)
	{
		if (!(DGDEAALIDFK == null))
		{
			DGDEAALIDFK.vertical = true;
			if (DGDEAALIDFK.verticalScrollbar != null)
			{
				DGDEAALIDFK.verticalScrollbar.transform.IDHJKFFKNME(JLDANEKNAAH: true);
			}
		}
	}

	private static float NNNFCAGMOMP(RectTransform IIHMKDNGOAA)
	{
		if (IIHMKDNGOAA == null)
		{
			return 0f;
		}
		VerticalLayoutGroup component = IIHMKDNGOAA.GetComponent<VerticalLayoutGroup>();
		if (!(component != null))
		{
			return ILIOIDJNIBG(IIHMKDNGOAA);
		}
		return OMAJGALGNKH(IIHMKDNGOAA, component);
	}

	private static void JMAFKLMNKHB(ScrollRect DGDEAALIDFK)
	{
		if (!(DGDEAALIDFK == null))
		{
			DGDEAALIDFK.vertical = false;
			DGDEAALIDFK.StopMovement();
			DGDEAALIDFK.normalizedPosition = new Vector2(0f, 1f);
			if (DGDEAALIDFK.verticalScrollbar != null)
			{
				DGDEAALIDFK.verticalScrollbar.transform.IDHJKFFKNME(JLDANEKNAAH: false);
			}
		}
	}

	private static void BDHBDNAJODE(RectTransform AJCPPGBMDJO, Camera CHDILGJOOFN, out Vector2 AHODKMPDNEP, out Vector2 HIDMHKCBMGC)
	{
		Vector3[] array = new Vector3[4];
		AJCPPGBMDJO.GetWorldCorners(array);
		AHODKMPDNEP = RectTransformUtility.WorldToScreenPoint(CHDILGJOOFN, array[0]);
		HIDMHKCBMGC = AHODKMPDNEP;
		for (int i = 1; i < array.Length; i++)
		{
			Vector2 rhs = RectTransformUtility.WorldToScreenPoint(CHDILGJOOFN, array[i]);
			AHODKMPDNEP = Vector2.Min(AHODKMPDNEP, rhs);
			HIDMHKCBMGC = Vector2.Max(HIDMHKCBMGC, rhs);
		}
	}

	private static void EDDFANCGBCI(RectTransform AGLPPKEIENE)
	{
		Canvas.ForceUpdateCanvases();
		LayoutRebuilder.ForceRebuildLayoutImmediate(AGLPPKEIENE);
		ScrollRect componentInChildren = AGLPPKEIENE.GetComponentInChildren<ScrollRect>(includeInactive: true);
		if (componentInChildren != null && componentInChildren.content != null)
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate(componentInChildren.content);
			LayoutRebuilder.ForceRebuildLayoutImmediate(AGLPPKEIENE);
		}
	}

	private static float ILIOIDJNIBG(RectTransform IIHMKDNGOAA)
	{
		bool flag = false;
		float num = 0f;
		float num2 = 0f;
		Vector3[] array = new Vector3[4];
		for (int i = 0; i < IIHMKDNGOAA.childCount; i++)
		{
			if (!(IIHMKDNGOAA.GetChild(i) is RectTransform rectTransform) || !rectTransform.gameObject.activeSelf || LMNMHMGKHJH(rectTransform))
			{
				continue;
			}
			rectTransform.GetWorldCorners(array);
			for (int j = 0; j < array.Length; j++)
			{
				Vector3 vector = IIHMKDNGOAA.InverseTransformPoint(array[j]);
				if (!flag)
				{
					num = vector.y;
					num2 = vector.y;
					flag = true;
				}
				else
				{
					num = Mathf.Min(num, vector.y);
					num2 = Mathf.Max(num2, vector.y);
				}
			}
		}
		if (!flag)
		{
			return 0f;
		}
		return Mathf.Abs(num2 - num);
	}

	private static Vector2 JOIJAGJGEGP(RectTransform AJCPPGBMDJO, Camera CHDILGJOOFN)
	{
		BDHBDNAJODE(AJCPPGBMDJO, CHDILGJOOFN, out var AHODKMPDNEP, out var HIDMHKCBMGC);
		return new Vector2(Mathf.Abs(HIDMHKCBMGC.x - AHODKMPDNEP.x), Mathf.Abs(HIDMHKCBMGC.y - AHODKMPDNEP.y));
	}

	private static LayoutElement PEHKOEHKAEE(RectTransform AJCPPGBMDJO)
	{
		return AJCPPGBMDJO.GetComponent<LayoutElement>() ?? AJCPPGBMDJO.gameObject.AddComponent<LayoutElement>();
	}

	public static bool HGKIKOLHOKD(RectTransform AGLPPKEIENE, RectTransform GOPJEDPDFCE, RectTransform IAAACOEDLED = null)
	{
		return BMPKMJAHGJB(AGLPPKEIENE, GOPJEDPDFCE, IAAACOEDLED, LJMCIPDGIAK: false, FKMEFIBEGEE: true);
	}

	private static bool BMPKMJAHGJB(RectTransform AGLPPKEIENE, RectTransform GOPJEDPDFCE, RectTransform IAAACOEDLED, bool LJMCIPDGIAK, bool FKMEFIBEGEE)
	{
		if (AGLPPKEIENE == null || GOPJEDPDFCE == null)
		{
			return false;
		}
		RectTransform rectTransform = AGLPPKEIENE.parent as RectTransform;
		if (rectTransform == null)
		{
			return false;
		}
		Camera camera = PPFPDHHFFLN(AGLPPKEIENE);
		if (!GLMECEJJBJG(FMCFBMKEFKF(AGLPPKEIENE) ?? rectTransform, camera, out var GDCNPGAEJAA))
		{
			return false;
		}
		EDDFANCGBCI(AGLPPKEIENE);
		PEDDODLBPCC(AGLPPKEIENE, PNMGGIMDLCI(rectTransform, GDCNPGAEJAA, camera));
		EDDFANCGBCI(AGLPPKEIENE);
		Vector2 vector = JOIJAGJGEGP(AGLPPKEIENE, camera);
		if (vector.x <= 0f || vector.y <= 0f)
		{
			return false;
		}
		DOBNCPFIHGI(AGLPPKEIENE, IAAACOEDLED, camera, out var LBLNAPPENIC, out var FMCNGGKDLGF);
		float num = LBLNAPPENIC + vector.x + FMCNGGKDLGF;
		BDHBDNAJODE(GOPJEDPDFCE, camera, out var AHODKMPDNEP, out var HIDMHKCBMGC);
		float num2 = (LJMCIPDGIAK ? HOAIEEHJDFI(HIDMHKCBMGC.x + 5f, GDCNPGAEJAA.xMin, GDCNPGAEJAA.xMax, num) : PFCDHLJCCIN(AHODKMPDNEP, HIDMHKCBMGC, num, GDCNPGAEJAA)) + LBLNAPPENIC;
		float iMBDBDFDNLH = (FKMEFIBEGEE ? AHODKMPDNEP.y : (HIDMHKCBMGC.y - vector.y));
		iMBDBDFDNLH = HOAIEEHJDFI(iMBDBDFDNLH, GDCNPGAEJAA.yMin, GDCNPGAEJAA.yMax, vector.y);
		Vector2 pivot = AGLPPKEIENE.pivot;
		Vector2 screenPoint = new Vector2(num2 + vector.x * pivot.x, iMBDBDFDNLH + vector.y * pivot.y);
		if (!RectTransformUtility.ScreenPointToWorldPointInRectangle(rectTransform, screenPoint, camera, out var worldPoint))
		{
			return false;
		}
		AGLPPKEIENE.position = worldPoint;
		return true;
	}

	private static bool LMNMHMGKHJH(RectTransform IIFNEBFEMAN)
	{
		LayoutElement component = IIFNEBFEMAN.GetComponent<LayoutElement>();
		if (component != null)
		{
			return component.ignoreLayout;
		}
		return false;
	}

	private static float PFCDHLJCCIN(Vector2 AKNJPEOKHMB, Vector2 NALHEOCPNLO, float HEGFIDJHBOK, Rect GDCNPGAEJAA)
	{
		if ((AKNJPEOKHMB.x + NALHEOCPNLO.x) * 0.5f < (float)Screen.width * 0.5f)
		{
			float num = NALHEOCPNLO.x + 5f;
			if (num + HEGFIDJHBOK <= GDCNPGAEJAA.xMax)
			{
				return num;
			}
			float num2 = AKNJPEOKHMB.x - 5f - HEGFIDJHBOK;
			if (num2 >= GDCNPGAEJAA.xMin)
			{
				return num2;
			}
			return HOAIEEHJDFI(num, GDCNPGAEJAA.xMin, GDCNPGAEJAA.xMax, HEGFIDJHBOK);
		}
		float num3 = AKNJPEOKHMB.x - 5f - HEGFIDJHBOK;
		if (num3 >= GDCNPGAEJAA.xMin)
		{
			return num3;
		}
		float num4 = NALHEOCPNLO.x + 5f;
		if (num4 + HEGFIDJHBOK <= GDCNPGAEJAA.xMax)
		{
			return num4;
		}
		return HOAIEEHJDFI(num3, GDCNPGAEJAA.xMin, GDCNPGAEJAA.xMax, HEGFIDJHBOK);
	}

	private static float HOAIEEHJDFI(float IMBDBDFDNLH, float AHODKMPDNEP, float HIDMHKCBMGC, float MICLJJNHJEA)
	{
		return Mathf.Clamp(IMBDBDFDNLH, AHODKMPDNEP, Mathf.Max(AHODKMPDNEP, HIDMHKCBMGC - MICLJJNHJEA));
	}

	private static float OCIIPMKOKOJ(float KLCPEBDGJAM)
	{
		if (!(KLCPEBDGJAM > 0f))
		{
			return float.MaxValue;
		}
		return KLCPEBDGJAM;
	}

	public static bool BMPKMJAHGJB(RectTransform AGLPPKEIENE, RectTransform GOPJEDPDFCE, RectTransform IAAACOEDLED = null)
	{
		return BMPKMJAHGJB(AGLPPKEIENE, GOPJEDPDFCE, IAAACOEDLED, LJMCIPDGIAK: false, FKMEFIBEGEE: false);
	}

	private static bool GLMECEJJBJG(RectTransform HCPAJLBJHDD, Camera CHDILGJOOFN, out Rect GDCNPGAEJAA)
	{
		BDHBDNAJODE(HCPAJLBJHDD, CHDILGJOOFN, out var AHODKMPDNEP, out var HIDMHKCBMGC);
		Rect safeArea = Screen.safeArea;
		GDCNPGAEJAA = Rect.MinMaxRect(Mathf.Max(AHODKMPDNEP.x, safeArea.xMin), Mathf.Max(AHODKMPDNEP.y, safeArea.yMin), Mathf.Min(HIDMHKCBMGC.x, safeArea.xMax), Mathf.Min(HIDMHKCBMGC.y, safeArea.yMax));
		CCMNPMNOBLI(ref GDCNPGAEJAA);
		if (GDCNPGAEJAA.width > 0f && GDCNPGAEJAA.height > 0f)
		{
			return true;
		}
		GDCNPGAEJAA = Rect.MinMaxRect(AHODKMPDNEP.x, AHODKMPDNEP.y, HIDMHKCBMGC.x, HIDMHKCBMGC.y);
		CCMNPMNOBLI(ref GDCNPGAEJAA);
		if (GDCNPGAEJAA.width > 0f)
		{
			return GDCNPGAEJAA.height > 0f;
		}
		return false;
	}

	public static bool NMAOECADIAB(RectTransform AGLPPKEIENE, RectTransform GOPJEDPDFCE, RectTransform IAAACOEDLED = null)
	{
		return BMPKMJAHGJB(AGLPPKEIENE, GOPJEDPDFCE, IAAACOEDLED, LJMCIPDGIAK: true, FKMEFIBEGEE: true);
	}

	private static void IFMCCPFNKEN(ScrollRect DGDEAALIDFK, LayoutElement LHOEBADADHP)
	{
		if (!(DGDEAALIDFK == null) && !(DGDEAALIDFK.content == null) && !(LHOEBADADHP == null))
		{
			float num = NNNFCAGMOMP(DGDEAALIDFK.content);
			if (num <= 0f)
			{
				num = Mathf.Max(LayoutUtility.GetPreferredHeight(DGDEAALIDFK.content), LayoutUtility.GetMinHeight(DGDEAALIDFK.content), DGDEAALIDFK.content.rect.height);
			}
			if (num > 0f)
			{
				LHOEBADADHP.preferredHeight = num + 20f;
			}
		}
	}

	private static Camera PPFPDHHFFLN(RectTransform AJCPPGBMDJO)
	{
		Canvas componentInParent = AJCPPGBMDJO.GetComponentInParent<Canvas>();
		if (componentInParent == null || componentInParent.renderMode == RenderMode.ScreenSpaceOverlay)
		{
			return null;
		}
		return componentInParent.worldCamera;
	}

	private static void DOBNCPFIHGI(RectTransform AGLPPKEIENE, RectTransform JJABGEFKDPH, Camera CHDILGJOOFN, out float LBLNAPPENIC, out float FMCNGGKDLGF)
	{
		LBLNAPPENIC = 0f;
		FMCNGGKDLGF = 0f;
		if (!(JJABGEFKDPH == null) && JJABGEFKDPH.gameObject.activeInHierarchy)
		{
			BDHBDNAJODE(AGLPPKEIENE, CHDILGJOOFN, out var AHODKMPDNEP, out var HIDMHKCBMGC);
			BDHBDNAJODE(JJABGEFKDPH, CHDILGJOOFN, out var AHODKMPDNEP2, out var HIDMHKCBMGC2);
			LBLNAPPENIC = Mathf.Max(0f, AHODKMPDNEP.x - AHODKMPDNEP2.x);
			FMCNGGKDLGF = Mathf.Max(0f, HIDMHKCBMGC2.x - HIDMHKCBMGC.x);
		}
	}

	private static void CCMNPMNOBLI(ref Rect GDCNPGAEJAA)
	{
		float num = Mathf.Clamp(0.11f, 0f, 0.49f);
		if (!(num <= 0f) && Screen.height > 0)
		{
			float num2 = Mathf.Max(GDCNPGAEJAA.yMin, (float)Screen.height * num);
			float num3 = Mathf.Min(GDCNPGAEJAA.yMax, (float)Screen.height * (1f - num));
			if (!(num3 <= num2))
			{
				GDCNPGAEJAA = Rect.MinMaxRect(GDCNPGAEJAA.xMin, num2, GDCNPGAEJAA.xMax, num3);
			}
		}
	}

	private static float OMAJGALGNKH(RectTransform IIHMKDNGOAA, VerticalLayoutGroup GOGLFGEMNCH)
	{
		int num = GOGLFGEMNCH.padding.top + GOGLFGEMNCH.padding.bottom;
		int num2 = 0;
		for (int i = 0; i < IIHMKDNGOAA.childCount; i++)
		{
			if (IIHMKDNGOAA.GetChild(i) is RectTransform rectTransform && rectTransform.gameObject.activeSelf && !LMNMHMGKHJH(rectTransform))
			{
				float num3 = Mathf.Max(LayoutUtility.GetPreferredHeight(rectTransform), LayoutUtility.GetMinHeight(rectTransform), rectTransform.rect.height);
				if (!(num3 <= 0f))
				{
					num += (int)num3;
					num2++;
				}
			}
		}
		if (num2 > 1)
		{
			num += (int)GOGLFGEMNCH.spacing * (num2 - 1);
		}
		return num;
	}

	private static void MDNECPJNDOC(RectTransform AJCPPGBMDJO)
	{
		LayoutElement component = AJCPPGBMDJO.GetComponent<LayoutElement>();
		if (component != null)
		{
			component.preferredHeight = -1f;
			component.minHeight = -1f;
			component.flexibleHeight = -1f;
		}
	}

	private static void PEDDODLBPCC(RectTransform AGLPPKEIENE, float HEPIDKPJLIO)
	{
		if (AGLPPKEIENE == null || HEPIDKPJLIO <= 0f)
		{
			return;
		}
		MDNECPJNDOC(AGLPPKEIENE);
		ScrollRect componentInChildren = AGLPPKEIENE.GetComponentInChildren<ScrollRect>(includeInactive: true);
		LayoutElement layoutElement = ((componentInChildren != null) ? componentInChildren.GetComponent<LayoutElement>() : null);
		if (layoutElement != null)
		{
			layoutElement.preferredHeight = -1f;
			layoutElement.minHeight = -1f;
			layoutElement.flexibleHeight = -1f;
		}
		EDDFANCGBCI(AGLPPKEIENE);
		IFMCCPFNKEN(componentInChildren, layoutElement);
		EDDFANCGBCI(AGLPPKEIENE);
		float num = NNNFCAGMOMP(AGLPPKEIENE);
		if (num <= 0f)
		{
			num = Mathf.Max(LayoutUtility.GetPreferredHeight(AGLPPKEIENE), LayoutUtility.GetMinHeight(AGLPPKEIENE), AGLPPKEIENE.rect.height);
		}
		if (num > HEPIDKPJLIO && componentInChildren != null && layoutElement != null)
		{
			MOPFJEHNDDE(componentInChildren);
			float num2 = num - HEPIDKPJLIO;
			float num3 = Mathf.Max(layoutElement.preferredHeight, LayoutUtility.GetPreferredHeight(componentInChildren.transform as RectTransform), componentInChildren.GetComponent<RectTransform>().rect.height);
			layoutElement.minHeight = Mathf.Min(b: layoutElement.preferredHeight = Mathf.Max(0f, num3 - num2), a: OCIIPMKOKOJ(layoutElement.minHeight));
			layoutElement.flexibleHeight = 0f;
			EDDFANCGBCI(AGLPPKEIENE);
			num = NNNFCAGMOMP(AGLPPKEIENE);
			if (num <= 0f)
			{
				num = Mathf.Max(LayoutUtility.GetPreferredHeight(AGLPPKEIENE), LayoutUtility.GetMinHeight(AGLPPKEIENE), AGLPPKEIENE.rect.height);
			}
		}
		else
		{
			JMAFKLMNKHB(componentInChildren);
		}
		float num5 = Mathf.Min(num, HEPIDKPJLIO);
		AGLPPKEIENE.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, num5);
		LayoutElement layoutElement2 = PEHKOEHKAEE(AGLPPKEIENE);
		layoutElement2.preferredHeight = num5;
		layoutElement2.minHeight = Mathf.Min(OCIIPMKOKOJ(layoutElement2.minHeight), num5);
		layoutElement2.flexibleHeight = 0f;
	}

	private static RectTransform FMCFBMKEFKF(RectTransform AGLPPKEIENE)
	{
		Canvas componentInParent = AGLPPKEIENE.GetComponentInParent<Canvas>();
		if (!(componentInParent != null))
		{
			return AGLPPKEIENE.parent as RectTransform;
		}
		return componentInParent.transform as RectTransform;
	}

	public static bool IIIPODELNEL(RectTransform AGLPPKEIENE, RectTransform GOPJEDPDFCE, RectTransform IAAACOEDLED = null)
	{
		return BMPKMJAHGJB(AGLPPKEIENE, GOPJEDPDFCE, IAAACOEDLED, LJMCIPDGIAK: true, FKMEFIBEGEE: false);
	}

	private static float PNMGGIMDLCI(RectTransform JPLJOEOEMIP, Rect BKLEPDFKEFG, Camera CHDILGJOOFN)
	{
		float x = (BKLEPDFKEFG.xMin + BKLEPDFKEFG.xMax) * 0.5f;
		if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(JPLJOEOEMIP, new Vector2(x, BKLEPDFKEFG.yMin), CHDILGJOOFN, out var localPoint) || !RectTransformUtility.ScreenPointToLocalPointInRectangle(JPLJOEOEMIP, new Vector2(x, BKLEPDFKEFG.yMax), CHDILGJOOFN, out var localPoint2))
		{
			return BKLEPDFKEFG.height;
		}
		return Mathf.Abs(localPoint2.y - localPoint.y);
	}
}
