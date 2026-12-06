using System;
using UnityEngine;

public static class FFEBOCDKDKG
{
	public enum PFFAPGFGENF
	{
		High = 64,
		Low = 8,
		Undef = 0
	}

	private static PFFAPGFGENF KIHEDKHAPLI;

	private const int NKIFKIMKJLK = 35;

	public static Color PJKHNCHDLAB(this Color OCFPBMHKNFO)
	{
		return new Color(OCFPBMHKNFO.r, OCFPBMHKNFO.g, OCFPBMHKNFO.b, 1f);
	}

	public static float ICAHHJBOFAK(this Color DEMILDDLMBN, int FMJNCNIPDAH)
	{
		Vector4 vector = BJBAOAOGHPM(DEMILDDLMBN * (FMJNCNIPDAH - 1));
		return 0f + vector.x * (float)FMJNCNIPDAH * (float)FMJNCNIPDAH * (float)FMJNCNIPDAH + vector.y * (float)FMJNCNIPDAH * (float)FMJNCNIPDAH + vector.z * (float)FMJNCNIPDAH + vector.w;
	}

	public static Vector2 AGPMMBKHGCL(this Vector3 AIPBJNFLDAG)
	{
		return new Vector2(AIPBJNFLDAG.x, AIPBJNFLDAG.z);
	}

	public static Color[] GLDPDNHDKIE(this Gradient OCFPBMHKNFO, int MNEBJOCFFAO)
	{
		Color[] array = new Color[MNEBJOCFFAO];
		for (int i = 0; i < MNEBJOCFFAO; i++)
		{
			array[i] = OCFPBMHKNFO.Evaluate(Mathf.Clamp01((float)i / (float)(MNEBJOCFFAO - 1)));
		}
		return array;
	}

	public static void ECFNCCOFLDJ(string LOFOELMBDBM, bool DOPNDNCHIAB)
	{
		if (DOPNDNCHIAB)
		{
			Shader.EnableKeyword(LOFOELMBDBM);
		}
		else
		{
			Shader.DisableKeyword(LOFOELMBDBM);
		}
	}

	public static bool IJPBNGKKNBN(this Enum BCDLGENOHEG, Enum BIHOOBHOMMJ)
	{
		return ((int)(object)BCDLGENOHEG & (int)(object)BIHOOBHOMMJ) == (int)(object)BIHOOBHOMMJ;
	}

	public static PFFAPGFGENF FMAHCAOCBAF()
	{
		if (KIHEDKHAPLI == PFFAPGFGENF.Undef)
		{
			KIHEDKHAPLI = ((SystemInfo.graphicsShaderLevel >= 35) ? PFFAPGFGENF.High : PFFAPGFGENF.Low);
		}
		return KIHEDKHAPLI;
	}

	public static Vector2 MEHCJFLMNPI(this Vector3 AIPBJNFLDAG)
	{
		return new Vector2(AIPBJNFLDAG.z, AIPBJNFLDAG.x);
	}

	public static string AJNLBAPOCCC(Transform JOCLPKEJGPM)
	{
		if (JOCLPKEJGPM.parent == null)
		{
			return "/" + JOCLPKEJGPM.name;
		}
		return AJNLBAPOCCC(JOCLPKEJGPM.parent) + "/" + JOCLPKEJGPM.name;
	}

	public static Vector2 OPGMCILDADD(this Vector3 AIPBJNFLDAG)
	{
		return new Vector2(AIPBJNFLDAG.z, AIPBJNFLDAG.y);
	}

	public static Matrix4x4 FDOPKMPHEAL(this Gradient OCFPBMHKNFO, int FMJNCNIPDAH)
	{
		Matrix4x4 result = default;
		for (int i = 0; i < 16; i++)
		{
			Color dEMILDDLMBN = OCFPBMHKNFO.Evaluate(Mathf.Clamp01((float)i / 15f));
			result.set_Item(i, dEMILDDLMBN.ICAHHJBOFAK(FMJNCNIPDAH));
		}
		return result;
	}

	public static void EFKECMIBHKG(this Material DJJEAPHOLIM, string LOFOELMBDBM, bool DOPNDNCHIAB)
	{
		if (DOPNDNCHIAB)
		{
			DJJEAPHOLIM.EnableKeyword(LOFOELMBDBM);
		}
		else
		{
			DJJEAPHOLIM.DisableKeyword(LOFOELMBDBM);
		}
	}

	public static void IPEOBPEMDIA(Vector3 EDMLKCMJGCP, Vector3 OPADFCOKLIM, Color DEMILDDLMBN, float MICLJJNHJEA = 1f)
	{
		Vector3 vector = Vector3.Cross(EDMLKCMJGCP, (Mathf.Abs(Vector3.Dot(EDMLKCMJGCP, Vector3.forward)) < 0.999f) ? Vector3.forward : Vector3.up).normalized * MICLJJNHJEA;
		Vector3 vector2 = OPADFCOKLIM + vector;
		Vector3 vector3 = OPADFCOKLIM - vector;
		vector = Quaternion.AngleAxis(90f, EDMLKCMJGCP) * vector;
		Vector3 vector4 = OPADFCOKLIM + vector;
		Vector3 vector5 = OPADFCOKLIM - vector;
		Gizmos.matrix = Matrix4x4.identity;
		Gizmos.color = DEMILDDLMBN;
		Gizmos.DrawLine(vector2, vector3);
		Gizmos.DrawLine(vector4, vector5);
		Gizmos.DrawLine(vector2, vector4);
		Gizmos.DrawLine(vector4, vector3);
		Gizmos.DrawLine(vector3, vector5);
		Gizmos.DrawLine(vector5, vector2);
	}

	public static void DFJMDGNEMKD<T>(ref T ACCGGGPIHAM, ref T FMDHHEJLPML)
	{
		T val = ACCGGGPIHAM;
		ACCGGGPIHAM = FMDHHEJLPML;
		FMDHHEJLPML = val;
	}

	public static void OILLNKOEMEJ(UnityEngine.Object BPNAMLNEDMJ)
	{
	}

	public static Vector2 NBCILBLDADC(this Vector3 AIPBJNFLDAG)
	{
		return new Vector2(AIPBJNFLDAG.x, AIPBJNFLDAG.y);
	}

	public static Plane POMOLHCJFBL(this Plane IBONGBHBMHO, Vector3 EKLMGDOHCIM)
	{
		IBONGBHBMHO.distance += Vector3.Dot(EKLMGDOHCIM.normalized, IBONGBHBMHO.normal) * EKLMGDOHCIM.magnitude;
		return IBONGBHBMHO;
	}

	public static Vector2 MHCKFFHOIBA(this Vector3 AIPBJNFLDAG)
	{
		return new Vector2(AIPBJNFLDAG.y, AIPBJNFLDAG.z);
	}

	public static float FMGLJLPIHIP(this Bounds OCFPBMHKNFO)
	{
		return Mathf.Max(Mathf.Max(OCFPBMHKNFO.size.x * OCFPBMHKNFO.size.y, OCFPBMHKNFO.size.y * OCFPBMHKNFO.size.z), OCFPBMHKNFO.size.x * OCFPBMHKNFO.size.z);
	}

	public static T GIKAOCJAKPL<T>(string LOFOELMBDBM) where T : Component
	{
		return new GameObject(LOFOELMBDBM, typeof(T)).GetComponent<T>();
	}

	public static Vector2 LILNIADLIFC(this Vector3 AIPBJNFLDAG)
	{
		return new Vector2(AIPBJNFLDAG.y, AIPBJNFLDAG.x);
	}

	public static float FFIDBBAMBID(float LGILDFMCMOI, float GAHONLGHJBE)
	{
		return LGILDFMCMOI * Mathf.Tan(GAHONLGHJBE * ((float)Math.PI / 180f) * 0.5f);
	}

	public static float EINNEHEOEAL(this Bounds OCFPBMHKNFO)
	{
		return OCFPBMHKNFO.size.x * OCFPBMHKNFO.size.y * OCFPBMHKNFO.size.z;
	}

	public static T GGIKAPJFCNL<T>(this MonoBehaviour OCFPBMHKNFO) where T : Component
	{
		//IL_0003: Invalid comparison between Unknown and F8
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((double)/*Error near IL_0005: Stack underflow*/ <= ((double[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0007: Unknown opcode: 0xF0*/;
	}

	public static void KJOGGPFNFKA()
	{
	}

	public static bool AFFJPPPMDLD(this Plane IBONGBHBMHO)
	{
		return IBONGBHBMHO.normal.sqrMagnitude > 0.5f;
	}

	private static Vector4 BJBAOAOGHPM(Vector4 OMFJJHKHKNC)
	{
		return new Vector4(Mathf.Floor(OMFJJHKHKNC.x), Mathf.Floor(OMFJJHKHKNC.y), Mathf.Floor(OMFJJHKHKNC.z), Mathf.Floor(OMFJJHKHKNC.w));
	}
}
