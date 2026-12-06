using UnityEngine;
using UnityEngine.UI;

internal sealed class HMGNNIILKGA
{
	private readonly RectTransform CLPFJEEMFNK;

	private readonly RectTransform JBKMAJEGGDI;

	private readonly RectTransform PGHIHKCAOCK;

	private readonly RectTransform JEJPOCELPAO;

	private readonly RectTransform PNMBPMLCMKM;

	private readonly Camera EACOILHKGIO;

	private readonly bool HBEMINHNHFF;

	private readonly Vector2 DLCEBFIIMDJ;

	private readonly Vector2 EBIADNFLILJ;

	private readonly Vector3[] FCALHPLEJPK = new Vector3[4];

	private void JPOBNOEKMNA(RectTransform ODKMBEEDKME, Vector3 FPCBBCBABEO, ref Vector2 LIFDFIOOBNM, ref Vector2 HJFJGKIEGHE)
	{
		if (!(ODKMBEEDKME == null))
		{
			ODKMBEEDKME.GetWorldCorners(FCALHPLEJPK);
			for (int i = 0; i < FCALHPLEJPK.Length; i++)
			{
				Vector2 rhs = PNMBPMLCMKM.InverseTransformPoint(FCALHPLEJPK[i]) - FPCBBCBABEO;
				LIFDFIOOBNM = Vector2.Min(LIFDFIOOBNM, rhs);
				HJFJGKIEGHE = Vector2.Max(HJFJGKIEGHE, rhs);
			}
		}
	}

	private Rect BDHBDNAJODE(RectTransform ODKMBEEDKME)
	{
		ODKMBEEDKME.GetWorldCorners(FCALHPLEJPK);
		return KMHBPEJKOKA();
	}

	private void OAOIPFLKEBJ(RectTransform IIHMKDNGOAA, Vector3 FPCBBCBABEO, ref Vector2 LIFDFIOOBNM, ref Vector2 HJFJGKIEGHE)
	{
		Graphic[] componentsInChildren = IIHMKDNGOAA.GetComponentsInChildren<Graphic>(includeInactive: true);
		foreach (Graphic graphic in componentsInChildren)
		{
			JPOBNOEKMNA(graphic.rectTransform, FPCBBCBABEO, ref LIFDFIOOBNM, ref HJFJGKIEGHE);
		}
	}

	public bool HFNIKJKFDMD(Vector2 PAAEFDEPBHB, out Vector2 NALKNPLLINF)
	{
		NALKNPLLINF = Vector2.zero;
		if (!HBEMINHNHFF || CLPFJEEMFNK == null || JBKMAJEGGDI == null || PGHIHKCAOCK == null || JEJPOCELPAO == null || PNMBPMLCMKM == null || Screen.width <= 0 || Screen.height <= 0)
		{
			return false;
		}
		Rect rect = BDHBDNAJODE(PNMBPMLCMKM);
		Rect safeArea = Screen.safeArea;
		float num = Mathf.Max(rect.xMin, safeArea.xMin, (float)Screen.width * 0.5f);
		float num2 = Mathf.Min(rect.xMax, safeArea.xMax, Screen.width);
		float num3 = Mathf.Max(rect.yMin, safeArea.yMin, 0f);
		float num4 = Mathf.Min(rect.yMax, safeArea.yMax, Screen.height);
		Vector3 fPCBBCBABEO = PNMBPMLCMKM.InverseTransformPoint(CLPFJEEMFNK.position);
		Vector2 vector = RectTransformUtility.WorldToScreenPoint(EACOILHKGIO, CLPFJEEMFNK.position);
		Rect rect2 = JCMFBAGOKFE(fPCBBCBABEO);
		Vector2 vector2 = rect2.min - vector;
		Vector2 vector3 = rect2.max - vector;
		float num5 = num - vector2.x;
		float num6 = num2 - vector3.x;
		float num7 = num3 - vector2.y;
		float num8 = num4 - vector3.y;
		if (num5 > num6 || num7 > num8)
		{
			return false;
		}
		if (!RectTransformUtility.ScreenPointToWorldPointInRectangle(screenPoint: new Vector2(Mathf.Clamp(PAAEFDEPBHB.x, num5, num6), Mathf.Clamp(PAAEFDEPBHB.y, num7, num8)), rect: CLPFJEEMFNK, cam: EACOILHKGIO, worldPoint: out var worldPoint))
		{
			return false;
		}
		Vector3 position = PGHIHKCAOCK.position + (worldPoint - CLPFJEEMFNK.position);
		PGHIHKCAOCK.position = position;
		NALKNPLLINF = RectTransformUtility.WorldToScreenPoint(EACOILHKGIO, CLPFJEEMFNK.position);
		return true;
	}

	public HMGNNIILKGA(GFButton CDGCGDEHMIO, GFButton HECAIBOALPL)
	{
		CLPFJEEMFNK = ((CDGCGDEHMIO != null) ? (CDGCGDEHMIO.transform as RectTransform) : null);
		JBKMAJEGGDI = ((HECAIBOALPL != null) ? (HECAIBOALPL.transform as RectTransform) : null);
		if (!(CLPFJEEMFNK == null) && !(JBKMAJEGGDI == null))
		{
			PGHIHKCAOCK = PEKAHKOBNPK.DADNGOEAIIJ(CDGCGDEHMIO);
			JEJPOCELPAO = PEKAHKOBNPK.DADNGOEAIIJ(HECAIBOALPL);
			PNMBPMLCMKM = OBNHNFEKLCB(PGHIHKCAOCK, JEJPOCELPAO);
			if (!(PNMBPMLCMKM == null) && !JEJPOCELPAO.IsChildOf(PGHIHKCAOCK))
			{
				Canvas componentInParent = CLPFJEEMFNK.GetComponentInParent<Canvas>();
				EACOILHKGIO = ((componentInParent != null && componentInParent.renderMode != RenderMode.ScreenSpaceOverlay) ? componentInParent.worldCamera : null);
				Vector3 fPCBBCBABEO = PNMBPMLCMKM.InverseTransformPoint(CLPFJEEMFNK.position);
				Vector2 LIFDFIOOBNM = Vector2.zero;
				Vector2 HJFJGKIEGHE = Vector2.zero;
				JPOBNOEKMNA(CLPFJEEMFNK, fPCBBCBABEO, ref LIFDFIOOBNM, ref HJFJGKIEGHE);
				OAOIPFLKEBJ(CLPFJEEMFNK, fPCBBCBABEO, ref LIFDFIOOBNM, ref HJFJGKIEGHE);
				DLCEBFIIMDJ = LIFDFIOOBNM;
				EBIADNFLILJ = HJFJGKIEGHE;
				HBEMINHNHFF = true;
			}
		}
	}

	private Rect JCMFBAGOKFE(Vector3 FPCBBCBABEO)
	{
		FCALHPLEJPK[0] = PNMBPMLCMKM.TransformPoint(FPCBBCBABEO + new Vector3(DLCEBFIIMDJ.x, DLCEBFIIMDJ.y, 0f));
		FCALHPLEJPK[1] = PNMBPMLCMKM.TransformPoint(FPCBBCBABEO + new Vector3(DLCEBFIIMDJ.x, EBIADNFLILJ.y, 0f));
		FCALHPLEJPK[2] = PNMBPMLCMKM.TransformPoint(FPCBBCBABEO + new Vector3(EBIADNFLILJ.x, EBIADNFLILJ.y, 0f));
		FCALHPLEJPK[3] = PNMBPMLCMKM.TransformPoint(FPCBBCBABEO + new Vector3(EBIADNFLILJ.x, DLCEBFIIMDJ.y, 0f));
		return KMHBPEJKOKA();
	}

	private static RectTransform OBNHNFEKLCB(RectTransform JOEGOGLMEBM, RectTransform KHNBMNBNOIO)
	{
		if (JOEGOGLMEBM == null || KHNBMNBNOIO == null)
		{
			return null;
		}
		Transform parent = JOEGOGLMEBM.parent;
		while (parent != null)
		{
			Transform parent2 = KHNBMNBNOIO.parent;
			while (parent2 != null)
			{
				if (parent == parent2 && parent is RectTransform result)
				{
					return result;
				}
				parent2 = parent2.parent;
			}
			parent = parent.parent;
		}
		return null;
	}

	private Rect KMHBPEJKOKA()
	{
		Vector2 vector = RectTransformUtility.WorldToScreenPoint(EACOILHKGIO, FCALHPLEJPK[0]);
		Vector2 lhs = vector;
		for (int i = 1; i < FCALHPLEJPK.Length; i++)
		{
			Vector2 rhs = RectTransformUtility.WorldToScreenPoint(EACOILHKGIO, FCALHPLEJPK[i]);
			vector = Vector2.Min(vector, rhs);
			lhs = Vector2.Max(lhs, rhs);
		}
		return Rect.MinMaxRect(vector.x, vector.y, lhs.x, lhs.y);
	}
}
