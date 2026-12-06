using System;
using UnityEngine;

public class GKONOFLMIPO
{
	private struct DJBEDBAOMKF
	{
		public float GDAEEFNJOMO;

		public float EOLNPCEMDAC;

		public float IEPEBCKJHKF;

		public int JFDBEBMJNEE;
	}

	private DJBEDBAOMKF[][] PKNPCCAEBGM;

	private float[] GBGBJDIGGCJ;

	private float[] MLBMGOADJHN;

	private Vector4[] LBAAKOLLKJL;

	public Vector2[] NOKLLAOJHEB;

	public Vector2[] GHBJBFDBMFB;

	public Vector2[] CPJMBCCLCNN;

	private float ILJMDCOAHBC = 2f / (float)Math.PI;

	private float FJGLELIPGPA = (float)Math.PI / 2f;

	private float MJFEBMDJAAB = (float)Math.PI * 2f;

	private float MNBNECLKGKF = 0.33661976f;

	private int AHGCENDCKFF;

	private const float NDFHFDIBGHK = 9.81f;

	private int MICLJJNHJEA;

	private DJBEDBAOMKF KMIPOIEIBOB;

	private float MPCBHFAMMBD;

	private int JFDBEBMJNEE;

	private float HHJMIIHGFPG;

	private float BBLMFCLNIIM;

	private float PLMIMIKOJCG;

	private float KDECLBJOCMA;

	private float DLFJCCKOEFF()
	{
		return (float)EDHOHDPAJDD() / 4.2949673E+09f;
	}

	private void NPDMGKJOMDO(int OCIPEFDNGOB)
	{
		MICLJJNHJEA = OCIPEFDNGOB;
		GBGBJDIGGCJ = new float[6284];
		MLBMGOADJHN = new float[6284];
		for (int i = 0; i < 6284; i++)
		{
			GBGBJDIGGCJ[i] = Mathf.Sin((float)i / 100f);
			MLBMGOADJHN[i] = Mathf.Cos((float)i / 100f);
		}
		LBAAKOLLKJL = new Vector4[MICLJJNHJEA * MICLJJNHJEA];
		NOKLLAOJHEB = new Vector2[MICLJJNHJEA * MICLJJNHJEA];
		GHBJBFDBMFB = new Vector2[MICLJJNHJEA * MICLJJNHJEA];
		CPJMBCCLCNN = new Vector2[MICLJJNHJEA * MICLJJNHJEA];
	}

	public void CCGEKALPOAB(float GPHLEGGDIHH, float OMCOIIPHMKH, float MAFGBGEHLBJ, int OFAEOJHGKOL)
	{
		if (MICLJJNHJEA != OFAEOJHGKOL)
		{
			NPDMGKJOMDO(OFAEOJHGKOL);
		}
		for (int i = 0; i < MICLJJNHJEA; i++)
		{
			for (int j = 0; j < MICLJJNHJEA; j++)
			{
				int num = MICLJJNHJEA / 2;
				int num2 = i - num;
				int num3 = j - num;
				if (num2 != 0 || num3 != 0)
				{
					float num4 = MJFEBMDJAAB * (float)num2 / GPHLEGGDIHH;
					float num5 = MJFEBMDJAAB * (float)num3 / GPHLEGGDIHH;
					float magnitude = new Vector2(num4, num5).magnitude;
					AHGCENDCKFF = JDECGMBMALK(j * MICLJJNHJEA + i);
					float num6 = Mathf.Sqrt(Mathf.Abs(9.81f * magnitude));
					float num7 = 9.81f / (2f * num6);
					float num9;
					float num8 = (num9 = NJMCEBNAJAH(num6, OMCOIIPHMKH));
					float num10 = MJFEBMDJAAB / GPHLEGGDIHH;
					float fPCGFCIKPFP = Mathf.Atan2(0f - num5, num4);
					float fPCGFCIKPFP2 = Mathf.Atan2(num5, 0f - num4);
					num9 *= HHHHCHGNPOL(fPCGFCIKPFP, MAFGBGEHLBJ);
					num8 *= HHHHCHGNPOL(fPCGFCIKPFP2, MAFGBGEHLBJ);
					num9 *= num10 * num10 * num7 / magnitude;
					num8 *= num10 * num10 * num7 / magnitude;
					float num11 = AELFCKOMFKG() * Mathf.Sqrt(Mathf.Abs(num9) * 2f);
					float num12 = AELFCKOMFKG() * Mathf.Sqrt(Mathf.Abs(num8) * 2f);
					float f = DLFJCCKOEFF() * MJFEBMDJAAB;
					float f2 = DLFJCCKOEFF() * MJFEBMDJAAB;
					float x = num11 * Mathf.Cos(f);
					float y = num11 * (0f - Mathf.Sin(f));
					float z = num12 * Mathf.Cos(f2);
					float w = num12 * (0f - Mathf.Sin(f2));
					LBAAKOLLKJL[j * MICLJJNHJEA + i] = new Vector4(x, y, z, w);
				}
			}
		}
		PKNPCCAEBGM = new DJBEDBAOMKF[MICLJJNHJEA][];
		for (int k = 0; k < MICLJJNHJEA; k++)
		{
			PKNPCCAEBGM[k] = new DJBEDBAOMKF[MICLJJNHJEA];
		}
		for (int l = 0; l < MICLJJNHJEA; l++)
		{
			for (int m = 0; m < MICLJJNHJEA; m++)
			{
				PKNPCCAEBGM[l][m] = CNFKDAOEHDC(l, m, GPHLEGGDIHH);
			}
		}
	}

	private float PGNNDAPDLME(float PHEDDMOBEBD, float DKLDMOIJKBG, float JLFPBEAAJPL, float IEPEBCKJHKF, float PAIPEBMCFGF)
	{
		return PHEDDMOBEBD * JLFPBEAAJPL * JLFPBEAAJPL / Mathf.Pow(IEPEBCKJHKF, 5f) * Mathf.Exp((0f - DKLDMOIJKBG) * Mathf.Pow(PAIPEBMCFGF / IEPEBCKJHKF, 4f));
	}

	private DJBEDBAOMKF CNFKDAOEHDC(int MDLJCPCEJCM, int JNMGEKPDOCF, float GPHLEGGDIHH)
	{
		int num = MICLJJNHJEA / 2;
		int num2 = MDLJCPCEJCM - num;
		int num3 = JNMGEKPDOCF - num;
		float num4 = MJFEBMDJAAB * (float)num2 / GPHLEGGDIHH;
		float num5 = MJFEBMDJAAB * (float)num3 / GPHLEGGDIHH;
		float num6 = Mathf.Sqrt(num4 * num4 + num5 * num5);
		float iEPEBCKJHKF = Mathf.Sqrt(Mathf.Abs(9.81f * num6));
		num6 += 1E-05f;
		num4 /= num6;
		num5 /= num6;
		int jFDBEBMJNEE = MDLJCPCEJCM * MICLJJNHJEA + JNMGEKPDOCF;
		return new DJBEDBAOMKF
		{
			JFDBEBMJNEE = jFDBEBMJNEE,
			GDAEEFNJOMO = num4,
			EOLNPCEMDAC = num5,
			IEPEBCKJHKF = iEPEBCKJHKF
		};
	}

	public void PNALIIDBDGK(float LMPKNNDBFFF, int OFAEOJHGKOL)
	{
		MPCBHFAMMBD = LMPKNNDBFFF / 10f;
		for (int i = 0; i < MICLJJNHJEA; i++)
		{
			for (int j = 0; j < MICLJJNHJEA; j++)
			{
				KMIPOIEIBOB = PKNPCCAEBGM[i][j];
				JFDBEBMJNEE = (int)(KMIPOIEIBOB.IEPEBCKJHKF * MPCBHFAMMBD % MJFEBMDJAAB * 1000f);
				PLMIMIKOJCG = GBGBJDIGGCJ[JFDBEBMJNEE];
				KDECLBJOCMA = MLBMGOADJHN[JFDBEBMJNEE];
				JFDBEBMJNEE = KMIPOIEIBOB.JFDBEBMJNEE;
				HHJMIIHGFPG = LBAAKOLLKJL[JFDBEBMJNEE].x * KDECLBJOCMA - LBAAKOLLKJL[JFDBEBMJNEE].y * (0f - PLMIMIKOJCG) + LBAAKOLLKJL[JFDBEBMJNEE].z * KDECLBJOCMA - LBAAKOLLKJL[JFDBEBMJNEE].w * PLMIMIKOJCG;
				BBLMFCLNIIM = LBAAKOLLKJL[JFDBEBMJNEE].x * (0f - PLMIMIKOJCG) + LBAAKOLLKJL[JFDBEBMJNEE].y * KDECLBJOCMA + LBAAKOLLKJL[JFDBEBMJNEE].z * PLMIMIKOJCG + LBAAKOLLKJL[JFDBEBMJNEE].w * KDECLBJOCMA;
				NOKLLAOJHEB[JFDBEBMJNEE].x = HHJMIIHGFPG;
				NOKLLAOJHEB[JFDBEBMJNEE].y = BBLMFCLNIIM;
				GHBJBFDBMFB[JFDBEBMJNEE].x = (0f - BBLMFCLNIIM) * KMIPOIEIBOB.GDAEEFNJOMO;
				GHBJBFDBMFB[JFDBEBMJNEE].y = HHJMIIHGFPG * KMIPOIEIBOB.GDAEEFNJOMO;
				CPJMBCCLCNN[JFDBEBMJNEE].x = (0f - BBLMFCLNIIM) * KMIPOIEIBOB.EOLNPCEMDAC;
				CPJMBCCLCNN[JFDBEBMJNEE].y = HHJMIIHGFPG * KMIPOIEIBOB.EOLNPCEMDAC;
			}
		}
	}

	private float NJMCEBNAJAH(float IEPEBCKJHKF, float OMCOIIPHMKH)
	{
		float pAIPEBMCFGF = 8.5347f / OMCOIIPHMKH;
		return PGNNDAPDLME(0.0081f, 1.291f, 9.81f, IEPEBCKJHKF, pAIPEBMCFGF);
	}

	private float AELFCKOMFKG()
	{
		float num = DLFJCCKOEFF();
		float num2 = DLFJCCKOEFF();
		if (num < 1E-06f)
		{
			num = 1E-06f;
		}
		return Mathf.Sqrt(-2f * Mathf.Log(num)) * Mathf.Cos(MJFEBMDJAAB * num2);
	}

	private float HHHHCHGNPOL(float FPCGFCIKPFP, float MAFGBGEHLBJ)
	{
		if (FPCGFCIKPFP > 0f - FJGLELIPGPA && FPCGFCIKPFP < FJGLELIPGPA)
		{
			float num = Mathf.Cos(FPCGFCIKPFP);
			return ILJMDCOAHBC * (num * num) * (1f - MAFGBGEHLBJ) + MNBNECLKGKF * MAFGBGEHLBJ;
		}
		return MNBNECLKGKF * MAFGBGEHLBJ;
	}

	private int EDHOHDPAJDD()
	{
		AHGCENDCKFF ^= AHGCENDCKFF << 13;
		AHGCENDCKFF ^= AHGCENDCKFF >> 17;
		AHGCENDCKFF ^= AHGCENDCKFF << 5;
		return Mathf.Abs(AHGCENDCKFF);
	}

	private int JDECGMBMALK(int GIHANCHNOKE)
	{
		GIHANCHNOKE = GIHANCHNOKE ^ 0x3D ^ (GIHANCHNOKE >> 16);
		GIHANCHNOKE *= 9;
		GIHANCHNOKE ^= GIHANCHNOKE >> 4;
		GIHANCHNOKE *= 668265261;
		GIHANCHNOKE ^= GIHANCHNOKE >> 15;
		return GIHANCHNOKE;
	}

	public GKONOFLMIPO(int OCIPEFDNGOB)
	{
		NPDMGKJOMDO(OCIPEFDNGOB);
	}
}
