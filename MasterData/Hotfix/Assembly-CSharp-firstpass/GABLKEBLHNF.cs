using System;
using UnityEngine;

public static class GABLKEBLHNF
{
	public static Vector3 NCINLJDPDMM(Vector3 GFJLEDIDCNG, Vector3 AOFBMHNMJHP)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xF3*/;
	}

	public static Vector3 JEGNEDAKLLC(Transform GIANBBJADPH, Vector3 PLBJLNMMDCI)
	{
		return Quaternion.Inverse(GIANBBJADPH.rotation) * (PLBJLNMMDCI - GIANBBJADPH.position);
	}

	public static Vector3 CODEONGNGFC(Vector3 MCCIAABJOCO, Vector3 MNNHFFEJJON, float HKBKMKOIBMD)
	{
		if (HKBKMKOIBMD <= 0f)
		{
			return MCCIAABJOCO;
		}
		if (HKBKMKOIBMD >= 1f)
		{
			return MNNHFFEJJON;
		}
		return Vector3.Slerp(MCCIAABJOCO, MNNHFFEJJON, HKBKMKOIBMD);
	}

	public static Vector3 BHKODBFJIGC(Vector3 FPCBBCBABEO, Vector3 MAFGBGEHLBJ, Vector3 NEJOGHFLELD, Vector3 FLCHFMLAKHE)
	{
		float num = Vector3.Dot(FLCHFMLAKHE - FPCBBCBABEO, NEJOGHFLELD);
		float num2 = Vector3.Dot(MAFGBGEHLBJ, NEJOGHFLELD);
		if (num2 == 0f)
		{
			return Vector3.zero;
		}
		float num3 = num / num2;
		return FPCBBCBABEO + MAFGBGEHLBJ.normalized * num3;
	}

	public static Vector3 KGPBPOKPDNF(Vector3 NECKPKCEBJM, Vector3 ELIHPDHBHKO, float HKBKMKOIBMD)
	{
		if (HKBKMKOIBMD == 0f)
		{
			return Vector3.zero;
		}
		return Vector3.Project(NECKPKCEBJM, ELIHPDHBHKO) * HKBKMKOIBMD;
	}

	public static Vector3 JKNEANIFOHE(Vector3 MAFGBGEHLBJ, Vector3 HPFPPCECKFG, float FNDDFPIMMFK, int JMNJHGLDHCP, out bool HGLHDPELNPL)
	{
		HGLHDPELNPL = false;
		if (FNDDFPIMMFK <= 0f)
		{
			return MAFGBGEHLBJ;
		}
		if (FNDDFPIMMFK >= 1f)
		{
			HGLHDPELNPL = true;
			return HPFPPCECKFG;
		}
		float num = Vector3.Angle(HPFPPCECKFG, MAFGBGEHLBJ);
		float num2 = 1f - num / 180f;
		if (num2 > FNDDFPIMMFK)
		{
			return MAFGBGEHLBJ;
		}
		HGLHDPELNPL = true;
		float num3 = ((FNDDFPIMMFK > 0f) ? Mathf.Clamp(1f - (FNDDFPIMMFK - num2) / (1f - num2), 0f, 1f) : 1f);
		float num4 = ((FNDDFPIMMFK > 0f) ? Mathf.Clamp(num2 / FNDDFPIMMFK, 0f, 1f) : 1f);
		for (int i = 0; i < JMNJHGLDHCP; i++)
		{
			num4 = Mathf.Sin(num4 * (float)Math.PI * 0.5f);
		}
		return Vector3.Slerp(HPFPPCECKFG, MAFGBGEHLBJ, num4 * num3);
	}

	public static Vector3 JKNEANIFOHE(Vector3 MAFGBGEHLBJ, Vector3 HPFPPCECKFG, float FNDDFPIMMFK, int JMNJHGLDHCP, out float FPDNEEOEGIE)
	{
		FPDNEEOEGIE = 1f;
		if (FNDDFPIMMFK <= 0f)
		{
			return MAFGBGEHLBJ;
		}
		if (FNDDFPIMMFK >= 1f)
		{
			return HPFPPCECKFG;
		}
		float num = Vector3.Angle(HPFPPCECKFG, MAFGBGEHLBJ);
		float num2 = 1f - num / 180f;
		if (num2 > FNDDFPIMMFK)
		{
			FPDNEEOEGIE = 0f;
			return MAFGBGEHLBJ;
		}
		float num3 = ((FNDDFPIMMFK > 0f) ? Mathf.Clamp(1f - (FNDDFPIMMFK - num2) / (1f - num2), 0f, 1f) : 1f);
		float num4 = ((FNDDFPIMMFK > 0f) ? Mathf.Clamp(num2 / FNDDFPIMMFK, 0f, 1f) : 1f);
		for (int i = 0; i < JMNJHGLDHCP; i++)
		{
			num4 = Mathf.Sin(num4 * (float)Math.PI * 0.5f);
		}
		float num5 = num4 * num3;
		FPDNEEOEGIE = 1f - num5;
		return Vector3.Slerp(HPFPPCECKFG, MAFGBGEHLBJ, num5);
	}

	public static float EFPMFLIDMKL(Vector3 ODBEJCMEHMB, Vector3 BBKFIGAJDNG, Vector3 KJHBGFCCFCE)
	{
		return (0f - Mathf.Asin((Quaternion.Inverse(Quaternion.LookRotation(ODBEJCMEHMB, BBKFIGAJDNG)) * KJHBGFCCFCE).y)) * 57.29578f;
	}

	public static Vector3 EKNKKNAGJLN(Vector3 PLBJLNMMDCI, Vector3 EJJOBCHMFHL, Vector3 NEJOGHFLELD)
	{
		if (NEJOGHFLELD == Vector3.up)
		{
			return new Vector3(PLBJLNMMDCI.x, EJJOBCHMFHL.y, PLBJLNMMDCI.z);
		}
		Vector3 tangent = PLBJLNMMDCI - EJJOBCHMFHL;
		Vector3 normal = NEJOGHFLELD;
		Vector3.OrthoNormalize(ref normal, ref tangent);
		return EJJOBCHMFHL + Vector3.Project(PLBJLNMMDCI - EJJOBCHMFHL, tangent);
	}

	public static float NDJBMGOBEKI(Vector3 KJHBGFCCFCE)
	{
		return Mathf.Atan2(KJHBGFCCFCE.x, KJHBGFCCFCE.z) * 57.29578f;
	}

	public static Vector3 JKNEANIFOHE(Vector3 MAFGBGEHLBJ, Vector3 HPFPPCECKFG, float FNDDFPIMMFK, int JMNJHGLDHCP)
	{
		if (FNDDFPIMMFK <= 0f)
		{
			return MAFGBGEHLBJ;
		}
		if (FNDDFPIMMFK >= 1f)
		{
			return HPFPPCECKFG;
		}
		float num = Vector3.Angle(HPFPPCECKFG, MAFGBGEHLBJ);
		float num2 = 1f - num / 180f;
		if (num2 > FNDDFPIMMFK)
		{
			return MAFGBGEHLBJ;
		}
		float num3 = ((FNDDFPIMMFK > 0f) ? Mathf.Clamp(1f - (FNDDFPIMMFK - num2) / (1f - num2), 0f, 1f) : 1f);
		float num4 = ((FNDDFPIMMFK > 0f) ? Mathf.Clamp(num2 / FNDDFPIMMFK, 0f, 1f) : 1f);
		for (int i = 0; i < JMNJHGLDHCP; i++)
		{
			num4 = Mathf.Sin(num4 * (float)Math.PI * 0.5f);
		}
		return Vector3.Slerp(HPFPPCECKFG, MAFGBGEHLBJ, num4 * num3);
	}

	public static float EFPMFLIDMKL(Vector3 KJHBGFCCFCE)
	{
		KJHBGFCCFCE = KJHBGFCCFCE.normalized;
		return (0f - Mathf.Asin(KJHBGFCCFCE.y)) * 57.29578f;
	}

	public static Vector3 BEMIOAOCOKA(Vector3 NJGMDNOFIKL, Quaternion OPKOAJIDHOK, Vector3 FEHGBHGGLCA, Vector3 PLBJLNMMDCI)
	{
		return NJGMDNOFIKL + Vector3.Scale(OPKOAJIDHOK * PLBJLNMMDCI, FEHGBHGGLCA);
	}

	public static Vector3 INMFBKBBCKH(Vector3 NJGMDNOFIKL, Quaternion OPKOAJIDHOK, Vector3 FEHGBHGGLCA, Vector3 PLBJLNMMDCI)
	{
		return NCINLJDPDMM(Quaternion.Inverse(OPKOAJIDHOK) * (PLBJLNMMDCI - NJGMDNOFIKL), FEHGBHGGLCA);
	}

	public static float LFAMJKOELAI(Vector3 KJHBGFCCFCE, Vector3 PDOJHIHOJKC)
	{
		PDOJHIHOJKC = Quaternion.Inverse(Quaternion.LookRotation(Vector3.up, KJHBGFCCFCE)) * PDOJHIHOJKC;
		return Mathf.Atan2(PDOJHIHOJKC.x, PDOJHIHOJKC.z) * 57.29578f;
	}

	public static float LFAMJKOELAI(Vector3 ODBEJCMEHMB, Vector3 BBKFIGAJDNG, Vector3 KJHBGFCCFCE, Vector3 PDOJHIHOJKC)
	{
		Quaternion quaternion = Quaternion.Inverse(Quaternion.LookRotation(ODBEJCMEHMB, BBKFIGAJDNG));
		KJHBGFCCFCE = quaternion * KJHBGFCCFCE;
		PDOJHIHOJKC = quaternion * PDOJHIHOJKC;
		PDOJHIHOJKC = Quaternion.Inverse(Quaternion.LookRotation(BBKFIGAJDNG, KJHBGFCCFCE)) * PDOJHIHOJKC;
		return Mathf.Atan2(PDOJHIHOJKC.x, PDOJHIHOJKC.z) * 57.29578f;
	}

	public static Vector3 IGGMJMCCCGA(Transform GIANBBJADPH, Vector3 PLBJLNMMDCI)
	{
		return GIANBBJADPH.position + GIANBBJADPH.rotation * PLBJLNMMDCI;
	}

	public static Vector3 LJFPOOKIIOM(Vector3 NECKPKCEBJM, Vector3 EDMLKCMJGCP, float HKBKMKOIBMD)
	{
		if (HKBKMKOIBMD == 0f)
		{
			return Vector3.zero;
		}
		Vector3 tangent = NECKPKCEBJM;
		Vector3.OrthoNormalize(ref EDMLKCMJGCP, ref tangent);
		return Vector3.Project(NECKPKCEBJM, tangent) * HKBKMKOIBMD;
	}

	public static float NDJBMGOBEKI(Vector3 ODBEJCMEHMB, Vector3 BBKFIGAJDNG, Vector3 KJHBGFCCFCE)
	{
		Vector3 vector = Quaternion.Inverse(Quaternion.LookRotation(ODBEJCMEHMB, BBKFIGAJDNG)) * KJHBGFCCFCE;
		return Mathf.Atan2(vector.x, vector.z) * 57.29578f;
	}

	public static Vector3 AFNKAFAGNIB(Vector3 MCCIAABJOCO, Vector3 MNNHFFEJJON, float HKBKMKOIBMD)
	{
		if (HKBKMKOIBMD <= 0f)
		{
			return MCCIAABJOCO;
		}
		if (HKBKMKOIBMD >= 1f)
		{
			return MNNHFFEJJON;
		}
		return Vector3.Lerp(MCCIAABJOCO, MNNHFFEJJON, HKBKMKOIBMD);
	}
}
