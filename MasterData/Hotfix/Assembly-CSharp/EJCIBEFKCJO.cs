using System;
using Live2D.Cubism.Core;
using UnityEngine;

public static class EJCIBEFKCJO
{
	internal static void CFJCDKOALEN(this CubismDrawable[] OCFPBMHKNFO, JJJEONFDBOC FPGEFLMBLHH)
	{
		Array.Sort(OCFPBMHKNFO, (CubismDrawable a, CubismDrawable b) => a.KGAPEMOHGCN - b.KGAPEMOHGCN);
		for (int num = 0; num < OCFPBMHKNFO.Length; num++)
		{
			OCFPBMHKNFO[num].CFJCDKOALEN(FPGEFLMBLHH);
		}
	}

	internal static void EBMGNINDDLD(this CubismPart[] OCFPBMHKNFO, JJJEONFDBOC MNIJCHDOADL)
	{
		KPCLOGKDKNK kPCLOGKDKNK = MNIJCHDOADL.PCKGGIMNNOC.MNIHCCLJFNH;
		for (int i = 0; i < OCFPBMHKNFO.Length; i++)
		{
			kPCLOGKDKNK.HPBNKJPDKIC(OCFPBMHKNFO[i].KGAPEMOHGCN, OCFPBMHKNFO[i].Opacity);
		}
	}

	internal static void CFJCDKOALEN(this CubismPart[] OCFPBMHKNFO, JJJEONFDBOC FPGEFLMBLHH)
	{
		Array.Sort(OCFPBMHKNFO, (CubismPart a, CubismPart b) => a.KGAPEMOHGCN - b.KGAPEMOHGCN);
		for (int num = 0; num < OCFPBMHKNFO.Length; num++)
		{
			OCFPBMHKNFO[num].CFJCDKOALEN(FPGEFLMBLHH);
		}
	}

	internal static void ODCAHLKPNFL(this CubismParameter[] OCFPBMHKNFO, JJJEONFDBOC MNIJCHDOADL)
	{
		KPCLOGKDKNK kPCLOGKDKNK = MNIJCHDOADL.BJMDHBMDEPI.EEJDOMEICDN;
		for (int i = 0; i < OCFPBMHKNFO.Length; i++)
		{
			OCFPBMHKNFO[i].Value = kPCLOGKDKNK.JOKJKBCBJAG(OCFPBMHKNFO[i].KGAPEMOHGCN);
		}
	}

	public static CubismDrawable OGHGDCFEJJF(this CubismDrawable[] OCFPBMHKNFO, string IHCHOJFOAAJ)
	{
		if (OCFPBMHKNFO == null)
		{
			return null;
		}
		for (int i = 0; i < OCFPBMHKNFO.Length; i++)
		{
			if (!(OCFPBMHKNFO[i].name != IHCHOJFOAAJ))
			{
				return OCFPBMHKNFO[i];
			}
		}
		return null;
	}

	internal unsafe static void ODCAHLKPNFL(this LGCOOONLEED[] OCFPBMHKNFO, JJJEONFDBOC MNIJCHDOADL)
	{
		OKMLDIBBGLO oKMLDIBBGLO = MNIJCHDOADL.IEDCKKJPOEK;
		MJDMGAALFAO mJDMGAALFAO = oKMLDIBBGLO.HGKILDMJAEB;
		KPCLOGKDKNK kPCLOGKDKNK = oKMLDIBBGLO.MNIHCCLJFNH;
		OKNNBHKDIEB oKNNBHKDIEB = oKMLDIBBGLO.EGOKKKNBFHN;
		OKNNBHKDIEB oKNNBHKDIEB2 = oKMLDIBBGLO.LBODLPOFDAO;
		KPCLOGKDKNK[] array = oKMLDIBBGLO.NILBILDENEF;
		for (int i = 0; i < OCFPBMHKNFO.Length; i++)
		{
			LGCOOONLEED lGCOOONLEED = OCFPBMHKNFO[i];
			lGCOOONLEED.NOIONHMEMJM = mJDMGAALFAO.JOKJKBCBJAG(i);
			lGCOOONLEED.KMMKDFGCGLI = kPCLOGKDKNK.JOKJKBCBJAG(i);
			lGCOOONLEED.GLGAPBLMBGG = oKNNBHKDIEB.JOKJKBCBJAG(i);
			lGCOOONLEED.DGCDJNJGJAC = oKNNBHKDIEB2.JOKJKBCBJAG(i);
			if (!lGCOOONLEED.HLMBAFOGBEE)
			{
				continue;
			}
			fixed (Vector3* ptr = lGCOOONLEED.NILBILDENEF)
			{
				for (int j = 0; j < lGCOOONLEED.NILBILDENEF.Length; j++)
				{
					ptr[j].x = array[i].JOKJKBCBJAG(j * 2);
					ptr[j].y = array[i].JOKJKBCBJAG(j * 2 + 1);
				}
			}
		}
		oKMLDIBBGLO.KIOFJCEPMMD();
	}

	public static CubismParameter OGHGDCFEJJF(this CubismParameter[] OCFPBMHKNFO, string IHCHOJFOAAJ)
	{
		if (OCFPBMHKNFO == null)
		{
			return null;
		}
		for (int i = 0; i < OCFPBMHKNFO.Length; i++)
		{
			if (!(OCFPBMHKNFO[i].name != IHCHOJFOAAJ))
			{
				return OCFPBMHKNFO[i];
			}
		}
		return null;
	}

	internal static void CFJCDKOALEN(this CubismParameter[] OCFPBMHKNFO, JJJEONFDBOC FPGEFLMBLHH)
	{
		Array.Sort(OCFPBMHKNFO, (CubismParameter a, CubismParameter b) => a.KGAPEMOHGCN - b.KGAPEMOHGCN);
		for (int num = 0; num < OCFPBMHKNFO.Length; num++)
		{
			OCFPBMHKNFO[num].CFJCDKOALEN(FPGEFLMBLHH);
		}
	}

	public static CubismPart OGHGDCFEJJF(this CubismPart[] OCFPBMHKNFO, string IHCHOJFOAAJ)
	{
		if (OCFPBMHKNFO == null)
		{
			return null;
		}
		for (int i = 0; i < OCFPBMHKNFO.Length; i++)
		{
			if (!(OCFPBMHKNFO[i].name != IHCHOJFOAAJ))
			{
				return OCFPBMHKNFO[i];
			}
		}
		return null;
	}

	internal static void EBMGNINDDLD(this CubismParameter[] OCFPBMHKNFO, JJJEONFDBOC MNIJCHDOADL)
	{
		KPCLOGKDKNK kPCLOGKDKNK = MNIJCHDOADL.BJMDHBMDEPI.EEJDOMEICDN;
		for (int i = 0; i < OCFPBMHKNFO.Length; i++)
		{
			kPCLOGKDKNK.HPBNKJPDKIC(OCFPBMHKNFO[i].KGAPEMOHGCN, OCFPBMHKNFO[i].Value);
		}
	}
}
