public class JDJKFDGCPJN
{
	public enum EJOFBOMGDLM
	{
		OtherPrice,
		RealMoney
	}

	public bool CFACBHFGIJJ;

	public uint ODKBAMLOAGJ;

	public uint DFNOLPEKFBA;

	public uint FAFFJAMCEKH;

	public string PBLEOLLEPFM;

	public string HBJAPAPCCEB;

	public string IMBGCEDBICP;

	public string NKNAFABDNAP;

	public string BKBECLHOGIM;

	public bool OBDBANPCDHI;

	public bool PJFHEMCFMOC;

	public bool NCKMBNOAKOC => ODKBAMLOAGJ == 0;

	public bool FPBDBBMMKPM
	{
		get
		{
			if (!OBDBANPCDHI)
			{
				return PJFHEMCFMOC;
			}
			return true;
		}
	}

	public uint EPGNAMCNAKN
	{
		get
		{
			if (!FPBDBBMMKPM)
			{
				return DFNOLPEKFBA;
			}
			return FAFFJAMCEKH;
		}
	}

	public string EKOENOGDBJP
	{
		get
		{
			if (FPBDBBMMKPM)
			{
				return HBJAPAPCCEB;
			}
			return PBLEOLLEPFM;
		}
	}

	public string EHEDKCFBMOH
	{
		get
		{
			if (FPBDBBMMKPM)
			{
				return IMBGCEDBICP;
			}
			return BKBECLHOGIM;
		}
	}

	public JDJKFDGCPJN HEOPIBHJGIL(LDLDDKKCPLH APOCEFEPLFD, int IAEHKIADDMF)
	{
		if (APOCEFEPLFD == null)
		{
			CFACBHFGIJJ = false;
			return this;
		}
		switch (IAEHKIADDMF)
		{
		case 1:
			CFACBHFGIJJ = APOCEFEPLFD.LCHJEDDDPLP != 0 || APOCEFEPLFD.MLJBDOFEPOG.MHHGJHNNILF != 0;
			if (CFACBHFGIJJ)
			{
				ODKBAMLOAGJ = APOCEFEPLFD.LCHJEDDDPLP;
				DFNOLPEKFBA = APOCEFEPLFD.KLKBGNEDFOE;
				FAFFJAMCEKH = APOCEFEPLFD.DDJABGDAOKF();
				PBLEOLLEPFM = APOCEFEPLFD.KPMPIFBHACK();
				HBJAPAPCCEB = APOCEFEPLFD.HEEPHMHJDIK();
				IMBGCEDBICP = APOCEFEPLFD.KNGMDNBHOLK();
				BKBECLHOGIM = APOCEFEPLFD.EBPAKPNIJJE();
				OBDBANPCDHI = APOCEFEPLFD.JOPFAHLGKHJ;
				NKNAFABDNAP = APOCEFEPLFD.ODIHEEMDEGB();
			}
			break;
		case 2:
			CFACBHFGIJJ = APOCEFEPLFD.OLMPICICJNA != 0 || APOCEFEPLFD.MLJBDOFEPOG.NOJDGBNOPFB != 0;
			if (CFACBHFGIJJ)
			{
				ODKBAMLOAGJ = APOCEFEPLFD.OLMPICICJNA;
				DFNOLPEKFBA = APOCEFEPLFD.JJMGJFMBPPG();
				FAFFJAMCEKH = APOCEFEPLFD.BOCFKOCJPNI();
				PBLEOLLEPFM = APOCEFEPLFD.OMBCFOGBHMF();
				BKBECLHOGIM = APOCEFEPLFD.ANHMKIFMJGM();
				HBJAPAPCCEB = APOCEFEPLFD.DBIMJEGODAN();
				IMBGCEDBICP = APOCEFEPLFD.NMCICDOJFAP();
				OBDBANPCDHI = APOCEFEPLFD.OBEKMJGNOBK;
				NKNAFABDNAP = APOCEFEPLFD.MELLLFFCNLI();
			}
			break;
		default:
			CFACBHFGIJJ = false;
			break;
		}
		return this;
	}

	public JDJKFDGCPJN CLJHPCKCBBF(LDLDDKKCPLH APOCEFEPLFD, EJOFBOMGDLM ODKBAMLOAGJ)
	{
		if (APOCEFEPLFD == null)
		{
			CFACBHFGIJJ = false;
			return this;
		}
		int iAEHKIADDMF = 0;
		switch (ODKBAMLOAGJ)
		{
		case EJOFBOMGDLM.OtherPrice:
			iAEHKIADDMF = APOCEFEPLFD.MAPFEHMDONG;
			break;
		case EJOFBOMGDLM.RealMoney:
			iAEHKIADDMF = APOCEFEPLFD.LDMHOOMDIIM;
			break;
		}
		HEOPIBHJGIL(APOCEFEPLFD, iAEHKIADDMF);
		return this;
	}

	public JDJKFDGCPJN()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}
}
