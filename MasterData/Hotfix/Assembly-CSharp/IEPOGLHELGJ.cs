using System.Runtime.CompilerServices;
using UnityEngine;

internal sealed class IEPOGLHELGJ
{
	[CompilerGenerated]
	private int LJFMJDLACNO__BackingField;

	[CompilerGenerated]
	private bool[] JEILFHHEKIE__BackingField;

	private int LBDPEACJJEI
	{
		[CompilerGenerated]
		get
		{
			return LJFMJDLACNO__BackingField;
		}
		[CompilerGenerated]
		set
		{
			LJFMJDLACNO__BackingField = value;
		}
	}

	private bool[] CGEIPFNNNGC
	{
		[CompilerGenerated]
		get
		{
			return JEILFHHEKIE__BackingField;
		}
		[CompilerGenerated]
		set
		{
			JEILFHHEKIE__BackingField = value;
		}
	}

	public CBKOCBNOIIN[] ADBLJCIADNM(int CCFNJIAIHMB)
	{
		CBKOCBNOIIN[] array = new CBKOCBNOIIN[CCFNJIAIHMB];
		for (int i = 0; i < CCFNJIAIHMB; i++)
		{
			bool flag = false;
			for (int j = 0; j < CGEIPFNNNGC.Length; j++)
			{
				if (!CGEIPFNNNGC[j])
				{
					array[i] = GGFCFHAMOMB(j);
					CGEIPFNNNGC[j] = true;
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				return null;
			}
		}
		return array;
	}

	private CBKOCBNOIIN GGFCFHAMOMB(int JFDBEBMJNEE)
	{
		int num = (int)Mathf.Pow(4f, LBDPEACJJEI - 1);
		int num2 = (int)Mathf.Pow(2f, LBDPEACJJEI - 1);
		float oCIPEFDNGOB = 1f / (float)num2;
		int num3 = JFDBEBMJNEE / num;
		int num4 = JFDBEBMJNEE - num3 * num;
		int num5 = num4 / num2;
		int num6 = num4 % num2;
		return new CBKOCBNOIIN
		{
			NGFGGPDAOIH = num3,
			HEJPILMKMAL = num5,
			KNMOONJHJPI = num6,
			OCIPEFDNGOB = oCIPEFDNGOB
		};
	}

	private int EDKCCDGIJBK(CBKOCBNOIIN DBBLGJMABEH)
	{
		int num = (int)Mathf.Pow(4f, LBDPEACJJEI - 1);
		int num2 = (int)Mathf.Pow(2f, LBDPEACJJEI - 1);
		return (int)(DBBLGJMABEH.NGFGGPDAOIH * (float)num + DBBLGJMABEH.HEJPILMKMAL * (float)num2 + DBBLGJMABEH.KNMOONJHJPI);
	}

	public IEPOGLHELGJ(int IGGPKDNEDOE, int FLLDIFFKIJF)
	{
		LBDPEACJJEI = IGGPKDNEDOE;
		CGEIPFNNNGC = new bool[(int)Mathf.Pow(4f, IGGPKDNEDOE) * FLLDIFFKIJF];
	}

	public void DDDNEPPNIPJ(CBKOCBNOIIN[] CMBBDEAEFEH)
	{
		for (int i = 0; i < CMBBDEAEFEH.Length; i++)
		{
			CGEIPFNNNGC[EDKCCDGIJBK(CMBBDEAEFEH[i])] = false;
		}
	}
}
