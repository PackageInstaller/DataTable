using CommonFrameWork;
using GF2.Message;

public class KPJKINEKOFP : global::IDMLPJNFGGC<KPJKINEKOFP>
{
	private uint IINFDLKANGP;

	private bool GLLABMFFBEE;

	public uint HADLJHNHFNC => IINFDLKANGP;

	public override NKBNNLJBDCN BBEDDENLMAH()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public override void HIEEPMPIBJD()
	{
	}

	private void GPGPEGBEEJH(DNJBEJGCEKM DKMPBDOFJNA)
	{
		LPMJBJNIIGE();
	}

	public override bool KKEACBCCELD(uint BBADBPKMNDA)
	{
		return GLLABMFFBEE;
	}

	public override void FCJANODCMOJ()
	{
		LCJDBMAJHKA();
	}

	private void NAJOCLJEMPK(ALFJHCKDCOL FJIJPJEHALB)
	{
		if (FJIJPJEHALB.BJHIGAPDGBP != 0)
		{
			if (IINFDLKANGP == 0)
			{
				IINFDLKANGP = FJIJPJEHALB.BJHIGAPDGBP;
			}
			if (IINFDLKANGP == FJIJPJEHALB.BJHIGAPDGBP)
			{
				GLLABMFFBEE = true;
				LPMJBJNIIGE();
			}
		}
	}

	public void LCJDBMAJHKA(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		ONANHMMMPCP dKMPBDOFJNA = new ONANHMMMPCP();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public override string JCMFDADMGFG()
	{
		return "";
	}

	public override bool EAHDCDDPDIF(uint BBADBPKMNDA)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public override void NNMHNLKPCHP()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<DGOCANOHONH>(AFKDMDMGOAJ.MsgScGetActivityConversion, KEIEDBFFINC);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<ALFJHCKDCOL>(AFKDMDMGOAJ.MsgScActivityConversionGetReward, NAJOCLJEMPK);
		Singleton<MessageSystemEx>.Instance.RemoveListener(6003u, GPGPEGBEEJH);
	}

	public void BIGMKKCBIGJ(uint IHCHOJFOAAJ, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		FNMDAFKKHCF fNMDAFKKHCF = new FNMDAFKKHCF();
		fNMDAFKKHCF.BJHIGAPDGBP = IHCHOJFOAAJ;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(fNMDAFKKHCF, JJKNCOLEFOO);
	}

	public override void AFKBACPDFDO()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<DGOCANOHONH>(AFKDMDMGOAJ.MsgScGetActivityConversion, KEIEDBFFINC);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<ALFJHCKDCOL>(AFKDMDMGOAJ.MsgScActivityConversionGetReward, NAJOCLJEMPK);
		Singleton<MessageSystemEx>.Instance.AddListener(6003u, GPGPEGBEEJH);
	}

	public uint MAIFJPCNBGP()
	{
		if (IINFDLKANGP == 0)
		{
			return 0u;
		}
		if (!GLLABMFFBEE)
		{
			return 1u;
		}
		return 0u;
	}

	public override void PDMONGPIPCG()
	{
		FCJANODCMOJ();
	}

	private void KEIEDBFFINC(DGOCANOHONH FJIJPJEHALB)
	{
		CFNIAJOAJFP cFNIAJOAJFP = FJIJPJEHALB.NFIFCDIGJBP;
		if (cFNIAJOAJFP != null)
		{
			IINFDLKANGP = cFNIAJOAJFP.LPMEMDJCHND;
			GLLABMFFBEE = cFNIAJOAJFP.AKDLELACIFF;
			LPMJBJNIIGE();
		}
	}

	public override uint FIHBBJAHPIM(uint BBADBPKMNDA)
	{
		return MAIFJPCNBGP();
	}
}
