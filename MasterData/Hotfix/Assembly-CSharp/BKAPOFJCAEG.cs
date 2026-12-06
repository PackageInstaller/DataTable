using UnityEngine;

public static class BKAPOFJCAEG
{
	private static float JFPKEJJDDFC(float ONGOCIIFDHH, float JCAIANEHFOD, float MCGMAMCGAFK, float DIOIPNCNBGM, float HNIPDEAKPGE, float DBLGHNBOLCG, float OHONBAIHFMB)
	{
		float num = MCGMAMCGAFK * ONGOCIIFDHH / (OHONBAIHFMB + HNIPDEAKPGE);
		float num2 = DIOIPNCNBGM * JCAIANEHFOD / (OHONBAIHFMB + DBLGHNBOLCG);
		return num * num + num2 * num2;
	}

	public static bool FACBLBAEILA(Vector2 BEDPFPNPBMH, Vector2 MNABOCIOEKF, Vector2 JPMLEOFBPOH, float GMFEAPEFCJP)
	{
		if (!KHJMECKLPGG(BEDPFPNPBMH.x) || !KHJMECKLPGG(BEDPFPNPBMH.y) || !KHJMECKLPGG(MNABOCIOEKF.x) || !KHJMECKLPGG(MNABOCIOEKF.y) || !KHJMECKLPGG(JPMLEOFBPOH.x) || !KHJMECKLPGG(JPMLEOFBPOH.y) || !KHJMECKLPGG(GMFEAPEFCJP) || GMFEAPEFCJP <= 0f)
		{
			return false;
		}
		float num = Mathf.Abs(MNABOCIOEKF.x) * 0.5f;
		float num2 = Mathf.Abs(MNABOCIOEKF.y) * 0.5f;
		if (num <= 0f || num2 <= 0f)
		{
			return false;
		}
		Vector2 vector = JPMLEOFBPOH - BEDPFPNPBMH;
		float num3 = Mathf.Abs(vector.x);
		float num4 = Mathf.Abs(vector.y);
		if (num3 > num + GMFEAPEFCJP || num4 > num2 + GMFEAPEFCJP)
		{
			return false;
		}
		float num5 = num * num;
		float num6 = num2 * num2;
		if (num3 * num3 / num5 + num4 * num4 / num6 <= 1f)
		{
			return true;
		}
		float num7 = 0f;
		float num8 = Mathf.Max(num * num3, num2 * num4);
		for (int i = 0; i < 16; i++)
		{
			if (!(JFPKEJJDDFC(num3, num4, num, num2, num5, num6, num8) > 1f))
			{
				break;
			}
			num8 *= 2f;
		}
		for (int j = 0; j < 24; j++)
		{
			float num9 = (num7 + num8) * 0.5f;
			if (JFPKEJJDDFC(num3, num4, num, num2, num5, num6, num9) > 1f)
			{
				num7 = num9;
			}
			else
			{
				num8 = num9;
			}
		}
		float num10 = num5 * num3 / (num8 + num5);
		float num11 = num6 * num4 / (num8 + num6);
		float num12 = num3 - num10;
		float num13 = num4 - num11;
		return num12 * num12 + num13 * num13 <= GMFEAPEFCJP * GMFEAPEFCJP;
	}

	private static bool KHJMECKLPGG(float IMBDBDFDNLH)
	{
		if (!float.IsNaN(IMBDBDFDNLH))
		{
			return !float.IsInfinity(IMBDBDFDNLH);
		}
		return false;
	}

	public static Vector2 LGIGJKPPHIO(float EBHHIOPELPO, Vector2 LGIPKDOOOCI, Vector2 EAMBILIBNLF)
	{
		if (float.IsNaN(EBHHIOPELPO) || float.IsInfinity(EBHHIOPELPO) || EBHHIOPELPO <= 0f)
		{
			return Vector2.zero;
		}
		float num = EBHHIOPELPO * 2f;
		float num2 = Mathf.Max(Mathf.Abs(LGIPKDOOOCI.x), 0.0001f);
		float num3 = Mathf.Max(Mathf.Abs(LGIPKDOOOCI.y), 0.0001f);
		return new Vector2(num / num2 * Mathf.Abs(EAMBILIBNLF.x), num / num3 * Mathf.Abs(EAMBILIBNLF.y));
	}
}
