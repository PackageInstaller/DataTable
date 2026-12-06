using System.Runtime.CompilerServices;

internal sealed class PJDONNPMDHF
{
	[CompilerGenerated]
	private readonly long GBJCJJHLJLN__BackingField;

	[CompilerGenerated]
	private readonly NDMOAIAPAIC LOKGHCGLBJH__BackingField;

	[CompilerGenerated]
	private readonly KMFPCHDNGGL GKDMMKGKKDG__BackingField;

	[CompilerGenerated]
	private readonly int FAHCDBAJIBB__BackingField;

	[CompilerGenerated]
	private readonly long GFOKNNEIBLO__BackingField;

	[CompilerGenerated]
	private readonly HFBEGANMDIB FJMEDNDLAJE__BackingField;

	public long FELIKKDCHBJ
	{
		[CompilerGenerated]
		get
		{
			return GBJCJJHLJLN__BackingField;
		}
	}

	public NDMOAIAPAIC MKFKIGOPDGB
	{
		[CompilerGenerated]
		get
		{
			return LOKGHCGLBJH__BackingField;
		}
	}

	public KMFPCHDNGGL BHHGAOODPKH
	{
		[CompilerGenerated]
		get
		{
			return GKDMMKGKKDG__BackingField;
		}
	}

	public int KFBBKDNAHNC
	{
		[CompilerGenerated]
		get
		{
			return FAHCDBAJIBB__BackingField;
		}
	}

	public long BENPOBAJKBM
	{
		[CompilerGenerated]
		get
		{
			return GFOKNNEIBLO__BackingField;
		}
	}

	public HFBEGANMDIB PBPJODECFFO
	{
		[CompilerGenerated]
		get
		{
			return FJMEDNDLAJE__BackingField;
		}
	}

	public bool KOLKCOJPDDG
	{
		get
		{
			if (MKFKIGOPDGB != NDMOAIAPAIC.SyncApplied && MKFKIGOPDGB != NDMOAIAPAIC.ServerRejected && MKFKIGOPDGB != NDMOAIAPAIC.DispatchRejected && MKFKIGOPDGB != NDMOAIAPAIC.TimedOut)
			{
				return MKFKIGOPDGB == NDMOAIAPAIC.ContextInvalidated;
			}
			return true;
		}
	}

	public PJDONNPMDHF(long LPOHIHMLBPO, NDMOAIAPAIC FGFDEEDIBAO, KMFPCHDNGGL EKKHGACDHMG, int JENJHNLHGFO, long GNKHJDPMKDF = 0L, HFBEGANMDIB KJKNNLJPJHC = HFBEGANMDIB.None)
	{
		GBJCJJHLJLN__BackingField = LPOHIHMLBPO;
		LOKGHCGLBJH__BackingField = FGFDEEDIBAO;
		GKDMMKGKKDG__BackingField = EKKHGACDHMG;
		FAHCDBAJIBB__BackingField = JENJHNLHGFO;
		GFOKNNEIBLO__BackingField = GNKHJDPMKDF;
		FJMEDNDLAJE__BackingField = KJKNNLJPJHC;
	}
}
