using System;
using RootMotion;
using UnityEngine;

public class BCGPHILMBND
{
	private static float GNPCAMNLAEO(float GIANBBJADPH, float FMDHHEJLPML, float EPCMFJADIGC)
	{
		float num = GIANBBJADPH * GIANBBJADPH;
		float num2 = num * GIANBBJADPH;
		return FMDHHEJLPML + EPCMFJADIGC * (-1f * num * num + 4f * num2 + -6f * num + 4f * GIANBBJADPH);
	}

	private static float OBCIEMKPHMG(float GIANBBJADPH, float FMDHHEJLPML, float EPCMFJADIGC)
	{
		float num = GIANBBJADPH * GIANBBJADPH;
		float num2 = num * GIANBBJADPH;
		return FMDHHEJLPML + EPCMFJADIGC * (33f * num2 * num + -59f * num * num + 32f * num2 + -5f * num);
	}

	private static float NLJEENAGHEF(float GIANBBJADPH, float FMDHHEJLPML, float EPCMFJADIGC)
	{
		EPCMFJADIGC -= FMDHHEJLPML;
		return EPCMFJADIGC * Mathf.Sin(GIANBBJADPH / 1f * ((float)Math.PI / 2f)) + FMDHHEJLPML;
	}

	private static float IBAKCLNGCMO(float GIANBBJADPH, float FMDHHEJLPML, float EPCMFJADIGC)
	{
		float num = GIANBBJADPH * GIANBBJADPH;
		float num2 = num * GIANBBJADPH;
		return FMDHHEJLPML + EPCMFJADIGC * (4f * num2 + -9f * num + 6f * GIANBBJADPH);
	}

	private static float IOHCBHCLAAG(float GIANBBJADPH, float FMDHHEJLPML, float EPCMFJADIGC)
	{
		float num = GIANBBJADPH * GIANBBJADPH;
		float num2 = num * GIANBBJADPH;
		return FMDHHEJLPML + EPCMFJADIGC * (-2f * num * num + 10f * num2 + -15f * num + 8f * GIANBBJADPH);
	}

	private static float MEKIKKAFCLL(float GIANBBJADPH, float FMDHHEJLPML, float EPCMFJADIGC)
	{
		float num = GIANBBJADPH * GIANBBJADPH;
		float num2 = num * GIANBBJADPH;
		return FMDHHEJLPML + EPCMFJADIGC * (2f * num * num + 2f * num2 + -3f * num);
	}

	private static float LCHHJLKHKIO(float GIANBBJADPH, float FMDHHEJLPML, float EPCMFJADIGC)
	{
		float num = GIANBBJADPH * GIANBBJADPH;
		float num2 = num * GIANBBJADPH;
		return FMDHHEJLPML + EPCMFJADIGC * (num2 * num);
	}

	private static float OOIKLJPOOLF(float GIANBBJADPH, float FMDHHEJLPML, float EPCMFJADIGC)
	{
		float num = GIANBBJADPH * GIANBBJADPH;
		float num2 = num * GIANBBJADPH;
		return FMDHHEJLPML + EPCMFJADIGC * (4f * num2 + -6f * num + 3f * GIANBBJADPH);
	}

	private static float HDAAFMBGNDP(float GIANBBJADPH, float FMDHHEJLPML, float EPCMFJADIGC)
	{
		float num = GIANBBJADPH * GIANBBJADPH;
		float num2 = num * GIANBBJADPH;
		return FMDHHEJLPML + EPCMFJADIGC * (6f * num2 + -9f * num + 4f * GIANBBJADPH);
	}

	private static float AJNBGGAHHPB(float GIANBBJADPH, float FMDHHEJLPML, float EPCMFJADIGC)
	{
		float num = GIANBBJADPH * GIANBBJADPH;
		float num2 = num * GIANBBJADPH;
		return FMDHHEJLPML + EPCMFJADIGC * (num2 + -3f * num + 3f * GIANBBJADPH);
	}

	public BCGPHILMBND()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Invalid field token*/;
	}

	public static Vector3 DHPCDADGLIE(Vector3 GFJLEDIDCNG, Vector3 AOFBMHNMJHP, float GIANBBJADPH, InterpolationMode GDOKHMHOCKH)
	{
		float num = MAGMGALDGAJ(GIANBBJADPH, GDOKHMHOCKH);
		return (1f - num) * GFJLEDIDCNG + num * AOFBMHNMJHP;
	}

	private static float DIIAOLKDMEM(float GIANBBJADPH, float FMDHHEJLPML, float EPCMFJADIGC)
	{
		float num = GIANBBJADPH * GIANBBJADPH;
		float num2 = num * GIANBBJADPH;
		return FMDHHEJLPML + EPCMFJADIGC * (33f * num2 * num + -106f * num * num + 126f * num2 + -67f * num + 15f * GIANBBJADPH);
	}

	private static float JNHJJLHCOIM(float GIANBBJADPH, float FMDHHEJLPML, float EPCMFJADIGC)
	{
		float num = 1.70158f;
		EPCMFJADIGC -= FMDHHEJLPML;
		GIANBBJADPH = GIANBBJADPH / 1f - 1f;
		return EPCMFJADIGC * (GIANBBJADPH * GIANBBJADPH * ((num + 1f) * GIANBBJADPH + num) + 1f) + FMDHHEJLPML;
	}

	private static float KCKLNEGACOE(float GIANBBJADPH, float FMDHHEJLPML, float EPCMFJADIGC)
	{
		float num = GIANBBJADPH * GIANBBJADPH;
		return FMDHHEJLPML + EPCMFJADIGC * num;
	}

	public static float MAGMGALDGAJ(float GIANBBJADPH, InterpolationMode GDOKHMHOCKH)
	{
		float num = 0f;
		return GDOKHMHOCKH switch
		{
			InterpolationMode.None => GBAGCEGMLIF(GIANBBJADPH, 0f, 1f), 
			InterpolationMode.InOutCubic => NLOGHIHHKDJ(GIANBBJADPH, 0f, 1f), 
			InterpolationMode.InOutQuintic => AFPMBGAANBO(GIANBBJADPH, 0f, 1f), 
			InterpolationMode.InQuintic => LCHHJLKHKIO(GIANBBJADPH, 0f, 1f), 
			InterpolationMode.InQuartic => OODOPMFKODN(GIANBBJADPH, 0f, 1f), 
			InterpolationMode.InCubic => AIPPBNMOHPN(GIANBBJADPH, 0f, 1f), 
			InterpolationMode.InQuadratic => KCKLNEGACOE(GIANBBJADPH, 0f, 1f), 
			InterpolationMode.OutQuintic => AGFKOMFHDIB(GIANBBJADPH, 0f, 1f), 
			InterpolationMode.OutQuartic => GNPCAMNLAEO(GIANBBJADPH, 0f, 1f), 
			InterpolationMode.OutCubic => AJNBGGAHHPB(GIANBBJADPH, 0f, 1f), 
			InterpolationMode.OutInCubic => OOIKLJPOOLF(GIANBBJADPH, 0f, 1f), 
			InterpolationMode.OutInQuartic => OOIKLJPOOLF(GIANBBJADPH, 0f, 1f), 
			InterpolationMode.BackInCubic => OEFNDJNPEHC(GIANBBJADPH, 0f, 1f), 
			InterpolationMode.BackInQuartic => MEKIKKAFCLL(GIANBBJADPH, 0f, 1f), 
			InterpolationMode.OutBackCubic => IBAKCLNGCMO(GIANBBJADPH, 0f, 1f), 
			InterpolationMode.OutBackQuartic => IOHCBHCLAAG(GIANBBJADPH, 0f, 1f), 
			InterpolationMode.OutElasticSmall => DIIAOLKDMEM(GIANBBJADPH, 0f, 1f), 
			InterpolationMode.OutElasticBig => LAELKCPCGAF(GIANBBJADPH, 0f, 1f), 
			InterpolationMode.InElasticSmall => OBCIEMKPHMG(GIANBBJADPH, 0f, 1f), 
			InterpolationMode.InElasticBig => HKAPMAHGGDG(GIANBBJADPH, 0f, 1f), 
			InterpolationMode.InSine => HFDFPBHBPIH(GIANBBJADPH, 0f, 1f), 
			InterpolationMode.OutSine => NLJEENAGHEF(GIANBBJADPH, 0f, 1f), 
			InterpolationMode.InOutSine => KONHMLAIOFK(GIANBBJADPH, 0f, 1f), 
			InterpolationMode.InElastic => FLMLLMIMKOC(GIANBBJADPH, 0f, 1f), 
			InterpolationMode.OutElastic => FLMLLMIMKOC(GIANBBJADPH, 0f, 1f), 
			InterpolationMode.InBack => LGCMOMGNEOE(GIANBBJADPH, 0f, 1f), 
			InterpolationMode.OutBack => JNHJJLHCOIM(GIANBBJADPH, 0f, 1f), 
			_ => 0f, 
		};
	}

	private static float OEFNDJNPEHC(float GIANBBJADPH, float FMDHHEJLPML, float EPCMFJADIGC)
	{
		float num = GIANBBJADPH * GIANBBJADPH;
		float num2 = num * GIANBBJADPH;
		return FMDHHEJLPML + EPCMFJADIGC * (4f * num2 + -3f * num);
	}

	private static float AGFKOMFHDIB(float GIANBBJADPH, float FMDHHEJLPML, float EPCMFJADIGC)
	{
		float num = GIANBBJADPH * GIANBBJADPH;
		float num2 = num * GIANBBJADPH;
		return FMDHHEJLPML + EPCMFJADIGC * (num2 * num + -5f * num * num + 10f * num2 + -10f * num + 5f * GIANBBJADPH);
	}

	private static float NLOGHIHHKDJ(float GIANBBJADPH, float FMDHHEJLPML, float EPCMFJADIGC)
	{
		float num = GIANBBJADPH * GIANBBJADPH;
		float num2 = num * GIANBBJADPH;
		return FMDHHEJLPML + EPCMFJADIGC * (-2f * num2 + 3f * num);
	}

	public static float HLCCLMHONGE(float IMBDBDFDNLH, float IEELGIJIDAL, float GEHGNGCPHJF, float LNGMNLPOOAF)
	{
		if (IMBDBDFDNLH == IEELGIJIDAL)
		{
			return IEELGIJIDAL;
		}
		if (IMBDBDFDNLH < IEELGIJIDAL)
		{
			return Mathf.Clamp(IMBDBDFDNLH + Time.deltaTime * GEHGNGCPHJF, float.NegativeInfinity, IEELGIJIDAL);
		}
		return Mathf.Clamp(IMBDBDFDNLH - Time.deltaTime * LNGMNLPOOAF, IEELGIJIDAL, float.PositiveInfinity);
	}

	private static float KONHMLAIOFK(float GIANBBJADPH, float FMDHHEJLPML, float EPCMFJADIGC)
	{
		EPCMFJADIGC -= FMDHHEJLPML;
		return (0f - EPCMFJADIGC) / 2f * (Mathf.Cos((float)Math.PI * GIANBBJADPH / 1f) - 1f) + FMDHHEJLPML;
	}

	private static float LMJGCNIMIFJ(float GIANBBJADPH, float FMDHHEJLPML, float EPCMFJADIGC)
	{
		EPCMFJADIGC -= FMDHHEJLPML;
		float num = 1f;
		float num2 = num * 0.3f;
		float num3 = 0f;
		float num4 = 0f;
		if (GIANBBJADPH == 0f)
		{
			return FMDHHEJLPML;
		}
		if ((GIANBBJADPH /= num) == 1f)
		{
			return FMDHHEJLPML + EPCMFJADIGC;
		}
		if (num4 == 0f || num4 < Mathf.Abs(EPCMFJADIGC))
		{
			num4 = EPCMFJADIGC;
			num3 = num2 / 4f;
		}
		else
		{
			num3 = num2 / ((float)Math.PI * 2f) * Mathf.Asin(EPCMFJADIGC / num4);
		}
		return 0f - num4 * Mathf.Pow(2f, 10f * --GIANBBJADPH) * Mathf.Sin((GIANBBJADPH * num - num3) * ((float)Math.PI * 2f) / num2) + FMDHHEJLPML;
	}

	private static float OODOPMFKODN(float GIANBBJADPH, float FMDHHEJLPML, float EPCMFJADIGC)
	{
		float num = GIANBBJADPH * GIANBBJADPH;
		return FMDHHEJLPML + EPCMFJADIGC * (num * num);
	}

	private static float HFDFPBHBPIH(float GIANBBJADPH, float FMDHHEJLPML, float EPCMFJADIGC)
	{
		EPCMFJADIGC -= FMDHHEJLPML;
		return (0f - EPCMFJADIGC) * Mathf.Cos(GIANBBJADPH / 1f * ((float)Math.PI / 2f)) + EPCMFJADIGC + FMDHHEJLPML;
	}

	private static float AIPPBNMOHPN(float GIANBBJADPH, float FMDHHEJLPML, float EPCMFJADIGC)
	{
		float num = GIANBBJADPH * GIANBBJADPH * GIANBBJADPH;
		return FMDHHEJLPML + EPCMFJADIGC * num;
	}

	private static float LAELKCPCGAF(float GIANBBJADPH, float FMDHHEJLPML, float EPCMFJADIGC)
	{
		float num = GIANBBJADPH * GIANBBJADPH;
		float num2 = num * GIANBBJADPH;
		return FMDHHEJLPML + EPCMFJADIGC * (56f * num2 * num + -175f * num * num + 200f * num2 + -100f * num + 20f * GIANBBJADPH);
	}

	private static float GBAGCEGMLIF(float GIANBBJADPH, float FMDHHEJLPML, float EPCMFJADIGC)
	{
		return FMDHHEJLPML + EPCMFJADIGC * GIANBBJADPH;
	}

	private static float HKAPMAHGGDG(float GIANBBJADPH, float FMDHHEJLPML, float EPCMFJADIGC)
	{
		float num = GIANBBJADPH * GIANBBJADPH;
		float num2 = num * GIANBBJADPH;
		return FMDHHEJLPML + EPCMFJADIGC * (56f * num2 * num + -105f * num * num + 60f * num2 + -10f * num);
	}

	private static float LGCMOMGNEOE(float GIANBBJADPH, float FMDHHEJLPML, float EPCMFJADIGC)
	{
		EPCMFJADIGC -= FMDHHEJLPML;
		GIANBBJADPH /= 1f;
		float num = 1.70158f;
		return EPCMFJADIGC * GIANBBJADPH * GIANBBJADPH * ((num + 1f) * GIANBBJADPH - num) + FMDHHEJLPML;
	}

	private static float FLMLLMIMKOC(float GIANBBJADPH, float FMDHHEJLPML, float EPCMFJADIGC)
	{
		EPCMFJADIGC -= FMDHHEJLPML;
		float num = 1f;
		float num2 = num * 0.3f;
		float num3 = 0f;
		float num4 = 0f;
		if (GIANBBJADPH == 0f)
		{
			return FMDHHEJLPML;
		}
		if ((GIANBBJADPH /= num) == 1f)
		{
			return FMDHHEJLPML + EPCMFJADIGC;
		}
		if (num4 == 0f || num4 < Mathf.Abs(EPCMFJADIGC))
		{
			num4 = EPCMFJADIGC;
			num3 = num2 / 4f;
		}
		else
		{
			num3 = num2 / ((float)Math.PI * 2f) * Mathf.Asin(EPCMFJADIGC / num4);
		}
		return num4 * Mathf.Pow(2f, -10f * GIANBBJADPH) * Mathf.Sin((GIANBBJADPH * num - num3) * ((float)Math.PI * 2f) / num2) + EPCMFJADIGC + FMDHHEJLPML;
	}

	private static float AFPMBGAANBO(float GIANBBJADPH, float FMDHHEJLPML, float EPCMFJADIGC)
	{
		float num = GIANBBJADPH * GIANBBJADPH;
		float num2 = num * GIANBBJADPH;
		return FMDHHEJLPML + EPCMFJADIGC * (6f * num2 * num + -15f * num * num + 10f * num2);
	}
}
