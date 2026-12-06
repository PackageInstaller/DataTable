using System;
using System.Runtime.InteropServices;
using GF2.FixedMath;

[StructLayout(LayoutKind.Sequential, Size = 1)]
public struct CGEMHMDNGBH
{
	public const float BGOLOPJLMPD = 3.141593f;

	public const float FOGLFIEDPBN = float.PositiveInfinity;

	public const float PNAFLCGMDIH = float.NegativeInfinity;

	public const float HLAIDHPAPCD = 0.01745329f;

	public const float KJIPAKEGJME = 57.29578f;

	public static float DOIPLGBCLGN(float IMBDBDFDNLH, float OGNLLDMCHIF, float DELPNFKDBCL)
	{
		bool flag = false;
		if ((double)IMBDBDFDNLH < 0.0)
		{
			flag = true;
		}
		float num = GILFOBPFLDA(IMBDBDFDNLH);
		if ((double)num > (double)OGNLLDMCHIF)
		{
			if (flag)
			{
				return 0f - num;
			}
			return num;
		}
		float num2 = JNKBKNIMNED(num / OGNLLDMCHIF, DELPNFKDBCL) * OGNLLDMCHIF;
		if (flag)
		{
			return 0f - num2;
		}
		return num2;
	}

	public static int BGIOJLCMCEN(float PPOHPBNCOJC)
	{
		return (int)Math.Round(PPOHPBNCOJC);
	}

	public static float LDGIGHCJCIM(float BLJABADIBLL)
	{
		return (float)Math.Exp(BLJABADIBLL);
	}

	public static int GILFOBPFLDA(int IMBDBDFDNLH)
	{
		return Math.Abs(IMBDBDFDNLH);
	}

	public static fix64 ECFJNJHLJDG(fix64 ACCGGGPIHAM, fix64 FMDHHEJLPML)
	{
		if (!fix64.EADCAHOAADH(ACCGGGPIHAM, FMDHHEJLPML))
		{
			return ACCGGGPIHAM;
		}
		return FMDHHEJLPML;
	}

	public static float LMMOFFFLKKG(float GIANBBJADPH, float JKGKBGCPPDN)
	{
		return LACLIAFNBKE(GIANBBJADPH - MLFAJAPNCIG(GIANBBJADPH / JKGKBGCPPDN) * JKGKBGCPPDN, 0f, JKGKBGCPPDN);
	}

	public static float NPKIDPDDOOD(float JOCLPKEJGPM, float IEELGIJIDAL)
	{
		float num = LMMOFFFLKKG(IEELGIJIDAL - JOCLPKEJGPM, 360f);
		if ((double)num > 180.0)
		{
			num -= 360f;
		}
		return num;
	}

	public static float DPBGAKCCLPD(float IMBDBDFDNLH)
	{
		if ((double)IMBDBDFDNLH < 0.0)
		{
			return 0f;
		}
		if ((double)IMBDBDFDNLH > 1.0)
		{
			return 1f;
		}
		return IMBDBDFDNLH;
	}

	public static float KKGHNHELKMD(float PPOHPBNCOJC)
	{
		return (float)Math.Tan(PPOHPBNCOJC);
	}

	public static int LACLIAFNBKE(int IMBDBDFDNLH, int AHODKMPDNEP, int HIDMHKCBMGC)
	{
		if (IMBDBDFDNLH < AHODKMPDNEP)
		{
			IMBDBDFDNLH = AHODKMPDNEP;
		}
		else if (IMBDBDFDNLH > HIDMHKCBMGC)
		{
			IMBDBDFDNLH = HIDMHKCBMGC;
		}
		return IMBDBDFDNLH;
	}

	public static float ICHONFCDAAE(float ACCGGGPIHAM, float FMDHHEJLPML, float IMBDBDFDNLH)
	{
		if ((double)ACCGGGPIHAM != (double)FMDHHEJLPML)
		{
			return DPBGAKCCLPD((float)(((double)IMBDBDFDNLH - (double)ACCGGGPIHAM) / ((double)FMDHHEJLPML - (double)ACCGGGPIHAM)));
		}
		return 0f;
	}

	public static int BBENFCPEDII(float PPOHPBNCOJC)
	{
		return (int)Math.Ceiling(PPOHPBNCOJC);
	}

	public static float NNEFKCJGPFH(float PPOHPBNCOJC)
	{
		return (float)Math.Acos(PPOHPBNCOJC);
	}

	public static bool GCCFHCIBJNK(float ACCGGGPIHAM, float FMDHHEJLPML)
	{
		return float.Epsilon > GILFOBPFLDA(ACCGGGPIHAM - FMDHHEJLPML);
	}

	public static float AGBOBMBBHJI(float PPOHPBNCOJC)
	{
		return (float)Math.Atan(PPOHPBNCOJC);
	}

	public static int CHFJFDPPDAG(fix64 PPOHPBNCOJC)
	{
		return fix64.EFNFOLCJBFP(PPOHPBNCOJC);
	}

	public static float FBIAJJPEADB(float FEJNILNCPEL, float BHPNAHLMIHE, float GIANBBJADPH)
	{
		GIANBBJADPH = DPBGAKCCLPD(GIANBBJADPH);
		GIANBBJADPH = (float)(-2.0 * (double)GIANBBJADPH * (double)GIANBBJADPH * (double)GIANBBJADPH + 3.0 * (double)GIANBBJADPH * (double)GIANBBJADPH);
		return (float)((double)BHPNAHLMIHE * (double)GIANBBJADPH + (double)FEJNILNCPEL * (1.0 - (double)GIANBBJADPH));
	}

	public static float AFNKAFAGNIB(float ACCGGGPIHAM, float FMDHHEJLPML, float GIANBBJADPH)
	{
		return ACCGGGPIHAM + (FMDHHEJLPML - ACCGGGPIHAM) * DPBGAKCCLPD(GIANBBJADPH);
	}

	public static float GKIGLBAEGCI(float PPOHPBNCOJC)
	{
		return (float)Math.Sin(PPOHPBNCOJC);
	}

	public static float GOEAIIHECDH(float GIANBBJADPH, float JKGKBGCPPDN)
	{
		GIANBBJADPH = LMMOFFFLKKG(GIANBBJADPH, JKGKBGCPPDN * 2f);
		return JKGKBGCPPDN - GILFOBPFLDA(GIANBBJADPH - JKGKBGCPPDN);
	}

	public static float NAHDGPKPPNM(float PPOHPBNCOJC)
	{
		return (float)Math.Asin(PPOHPBNCOJC);
	}

	public static float LACLIAFNBKE(float IMBDBDFDNLH, float AHODKMPDNEP, float HIDMHKCBMGC)
	{
		if ((double)IMBDBDFDNLH < (double)AHODKMPDNEP)
		{
			IMBDBDFDNLH = AHODKMPDNEP;
		}
		else if ((double)IMBDBDFDNLH > (double)HIDMHKCBMGC)
		{
			IMBDBDFDNLH = HIDMHKCBMGC;
		}
		return IMBDBDFDNLH;
	}

	public static float OLCCKIFEKOG(float ACCGGGPIHAM, float FMDHHEJLPML)
	{
		if (!((double)ACCGGGPIHAM >= (double)FMDHHEJLPML))
		{
			return ACCGGGPIHAM;
		}
		return FMDHHEJLPML;
	}

	public static float FDDEMIGPCKK(float PPOHPBNCOJC)
	{
		return (float)Math.Sqrt(PPOHPBNCOJC);
	}

	public static float CKLODKJACIH(float JNMGEKPDOCF, float MDLJCPCEJCM)
	{
		return (float)Math.Atan2(JNMGEKPDOCF, MDLJCPCEJCM);
	}

	public static float OLCCKIFEKOG(params float[] MHJJIJFELHB)
	{
		int num = MHJJIJFELHB.Length;
		if (num == 0)
		{
			return 0f;
		}
		float num2 = MHJJIJFELHB[0];
		for (int i = 1; i < num; i++)
		{
			if ((double)MHJJIJFELHB[i] < (double)num2)
			{
				num2 = MHJJIJFELHB[i];
			}
		}
		return num2;
	}

	public static float CMHFCBLMKEL(float PPOHPBNCOJC, float PDHMIFOADMN)
	{
		return (float)Math.Log(PPOHPBNCOJC, PDHMIFOADMN);
	}

	public static float KKDBIHPOPBH(float PPOHPBNCOJC)
	{
		return (float)Math.Log10(PPOHPBNCOJC);
	}

	public static float MFJJKPBDFDA(float JOCLPKEJGPM, float IEELGIJIDAL, float GCPCPCPLHNL)
	{
		float num = NPKIDPDDOOD(JOCLPKEJGPM, IEELGIJIDAL);
		if (0.0 - (double)GCPCPCPLHNL < (double)num && (double)num < (double)GCPCPCPLHNL)
		{
			return IEELGIJIDAL;
		}
		IEELGIJIDAL = JOCLPKEJGPM + num;
		return JPHDPMCNAGO(JOCLPKEJGPM, IEELGIJIDAL, GCPCPCPLHNL);
	}

	public static int OLCCKIFEKOG(params int[] MHJJIJFELHB)
	{
		int num = MHJJIJFELHB.Length;
		if (num == 0)
		{
			return 0;
		}
		int num2 = MHJJIJFELHB[0];
		for (int i = 1; i < num; i++)
		{
			if (MHJJIJFELHB[i] < num2)
			{
				num2 = MHJJIJFELHB[i];
			}
		}
		return num2;
	}

	public static float JNKBKNIMNED(float PPOHPBNCOJC, float PDHMIFOADMN)
	{
		return (float)Math.Pow(PPOHPBNCOJC, PDHMIFOADMN);
	}

	public static float KKKCENBMFKI(float PPOHPBNCOJC)
	{
		return (float)Math.Round(PPOHPBNCOJC);
	}

	public static float JPHDPMCNAGO(float JOCLPKEJGPM, float IEELGIJIDAL, float GCPCPCPLHNL)
	{
		if ((double)GILFOBPFLDA(IEELGIJIDAL - JOCLPKEJGPM) <= (double)GCPCPCPLHNL)
		{
			return IEELGIJIDAL;
		}
		return JOCLPKEJGPM + (float)MINEBGHIHKO(IEELGIJIDAL - JOCLPKEJGPM) * GCPCPCPLHNL;
	}

	public static float LDDKDGBPDME(float PPOHPBNCOJC)
	{
		return (float)Math.Ceiling(PPOHPBNCOJC);
	}

	public static float EPKHNKHGELH(float PPOHPBNCOJC)
	{
		return (float)Math.Cos(PPOHPBNCOJC);
	}

	public static float ECFJNJHLJDG(float ACCGGGPIHAM, float FMDHHEJLPML)
	{
		if (!((double)ACCGGGPIHAM <= (double)FMDHHEJLPML))
		{
			return ACCGGGPIHAM;
		}
		return FMDHHEJLPML;
	}

	public static float ECFJNJHLJDG(params float[] MHJJIJFELHB)
	{
		int num = MHJJIJFELHB.Length;
		if (num == 0)
		{
			return 0f;
		}
		float num2 = MHJJIJFELHB[0];
		for (int i = 1; i < num; i++)
		{
			if ((double)MHJJIJFELHB[i] > (double)num2)
			{
				num2 = MHJJIJFELHB[i];
			}
		}
		return num2;
	}

	public static int MINEBGHIHKO(float PPOHPBNCOJC)
	{
		if (!((double)PPOHPBNCOJC < 0.0))
		{
			return 1;
		}
		return -1;
	}

	public static float GILFOBPFLDA(float PPOHPBNCOJC)
	{
		return Math.Abs(PPOHPBNCOJC);
	}

	public static float GILFOBPFLDA(fix64 PPOHPBNCOJC)
	{
		return Math.Abs(PPOHPBNCOJC.AEGDKGKFIEC());
	}

	public static int ECFJNJHLJDG(int ACCGGGPIHAM, int FMDHHEJLPML)
	{
		if (ACCGGGPIHAM > FMDHHEJLPML)
		{
			return ACCGGGPIHAM;
		}
		return FMDHHEJLPML;
	}

	public static int OLCCKIFEKOG(int ACCGGGPIHAM, int FMDHHEJLPML)
	{
		if (ACCGGGPIHAM < FMDHHEJLPML)
		{
			return ACCGGGPIHAM;
		}
		return FMDHHEJLPML;
	}

	public static float JEOBKFAMKAP(float ACCGGGPIHAM, float FMDHHEJLPML, float GIANBBJADPH)
	{
		float num = LMMOFFFLKKG(FMDHHEJLPML - ACCGGGPIHAM, 360f);
		if ((double)num > 180.0)
		{
			num -= 360f;
		}
		return ACCGGGPIHAM + num * DPBGAKCCLPD(GIANBBJADPH);
	}

	public static float MLFAJAPNCIG(float PPOHPBNCOJC)
	{
		return (float)Math.Floor(PPOHPBNCOJC);
	}

	public static fix64 OLCCKIFEKOG(fix64 ACCGGGPIHAM, fix64 FMDHHEJLPML)
	{
		if (!fix64.EMJMCILLGIE(ACCGGGPIHAM, FMDHHEJLPML))
		{
			return ACCGGGPIHAM;
		}
		return FMDHHEJLPML;
	}

	public unsafe static fix64 DPBGAKCCLPD(fix64 IMBDBDFDNLH)
	{
		//IL_0008: Invalid comparison between Unknown and I4
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: stloc 2 (out-of-bounds)*/;
		if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ <= /*Error near IL_0007: Stack underflow*/)
		{
			if ((int)/*Error near IL_000a: Stack underflow*/ < (int)(*(byte*)(nint)/*Error near IL_0008: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000c: Stack underflow*/ >= /*Error near IL_000c: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000e: Stack underflow*/ > /*Error near IL_000e: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_000e: stloc 2 (out-of-bounds)*/;
			if (/*Error near IL_0011: Stack underflow*/ <= /*Error near IL_0011: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0013: Stack underflow*/ > /*Error near IL_0013: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0015: Stack underflow*/ >= /*Error near IL_0015: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0015: stloc 3 (out-of-bounds)*/;
			if (/*Error near IL_0018: Stack underflow*/ < /*Error near IL_0018: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_001a: Stack underflow*/ < /*Error near IL_001a: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_001d: Stack underflow*/ <= /*Error near IL_001b: Stack underflow*/+ /*Error near IL_001b: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_001f: Stack underflow*/ < /*Error near IL_001f: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0021: Stack underflow*/ > /*Error near IL_0021: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0021: stloc 3 (out-of-bounds)*/;
			if (/*Error near IL_0024: Stack underflow*/ < /*Error near IL_0024: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0026: Stack underflow*/ < /*Error near IL_0026: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
		}
		if (/*Error near IL_0028: Stack underflow*/ > /*Error near IL_0028: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public static int CHFJFDPPDAG(float PPOHPBNCOJC)
	{
		return (int)Math.Floor(PPOHPBNCOJC);
	}

	public static float CMHFCBLMKEL(float PPOHPBNCOJC)
	{
		return (float)Math.Log(PPOHPBNCOJC);
	}

	public static int ECFJNJHLJDG(params int[] MHJJIJFELHB)
	{
		int num = MHJJIJFELHB.Length;
		if (num == 0)
		{
			return 0;
		}
		int num2 = MHJJIJFELHB[0];
		for (int i = 1; i < num; i++)
		{
			if (MHJJIJFELHB[i] > num2)
			{
				num2 = MHJJIJFELHB[i];
			}
		}
		return num2;
	}

	public static float PGCKHOCPHIA(float ACCGGGPIHAM, float FMDHHEJLPML, float GIANBBJADPH)
	{
		return ACCGGGPIHAM + (FMDHHEJLPML - ACCGGGPIHAM) * GIANBBJADPH;
	}

	public static int BGIOJLCMCEN(fix64 PPOHPBNCOJC)
	{
		PPOHPBNCOJC._serializedValue += 2147483648L;
		return fix64.KPIDMNAKHIJ(PPOHPBNCOJC);
	}
}
