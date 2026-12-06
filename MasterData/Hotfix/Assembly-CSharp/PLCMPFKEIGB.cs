using System;
using System.Collections.Generic;
using UnityEngine;

internal sealed class PLCMPFKEIGB
{
	private readonly ScrollListChild GCKPICKEBLK;

	private readonly Func<Vector3, RectTransform, Vector2> LAEEHBLIDOP;

	private readonly Func<float, RectTransform, Vector2> KLBIHCEIDPM;

	private readonly Func<Vector2, Vector2, RectTransform, bool> HBGALCJDIGJ;

	private readonly Dictionary<uint, RectTransform> NKFJEDOGMNK = new Dictionary<uint, RectTransform>();

	private readonly Dictionary<uint, AKJNFJCLGCL> LMONCBPPNJA = new Dictionary<uint, AKJNFJCLGCL>();

	private readonly HashSet<uint> EPJPJPIGMEF = new HashSet<uint>();

	public void GCOIBHGFMOC()
	{
		NKFJEDOGMNK.Clear();
		LMONCBPPNJA.Clear();
		EPJPJPIGMEF.Clear();
		GCKPICKEBLK?.PNIJEOPHBEE();
	}

	public PLCMPFKEIGB(ScrollListChild OKPCKJFLLPD, Func<Vector3, RectTransform, Vector2> CLNEGFOKHBK, Func<float, RectTransform, Vector2> KOLJHODIIBH, Func<Vector2, Vector2, RectTransform, bool> INAMPPDEKLE)
	{
		GCKPICKEBLK = OKPCKJFLLPD;
		LAEEHBLIDOP = CLNEGFOKHBK;
		KLBIHCEIDPM = KOLJHODIIBH;
		HBGALCJDIGJ = INAMPPDEKLE;
		GCKPICKEBLK?.PNIJEOPHBEE();
	}

	public void COLDJCAAFOG(List<EKBHOIHCBHH> AEHOBKJIEPP)
	{
		EPJPJPIGMEF.Clear();
		int num = AEHOBKJIEPP?.Count ?? 0;
		for (int i = 0; i < num; i++)
		{
			EKBHOIHCBHH eKBHOIHCBHH = AEHOBKJIEPP.get_Item(i);
			if (eKBHOIHCBHH.BJHIGAPDGBP == 0 || eKBHOIHCBHH.AFCKCGOPEPP != GMKOGKNBNCK.Event || eKBHOIHCBHH.EDNGIPAJIEK <= 0f)
			{
				continue;
			}
			RectTransform rectTransform = DGNOIAMIIEE(eKBHOIHCBHH.BJHIGAPDGBP);
			if (rectTransform == null || !LMONCBPPNJA.TryGetValue(eKBHOIHCBHH.BJHIGAPDGBP, out var value))
			{
				continue;
			}
			EPJPJPIGMEF.Add(eKBHOIHCBHH.BJHIGAPDGBP);
			Vector2 vector = ((KLBIHCEIDPM != null) ? KLBIHCEIDPM(eKBHOIHCBHH.EDNGIPAJIEK, rectTransform) : Vector2.zero);
			if (vector.x <= 0f || vector.y <= 0f)
			{
				value.FJCKNDEFDKB(IDJOLHPECMD: false);
				continue;
			}
			Vector2 vector2 = ((LAEEHBLIDOP != null) ? LAEEHBLIDOP(eKBHOIHCBHH.PKGABAEELAA, rectTransform) : Vector2.zero);
			if (HBGALCJDIGJ != null && !HBGALCJDIGJ(vector2, vector, rectTransform))
			{
				value.FJCKNDEFDKB(IDJOLHPECMD: false);
				continue;
			}
			Color dEMILDDLMBN = ((eKBHOIHCBHH.MIAAHFLBBPC.a > 0f) ? eKBHOIHCBHH.MIAAHFLBBPC : DAJPEDJKCPJ.IAEMHDLCLEH);
			value.PKBKGFGNFBL(1u, vector2, vector, HFOPHNKDKPL.BEMEGMEGDHL(eKBHOIHCBHH.LAFNMPJEFAO, eKBHOIHCBHH.HEAKDELLBPK), dEMILDDLMBN);
		}
		foreach (KeyValuePair<uint, AKJNFJCLGCL> item in LMONCBPPNJA)
		{
			if (!EPJPJPIGMEF.Contains(item.Key))
			{
				item.Value?.FJCKNDEFDKB(IDJOLHPECMD: false);
			}
		}
	}

	private RectTransform DGNOIAMIIEE(uint IHCHOJFOAAJ)
	{
		if (NKFJEDOGMNK.TryGetValue(IHCHOJFOAAJ, out var value) && value != null)
		{
			return value;
		}
		if (GCKPICKEBLK == null)
		{
			return null;
		}
		Transform transform = GCKPICKEBLK.JBJILGPFMHJ();
		value = (transform as RectTransform) ?? transform?.GetComponent<RectTransform>();
		if (value == null)
		{
			return null;
		}
		NKFJEDOGMNK.set_Item(IHCHOJFOAAJ, value);
		LMONCBPPNJA.set_Item(IHCHOJFOAAJ, new AKJNFJCLGCL(value));
		return value;
	}
}
