using System;
using System.Runtime.CompilerServices;
using GF2.FixedMath;
using UnityEngine;

public class NDLNNHLNJAP : AANJJDLLNDF
{
	private const int PJKABIHDBMF = 1;

	private const int JFODOKHGAOM = 2;

	private static Material NGHOGFLCBJP;

	private Color[] KAAIJDCONKP;

	private int PFMALHHELMA = 30;

	private int POCECBKMCFD = 1;

	private Texture2D OFEBMKDIAMH;

	private RenderTexture IGJFCFBDCLC;

	private int AKHADKIAHHF = 1;

	private bool LCHAFDACGDB;

	private float MKNHMFMBEHJ = 1f;

	private float NBIDKNPHBCN = 1f;

	private int PAIJMICKMEK = 1;

	private int GOPFEMJBHDM = 1;

	private int BMOOBIPJCOA = 1;

	private int LOKKLPOEEGE = 1;

	private int DIKKODBPMAM = 60;

	[CompilerGenerated]
	private Vector4 OOLKKFEHPNE__BackingField;

	private int FKDLNBEHMBI;

	private int DLPEDNHFKJO;

	private Vector4 JKCFPEELMCB
	{
		[CompilerGenerated]
		get
		{
			return OOLKKFEHPNE__BackingField;
		}
		[CompilerGenerated]
		set
		{
			OOLKKFEHPNE__BackingField = value;
		}
	}

	private Texture CBOHEEEGFPG
	{
		get
		{
			if (IGJFCFBDCLC != null)
			{
				return IGJFCFBDCLC;
			}
			return OFEBMKDIAMH;
		}
	}

	private Texture2D IIMOBMMJGKJ()
	{
		Texture2D result = new Texture2D(LOKKLPOEEGE, BMOOBIPJCOA, TextureFormat.RGB24, mipChain: false, linear: true)
		{
			wrapMode = TextureWrapMode.Clamp
		};
		KAAIJDCONKP = new Color[LOKKLPOEEGE * BMOOBIPJCOA];
		return result;
	}

	public void MGGBPBCDMOE(int OBIFBCAFIPI, int NMPBEGGKOLL, int NGGBODMKEDK, int EFLHCIPHKBM, int KIEMACCKLHF, bool HFGLEJJDJPB)
	{
		DIKKODBPMAM = KIEMACCKLHF;
		PFMALHHELMA = KIEMACCKLHF / 2;
		FKDLNBEHMBI = OBIFBCAFIPI;
		DLPEDNHFKJO = NMPBEGGKOLL;
		GOPFEMJBHDM = NGGBODMKEDK + DIKKODBPMAM;
		PAIJMICKMEK = EFLHCIPHKBM + DIKKODBPMAM;
		AKHADKIAHHF = Mathf.Min(GOPFEMJBHDM, 510 - DIKKODBPMAM);
		POCECBKMCFD = Mathf.Min(PAIJMICKMEK, 510 - DIKKODBPMAM);
		LOKKLPOEEGE = AKHADKIAHHF + 2;
		BMOOBIPJCOA = POCECBKMCFD + 2;
		MKNHMFMBEHJ = ((GOPFEMJBHDM == AKHADKIAHHF) ? 1 : (AKHADKIAHHF / GOPFEMJBHDM));
		NBIDKNPHBCN = ((PAIJMICKMEK == POCECBKMCFD) ? 1 : (POCECBKMCFD / PAIJMICKMEK));
		LCHAFDACGDB = HFGLEJJDJPB;
		if (OFEBMKDIAMH != null && (OFEBMKDIAMH.width != LOKKLPOEEGE || OFEBMKDIAMH.height != BMOOBIPJCOA))
		{
			OFEBMKDIAMH = null;
			if (IGJFCFBDCLC != null)
			{
				RenderTexture.ReleaseTemporary(IGJFCFBDCLC);
				IGJFCFBDCLC = null;
			}
		}
	}

	private float JEMAHJCKIKL(float JCMPGFFGENB, int JFDBEBMJNEE, int AHODKMPDNEP, int HIDMHKCBMGC)
	{
		float result = 1f;
		if (AHODKMPDNEP == HIDMHKCBMGC)
		{
			return result;
		}
		if (JFDBEBMJNEE == AHODKMPDNEP)
		{
			result = JCMPGFFGENB - MKNHMFMBEHJ - (float)AHODKMPDNEP;
		}
		else if (JFDBEBMJNEE == HIDMHKCBMGC)
		{
			result = (float)HIDMHKCBMGC - JCMPGFFGENB;
		}
		return result;
	}

	private float MHKAPBNHELD(int DEPAMIMDEAD, int BPMLBDCFIBG)
	{
		float num = 0f;
		DEPAMIMDEAD -= PFMALHHELMA;
		BPMLBDCFIBG -= PFMALHHELMA;
		float num2 = (float)DEPAMIMDEAD * MKNHMFMBEHJ;
		float num3 = (float)BPMLBDCFIBG * NBIDKNPHBCN;
		int num4 = ((GOPFEMJBHDM != AKHADKIAHHF) ? Mathf.CeilToInt(num2 - MKNHMFMBEHJ) : DEPAMIMDEAD);
		int num5 = ((GOPFEMJBHDM != AKHADKIAHHF) ? Mathf.FloorToInt(num2) : DEPAMIMDEAD);
		int num6 = ((PAIJMICKMEK != POCECBKMCFD) ? Mathf.CeilToInt(num3 - NBIDKNPHBCN) : BPMLBDCFIBG);
		int num7 = ((PAIJMICKMEK != POCECBKMCFD) ? Mathf.FloorToInt(num3) : BPMLBDCFIBG);
		for (int i = num4; i <= num5; i++)
		{
			float num8 = JEMAHJCKIKL(num2, i, num4, num5);
			for (int j = num6; j <= num7; j++)
			{
				float num9 = JEMAHJCKIKL(num3, j, num6, num7);
				num += num8 * num9 * PKHBPGJGOGF(i + FKDLNBEHMBI, j + DLPEDNHFKJO);
			}
		}
		return Mathf.Clamp01(num / MKNHMFMBEHJ / NBIDKNPHBCN);
	}

	private void NGIHDJLICMI()
	{
		if (NGHOGFLCBJP == null)
		{
			NGHOGFLCBJP = APEBDBONLFN.OJBEACEOCJG(HNLEPPBJLBO.eBlur);
			if (NGHOGFLCBJP == null)
			{
				return;
			}
		}
		if (IGJFCFBDCLC == null)
		{
			IGJFCFBDCLC = RenderTexture.GetTemporary(OFEBMKDIAMH.width, OFEBMKDIAMH.height, 0, RenderTextureFormat.RGB565);
		}
		RenderTexture temporary = RenderTexture.GetTemporary(IGJFCFBDCLC.width, IGJFCFBDCLC.height, 0, IGJFCFBDCLC.format);
		float num = 2f / 1024f;
		for (int i = 0; i < 1; i++)
		{
			float num2 = (1f + (float)i * 0.25f) * 1.5f;
			NGHOGFLCBJP.SetVector("_BlurOffsets", new Vector4(0f, num2 * num, 0f, 0f));
			Graphics.Blit(OFEBMKDIAMH, temporary, NGHOGFLCBJP, 0);
			NGHOGFLCBJP.SetVector("_BlurOffsets", new Vector4(num2 * num, 0f, 0f, 0f));
			Graphics.Blit(temporary, IGJFCFBDCLC, NGHOGFLCBJP, 0);
		}
		RenderTexture.ReleaseTemporary(temporary);
	}

	public override void GOPMKDKOOEE(bool NMBFAHLNFFF)
	{
		base.GOPMKDKOOEE(NMBFAHLNFFF);
		if (!NMBFAHLNFFF)
		{
			OFEBMKDIAMH = null;
			KAAIJDCONKP = null;
			if (IGJFCFBDCLC != null)
			{
				RenderTexture.ReleaseTemporary(IGJFCFBDCLC);
				IGJFCFBDCLC = null;
			}
		}
	}

	private void JBPNEKEOOED()
	{
		if (OFEBMKDIAMH == null)
		{
			OFEBMKDIAMH = IIMOBMMJGKJ();
		}
		float x = fix64.NHLIFFEIEPA(fix64.MEKONCAOKFG(1), fix64.EPKDOJLJKKD(fix64.EPKDOJLJKKD(fix64.MEKONCAOKFG(MKNHMFMBEHJ), OEOECJDKKGM.IBODMENCKFG), fix64.MEKONCAOKFG(LOKKLPOEEGE))).AEGDKGKFIEC();
		float y = fix64.NHLIFFEIEPA(fix64.MEKONCAOKFG(1), fix64.EPKDOJLJKKD(fix64.EPKDOJLJKKD(fix64.MEKONCAOKFG(NBIDKNPHBCN), OEOECJDKKGM.IBODMENCKFG), fix64.MEKONCAOKFG(BMOOBIPJCOA))).AEGDKGKFIEC();
		JKCFPEELMCB = new Vector4(x, y, (float)(PFMALHHELMA - FKDLNBEHMBI) / (float)LOKKLPOEEGE, (float)(PFMALHHELMA - DLPEDNHFKJO) / (float)BMOOBIPJCOA);
		for (int i = 1; i < AKHADKIAHHF + 1; i++)
		{
			for (int j = 1; j < POCECBKMCFD + 1; j++)
			{
				int num = j * LOKKLPOEEGE + i;
				Color color = KAAIJDCONKP[num];
				color.r = Mathf.Clamp01(color.r + color.g);
				color.b = color.g;
				color.g = MHKAPBNHELD(i, j);
				KAAIJDCONKP[num] = color;
			}
		}
		OFEBMKDIAMH.SetPixels(KAAIJDCONKP);
		OFEBMKDIAMH.Apply();
		if (LCHAFDACGDB)
		{
			NGIHDJLICMI();
		}
		FAACJNEEKPB.DBKLLFHICLA(JKCFPEELMCB);
		FAACJNEEKPB.PIMKKNFJIFG(CBOHEEEGFPG);
	}

	public override void GPHDCGHNAOJ(Action<FIHOFPHCBOI> JJKNCOLEFOO)
	{
		base.GPHDCGHNAOJ(JJKNCOLEFOO);
		if (!DPLOAMHFIBC() || JJKNCOLEFOO == null)
		{
			JBPNEKEOOED();
		}
	}
}
