using System;
using UnityEngine;
using UnityEngine.UI;

internal sealed class AKJNFJCLGCL
{
	private readonly RectTransform JKGCGJEILDL;

	private readonly RectTransform CAIAEMAKAFN;

	private readonly RectTransform OAJHOLEIDDG;

	private readonly Graphic[] NNGBMEODMEN;

	private void GPAHFGCPCKK(Color DEMILDDLMBN)
	{
		for (int i = 0; i < NNGBMEODMEN.Length; i++)
		{
			Graphic graphic = NNGBMEODMEN[i];
			if (!(graphic == null))
			{
				Color color = graphic.color;
				graphic.color = new Color(DEMILDDLMBN.r, DEMILDDLMBN.g, DEMILDDLMBN.b, color.a);
			}
		}
	}

	public void FJCKNDEFDKB(bool IDJOLHPECMD)
	{
		JKGCGJEILDL?.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void PKBKGFGNFBL(uint LMHEDIJCOJE, Vector2 OPADFCOKLIM, Vector2 MICLJJNHJEA, string LOFOELMBDBM, Color DEMILDDLMBN)
	{
		if (!(JKGCGJEILDL == null))
		{
			JKGCGJEILDL.anchoredPosition = OPADFCOKLIM;
			JKGCGJEILDL.sizeDelta = MICLJJNHJEA;
			JKGCGJEILDL.localScale = Vector3.one;
			JKGCGJEILDL.localEulerAngles = Vector3.zero;
			if (!string.IsNullOrEmpty(LOFOELMBDBM))
			{
				JKGCGJEILDL.gameObject.name = LOFOELMBDBM;
			}
			GPAHFGCPCKK(DEMILDDLMBN);
			DNBBCHIDMBF(LMHEDIJCOJE);
			FJCKNDEFDKB(IDJOLHPECMD: true);
		}
	}

	private static RectTransform CAEFKEIMAKO(Transform IIHMKDNGOAA, string AHEIGFLMOBP)
	{
		if (IIHMKDNGOAA == null || string.IsNullOrEmpty(AHEIGFLMOBP))
		{
			return null;
		}
		Transform transform = IIHMKDNGOAA.Find(AHEIGFLMOBP);
		object obj = transform as RectTransform;
		if (obj == null)
		{
			if ((object)transform == null)
			{
				return null;
			}
			obj = transform.GetComponent<RectTransform>();
		}
		return (RectTransform)obj;
	}

	private void DNBBCHIDMBF(uint LMHEDIJCOJE)
	{
		bool eCACABAAFDJ = LMHEDIJCOJE == 1;
		bool eCACABAAFDJ2 = LMHEDIJCOJE == 2;
		if (CAIAEMAKAFN != null)
		{
			CAIAEMAKAFN.gameObject.JMHGAPHAOEO(eCACABAAFDJ);
		}
		if (OAJHOLEIDDG != null)
		{
			OAJHOLEIDDG.gameObject.JMHGAPHAOEO(eCACABAAFDJ2);
		}
	}

	public AKJNFJCLGCL(RectTransform IIHMKDNGOAA)
	{
		JKGCGJEILDL = IIHMKDNGOAA;
		CAIAEMAKAFN = CAEFKEIMAKO(IIHMKDNGOAA, "Trans_Ring");
		OAJHOLEIDDG = CAEFKEIMAKO(IIHMKDNGOAA, "Trans_Square");
		NNGBMEODMEN = ((IIHMKDNGOAA != null) ? IIHMKDNGOAA.GetComponentsInChildren<Graphic>(includeInactive: true) : Array.Empty<Graphic>());
	}
}
