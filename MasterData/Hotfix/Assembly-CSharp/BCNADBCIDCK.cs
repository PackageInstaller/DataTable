using System.Runtime.CompilerServices;

internal sealed class BCNADBCIDCK
{
	private readonly EFNFHMFKCPJ APBKEOIENCE;

	[CompilerGenerated]
	private uint FMKBKPGDKFO__BackingField;

	[CompilerGenerated]
	private int BEEABECNFNP__BackingField;

	[CompilerGenerated]
	private LFFFNDMKMHG PAOHMIJMEPF__BackingField;

	public uint KJCIKGFCDEP
	{
		[CompilerGenerated]
		get
		{
			return FMKBKPGDKFO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FMKBKPGDKFO__BackingField = value;
		}
	}

	public int MMDABBJGEAC
	{
		[CompilerGenerated]
		get
		{
			return BEEABECNFNP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BEEABECNFNP__BackingField = value;
		}
	}

	public LFFFNDMKMHG CPBCCELOMJJ
	{
		[CompilerGenerated]
		get
		{
			return PAOHMIJMEPF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PAOHMIJMEPF__BackingField = value;
		}
	}

	public void NIJCKENBIHJ()
	{
		KJCIKGFCDEP = 0u;
		MMDABBJGEAC = 0;
		CPBCCELOMJJ = null;
	}

	public bool OOBMAFNFHCM(uint NAJIIMOICOE, int CNIAKPFKFJF)
	{
		KJCIKGFCDEP = NAJIIMOICOE;
		MMDABBJGEAC = CNIAKPFKFJF;
		CPBCCELOMJJ = null;
		if (NAJIIMOICOE == 0)
		{
			return false;
		}
		NLNNEFFLPGD dataById = LKPKEOCIFAI.HNIOIPHKKDM.GetDataById(NAJIIMOICOE, ignoreEmpty: true);
		if (dataById == null)
		{
			APBKEOIENCE.MDHIJMLKKEN("stage-level-group-missing", NAJIIMOICOE.ToString(), $"StageLevel group missing, level={NAJIIMOICOE}, difficulty={CNIAKPFKFJF}.");
			return false;
		}
		for (int i = 0; i < dataById.EEKPIJAHOFK.Count; i++)
		{
			LFFFNDMKMHG dataById2 = LKPKEOCIFAI.JICIPHMOIJC.GetDataById(dataById.EEKPIJAHOFK[i], ignoreEmpty: true);
			if (dataById2 != null && dataById2.IHCHOJFOAAJ == NAJIIMOICOE && dataById2.CNIAKPFKFJF == CNIAKPFKFJF)
			{
				if (CPBCCELOMJJ != null)
				{
					APBKEOIENCE.MDHIJMLKKEN("stage-level-duplicate", NAJIIMOICOE + ":" + CNIAKPFKFJF, $"Duplicate StageLevel rows, level={NAJIIMOICOE}, difficulty={CNIAKPFKFJF}, uid={CPBCCELOMJJ.FJLPDJOIEAI}/{dataById2.FJLPDJOIEAI}.");
					CPBCCELOMJJ = null;
					return false;
				}
				CPBCCELOMJJ = dataById2;
			}
		}
		if (CPBCCELOMJJ == null)
		{
			APBKEOIENCE.MDHIJMLKKEN("stage-level-missing", NAJIIMOICOE + ":" + CNIAKPFKFJF, $"StageLevel row missing, level={NAJIIMOICOE}, difficulty={CNIAKPFKFJF}.");
			return false;
		}
		return true;
	}

	public BCNADBCIDCK(EFNFHMFKCPJ EPHJHFBHEJD)
	{
		APBKEOIENCE = EPHJHFBHEJD;
	}

	public bool DMHGNMMOILF(out LFFFNDMKMHG DMLAAAJAFLL)
	{
		DMLAAAJAFLL = CPBCCELOMJJ;
		return DMLAAAJAFLL != null;
	}
}
