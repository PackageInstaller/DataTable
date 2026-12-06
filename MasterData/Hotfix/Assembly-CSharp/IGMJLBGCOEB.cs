using System;
using System.Runtime.CompilerServices;

public sealed class IGMJLBGCOEB : MHENBDMLMAE
{
	[CompilerGenerated]
	private long CDGHBHEHFJB__BackingField;

	public long LFBGOBBCKDE
	{
		[CompilerGenerated]
		get
		{
			return CDGHBHEHFJB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CDGHBHEHFJB__BackingField = value;
		}
	}

	public static IGMJLBGCOEB CPHAJOBJLKL(long JKGKBGCPPDN)
	{
		if (JKGKBGCPPDN < 0)
		{
			throw new Exception("Length is invalid.");
		}
		IGMJLBGCOEB iGMJLBGCOEB = global::CBJBMMNFNCJ<IGMJLBGCOEB>.BPNNBLKPKGL();
		iGMJLBGCOEB.LFBGOBBCKDE = JKGKBGCPPDN;
		return iGMJLBGCOEB;
	}

	public void Clear()
	{
		LFBGOBBCKDE = 0L;
	}

	public IGMJLBGCOEB()
	{
		LFBGOBBCKDE = 0L;
	}
}
