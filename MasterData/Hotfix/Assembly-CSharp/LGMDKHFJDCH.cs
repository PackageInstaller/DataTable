using DarKov.UI;
using UnityEngine;

public static class LGMDKHFJDCH
{
	private const float CLPDKHLJNOG = 3f;

	private const float EAELJCFFJLG = 1.5f;

	private const float JBOCCMJPJLJ = 0.5f;

	private const float ADIEJNIDIMM = 1.5f;

	public static bool GKIJJKCAKBM(NOIBENINIII LHNLBNABPBD)
	{
		NOIBENINIII nOIBENINIII = PHLALMOHEID.NJDAHKKCOKB?.AGKLHECLKBL;
		if (nOIBENINIII != null)
		{
			return nOIBENINIII == LHNLBNABPBD;
		}
		return false;
	}

	public static bool ENNNBLEBJKC(NOIBENINIII LHNLBNABPBD, string LDDGKDEBKFM = null)
	{
		if (LHNLBNABPBD == null || LHNLBNABPBD.PCEENLDJAOB || !GKIJJKCAKBM(LHNLBNABPBD))
		{
			return false;
		}
		bool result = LHNLBNABPBD.OONPPDDLLNL?.LFMKEIIPMBA() ?? false;
		if (!string.IsNullOrEmpty(LDDGKDEBKFM) && IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Move))
		{
			_ = LHNLBNABPBD.COAJIAIFHLN.GMBACJEEACH(IDPCGPNFNAE.Client).KJHBGFCCFCE;
		}
		return result;
	}

	public static bool FODCMOIIMGF(NOIBENINIII LHNLBNABPBD, string LDDGKDEBKFM = null)
	{
		if (LHNLBNABPBD == null || LHNLBNABPBD.PCEENLDJAOB || !GKIJJKCAKBM(LHNLBNABPBD))
		{
			return false;
		}
		GEGBEOJGOOD gEGBEOJGOOD = LHNLBNABPBD.COAJIAIFHLN.GMBACJEEACH(IDPCGPNFNAE.Client);
		Vector3 vector = gEGBEOJGOOD.NNIKPDKALCI;
		Vector3 vector2 = gEGBEOJGOOD.KJHBGFCCFCE;
		vector2.y = 0f;
		IKGIAKKDHIC iKGIAKKDHIC = ((LHNLBNABPBD.HPMHAMDGPII != null) ? LHNLBNABPBD.HPMHAMDGPII.JMPFMEIHELG : null);
		if (iKGIAKKDHIC != null && vector2.sqrMagnitude >= 0.0001f)
		{
			iKGIAKKDHIC.KJKLIJABDBG("MouseHitPointKey", vector + vector2.normalized * 0.5f);
		}
		Transform transform = ((DMAIBPDOCDD.GOCAFCKIFMO != null) ? DMAIBPDOCDD.GOCAFCKIFMO.FHOIEDJJGIJ : null);
		Vector3 position = ((transform != null) ? transform.position : vector) + Vector3.up * 1.5f;
		Camera main = Camera.main;
		Vector3 vector3 = ((main != null) ? main.WorldToScreenPoint(position) : Vector3.zero);
		if (main != null && vector3.z > 0f)
		{
			DarKovCursor.KFIENJDNPJB(new Vector2(vector3.x, vector3.y));
		}
		if (!string.IsNullOrEmpty(LDDGKDEBKFM))
		{
			IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Move);
		}
		return true;
	}

	public static bool MIDEFPDEJED(NOIBENINIII LHNLBNABPBD, string LDDGKDEBKFM = null, float HHLGADAEHKI = 3f)
	{
		if (LHNLBNABPBD == null || LHNLBNABPBD.PCEENLDJAOB || !GKIJJKCAKBM(LHNLBNABPBD))
		{
			return false;
		}
		GEGBEOJGOOD gEGBEOJGOOD = LHNLBNABPBD.COAJIAIFHLN.GMBACJEEACH(IDPCGPNFNAE.Client);
		Vector3 vector = gEGBEOJGOOD.KJHBGFCCFCE;
		vector.y = 0f;
		if (vector.sqrMagnitude < 0.0001f)
		{
			return false;
		}
		vector.Normalize();
		Vector3 vector2 = gEGBEOJGOOD.NNIKPDKALCI + vector * HHLGADAEHKI + Vector3.up * 1.5f;
		((LHNLBNABPBD.HPMHAMDGPII != null) ? LHNLBNABPBD.HPMHAMDGPII.JMPFMEIHELG : null)?.KJKLIJABDBG("MouseHitPointKey", vector2);
		Camera main = Camera.main;
		Vector3 vector3 = ((main != null) ? main.WorldToScreenPoint(vector2) : Vector3.zero);
		if (main != null && vector3.z > 0f)
		{
			DarKovCursor.KFIENJDNPJB(new Vector2(vector3.x, vector3.y));
		}
		if (!string.IsNullOrEmpty(LDDGKDEBKFM))
		{
			IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Move);
		}
		return true;
	}
}
