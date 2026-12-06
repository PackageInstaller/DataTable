using UnityEngine;

public static class DBCLDOBCMNA
{
	public static Vector2 FENCDIJGAFP(in Vector2 NECKPKCEBJM)
	{
		float num = NECKPKCEBJM.x * NECKPKCEBJM.x + NECKPKCEBJM.y * NECKPKCEBJM.y;
		if (num <= 1E-12f)
		{
			return Vector2.right;
		}
		float num2 = 1f / Mathf.Sqrt(num);
		return new Vector2(NECKPKCEBJM.x * num2, NECKPKCEBJM.y * num2);
	}

	public static float BJFHCNBOKON(in Vector2 ACCGGGPIHAM, in Vector2 FMDHHEJLPML)
	{
		return ACCGGGPIHAM.x * FMDHHEJLPML.x + ACCGGGPIHAM.y * FMDHHEJLPML.y;
	}

	public static Vector2 OHGJKNADPJK(this Vector3 NECKPKCEBJM)
	{
		return new Vector2(NECKPKCEBJM.x, NECKPKCEBJM.z);
	}

	public static float DNPPFGPGIGC(in Vector2 ACCGGGPIHAM, in Vector2 FMDHHEJLPML)
	{
		return ACCGGGPIHAM.x * FMDHHEJLPML.y - ACCGGGPIHAM.y * FMDHHEJLPML.x;
	}
}
