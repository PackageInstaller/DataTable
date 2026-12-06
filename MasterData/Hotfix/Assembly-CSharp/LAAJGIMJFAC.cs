using System;
using UnityEngine;

public static class LAAJGIMJFAC
{
	public const float CECCLHMKPPE = 0.2f;

	private const float GBGGKKIEGLE = 0.0001f;

	public static bool CPIKMPKJFAA(Vector3 KJFHGALPJLK, Vector3 BFFBEHJDDIG, Vector3 AEAOGFHINNI, Vector3 PBJMIHEELIH, Ray LOMALADLCMM, Ray GECHONGIJGM, out Vector3 DKJGEFDLLGC)
	{
		DKJGEFDLLGC = KJFHGALPJLK;
		if (!HCDJGOPBEKF(KJFHGALPJLK) || !KHJMECKLPGG(BFFBEHJDDIG) || !KHJMECKLPGG(PBJMIHEELIH) || !HCDJGOPBEKF(AEAOGFHINNI) || !KHJMECKLPGG(LOMALADLCMM.origin) || !KHJMECKLPGG(GECHONGIJGM.origin) || !HCDJGOPBEKF(LOMALADLCMM.direction) || !HCDJGOPBEKF(GECHONGIJGM.direction))
		{
			return false;
		}
		Vector3 normalized = AEAOGFHINNI.normalized;
		float num = Vector3.Dot(PBJMIHEELIH - BFFBEHJDDIG, normalized);
		float num2 = Vector3.Dot(LOMALADLCMM.direction, normalized);
		float num3 = Vector3.Dot(GECHONGIJGM.direction, normalized);
		if (num <= 0f || num2 <= 1E-06f || num3 <= 1E-06f)
		{
			return false;
		}
		Vector3 vector = BFFBEHJDDIG + normalized * num;
		float num4 = Vector3.Dot(vector - LOMALADLCMM.origin, normalized) / num2;
		float num5 = Vector3.Dot(vector - GECHONGIJGM.origin, normalized) / num3;
		if (num4 < 0f || num5 < 0f)
		{
			return false;
		}
		Vector3 normalized2 = (LOMALADLCMM.GetPoint(num4) - BFFBEHJDDIG).normalized;
		Vector3 normalized3 = (GECHONGIJGM.GetPoint(num5) - BFFBEHJDDIG).normalized;
		float num6 = 1f + Vector3.Dot(normalized2, normalized3);
		if (!HCDJGOPBEKF(normalized2) || !HCDJGOPBEKF(normalized3) || num6 <= 1E-06f)
		{
			return false;
		}
		Vector3 lhs = Vector3.Cross(normalized2, normalized3);
		Vector3 aCCPPFCJFKG = KJFHGALPJLK + Vector3.Cross(lhs, KJFHGALPJLK) + Vector3.Cross(lhs, Vector3.Cross(lhs, KJFHGALPJLK)) / num6;
		if (!HCDJGOPBEKF(aCCPPFCJFKG))
		{
			return false;
		}
		DKJGEFDLLGC = aCCPPFCJFKG.normalized;
		return true;
	}

	public static float GIPPKKLFPLN(Vector3 AHMOOBCLOEM, Vector3 LLPEPNFHGEG, Vector3 AFEANGCIHIP)
	{
		Vector3 vector = Vector3.ProjectOnPlane(AHMOOBCLOEM, Vector3.up).normalized;
		if (vector.sqrMagnitude < 0.0001f)
		{
			vector = Vector3.forward;
		}
		Vector3 vector2 = Vector3.ProjectOnPlane(AFEANGCIHIP - LLPEPNFHGEG, Vector3.up);
		if (vector2.sqrMagnitude < 0.0001f)
		{
			return 0f;
		}
		return Vector3.SignedAngle(vector, vector2.normalized, Vector3.up);
	}

	public static bool NODIACOOCOF(Vector3 FPCBBCBABEO, Vector3 JCECOLIPJCB, out Vector2 MAFGBGEHLBJ)
	{
		MAFGBGEHLBJ = Vector2.zero;
		if (!KHJMECKLPGG(FPCBBCBABEO) || !KHJMECKLPGG(JCECOLIPJCB) || FPCBBCBABEO.z <= 0f || JCECOLIPJCB.z <= 0f)
		{
			return false;
		}
		Vector2 vector = new Vector2(JCECOLIPJCB.x - FPCBBCBABEO.x, JCECOLIPJCB.y - FPCBBCBABEO.y);
		float magnitude = vector.magnitude;
		if (magnitude <= 1E-06f || float.IsInfinity(magnitude))
		{
			return false;
		}
		MAFGBGEHLBJ = vector / magnitude;
		return true;
	}

	public static Vector2 DJJGKGGGECJ(Vector2 GNFJJBNFJOL, Vector2 MAFGBGEHLBJ)
	{
		return new Vector2(MAFGBGEHLBJ.y, 0f - MAFGBGEHLBJ.x) * GNFJJBNFJOL.x + MAFGBGEHLBJ * GNFJJBNFJOL.y;
	}

	public static bool KHJMECKLPGG(Vector3 NECKPKCEBJM)
	{
		if (!float.IsNaN(NECKPKCEBJM.x) && !float.IsInfinity(NECKPKCEBJM.x) && !float.IsNaN(NECKPKCEBJM.y) && !float.IsInfinity(NECKPKCEBJM.y) && !float.IsNaN(NECKPKCEBJM.z))
		{
			return !float.IsInfinity(NECKPKCEBJM.z);
		}
		return false;
	}

	public static float COOMFBNBHKH(float GGFLNDJHPON, float ENILEJOKHEP)
	{
		if (Mathf.Abs(ENILEJOKHEP) < 0.2f)
		{
			return 0f;
		}
		return Mathf.Clamp(GGFLNDJHPON, -45f, 60f);
	}

	public static bool HCDJGOPBEKF(Vector3 ACCPPFCJFKG)
	{
		if (KHJMECKLPGG(ACCPPFCJFKG))
		{
			return ACCPPFCJFKG.sqrMagnitude > 0.0001f;
		}
		return false;
	}

	public static Vector3 DMFFFOGCHHM(Vector3 FPCBBCBABEO, Vector3 IEELGIJIDAL, bool DKBBKNGKPNN, Vector3 KJFHGALPJLK, Vector3 EDPOHOPLMGI, float HNOGJADCJKC, ref Vector3 EBIJOMFBNKF, float MMFAFLAJOCH, bool IFJDOPCFILL = true)
	{
		Vector3 vector = IEELGIJIDAL - FPCBBCBABEO;
		Vector3 nECKPKCEBJM = new Vector3(KJFHGALPJLK.x, 0f, KJFHGALPJLK.z);
		if ((!(IFJDOPCFILL & DKBBKNGKPNN) || !(new Vector2(vector.x, vector.z).sqrMagnitude < 0.040000003f)) && KHJMECKLPGG(nECKPKCEBJM) && nECKPKCEBJM.sqrMagnitude > 1E-10f)
		{
			EBIJOMFBNKF = nECKPKCEBJM.normalized;
		}
		else if (!HCDJGOPBEKF(EBIJOMFBNKF))
		{
			EBIJOMFBNKF = new Vector3(EDPOHOPLMGI.x, 0f, EDPOHOPLMGI.z);
			EBIJOMFBNKF = (HCDJGOPBEKF(EBIJOMFBNKF) ? EBIJOMFBNKF.normalized : Vector3.forward);
		}
		float num = Mathf.Max(DKBBKNGKPNN ? new Vector2(vector.x, vector.z).magnitude : MMFAFLAJOCH, Mathf.Max(0.01f, HNOGJADCJKC));
		float gGFLNDJHPON = (DKBBKNGKPNN ? (Mathf.Atan2(vector.y, num) * 57.29578f) : (Mathf.Atan2(KJFHGALPJLK.y, nECKPKCEBJM.magnitude) * 57.29578f));
		gGFLNDJHPON = COOMFBNBHKH(gGFLNDJHPON, DKBBKNGKPNN ? vector.y : float.NaN);
		return FPCBBCBABEO + EBIJOMFBNKF * num + Vector3.up * (Mathf.Tan(gGFLNDJHPON * ((float)Math.PI / 180f)) * num);
	}
}
