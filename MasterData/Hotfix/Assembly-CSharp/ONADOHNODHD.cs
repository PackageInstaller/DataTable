using Darkov.Common;
using UnityEngine;

internal static class ONADOHNODHD
{
	public const float GHNOJNBKBMB = 0.6f;

	public const float CHIFFFHFNKB = 2.5f;

	public const float LNBPMJBAIEA = 0.1f;

	public const float HNLGOMHCOJC = 0.12f;

	public const float MLPLNJFPEKJ = 0.01f;

	public const float EPHIAPNMADB = 0.4f;

	public const float HDBIGHIJDFB = 0.1f;

	public static void GOGHKECJDKA(ref GOMPKAKEGOL OHOBGIGFMNL, DarkovMapRegionConfig OFFJPDGKNDL)
	{
		if (OFFJPDGKNDL != null)
		{
			if (OFFJPDGKNDL.zoomMin > 0f)
			{
				OHOBGIGFMNL.HILCOLJHMNG = OFFJPDGKNDL.zoomMin;
			}
			if (OFFJPDGKNDL.zoomMax > OHOBGIGFMNL.HILCOLJHMNG)
			{
				OHOBGIGFMNL.DOLOKNHEMDK = OFFJPDGKNDL.zoomMax;
			}
			OHOBGIGFMNL.EDLKPEIPPIG = Mathf.Clamp((OFFJPDGKNDL.zoomDefault > 0f) ? OFFJPDGKNDL.zoomDefault : OHOBGIGFMNL.DOLOKNHEMDK, OHOBGIGFMNL.HILCOLJHMNG, OHOBGIGFMNL.DOLOKNHEMDK);
		}
	}

	public static float AEMFKJBMCCO(float MILFLGMEPPI)
	{
		if (!Mathf.Approximately(MILFLGMEPPI, 0f))
		{
			return 1f / MILFLGMEPPI;
		}
		return 1f;
	}

	public static bool FKOCGOKFFNM(BAFGDOHJGHK IEELGIJIDAL, uint HGPFOIDPJJD)
	{
		if (IEELGIJIDAL != null && IEELGIJIDAL.JBOAIJLICAF != 0 && IEELGIJIDAL.JBOAIJLICAF == HGPFOIDPJJD && IEELGIJIDAL.EDJPLPLAGJJ)
		{
			return !IEELGIJIDAL.CHBHOPHEGHL;
		}
		return false;
	}

	public static float KFECICENIMF(float LNMBPJHDCHD)
	{
		if (!(Mathf.Abs(LNMBPJHDCHD) <= 0.01f))
		{
			return Mathf.Clamp(LNMBPJHDCHD, -1f, 1f) * 0.12f;
		}
		return 0f;
	}

	public static bool LHDEOFBIING(ref GOMPKAKEGOL OHOBGIGFMNL, float AHODKMPDNEP, float HIDMHKCBMGC)
	{
		OHOBGIGFMNL.HILCOLJHMNG = 0.6f;
		OHOBGIGFMNL.DOLOKNHEMDK = 2.5f;
		OHOBGIGFMNL.EDLKPEIPPIG = 2.5f;
		if (AHODKMPDNEP > 0f)
		{
			OHOBGIGFMNL.HILCOLJHMNG = AHODKMPDNEP;
		}
		if (HIDMHKCBMGC > 0f)
		{
			OHOBGIGFMNL.DOLOKNHEMDK = HIDMHKCBMGC;
		}
		if (OHOBGIGFMNL.DOLOKNHEMDK > OHOBGIGFMNL.HILCOLJHMNG)
		{
			return true;
		}
		OHOBGIGFMNL.HILCOLJHMNG = 0.6f;
		OHOBGIGFMNL.DOLOKNHEMDK = 2.5f;
		return false;
	}

	public static float NLGDLFHLBON(GOMPKAKEGOL OHOBGIGFMNL)
	{
		if (!(OHOBGIGFMNL.HILCOLJHMNG > 0f))
		{
			return 0.6f;
		}
		return OHOBGIGFMNL.HILCOLJHMNG;
	}

	public static NNGHJAJIFFM LNODJAJCKKC(float MILFLGMEPPI, float AHODKMPDNEP, float HIDMHKCBMGC)
	{
		float num = HIDMHKCBMGC - AHODKMPDNEP;
		if (num <= Mathf.Epsilon)
		{
			return NNGHJAJIFFM.Level1;
		}
		float num2 = Mathf.Clamp01((MILFLGMEPPI - AHODKMPDNEP) / num);
		if (num2 >= 2f / 3f)
		{
			return NNGHJAJIFFM.Level1;
		}
		if (!(num2 >= 1f / 3f))
		{
			return NNGHJAJIFFM.Level3;
		}
		return NNGHJAJIFFM.Level2;
	}

	public static float KLHEINMCPMB(GOMPKAKEGOL OHOBGIGFMNL)
	{
		if (!(OHOBGIGFMNL.DOLOKNHEMDK > NLGDLFHLBON(OHOBGIGFMNL)))
		{
			return 2.5f;
		}
		return OHOBGIGFMNL.DOLOKNHEMDK;
	}
}
