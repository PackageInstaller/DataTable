using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public static class ENCAHCDECGJ
{
	private const float OKGLGEIFJBP = 0.001f;

	private const float APDPEHPEDKA = 0.01f;

	private const float OKNHNBLAHOE = 0.5f;

	private const float EBDFPPELFEI = 1f;

	public static Vector3 NPDCGEFDDAD(Vector3 CONEILLICCH, Vector3 JCECOLIPJCB, float GEIDKANMEFM, int OCMBBOHMIPN, NOIBENINIII IMJEPJKHLDA, List<Vector3> LJOKKHADJFE = null)
	{
		LJOKKHADJFE?.Clear();
		LJOKKHADJFE?.Add(CONEILLICCH);
		OCMBBOHMIPN = Mathf.Max(1, OCMBBOHMIPN);
		Vector3 vector = (CONEILLICCH + JCECOLIPJCB) * 0.5f + Vector3.up * (Vector3.Distance(CONEILLICCH, JCECOLIPJCB) * GEIDKANMEFM);
		Vector3 vector2 = Vector3.Min(Vector3.Min(CONEILLICCH, vector), JCECOLIPJCB);
		Vector3 vector3 = Vector3.Max(Vector3.Max(CONEILLICCH, vector), JCECOLIPJCB);
		Vector3 vector4 = Vector3.one * 0.001f;
		GBKHGKCNLLH gBKHGKCNLLH = PMOPOAMOAHO.KKEFBKJAOGA<GBKHGKCNLLH>();
		bool flag = gBKHGKCNLLH?.DAKAMDNOGAM(IMJEPJKHLDA, GBKHGKCNLLH.GBDAALGKOJP.Throw, vector2 - vector4, vector3 + vector4) ?? false;
		try
		{
			Vector3 cONEILLICCH = CONEILLICCH;
			for (int i = 1; i <= OCMBBOHMIPN; i++)
			{
				Vector3 vector5 = AJOOKCLJMAP.AIONBMIFEPG((float)i / (float)OCMBBOHMIPN, CONEILLICCH, vector, JCECOLIPJCB);
				if (DEBKMKKPKNO(cONEILLICCH, vector5, out var CDDENBGIPKG, out var _, IMJEPJKHLDA))
				{
					LJOKKHADJFE?.Add(CDDENBGIPKG);
					return CDDENBGIPKG;
				}
				LJOKKHADJFE?.Add(vector5);
				cONEILLICCH = vector5;
			}
			return JCECOLIPJCB;
		}
		finally
		{
			if (flag)
			{
				gBKHGKCNLLH.LNEHAPPNIEN();
			}
		}
	}

	public static Vector3 IJEKCLEKCHA(Vector3 NNMMEPDOHAB, Vector3 MFCBCEADHPJ, NOIBENINIII IMJEPJKHLDA)
	{
		GBKHGKCNLLH gBKHGKCNLLH = PMOPOAMOAHO.KKEFBKJAOGA<GBKHGKCNLLH>();
		if (gBKHGKCNLLH != null && gBKHGKCNLLH.OHNOFBLNOEK(NNMMEPDOHAB, out var KOOLEEOEOHN))
		{
			NNMMEPDOHAB = KOOLEEOEOHN;
		}
		if (DEBKMKKPKNO(NNMMEPDOHAB, MFCBCEADHPJ, out var CDDENBGIPKG, out var _, IMJEPJKHLDA))
		{
			Vector3 vector = NNMMEPDOHAB - CDDENBGIPKG;
			float magnitude = vector.magnitude;
			if (!(magnitude > 0.01f))
			{
				return NNMMEPDOHAB;
			}
			return CDDENBGIPKG + vector / magnitude * 0.01f;
		}
		return MFCBCEADHPJ;
	}

	private static float ACLIOHMPHKN(float KLCPEBDGJAM, float FKOAPBBDHHM, float ICJDPLKFGMP, float GLOPBHJCGBA)
	{
		if (KLCPEBDGJAM <= 0f)
		{
			return 0f;
		}
		if (FKOAPBBDHHM > 0f)
		{
			float num = KLCPEBDGJAM + FKOAPBBDHHM * FKOAPBBDHHM / (2f * ICJDPLKFGMP);
			return FKOAPBBDHHM / ICJDPLKFGMP + Mathf.Sqrt(2f * num / GLOPBHJCGBA);
		}
		float num2 = 0f - FKOAPBBDHHM;
		return (0f - num2 + Mathf.Sqrt(num2 * num2 + 2f * GLOPBHJCGBA * KLCPEBDGJAM)) / GLOPBHJCGBA;
	}

	private static bool GOCBIKAAJGL(Vector3 CONEILLICCH, float ABNJNGEBLOG, float NBHMDFHMJFA, out Vector3 OJGJPMDOEMK)
	{
		if (NavMesh.SamplePosition(CONEILLICCH, out var hit, ABNJNGEBLOG, -1))
		{
			OJGJPMDOEMK = hit.position;
			return true;
		}
		float num = Mathf.Max(0.1f, ABNJNGEBLOG * 2f);
		for (float num2 = num; num2 <= NBHMDFHMJFA; num2 += num)
		{
			if (NavMesh.SamplePosition(new Vector3(CONEILLICCH.x, CONEILLICCH.y - num2, CONEILLICCH.z), out var hit2, ABNJNGEBLOG, -1))
			{
				OJGJPMDOEMK = hit2.position;
				return true;
			}
		}
		OJGJPMDOEMK = Vector3.zero;
		return false;
	}

	public static bool LAFIMCLNGND(Vector3 CONEILLICCH, Vector3 JCECOLIPJCB, float FFLBDPKLPCF, float BGLGFIOOHLK, ref List<Vector3> LJOKKHADJFE, float DINCEBGGDIL = 0.5f, float JLFPBEAAJPL = 9.8f, bool PFMIKDBGKNN = true, uint GAOCHIINDPA = 60u, NOIBENINIII IMJEPJKHLDA = null)
	{
		if (LJOKKHADJFE == null)
		{
			LJOKKHADJFE = new List<Vector3>();
		}
		else
		{
			LJOKKHADJFE.Clear();
		}
		if (FFLBDPKLPCF <= 0f || GAOCHIINDPA == 0)
		{
			return false;
		}
		Vector3 vector = JCECOLIPJCB - CONEILLICCH;
		Vector2 lHGJBGIMICH = new Vector2(vector.x, vector.z);
		float magnitude = lHGJBGIMICH.magnitude;
		if (magnitude > 1E-06f)
		{
			lHGJBGIMICH /= magnitude;
		}
		Vector2 gMLNMKJCLGK = default;
		gMLNMKJCLGK.x = magnitude / FFLBDPKLPCF;
		gMLNMKJCLGK.y = vector.y / FFLBDPKLPCF + JLFPBEAAJPL / 2f * FFLBDPKLPCF;
		int num = (int)(BGLGFIOOHLK * (float)GAOCHIINDPA);
		float num2 = 1f / (float)GAOCHIINDPA;
		GBKHGKCNLLH gBKHGKCNLLH = PMOPOAMOAHO.KKEFBKJAOGA<GBKHGKCNLLH>();
		bool flag = false;
		if (gBKHGKCNLLH != null && num > 1)
		{
			float num3 = (float)num * num2;
			Vector3 rhs = CONEILLICCH + new Vector3(lHGJBGIMICH.x * gMLNMKJCLGK.x * num3, gMLNMKJCLGK.y * num3 - JLFPBEAAJPL / 2f * num3 * num3, lHGJBGIMICH.y * gMLNMKJCLGK.x * num3);
			Vector3 vector2 = Vector3.Min(CONEILLICCH, rhs);
			Vector3 vector3 = Vector3.Max(CONEILLICCH, rhs);
			if (JLFPBEAAJPL != 0f)
			{
				float num4 = gMLNMKJCLGK.y / JLFPBEAAJPL;
				if (num4 > 0f && num4 < num3)
				{
					float b = CONEILLICCH.y + gMLNMKJCLGK.y * num4 - JLFPBEAAJPL / 2f * num4 * num4;
					vector2.y = Mathf.Min(vector2.y, b);
					vector3.y = Mathf.Max(vector3.y, b);
				}
			}
			Vector3 vector4 = new Vector3(0.5f, 0.5f, 0.5f);
			flag = gBKHGKCNLLH.DAKAMDNOGAM(IMJEPJKHLDA, GBKHGKCNLLH.GBDAALGKOJP.Throw, vector2 - vector4, vector3 + vector4);
		}
		try
		{
			MFOPEABLPIE(CONEILLICCH, lHGJBGIMICH, gMLNMKJCLGK, num, num2, DINCEBGGDIL, JLFPBEAAJPL, PFMIKDBGKNN, IMJEPJKHLDA, LJOKKHADJFE);
		}
		finally
		{
			if (flag)
			{
				gBKHGKCNLLH.LNEHAPPNIEN();
			}
		}
		return true;
	}

	public static bool KAGMKEJJFNH(Vector3 CONEILLICCH, Vector3 JCECOLIPJCB, out Vector3 CDDENBGIPKG)
	{
		CDDENBGIPKG = JCECOLIPJCB;
		if ((JCECOLIPJCB - CONEILLICCH).sqrMagnitude < 1.0000001E-06f)
		{
			return false;
		}
		if (DMAIBPDOCDD.LPBPEDFIDJJ != null && DMAIBPDOCDD.LPBPEDFIDJJ.FLGFFBODFBE(CONEILLICCH, JCECOLIPJCB, out var HCAMKFEPJJI) && HCAMKFEPJJI.CBMMNJHIOLH > 0.001f)
		{
			CDDENBGIPKG = HCAMKFEPJJI.FMGBEOFMIDM;
			return true;
		}
		return false;
	}

	public static bool DEBKMKKPKNO(Vector3 CONEILLICCH, Vector3 JCECOLIPJCB, out Vector3 CDDENBGIPKG, out Vector3 AOAIDJBOEHA, NOIBENINIII IMJEPJKHLDA)
	{
		CDDENBGIPKG = JCECOLIPJCB;
		AOAIDJBOEHA = Vector3.zero;
		if ((JCECOLIPJCB - CONEILLICCH).sqrMagnitude < 1.0000001E-06f)
		{
			return false;
		}
		GBKHGKCNLLH gBKHGKCNLLH = PMOPOAMOAHO.KKEFBKJAOGA<GBKHGKCNLLH>();
		if (gBKHGKCNLLH == null || !gBKHGKCNLLH.OOFLOPLDCIP(CONEILLICCH, JCECOLIPJCB, IMJEPJKHLDA, GBKHGKCNLLH.GBDAALGKOJP.Throw, out var PLDNADKNAIA))
		{
			return false;
		}
		CDDENBGIPKG = PLDNADKNAIA.FMGBEOFMIDM;
		AOAIDJBOEHA = PLDNADKNAIA.FKEOEKIOIKN;
		return true;
	}

	private static void MFOPEABLPIE(Vector3 CONEILLICCH, Vector2 LHGJBGIMICH, Vector2 GMLNMKJCLGK, int CCFNJIAIHMB, float PHLIBECGKMO, float DINCEBGGDIL, float JLFPBEAAJPL, bool PFMIKDBGKNN, NOIBENINIII IMJEPJKHLDA, List<Vector3> LJOKKHADJFE)
	{
		Vector3 vector = CONEILLICCH;
		for (int i = 0; i < CCFNJIAIHMB; i++)
		{
			float num = GMLNMKJCLGK.x * PHLIBECGKMO;
			float y = GMLNMKJCLGK.y * PHLIBECGKMO - JLFPBEAAJPL / 2f * PHLIBECGKMO * PHLIBECGKMO;
			GMLNMKJCLGK.y -= JLFPBEAAJPL * PHLIBECGKMO;
			Vector3 vector2 = vector + new Vector3(LHGJBGIMICH.x * num, y, LHGJBGIMICH.y * num);
			if (DEBKMKKPKNO(vector, vector2, out var CDDENBGIPKG, out var AOAIDJBOEHA, IMJEPJKHLDA))
			{
				LJOKKHADJFE.Add(CDDENBGIPKG);
				if (!PFMIKDBGKNN)
				{
					break;
				}
				Vector3 inDirection = new Vector3(LHGJBGIMICH.x * GMLNMKJCLGK.x, GMLNMKJCLGK.y, LHGJBGIMICH.y * GMLNMKJCLGK.x);
				inDirection = Vector3.Reflect(inDirection, AOAIDJBOEHA) * DINCEBGGDIL;
				Vector2 vector3 = new Vector2(inDirection.x, inDirection.z);
				GMLNMKJCLGK.x = vector3.magnitude;
				GMLNMKJCLGK.y = inDirection.y;
				LHGJBGIMICH = ((GMLNMKJCLGK.x > 1E-06f) ? (vector3 / GMLNMKJCLGK.x) : Vector2.zero);
				vector = CDDENBGIPKG + AOAIDJBOEHA * 0.001f;
			}
			else
			{
				LJOKKHADJFE.Add(vector2);
				vector = vector2;
			}
		}
	}

	private static void PEPMDJELHLF(ref Vector3 OJGJPMDOEMK, ref Vector2 LHGJBGIMICH, ref Vector2 GMLNMKJCLGK, float MEEPBPJJGMN, float DINCEBGGDIL, float CBCKBDFHGOD)
	{
		if (MEEPBPJJGMN <= 0f || LHGJBGIMICH.sqrMagnitude < 1E-06f)
		{
			return;
		}
		Vector3 vector = OJGJPMDOEMK + new Vector3(LHGJBGIMICH.x * MEEPBPJJGMN, 0f, LHGJBGIMICH.y * MEEPBPJJGMN);
		if (!EMKDCEAOPID.IMHBIDPMKNF(OJGJPMDOEMK, vector, out var KDOGBLGEPFJ, out var AOAIDJBOEHA))
		{
			OJGJPMDOEMK = vector;
			if (EMKDCEAOPID.FMGGODHBDBA(vector, out var DPPELIBFEDH, 1f, -1, CJKIGPHMAKG: false))
			{
				OJGJPMDOEMK.y = DPPELIBFEDH.y;
			}
			return;
		}
		GMLNMKJCLGK.x *= DINCEBGGDIL;
		if ((KDOGBLGEPFJ - OJGJPMDOEMK).sqrMagnitude <= MEEPBPJJGMN * MEEPBPJJGMN + 0.01f)
		{
			OJGJPMDOEMK = KDOGBLGEPFJ;
		}
		Vector2 vector2 = new Vector2(AOAIDJBOEHA.x, AOAIDJBOEHA.z);
		if (vector2.sqrMagnitude > 0.0001f)
		{
			LHGJBGIMICH = vector2.normalized;
			OJGJPMDOEMK += new Vector3(LHGJBGIMICH.x, 0f, LHGJBGIMICH.y) * CBCKBDFHGOD;
		}
		else
		{
			LHGJBGIMICH = -LHGJBGIMICH;
		}
	}

	public static void IDMCIINJPIP(Vector3 CONEILLICCH, Vector3 AFFJNJELMFM, float NBABLMOLAEL, float JBHNHOAFPLP, float EKEIONNENCJ, float DINCEBGGDIL, ref List<Vector3> LJOKKHADJFE, out float MKNNCIDECBJ, float ABNJNGEBLOG = 1f, float HBFJCJKMPBI = 30f, float CBCKBDFHGOD = 0.05f, float OOAIGGIAALD = 1f, uint GAOCHIINDPA = 30u)
	{
		MKNNCIDECBJ = 0f;
		if (LJOKKHADJFE == null)
		{
			LJOKKHADJFE = new List<Vector3>();
		}
		else
		{
			LJOKKHADJFE.Clear();
		}
		Vector2 vector = new Vector2(AFFJNJELMFM.x, AFFJNJELMFM.z);
		Vector2 LHGJBGIMICH = ((vector.sqrMagnitude > 1E-06f) ? vector.normalized : Vector2.zero);
		Vector2 GMLNMKJCLGK = new Vector2(vector.magnitude, AFFJNJELMFM.y);
		float num = NBABLMOLAEL * Mathf.Max(1f, JBHNHOAFPLP);
		bool flag = GOCBIKAAJGL(CONEILLICCH, ABNJNGEBLOG, HBFJCJKMPBI, out var OJGJPMDOEMK);
		float num2 = (flag ? Mathf.Max(0f, CONEILLICCH.y - OJGJPMDOEMK.y) : 0f);
		float y = CONEILLICCH.y;
		if (EKEIONNENCJ > 0f && GMLNMKJCLGK.y > 0f)
		{
			float num3 = Mathf.Max(0f, EKEIONNENCJ - num2);
			float b = Mathf.Sqrt(2f * NBABLMOLAEL * num3);
			GMLNMKJCLGK.y = Mathf.Min(GMLNMKJCLGK.y, b);
		}
		float num4 = num2 + ((GMLNMKJCLGK.y > 0f) ? (GMLNMKJCLGK.y * GMLNMKJCLGK.y / (2f * NBABLMOLAEL)) : 0f);
		float num5 = ((!(num4 > 0f)) ? OOAIGGIAALD : (((GMLNMKJCLGK.y > 0f) ? (GMLNMKJCLGK.y / NBABLMOLAEL) : 0f) + Mathf.Sqrt(2f * num4 / num)));
		float num6 = 1f / (float)GAOCHIINDPA;
		Vector3 item = CONEILLICCH;
		LJOKKHADJFE.Add(item);
		float num7 = 0f;
		bool flag2 = false;
		int num8 = Mathf.CeilToInt((num5 + 1f) * (float)GAOCHIINDPA) + 8;
		for (int i = 0; i < num8; i++)
		{
			if (flag2)
			{
				break;
			}
			float num9 = ((GMLNMKJCLGK.y > 0f) ? NBABLMOLAEL : num);
			float num10 = GMLNMKJCLGK.x * num6;
			float num11 = GMLNMKJCLGK.y * num6 - num9 / 2f * num6 * num6;
			GMLNMKJCLGK.y -= num9 * num6;
			num7 += num6;
			float num12 = ((num7 > 0.1f) ? 0.04f : 0f);
			if (!flag)
			{
				item += new Vector3(LHGJBGIMICH.x * num10, num11, LHGJBGIMICH.y * num10);
				if (item.y <= y + num12)
				{
					item.y = y;
					flag2 = true;
				}
			}
			else
			{
				float y2 = OJGJPMDOEMK.y;
				PEPMDJELHLF(ref OJGJPMDOEMK, ref LHGJBGIMICH, ref GMLNMKJCLGK, num10, DINCEBGGDIL, CBCKBDFHGOD);
				float num13 = item.y + num11;
				if (num13 <= OJGJPMDOEMK.y + num12)
				{
					item = OJGJPMDOEMK;
					flag2 = true;
				}
				else
				{
					item = new Vector3(OJGJPMDOEMK.x, num13, OJGJPMDOEMK.z);
					if (OJGJPMDOEMK.y < y2)
					{
						float num14 = ACLIOHMPHKN(num13 - OJGJPMDOEMK.y, GMLNMKJCLGK.y, NBABLMOLAEL, num);
						if (num14 > num5 - num6)
						{
							num5 = num14 + num6;
							num8 = Mathf.Max(num8, i + 1 + Mathf.CeilToInt((num14 + 1f) * (float)GAOCHIINDPA) + 8);
						}
					}
				}
			}
			LJOKKHADJFE.Add(item);
			num5 -= num6;
			if (!flag2 && num5 <= 0f)
			{
				item = (flag ? OJGJPMDOEMK : new Vector3(item.x, y, item.z));
				LJOKKHADJFE.Add(item);
				flag2 = true;
			}
		}
		MKNNCIDECBJ = (float)Mathf.Max(0, LJOKKHADJFE.Count - 1) * num6;
	}
}
