using System.Runtime.CompilerServices;

internal readonly struct EFLAOGDCAFB
{
	[CompilerGenerated]
	private readonly OIHHGKKOHJB ONMIBHLGKEH__BackingField;

	[CompilerGenerated]
	private readonly AJJHPCKPHJO ENINHFLLNJM__BackingField;

	[CompilerGenerated]
	private readonly PJGJFGLPGBP AMHOFFJIGEI__BackingField;

	[CompilerGenerated]
	private readonly AEEJGAHDLDJ INNDNPJELAF__BackingField;

	public OIHHGKKOHJB HPJHGCMDJAB
	{
		[CompilerGenerated]
		get
		{
			return ONMIBHLGKEH__BackingField;
		}
	}

	public AJJHPCKPHJO MGBMEOHNEEK
	{
		[CompilerGenerated]
		get
		{
			return ENINHFLLNJM__BackingField;
		}
	}

	public PJGJFGLPGBP KDCLMONKAND
	{
		[CompilerGenerated]
		get
		{
			return AMHOFFJIGEI__BackingField;
		}
	}

	public AEEJGAHDLDJ MBMIALKNAIK
	{
		[CompilerGenerated]
		get
		{
			return INNDNPJELAF__BackingField;
		}
	}

	public static EFLAOGDCAFB KODJBHJJPDI => new EFLAOGDCAFB(OIHHGKKOHJB.NotHandled, default, default);

	public static EFLAOGDCAFB JPOKPDJPPDK => new EFLAOGDCAFB(OIHHGKKOHJB.Rejected, default, default);

	public static EFLAOGDCAFB AFHGOCJNEOO => new EFLAOGDCAFB(OIHHGKKOHJB.LocalCompleted, default, default);

	public static EFLAOGDCAFB PBEMJPCJMOD(AEEJGAHDLDJ AAPIANLGOFJ)
	{
		return new EFLAOGDCAFB(OIHHGKKOHJB.Rejected, default, default, AAPIANLGOFJ);
	}

	public static EFLAOGDCAFB KEDKDBNFCJF(AJJHPCKPHJO NJLELAOLJLP, PJGJFGLPGBP FLJLLILPOHI)
	{
		return new EFLAOGDCAFB(OIHHGKKOHJB.ForwardBagAction, NJLELAOLJLP, FLJLLILPOHI);
	}

	private EFLAOGDCAFB(OIHHGKKOHJB KAAFGNGLFGL, AJJHPCKPHJO MDDCONIIPDP, PJGJFGLPGBP BKEJBJPMCLN, AEEJGAHDLDJ AAPIANLGOFJ = AEEJGAHDLDJ.None)
	{
		ONMIBHLGKEH__BackingField = KAAFGNGLFGL;
		ENINHFLLNJM__BackingField = MDDCONIIPDP;
		AMHOFFJIGEI__BackingField = BKEJBJPMCLN;
		INNDNPJELAF__BackingField = AAPIANLGOFJ;
	}
}
