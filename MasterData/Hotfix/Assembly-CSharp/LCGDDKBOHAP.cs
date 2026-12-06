using System;
using Live2D.Cubism.Core;
using UnityEngine;

internal static class LCGDDKBOHAP
{
	public static float EALKOJKMAGE(float BBDKNINOLBB)
	{
		return BBDKNINOLBB * 180f / (float)Math.PI;
	}

	private static float LPHOPLDGEAP(float AHODKMPDNEP, float HIDMHKCBMGC)
	{
		return Mathf.Min(AHODKMPDNEP, HIDMHKCBMGC) + HDLKDKIAFCN(AHODKMPDNEP, HIDMHKCBMGC) / 2f;
	}

	public static Vector2 HHAJDPFIFJA(float NCIJEMCKEHO)
	{
		Vector2 zero = Vector2.zero;
		zero.x = Mathf.Sin(NCIJEMCKEHO);
		zero.y = Mathf.Cos(NCIJEMCKEHO);
		return zero;
	}

	private static float HDLKDKIAFCN(float AHODKMPDNEP, float HIDMHKCBMGC)
	{
		float num = Mathf.Max(AHODKMPDNEP, HIDMHKCBMGC);
		float num2 = Mathf.Min(AHODKMPDNEP, HIDMHKCBMGC);
		return Mathf.Abs(num - num2);
	}

	public static float FKJGMPJHCFE(float PHJLPJCKEIB)
	{
		return PHJLPJCKEIB / 180f * (float)Math.PI;
	}

	public static float BDOIKGFFFLP(CubismParameter OHONBAIHFMB, float PBPDBEIABEP, float ANCFHAHOGIF, float GOEALFLKBMG, bool JOFDONKDDCD = false)
	{
		float num = 0f;
		float num2 = Mathf.Max(OHONBAIHFMB.NNHADHECPMA, OHONBAIHFMB.BHBCNBOLELE);
		if (num2 < OHONBAIHFMB.Value)
		{
			OHONBAIHFMB.Value = num2;
		}
		float num3 = Mathf.Min(OHONBAIHFMB.NNHADHECPMA, OHONBAIHFMB.BHBCNBOLELE);
		if (num3 > OHONBAIHFMB.Value)
		{
			OHONBAIHFMB.Value = num3;
		}
		float num4 = Mathf.Min(PBPDBEIABEP, ANCFHAHOGIF);
		float num5 = Mathf.Max(PBPDBEIABEP, ANCFHAHOGIF);
		float num6 = LPHOPLDGEAP(num3, num2);
		float num7 = OHONBAIHFMB.Value - num6;
		switch ((int)Mathf.Sign(num7))
		{
		case 1:
		{
			float num10 = num5 - GOEALFLKBMG;
			float num11 = num2 - num6;
			if (num11 != 0f)
			{
				num = num7 * (num10 / num11);
				num += GOEALFLKBMG;
			}
			break;
		}
		case -1:
		{
			float num8 = num4 - GOEALFLKBMG;
			float num9 = num3 - num6;
			if (num9 != 0f)
			{
				num = num7 * (num8 / num9);
				num += GOEALFLKBMG;
			}
			break;
		}
		case 0:
			num = GOEALFLKBMG;
			break;
		}
		if (!JOFDONKDDCD)
		{
			return num * -1f;
		}
		return num;
	}

	public static float NEPPDNDPKCP(Vector2 FEJNILNCPEL, Vector2 BHPNAHLMIHE)
	{
		float num = EALKOJKMAGE(GGMENDPLFAF(FEJNILNCPEL, BHPNAHLMIHE));
		if (BHPNAHLMIHE.x - FEJNILNCPEL.x > 0f)
		{
			num = 0f - num;
		}
		return num;
	}

	public static float MPEGAHEEOAO(float HOIOFJMPDKF, float DCGHINPLKOD)
	{
		float num;
		for (num = HOIOFJMPDKF - DCGHINPLKOD; num < -(float)Math.PI; num += (float)Math.PI * 2f)
		{
		}
		while (num > (float)Math.PI)
		{
			num -= (float)Math.PI * 2f;
		}
		return num;
	}

	public static float GGMENDPLFAF(Vector2 FEJNILNCPEL, Vector2 BHPNAHLMIHE)
	{
		float hOIOFJMPDKF = Mathf.Atan2(BHPNAHLMIHE.y, BHPNAHLMIHE.x);
		float dCGHINPLKOD = Mathf.Atan2(FEJNILNCPEL.y, FEJNILNCPEL.x);
		return MPEGAHEEOAO(hOIOFJMPDKF, dCGHINPLKOD);
	}
}
