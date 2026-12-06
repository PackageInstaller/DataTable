using System.Runtime.CompilerServices;

internal sealed class MKFAADNDJKO
{
	[CompilerGenerated]
	private uint EEHILFMHHOH__BackingField;

	[CompilerGenerated]
	private string OOKBHNHKFFN__BackingField;

	[CompilerGenerated]
	private string AKBPHCOIBOC__BackingField;

	[CompilerGenerated]
	private HFHOINHBGLN NIEMPEOGNNJ__BackingField;

	private readonly string FILJAAMGLLN;

	public uint BJHIGAPDGBP
	{
		[CompilerGenerated]
		get
		{
			return EEHILFMHHOH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			EEHILFMHHOH__BackingField = value;
		}
	}

	public string MOLMKCBPIAH
	{
		[CompilerGenerated]
		get
		{
			return OOKBHNHKFFN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OOKBHNHKFFN__BackingField = value;
		}
	}

	public string FIEBNBKOBBP
	{
		[CompilerGenerated]
		get
		{
			return AKBPHCOIBOC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			AKBPHCOIBOC__BackingField = value;
		}
	}

	public HFHOINHBGLN NGIPKCINNBP
	{
		[CompilerGenerated]
		get
		{
			return NIEMPEOGNNJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NIEMPEOGNNJ__BackingField = value;
		}
	}

	public string AJNEJGFMAND
	{
		get
		{
			if (NGIPKCINNBP != null)
			{
				return GAOMGEGODCM(BJHIGAPDGBP, NGIPKCINNBP.PAHHECFAHGK(), FIEBNBKOBBP);
			}
			return FILJAAMGLLN;
		}
	}

	private static string GAOMGEGODCM(uint IHCHOJFOAAJ, string LOFOELMBDBM, string INCLEPFLHKN)
	{
		if (IHCHOJFOAAJ != 0)
		{
			return $"{IHCHOJFOAAJ} {LOFOELMBDBM} {INCLEPFLHKN}";
		}
		return LOFOELMBDBM + " " + INCLEPFLHKN;
	}

	public MKFAADNDJKO(uint IHCHOJFOAAJ, string LOFOELMBDBM, string INCLEPFLHKN, HFHOINHBGLN KOOMMMPHJHB = null)
	{
		BJHIGAPDGBP = IHCHOJFOAAJ;
		MOLMKCBPIAH = LOFOELMBDBM;
		FIEBNBKOBBP = INCLEPFLHKN;
		NGIPKCINNBP = KOOMMMPHJHB;
		FILJAAMGLLN = GAOMGEGODCM(IHCHOJFOAAJ, LOFOELMBDBM, INCLEPFLHKN);
	}
}
