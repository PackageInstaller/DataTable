using System.Runtime.CompilerServices;
using CommonFrameWork;

public class AMOIIFPPIMJ
{
	[CompilerGenerated]
	private uint KBJKMABMGCE__BackingField;

	[CompilerGenerated]
	private uint LNPGDBEDDHC__BackingField;

	public uint AGMECIEFKJB;

	public AGCKKPCOPKB FKJBGJONBJD;

	public global::KPLLNPNGNJM<FDDCCLJEMFK, ulong, ELEFJJHFDIA> ENPMFOFGGLK = new global::KPLLNPNGNJM<FDDCCLJEMFK, ulong, ELEFJJHFDIA>();

	public uint OMPKIALFHKL
	{
		[CompilerGenerated]
		get
		{
			return KBJKMABMGCE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KBJKMABMGCE__BackingField = value;
		}
	}

	public uint GHJDGMFEFDC
	{
		[CompilerGenerated]
		get
		{
			return LNPGDBEDDHC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LNPGDBEDDHC__BackingField = value;
		}
	}

	public void NIJCKENBIHJ()
	{
		OMPKIALFHKL = 0u;
		AGMECIEFKJB = 0u;
		FKJBGJONBJD = null;
		ENPMFOFGGLK.NIJCKENBIHJ();
	}

	public void HNDKDAHLFIN(uint PLBJLNMMDCI, bool LJBAECJBKDL = false)
	{
		if (FKJBGJONBJD == null)
		{
			return;
		}
		FKJBGJONBJD.FMGBEOFMIDM = PLBJLNMMDCI;
		if (!LJBAECJBKDL)
		{
			FDDCCLJEMFK fDDCCLJEMFK = PBGCOFCOABG(Singleton<AccountNetCmdHandler>.Instance.GetUID());
			if (fDDCCLJEMFK != null)
			{
				fDDCCLJEMFK.ADFLCMPNINC.EDCPAHMMPKP(PLBJLNMMDCI);
			}
			else
			{
				if (!LAHODNLDOEA(PLBJLNMMDCI))
				{
					return;
				}
				fDDCCLJEMFK = new FDDCCLJEMFK(FKJBGJONBJD);
			}
			ENPMFOFGGLK.DGNLHCAMELL(fDDCCLJEMFK);
		}
		else
		{
			ENPMFOFGGLK.DAOJPPHNMNE(Singleton<AccountNetCmdHandler>.Instance.GetUID());
		}
	}

	public void BFGLFHAGMHF(AGCKKPCOPKB GLJCEGGBFHC)
	{
		FDDCCLJEMFK fDDCCLJEMFK = ENPMFOFGGLK.PBGCOFCOABG(GLJCEGGBFHC.ELNACDAMPEL.EEKPIJAHOFK);
		if (fDDCCLJEMFK != null)
		{
			fDDCCLJEMFK.GOGIDEKIHEL(GLJCEGGBFHC);
		}
		else
		{
			fDDCCLJEMFK = new FDDCCLJEMFK(GLJCEGGBFHC);
		}
		ENPMFOFGGLK.DGNLHCAMELL(fDDCCLJEMFK);
	}

	public void OCLNABBFDJA(uint LMPKNNDBFFF)
	{
		GHJDGMFEFDC = LMPKNNDBFFF;
	}

	public FDDCCLJEMFK JKBPBEMPKMA()
	{
		return ENPMFOFGGLK.NIKJICMONLP(ENPMFOFGGLK.AOOCDKBNGED);
	}

	private bool LAHODNLDOEA(uint PLBJLNMMDCI)
	{
		if (PLBJLNMMDCI == 0)
		{
			return false;
		}
		if (ENPMFOFGGLK.AOOCDKBNGED < ENPMFOFGGLK.BFJGBLPAOOO)
		{
			return true;
		}
		FDDCCLJEMFK fDDCCLJEMFK = JKBPBEMPKMA();
		if (fDDCCLJEMFK == null)
		{
			return true;
		}
		return PLBJLNMMDCI > fDDCCLJEMFK.ADFLCMPNINC.FMGBEOFMIDM;
	}

	public void PHKPCIFOFJI()
	{
		if (FKJBGJONBJD == null)
		{
			FKJBGJONBJD = new AGCKKPCOPKB
			{
				ELNACDAMPEL = new MCJIIIFBLKJ()
			};
		}
		FKJBGJONBJD.ELNACDAMPEL.EEKPIJAHOFK = Singleton<AccountNetCmdHandler>.Instance.GetUID();
		FKJBGJONBJD.IILPPJKCLIO = 0u;
		FKJBGJONBJD.FMGBEOFMIDM = 0u;
	}

	public void LPGHBBNLIFA()
	{
		int cCFNJIAIHMB = (int)LKPKEOCIFAI.OIMAKIHDIPN.MGOOPEMIPCH;
		ENPMFOFGGLK.MJFFLOGDFGD(cCFNJIAIHMB);
	}

	public FDDCCLJEMFK PBGCOFCOABG(ulong FJLPDJOIEAI)
	{
		return ENPMFOFGGLK.PBGCOFCOABG(FJLPDJOIEAI);
	}

	public int CCMCAKEAHLF(ulong FJLPDJOIEAI)
	{
		return ENPMFOFGGLK.EHJGHLOHAAP(FJLPDJOIEAI);
	}

	public int OGPBJNNBKJD()
	{
		return ENPMFOFGGLK.AOOCDKBNGED;
	}

	public void HKJGFPBNLAN(uint GLMHFKJLMDP)
	{
		OMPKIALFHKL = GLMHFKJLMDP;
	}

	public FDDCCLJEMFK NIKJICMONLP(int LLHOLOLDGHL)
	{
		return ENPMFOFGGLK.NIKJICMONLP(LLHOLOLDGHL);
	}
}
