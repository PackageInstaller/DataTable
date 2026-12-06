using UnityEngine;

public static class LAIALHFPFPL
{
	private const float DHMJLBDFJJA = 0.0001f;

	public static GIJCMJPODCC EPCJAIHKPJD(Rect NNNMMGIBMEP, Vector2 IJMAGJFGBAF, float EHNGLIBDEHH, Vector2 KFGAHMGBAMA, Vector2 OJFIIPGIGCO, bool JBEEMIAKOMP, float ONGEDKGDPOB, float JGONOELJFHD, float HDABNCNNIAG = 0f)
	{
		Vector2 vector = CMDELGALEHI(NNNMMGIBMEP, ONGEDKGDPOB, JGONOELJFHD, HDABNCNNIAG);
		return EPCJAIHKPJD(NNNMMGIBMEP, new Rect(NNNMMGIBMEP.center - vector, vector * 2f), IJMAGJFGBAF, EHNGLIBDEHH, KFGAHMGBAMA, OJFIIPGIGCO, JBEEMIAKOMP);
	}

	private static bool FDJLADEHGHH(Rect ODKMBEEDKME, Vector2 OPADFCOKLIM)
	{
		if (OPADFCOKLIM.x >= ODKMBEEDKME.xMin && OPADFCOKLIM.x <= ODKMBEEDKME.xMax && OPADFCOKLIM.y >= ODKMBEEDKME.yMin)
		{
			return OPADFCOKLIM.y <= ODKMBEEDKME.yMax;
		}
		return false;
	}

	private static bool IAHOCHLJBDD(Vector2 EAILDJMBLML, Vector2 PDMJDBLAMGI, Vector2 BEDPFPNPBMH, float KEBPDGCCOGO, float CHDAAPBEIPC, out Vector2 ELJNDMCNCHD)
	{
		ELJNDMCNCHD = default;
		if (!EGNBIBPJGPG(EAILDJMBLML) || !EGNBIBPJGPG(PDMJDBLAMGI) || PDMJDBLAMGI.sqrMagnitude <= 0.0001f)
		{
			return false;
		}
		Vector2 vector = EAILDJMBLML - BEDPFPNPBMH;
		float num = KEBPDGCCOGO * KEBPDGCCOGO;
		float num2 = CHDAAPBEIPC * CHDAAPBEIPC;
		float num3 = PDMJDBLAMGI.x * PDMJDBLAMGI.x / num + PDMJDBLAMGI.y * PDMJDBLAMGI.y / num2;
		float num4 = 2f * (vector.x * PDMJDBLAMGI.x / num + vector.y * PDMJDBLAMGI.y / num2);
		float num5 = vector.x * vector.x / num + vector.y * vector.y / num2 - 1f;
		float num6 = num4 * num4 - 4f * num3 * num5;
		if (num3 <= 0f || !KHJMECKLPGG(num3) || num6 < 0f)
		{
			return false;
		}
		float num7 = Mathf.Sqrt(num6);
		float num8 = 2f * num3;
		float num9 = (0f - num4 - num7) / num8;
		float num10 = (0f - num4 + num7) / num8;
		float num11 = ((num9 >= 0f) ? num9 : num10);
		if (num11 < 0f || !KHJMECKLPGG(num11))
		{
			return false;
		}
		ELJNDMCNCHD = EAILDJMBLML + PDMJDBLAMGI * num11;
		return EGNBIBPJGPG(ELJNDMCNCHD);
	}

	public static GIJCMJPODCC EPCJAIHKPJD(Rect NNNMMGIBMEP, Rect EOELJOFAEJK, Vector2 IJMAGJFGBAF, float EHNGLIBDEHH, Vector2 KFGAHMGBAMA, Vector2 OJFIIPGIGCO, bool JBEEMIAKOMP)
	{
		if (!CHPBIOOMMEJ(NNNMMGIBMEP) || !CHPBIOOMMEJ(EOELJOFAEJK))
		{
			return default;
		}
		float num = EOELJOFAEJK.width * 0.5f;
		float num2 = EOELJOFAEJK.height * 0.5f;
		Vector2 center = EOELJOFAEJK.center;
		Vector2 vector = IJMAGJFGBAF - center;
		bool flag = EHNGLIBDEHH > 0f && EGNBIBPJGPG(IJMAGJFGBAF) && FDJLADEHGHH(NNNMMGIBMEP, IJMAGJFGBAF);
		if (JBEEMIAKOMP & flag)
		{
			return new GIJCMJPODCC(CFACBHFGIJJ: true, IDEJLFKPINC: false, IJMAGJFGBAF, 0f);
		}
		Vector2 vector2 = LKCMBEHFBNE(IJMAGJFGBAF, EHNGLIBDEHH, KFGAHMGBAMA);
		if (!EGNBIBPJGPG(vector2) || vector2.sqrMagnitude <= 0.0001f)
		{
			vector2 = OJFIIPGIGCO;
			if (!EGNBIBPJGPG(vector2) || vector2.sqrMagnitude <= 0.0001f)
			{
				vector2 = ((EGNBIBPJGPG(vector) && vector.sqrMagnitude > 0.0001f) ? vector : Vector2.up);
			}
		}
		vector2.Normalize();
		if (!IAHOCHLJBDD(KFGAHMGBAMA, vector2, center, num, num2, out var ELJNDMCNCHD))
		{
			float num3 = Mathf.Sqrt(vector2.x * vector2.x / (num * num) + vector2.y * vector2.y / (num2 * num2));
			float num4 = ((num3 > 0.0001f) ? (1f / num3) : 0f);
			ELJNDMCNCHD = center + vector2 * num4;
		}
		float jCCMBHINOPL = Mathf.Atan2(vector2.y, vector2.x) * 57.29578f;
		return new GIJCMJPODCC(CFACBHFGIJJ: true, IDEJLFKPINC: true, ELJNDMCNCHD, jCCMBHINOPL);
	}

	private static bool LKALJKNOHCG(Rect ODKMBEEDKME)
	{
		if (KHJMECKLPGG(ODKMBEEDKME.x) && KHJMECKLPGG(ODKMBEEDKME.y) && KHJMECKLPGG(ODKMBEEDKME.width))
		{
			return KHJMECKLPGG(ODKMBEEDKME.height);
		}
		return false;
	}

	public static bool CHPBIOOMMEJ(Rect DFADCJIPDON)
	{
		if (LKALJKNOHCG(DFADCJIPDON) && DFADCJIPDON.width > 0.0001f)
		{
			return DFADCJIPDON.height > 0.0001f;
		}
		return false;
	}

	private static bool KHJMECKLPGG(float IMBDBDFDNLH)
	{
		if (!float.IsNaN(IMBDBDFDNLH))
		{
			return !float.IsInfinity(IMBDBDFDNLH);
		}
		return false;
	}

	public static Vector2 CMDELGALEHI(Rect NNNMMGIBMEP, float ONGEDKGDPOB, float JGONOELJFHD, float HDABNCNNIAG)
	{
		return new Vector2(Mathf.Max(0.0001f, NNNMMGIBMEP.width * 0.5f * Mathf.Max(0f, ONGEDKGDPOB) - Mathf.Max(0f, HDABNCNNIAG)), Mathf.Max(0.0001f, NNNMMGIBMEP.height * 0.5f * Mathf.Max(0f, JGONOELJFHD) - Mathf.Max(0f, HDABNCNNIAG)));
	}

	private static bool EGNBIBPJGPG(Vector2 IMBDBDFDNLH)
	{
		if (KHJMECKLPGG(IMBDBDFDNLH.x))
		{
			return KHJMECKLPGG(IMBDBDFDNLH.y);
		}
		return false;
	}

	private static Vector2 LKCMBEHFBNE(Vector2 FCFELENFKNJ, float CEIIJFEBHFL, Vector2 KCNFCAEEINJ)
	{
		if (!EGNBIBPJGPG(FCFELENFKNJ) || !EGNBIBPJGPG(KCNFCAEEINJ) || !KHJMECKLPGG(CEIIJFEBHFL) || Mathf.Abs(CEIIJFEBHFL) <= 0.0001f)
		{
			return default;
		}
		Vector2 vector = FCFELENFKNJ - KCNFCAEEINJ;
		if (!(CEIIJFEBHFL > 0f))
		{
			return -vector;
		}
		return vector;
	}
}
