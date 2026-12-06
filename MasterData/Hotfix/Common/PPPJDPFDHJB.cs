using System.Collections.Generic;
using GF2.Data;

public static class PPPJDPFDHJB
{
	public static StageSide NMFFEOGHPBG<T>(T BPNAMLNEDMJ, StageSide ECPLMNIMDGH, int BODHMEEDEOM)
	{
		if (BPNAMLNEDMJ is NPMMDLALJLL)
		{
			StageSide stageSide = StageSide.NAN;
			if ((BODHMEEDEOM & 1) != 0)
			{
				stageSide |= FEIGEFKHBMM.HJFNNPONCIM(ECPLMNIMDGH);
			}
			if ((BODHMEEDEOM & 2) != 0)
			{
				stageSide |= FEIGEFKHBMM.GIDOKNDIBFL(ECPLMNIMDGH);
			}
			return stageSide;
		}
		return StageSide.NAN;
	}

	public static void ACOMPOALMKF(NBMLPMNPIMG BPNAMLNEDMJ, FMGBEDBKIIL GDOKHMHOCKH, SpecialTargetTag LCHEENAAGGA)
	{
		switch (GDOKHMHOCKH)
		{
		case FMGBEDBKIIL.Replace:
			BPNAMLNEDMJ.AOONHPOCBBJ = (int)LCHEENAAGGA;
			break;
		case FMGBEDBKIIL.Remove:
			BPNAMLNEDMJ.AOONHPOCBBJ &= (int)(~LCHEENAAGGA);
			break;
		case FMGBEDBKIIL.Add:
			BPNAMLNEDMJ.AOONHPOCBBJ |= (int)LCHEENAAGGA;
			break;
		}
	}

	public static bool MFOOJCIBHGK(NBMLPMNPIMG BPNAMLNEDMJ, StageSide ECPLMNIMDGH, int AOOILNFMBNF, long IHCHOJFOAAJ, List<uint> CCLFGLCKOPF)
	{
		if (BPNAMLNEDMJ.ELOBPFBJANG.Count != CCLFGLCKOPF.Count)
		{
			return false;
		}
		foreach (uint item in CCLFGLCKOPF)
		{
			if (!BPNAMLNEDMJ.ELOBPFBJANG.Contains((int)item))
			{
				return false;
			}
		}
		BPNAMLNEDMJ.BBAGJIDGKCG(out MBEGCDDEMGL KGDAFAKLEBI);
		if (KGDAFAKLEBI != null)
		{
			if (BPNAMLNEDMJ.HPMLIOLJFFH == (uint)ECPLMNIMDGH && KGDAFAKLEBI.ABGDJFGFGCJ == AOOILNFMBNF)
			{
				return IHCHOJFOAAJ == BPNAMLNEDMJ.NCNLJOAEJGK;
			}
			return false;
		}
		BPNAMLNEDMJ.BBAGJIDGKCG(out FPLPDJEAEKI JEKCOIINPOA);
		if (JEKCOIINPOA != null)
		{
			int eIFKJBEHLMN = LKPKEOCIFAI.PIOKPAOAMHC.GetDataById(BPNAMLNEDMJ.MCGAGLHLLPG).LKPFIIDCJOB.EIFKJBEHLMN;
			if (BPNAMLNEDMJ.HPMLIOLJFFH == (uint)ECPLMNIMDGH && AOOILNFMBNF == eIFKJBEHLMN)
			{
				return IHCHOJFOAAJ == JEKCOIINPOA.EAPJMKIJJIM;
			}
			return false;
		}
		return false;
	}
}
