using System;
using GF2.FixedMath;
using UnityEngine;

public static class JNIDOOODLNM
{
	private const float ECFNDFEECKA = 100f;

	public static Vector2Int CJPDBBDPCNI(this NCNLJOAEJGK IMBDBDFDNLH)
	{
		Vector2Int zero = Vector2Int.zero;
		if (IMBDBDFDNLH != null)
		{
			zero.x = IMBDBDFDNLH.HMAFMFPMMAA;
			zero.y = IMBDBDFDNLH.PDJKLHDPGMC;
		}
		return zero;
	}

	public static float NLLPELMBOHJ(this Vector2 MAFGBGEHLBJ)
	{
		return Vector2.zero.JCANFMOJGCH(MAFGBGEHLBJ.normalized);
	}

	public static Vector3 DABFGEAIMIC(this Vector2Int IMBDBDFDNLH)
	{
		return new Vector3(IMBDBDFDNLH.x, IMBDBDFDNLH.y, 0f);
	}

	public static Vector2Int CJPDBBDPCNI(this Vector2 IMBDBDFDNLH)
	{
		return new Vector2Int((int)IMBDBDFDNLH.x, (int)IMBDBDFDNLH.y);
	}

	public static float JOBDPCLGLHF(this Vector3 MAFGBGEHLBJ)
	{
		return Mathf.Atan2(MAFGBGEHLBJ.z, MAFGBGEHLBJ.x);
	}

	public static Vector2 FFABEIPNLJG(this Vector2 IMBDBDFDNLH)
	{
		return new Vector2(IMBDBDFDNLH.y, IMBDBDFDNLH.x);
	}

	public static Vector2Int FFABEIPNLJG(this Vector2Int IMBDBDFDNLH)
	{
		return new Vector2Int(IMBDBDFDNLH.y, IMBDBDFDNLH.x);
	}

	public static Quaternion MELHOODKOLG(this Vector3 MAFGBGEHLBJ)
	{
		return Quaternion.Euler(Vector3.up * MAFGBGEHLBJ.BEEPFIMPCAO());
	}

	public static void BDOIKGFFFLP(this Vector2 IMBDBDFDNLH, float JKGKBGCPPDN)
	{
		float num = JKGKBGCPPDN / IMBDBDFDNLH.magnitude;
		IMBDBDFDNLH.x *= num;
		IMBDBDFDNLH.y *= num;
	}

	public static float JCANFMOJGCH(this Vector2 LONNKLEKOKG, Vector2 PDCCILNGIIH)
	{
		float num = Mathf.Atan2(PDCCILNGIIH.y, PDCCILNGIIH.x);
		float num2 = Mathf.Atan2(LONNKLEKOKG.y, LONNKLEKOKG.x);
		float num3;
		for (num3 = num - num2; num3 < -(float)Math.PI; num3 += (float)Math.PI * 2f)
		{
		}
		while (num3 > (float)Math.PI)
		{
			num3 -= (float)Math.PI * 2f;
		}
		float num4 = num3 * 57.29578f;
		if (PDCCILNGIIH.x - LONNKLEKOKG.x > 0f)
		{
			num4 = 0f - num4;
		}
		return num4;
	}

	public static Vector2Int JGKGLCOAAKH(this Vector2Int IMBDBDFDNLH)
	{
		return new Vector2Int(-IMBDBDFDNLH.y, IMBDBDFDNLH.x);
	}

	public static float OAADGECJBEC(this Vector2 MAFGBGEHLBJ)
	{
		return Mathf.Atan2(MAFGBGEHLBJ.y, MAFGBGEHLBJ.x) * 57.29578f;
	}

	public static float GEJMACMFEHJ(this Vector3 KABIAPCDDHC)
	{
		return Mathf.Sqrt(KABIAPCDDHC.x * KABIAPCDDHC.x + KABIAPCDDHC.z * KABIAPCDDHC.z);
	}

	public static float KPNKLEPKPLF(this Vector2 MAFGBGEHLBJ)
	{
		return Mathf.Atan2(MAFGBGEHLBJ.y, MAFGBGEHLBJ.x);
	}

	public static Vector2 JGKGLCOAAKH(this Vector2 IMBDBDFDNLH)
	{
		return new Vector2(0f - IMBDBDFDNLH.y, IMBDBDFDNLH.x);
	}

	public static Vector3 MIMKBJLCCNP(string DMLAAAJAFLL)
	{
		string[] array = DMLAAAJAFLL.Split(',');
		return new Vector3((float)int.Parse(array[0]) / 100f, (float)int.Parse(array[1]) / 100f, (float)int.Parse(array[2]) / 100f);
	}

	public static Vector3 CODLDDCEAEK(this Vector3 LEAAFNKBEOG)
	{
		Vector3 vector = LEAAFNKBEOG * ((float)Math.PI / 180f);
		Mathf.Cos(vector.x);
		float num = Mathf.Sin(vector.x);
		Mathf.Cos(vector.y);
		Mathf.Sin(vector.y);
		return Vector3.zero;
	}

	public static float FMENDJGGEEI(this Vector3 MAFGBGEHLBJ)
	{
		return Mathf.Atan2(MAFGBGEHLBJ.z, MAFGBGEHLBJ.y) * 57.29578f;
	}

	public static float BEEPFIMPCAO(this Vector3 MAFGBGEHLBJ)
	{
		return Mathf.Atan2(MAFGBGEHLBJ.z, MAFGBGEHLBJ.x) * 57.29578f;
	}

	public static float JKDPCIPCCGK(this Vector3 MAFGBGEHLBJ)
	{
		return Mathf.Atan2(MAFGBGEHLBJ.y, MAFGBGEHLBJ.x) * 57.29578f;
	}

	public static fixV3 FLFICGBBGLI(string DMLAAAJAFLL)
	{
		string[] array = DMLAAAJAFLL.Split(',');
		return new fixV3(int.Parse(array[0]), int.Parse(array[1]), int.Parse(array[2]));
	}

	public static Vector2Int NLNIOFKGBOH(this Vector2Int IMBDBDFDNLH)
	{
		int num = IMBDBDFDNLH.x.NNIKPBNPNDO(IMBDBDFDNLH.y);
		return IMBDBDFDNLH / num;
	}

	public static int NNIKPBNPNDO(this int ACCGGGPIHAM, int FMDHHEJLPML)
	{
		while (FMDHHEJLPML != 0)
		{
			int num = FMDHHEJLPML;
			FMDHHEJLPML = ACCGGGPIHAM % FMDHHEJLPML;
			ACCGGGPIHAM = num;
		}
		return ACCGGGPIHAM;
	}

	public static float ICDMBOANFAB(this Vector3 KABIAPCDDHC)
	{
		return KABIAPCDDHC.x * KABIAPCDDHC.x + KABIAPCDDHC.z * KABIAPCDDHC.z;
	}

	public static bool OAGFIKGAJLK(this Vector2Int ACCGGGPIHAM, Vector2Int FMDHHEJLPML)
	{
		Vector2Int vector2Int = ACCGGGPIHAM.NLNIOFKGBOH();
		Vector2Int vector2Int2 = FMDHHEJLPML.NLNIOFKGBOH();
		if (vector2Int.x == vector2Int2.x && vector2Int.y == vector2Int2.y)
		{
			return true;
		}
		return false;
	}

	public static Vector2 BDOIKGFFFLP(this Vector2Int IMBDBDFDNLH)
	{
		Vector2 result = IMBDBDFDNLH;
		result.Normalize();
		return result;
	}
}
