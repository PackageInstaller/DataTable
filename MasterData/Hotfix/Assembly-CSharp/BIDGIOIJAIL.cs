using GF2.FixedMath;
using UnityEngine;

public static class BIDGIOIJAIL
{
	private static POAJLPBEHEC DNGLMFHKIAO;

	public static int PCNCPFNKPDF(this LKLOCECGHBK CBJNHMPKKCN)
	{
		return CBJNHMPKKCN.AOJBNODNNOG;
	}

	public static OPGMFBFDJNC OMHDPEFIINJ(ushort FABHKIENPEK, ushort FLEKCGFLJIA, PPDNHDBFLLD MIEDEBMLGDC, ulong EIAHHEDOCJL)
	{
		OPGMFBFDJNC oPGMFBFDJNC = new OPGMFBFDJNC();
		oPGMFBFDJNC.FFIBPHOMJGB = (short)FABHKIENPEK;
		oPGMFBFDJNC.OBMPDLACAKK = (short)FLEKCGFLJIA;
		switch (MIEDEBMLGDC)
		{
		case PPDNHDBFLLD.CenterCover:
			oPGMFBFDJNC.OILDFIKKJBG = 1;
			oPGMFBFDJNC.HKCOCHLJKFH = new int[4] { 1, 1, 1, 1 };
			break;
		case PPDNHDBFLLD.EdgeCover:
		{
			oPGMFBFDJNC.HKCOCHLJKFH = new int[4];
			oPGMFBFDJNC.OILDFIKKJBG = 0;
			int num = 4;
			for (int i = 0; i < num; i++)
			{
				PHIKKEPADGA fOOAAEOEKLM = (PHIKKEPADGA)i;
				if (OIKCBELPCGK.KKNAIMMLPOB(EIAHHEDOCJL, fOOAAEOEKLM))
				{
					oPGMFBFDJNC.HKCOCHLJKFH[i] = 1;
					oPGMFBFDJNC.OILDFIKKJBG++;
				}
			}
			break;
		}
		}
		return oPGMFBFDJNC;
	}

	public static void FOJEJFLLICL()
	{
	}

	public static bool HGCCOLMMBGG(PHIKKEPADGA KAHNHKAPEJN, int NNBDBPPCBOG, int HMADEDAMAGK, int AOJBNODNNOG, out int GPLGLBOIBIG, out int DLLLFLIJCKG)
	{
		int num = 5;
		int num2 = 0;
		int num3 = num / 2 + 1;
		bool flag = false;
		GPLGLBOIBIG = 0;
		DLLLFLIJCKG = 0;
		switch (KAHNHKAPEJN)
		{
		case PHIKKEPADGA.eUp:
			flag = true;
			GPLGLBOIBIG = num3;
			DLLLFLIJCKG = num;
			break;
		case PHIKKEPADGA.eDown:
			flag = true;
			GPLGLBOIBIG = num3;
			DLLLFLIJCKG = num2;
			break;
		case PHIKKEPADGA.eLeft:
			flag = false;
			DLLLFLIJCKG = num3;
			GPLGLBOIBIG = num2;
			break;
		case PHIKKEPADGA.eRight:
			flag = false;
			GPLGLBOIBIG = num;
			DLLLFLIJCKG = num3;
			break;
		}
		int i = (flag ? DLLLFLIJCKG : GPLGLBOIBIG);
		bool flag2 = i == num;
		int num4 = ((!flag2) ? 1 : (-1));
		for (int num5 = (flag2 ? (num2 - 1) : (num + 1)); i != num5; i += num4)
		{
			if (DKJAJHIHMBN.AOHGFNIPALO(NNBDBPPCBOG + GPLGLBOIBIG, HMADEDAMAGK + DLLLFLIJCKG, AOJBNODNNOG))
			{
				GPLGLBOIBIG += NNBDBPPCBOG;
				DLLLFLIJCKG += HMADEDAMAGK;
				return true;
			}
			if (flag)
			{
				DLLLFLIJCKG += num4;
			}
			else
			{
				GPLGLBOIBIG += num4;
			}
		}
		return false;
	}

	public static Vector3 JDCDCIMCEHA(int GPLGLBOIBIG, int DLLLFLIJCKG, int KFCEFKMCFDM)
	{
		return new Vector3((float)GPLGLBOIBIG * 0.3f, EHEENCHDPDF(KFCEFKMCFDM), (float)DLLLFLIJCKG * 0.3f);
	}

	public static fixV3 JDCDCIMCEHA(fix64 GPLGLBOIBIG, fix64 DLLLFLIJCKG, int KFCEFKMCFDM)
	{
		return new fixV3(fix64.EPKDOJLJKKD(GPLGLBOIBIG, fix64.MEKONCAOKFG(0.3f)), fix64.MEKONCAOKFG(EHEENCHDPDF(KFCEFKMCFDM)), fix64.EPKDOJLJKKD(DLLLFLIJCKG, fix64.MEKONCAOKFG(0.3f)));
	}

	public static bool GEDCAIGAGCM(PJMCJFAEDFP MCFCFONAKIL, HCEJBJJELAC IODBNOAGLBD, NCNLJOAEJGK PLBJLNMMDCI, Vector3 KJHBGFCCFCE)
	{
		Vector3 normalized = new Vector3(0f - KJHBGFCCFCE.x, 0f, 0f).normalized;
		Vector3 normalized2 = new Vector3(0f, 0f, 0f - KJHBGFCCFCE.z).normalized;
		Vector3 vector = ((Mathf.Abs(KJHBGFCCFCE.x) - Mathf.Abs(KJHBGFCCFCE.z) >= 0f) ? normalized : normalized2);
		PHIKKEPADGA mAFGBGEHLBJ = PHIKKEPADGA.eDown;
		MAJHKFJDPAL pAPJDGEPNMB = MAJHKFJDPAL.Down;
		if (vector.Equals(Vector3.left))
		{
			mAFGBGEHLBJ = PHIKKEPADGA.eLeft;
			pAPJDGEPNMB = MAJHKFJDPAL.Left;
		}
		else if (vector.Equals(Vector3.forward))
		{
			mAFGBGEHLBJ = PHIKKEPADGA.eUp;
			pAPJDGEPNMB = MAJHKFJDPAL.UP;
		}
		else if (vector.Equals(Vector3.right))
		{
			mAFGBGEHLBJ = PHIKKEPADGA.eRight;
			pAPJDGEPNMB = MAJHKFJDPAL.Right;
		}
		else if (vector.Equals(Vector3.back))
		{
			mAFGBGEHLBJ = PHIKKEPADGA.eDown;
			pAPJDGEPNMB = MAJHKFJDPAL.Down;
		}
		if (DKJAJHIHMBN.NPNANFOCKBI(PLBJLNMMDCI, out var DLJDFEKGJJH) && DLJDFEKGJJH.FHJNPLNAIJF(pAPJDGEPNMB))
		{
			return true;
		}
		NCNLJOAEJGK fGKOBABLIJG = MCFCFONAKIL.EGBAEEOLIMJ(PLBJLNMMDCI, mAFGBGEHLBJ);
		return OEOECJDKKGM.BNDHIBENFFF(IODBNOAGLBD, PLBJLNMMDCI, fGKOBABLIJG);
	}

	public static bool KGDOLKGHNNB(uint MDLJCPCEJCM, uint JNMGEKPDOCF)
	{
		KJJCLNLJNEK DLJDFEKGJJH;
		return DKJAJHIHMBN.NPNANFOCKBI((int)MDLJCPCEJCM, (int)JNMGEKPDOCF, out DLJDFEKGJJH);
	}

	public static float EHEENCHDPDF(int KFCEFKMCFDM)
	{
		if (KFCEFKMCFDM == 0)
		{
			return 0f;
		}
		return 3f;
	}
}
