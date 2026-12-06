using System;
using UnityEngine;

public static class KHMMPHLJJLJ
{
	public static Quaternion HEFKAPBHFMC(Quaternion HFPNIAIPPMH, float HKBKMKOIBMD)
	{
		if (HKBKMKOIBMD <= 0f)
		{
			return Quaternion.identity;
		}
		if (HKBKMKOIBMD >= 1f)
		{
			return HFPNIAIPPMH;
		}
		return Quaternion.Slerp(Quaternion.identity, HFPNIAIPPMH, HKBKMKOIBMD);
	}

	public static Quaternion ILGEPHJIHAB(Vector3 LONNKLEKOKG, Vector3 PDCCILNGIIH, Vector3 AINAKKLMPEA)
	{
		Quaternion quaternion = Quaternion.FromToRotation(LONNKLEKOKG, PDCCILNGIIH);
		float angle = 0f;
		Vector3 axis = Vector3.zero;
		quaternion.ToAngleAxis(out angle, out axis);
		if (Vector3.Dot(axis, AINAKKLMPEA) < 0f)
		{
			angle = 0f - angle;
		}
		return Quaternion.AngleAxis(angle, AINAKKLMPEA);
	}

	public static Vector3 AIBNBFMFIDJ(Vector3 NECKPKCEBJM)
	{
		Vector3 vector = Vector3.right;
		bool flag = false;
		float num = Vector3.Dot(NECKPKCEBJM, Vector3.right);
		float num2 = Mathf.Abs(num);
		if (num < 0f)
		{
			flag = true;
		}
		float num3 = Vector3.Dot(NECKPKCEBJM, Vector3.up);
		float num4 = Mathf.Abs(num3);
		if (num4 > num2)
		{
			num2 = num4;
			vector = Vector3.up;
			flag = num3 < 0f;
		}
		float num5 = Vector3.Dot(NECKPKCEBJM, Vector3.forward);
		num4 = Mathf.Abs(num5);
		if (num4 > num2)
		{
			vector = Vector3.forward;
			flag = num5 < 0f;
		}
		if (flag)
		{
			vector = -vector;
		}
		return vector;
	}

	public static float LFAMJKOELAI(Quaternion PCFMJBDHPJF, Quaternion LLKOLAIIBDB)
	{
		Vector3 forward = PCFMJBDHPJF * Vector3.up;
		Quaternion quaternion = Quaternion.Inverse(PCFMJBDHPJF);
		Vector3 upwards = quaternion * (LLKOLAIIBDB * Vector3.forward);
		Vector3 vector = quaternion * (LLKOLAIIBDB * Vector3.up);
		vector = Quaternion.Inverse(Quaternion.LookRotation(forward, upwards)) * vector;
		return Mathf.Atan2(vector.x, vector.z) * 57.29578f;
	}

	public static Quaternion ECOOKIMEMOB(Quaternion LLKOLAIIBDB, float FNDDFPIMMFK, int JMNJHGLDHCP)
	{
		if (FNDDFPIMMFK >= 1f)
		{
			return Quaternion.identity;
		}
		if (FNDDFPIMMFK <= 0f)
		{
			return LLKOLAIIBDB;
		}
		float num = Quaternion.Angle(Quaternion.identity, LLKOLAIIBDB);
		float num2 = 1f - num / 180f;
		float num3 = Mathf.Clamp(1f - (FNDDFPIMMFK - num2) / (1f - num2), 0f, 1f);
		float num4 = Mathf.Clamp(num2 / FNDDFPIMMFK, 0f, 1f);
		for (int i = 0; i < JMNJHGLDHCP; i++)
		{
			num4 = Mathf.Sin(num4 * (float)Math.PI * 0.5f);
		}
		return Quaternion.Slerp(Quaternion.identity, LLKOLAIIBDB, num4 * num3);
	}

	public static Quaternion NIBNCKGBNNB(Quaternion PCFMJBDHPJF, Quaternion LLKOLAIIBDB)
	{
		return Quaternion.Inverse(Quaternion.Inverse(PCFMJBDHPJF) * LLKOLAIIBDB);
	}

	public static float NDJBMGOBEKI(Quaternion PCFMJBDHPJF, Quaternion LLKOLAIIBDB)
	{
		Vector3 vector = Quaternion.Inverse(PCFMJBDHPJF) * (LLKOLAIIBDB * Vector3.forward);
		return Mathf.Atan2(vector.x, vector.z) * 57.29578f;
	}

	public static Vector3 CLKNNHLIFHM(Vector3 NHLPKFFGLCK)
	{
		return new Vector3(CLKNNHLIFHM(NHLPKFFGLCK.x), CLKNNHLIFHM(NHLPKFFGLCK.y), CLKNNHLIFHM(NHLPKFFGLCK.z));
	}

	public static float LFAMJKOELAI(Quaternion PCFMJBDHPJF, Vector3 KJHBGFCCFCE, Vector3 PDOJHIHOJKC)
	{
		Vector3 forward = PCFMJBDHPJF * Vector3.up;
		Quaternion quaternion = Quaternion.Inverse(PCFMJBDHPJF);
		KJHBGFCCFCE = quaternion * KJHBGFCCFCE;
		PDOJHIHOJKC = quaternion * PDOJHIHOJKC;
		PDOJHIHOJKC = Quaternion.Inverse(Quaternion.LookRotation(forward, KJHBGFCCFCE)) * PDOJHIHOJKC;
		return Mathf.Atan2(PDOJHIHOJKC.x, PDOJHIHOJKC.z) * 57.29578f;
	}

	public static Quaternion BOBLJGPKCMG(Quaternion FEJNILNCPEL, Quaternion BHPNAHLMIHE)
	{
		if (BHPNAHLMIHE == FEJNILNCPEL)
		{
			return Quaternion.identity;
		}
		return BHPNAHLMIHE * Quaternion.Inverse(FEJNILNCPEL);
	}

	public static float NDJBMGOBEKI(Quaternion PCFMJBDHPJF, Vector3 KJHBGFCCFCE)
	{
		Vector3 vector = Quaternion.Inverse(PCFMJBDHPJF) * KJHBGFCCFCE;
		return Mathf.Atan2(vector.x, vector.z) * 57.29578f;
	}

	public static float EFPMFLIDMKL(Quaternion PCFMJBDHPJF, Quaternion LLKOLAIIBDB)
	{
		return (0f - Mathf.Asin((Quaternion.Inverse(PCFMJBDHPJF) * (LLKOLAIIBDB * Vector3.forward)).y)) * 57.29578f;
	}

	public static float EFPMFLIDMKL(Quaternion PCFMJBDHPJF, Vector3 KJHBGFCCFCE)
	{
		KJHBGFCCFCE = KJHBGFCCFCE.normalized;
		return (0f - Mathf.Asin((Quaternion.Inverse(PCFMJBDHPJF) * KJHBGFCCFCE).y)) * 57.29578f;
	}

	public static Quaternion CODEONGNGFC(Quaternion OMCNJEPBBAA, Quaternion MHEODHNGHPO, float HKBKMKOIBMD)
	{
		if (HKBKMKOIBMD <= 0f)
		{
			return OMCNJEPBBAA;
		}
		if (HKBKMKOIBMD >= 1f)
		{
			return MHEODHNGHPO;
		}
		return Quaternion.Slerp(OMCNJEPBBAA, MHEODHNGHPO, HKBKMKOIBMD);
	}

	public static float GBAEPEIHKLE(float DHGMFPJDFNG, float FNDDFPIMMFK, int JMNJHGLDHCP)
	{
		if (FNDDFPIMMFK >= 1f)
		{
			return 0f;
		}
		if (FNDDFPIMMFK <= 0f)
		{
			return DHGMFPJDFNG;
		}
		float num = 1f - Mathf.Abs(DHGMFPJDFNG) / 180f;
		float num2 = Mathf.Clamp(1f - (FNDDFPIMMFK - num) / (1f - num), 0f, 1f);
		float num3 = Mathf.Clamp(num / FNDDFPIMMFK, 0f, 1f);
		for (int i = 0; i < JMNJHGLDHCP; i++)
		{
			num3 = Mathf.Sin(num3 * (float)Math.PI * 0.5f);
		}
		return Mathf.Lerp(0f, DHGMFPJDFNG, num3 * num2);
	}

	public static Quaternion AFNKAFAGNIB(Quaternion OMCNJEPBBAA, Quaternion MHEODHNGHPO, float HKBKMKOIBMD)
	{
		if (HKBKMKOIBMD <= 0f)
		{
			return OMCNJEPBBAA;
		}
		if (HKBKMKOIBMD >= 1f)
		{
			return MHEODHNGHPO;
		}
		return Quaternion.Lerp(OMCNJEPBBAA, MHEODHNGHPO, HKBKMKOIBMD);
	}

	public static Quaternion MKDODBFCFON(Quaternion HFPNIAIPPMH, float HKBKMKOIBMD)
	{
		if (HKBKMKOIBMD <= 0f)
		{
			return Quaternion.identity;
		}
		if (HKBKMKOIBMD >= 1f)
		{
			return HFPNIAIPPMH;
		}
		return Quaternion.Lerp(Quaternion.identity, HFPNIAIPPMH, HKBKMKOIBMD);
	}

	public static Quaternion GJMEKHOCBAB(Quaternion AELNFPKJPCK, Vector3 EGCIBCKKBDL, Vector3 ONFLJLPDFKB, Vector3 BHFMJHEGCJC, Vector3 GFIEDLIHHOG)
	{
		Quaternion rotation = Quaternion.LookRotation(BHFMJHEGCJC, GFIEDLIHHOG);
		Quaternion quaternion = Quaternion.LookRotation(EGCIBCKKBDL, ONFLJLPDFKB);
		return AELNFPKJPCK * quaternion * Quaternion.Inverse(rotation);
	}

	public static float CLKNNHLIFHM(float DHGMFPJDFNG)
	{
		DHGMFPJDFNG %= 360f;
		if (DHGMFPJDFNG >= 180f)
		{
			return DHGMFPJDFNG - 360f;
		}
		if (DHGMFPJDFNG <= -180f)
		{
			return DHGMFPJDFNG + 360f;
		}
		return DHGMFPJDFNG;
	}
}
