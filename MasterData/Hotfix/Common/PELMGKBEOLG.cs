using GF2.Data;
using GF2.FixedMath;

public class PELMGKBEOLG
{
	public static int NMHGGGALKCO(PJMCJFAEDFP MCFCFONAKIL, HCEJBJJELAC IODBNOAGLBD, PFCALOHBMDJ EGMIODABKIP, PFCALOHBMDJ NBFCCOJHGKC, HOOKCBGHHLC APADPFIPPMM = null)
	{
		ODEOPMDDEOP oDEOPMDDEOP = ODEOPMDDEOP.LineCover;
		int result = 0;
		if (APADPFIPPMM != null)
		{
			BOMJLJFMICM[] array = APADPFIPPMM.JJJJFNFNCAI;
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i] is FONOIPNMBCA fONOIPNMBCA)
				{
					oDEOPMDDEOP = fONOIPNMBCA.ODEOPMDDEOP;
				}
			}
		}
		if (oDEOPMDDEOP != ODEOPMDDEOP.IgnoreCover)
		{
			result = OEOECJDKKGM.HNFNJKNIHBJ(MCFCFONAKIL, IODBNOAGLBD, EGMIODABKIP, NBFCCOJHGKC, out var _);
		}
		return result;
	}

	public static int DINIFPMKPOP(PJMCJFAEDFP MCFCFONAKIL, HCEJBJJELAC IODBNOAGLBD, PFCALOHBMDJ EGMIODABKIP, PFCALOHBMDJ NBFCCOJHGKC, JGLEJONPJJG IEELGIJIDAL, JGLEJONPJJG PLKKMOJMPPO, HOOKCBGHHLC APADPFIPPMM = null)
	{
		ODEOPMDDEOP oDEOPMDDEOP = ODEOPMDDEOP.LineCover;
		int num = 0;
		if (APADPFIPPMM != null)
		{
			BOMJLJFMICM[] array = APADPFIPPMM.JJJJFNFNCAI;
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i] is FONOIPNMBCA fONOIPNMBCA)
				{
					oDEOPMDDEOP = fONOIPNMBCA.ODEOPMDDEOP;
				}
			}
		}
		int result = 0;
		if (oDEOPMDDEOP != ODEOPMDDEOP.IgnoreCover && oDEOPMDDEOP != ODEOPMDDEOP.ExplosionButIgnoreRole)
		{
			num = OEOECJDKKGM.HNFNJKNIHBJ(MCFCFONAKIL, IODBNOAGLBD, EGMIODABKIP, NBFCCOJHGKC, out var CHLNGDKKBGH);
			if (CHLNGDKKBGH != null && num != 0)
			{
				result = IEELGIJIDAL.BKHCLPAENKP(PLKKMOJMPPO.APGNMNKLLGL);
				result = result + IEELGIJIDAL.JMJGDAGECHD(DevelopProperty.SuppressResistRate) - PLKKMOJMPPO.JMJGDAGECHD(DevelopProperty.SuppressResistIgnore);
				if (result <= 0)
				{
					return 0;
				}
				return result;
			}
		}
		return result;
	}

	public static fix64[] LAGCOHPBDDA(long FDNLLFPJDHD, long DNNIJKHODKE, long ECFCHCFAIDC)
	{
		int num = 56;
		fix64[] array = new fix64[num];
		for (int i = 0; i < num; i++)
		{
			switch ((MBKCELAKEFA)i)
			{
			case MBKCELAKEFA.e_maker_id:
				array[i] = fix64.MEKONCAOKFG(FDNLLFPJDHD);
				break;
			case MBKCELAKEFA.e_skilldata_id:
				array[i] = fix64.MEKONCAOKFG(DNNIJKHODKE);
				break;
			case MBKCELAKEFA.e_skillinst_id:
				array[i] = fix64.MEKONCAOKFG(ECFCHCFAIDC);
				break;
			default:
				array[i] = fix64.Zero;
				break;
			}
		}
		return array;
	}

	public static int PNCKCIAPPHD()
	{
		return LKPKEOCIFAI.CJBBBNEDPJE.DKAPLJHJKHL;
	}

	public static fix64 MDEKKEBHIIC(int ECGCBPCGAAF, NCNLJOAEJGK EGMIODABKIP, NCNLJOAEJGK NBFCCOJHGKC)
	{
		fix64 result = fix64.MEKONCAOKFG(0);
		if (EGMIODABKIP.NADEOFCHGHF(NBFCCOJHGKC.KLCPEBDGJAM) || !EGMIODABKIP.BEKHOLNEJPB)
		{
			return result;
		}
		if (EGMIODABKIP.KEDPPBJMCCL != 0 && ECGCBPCGAAF == 1)
		{
			result = fix64.EPKDOJLJKKD(fix64.MEKONCAOKFG(LKPKEOCIFAI.MHKOHDIDDEO.GetDataById(EGMIODABKIP.KEDPPBJMCCL).LAKKCOHCNGJ), fix64.EN3);
		}
		return result;
	}

	public static int HNEBCJFEKOK(PJMCJFAEDFP MCFCFONAKIL, HCEJBJJELAC IODBNOAGLBD, ODEOPMDDEOP LKGPDHDLFOG, StageSide CFCCIPDMKJP, NCNLJOAEJGK MNFEPOKGMGD, PFCALOHBMDJ EGMIODABKIP, PFCALOHBMDJ NBFCCOJHGKC, out EKCFANBOHEA PGDAHDNPAKJ)
	{
		int result = 0;
		PGDAHDNPAKJ = null;
		switch (LKGPDHDLFOG)
		{
		case ODEOPMDDEOP.LineCover:
		case ODEOPMDDEOP.LineCoverButIgnoreRole:
			result = OEOECJDKKGM.HNFNJKNIHBJ(MCFCFONAKIL, IODBNOAGLBD, EGMIODABKIP, NBFCCOJHGKC, out PGDAHDNPAKJ);
			break;
		case ODEOPMDDEOP.Explosion:
		case ODEOPMDDEOP.ExplosionButIgnoreRole:
			result = OEOECJDKKGM.HNFNJKNIHBJ(MCFCFONAKIL, IODBNOAGLBD, new PFCALOHBMDJ(MNFEPOKGMGD, KKKHLGEPPEJ.None, CFCCIPDMKJP), NBFCCOJHGKC, out PGDAHDNPAKJ);
			break;
		}
		return result;
	}

	public static fix64 JPDCMALBCIO(int ECGCBPCGAAF, NCNLJOAEJGK EGMIODABKIP, NCNLJOAEJGK NBFCCOJHGKC)
	{
		fix64 result = fix64.MEKONCAOKFG(0);
		if (EGMIODABKIP.NADEOFCHGHF(NBFCCOJHGKC.KLCPEBDGJAM) || !NBFCCOJHGKC.BEKHOLNEJPB)
		{
			return result;
		}
		if (NBFCCOJHGKC.KEDPPBJMCCL != 0 && ECGCBPCGAAF == 1)
		{
			result = fix64.EPKDOJLJKKD(fix64.MEKONCAOKFG(LKPKEOCIFAI.MHKOHDIDDEO.GetDataById(NBFCCOJHGKC.KEDPPBJMCCL).LBFNEFNGFGD), fix64.EN3);
		}
		return result;
	}

	public PELMGKBEOLG()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xAA*/;
	}
}
