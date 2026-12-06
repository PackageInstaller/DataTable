using System.Runtime.CompilerServices;

public class JEJFDBGEPFP : HCJBDCOCNMO
{
	public enum LHBBFINHLJI
	{
		Clockwise = 1,
		Anticlockwise,
		Random
	}

	public enum CKJDBFBMLHE
	{
		Random = -1,
		Turn90 = 1,
		Turn180 = 2,
		Turn270 = 3
	}

	[CompilerGenerated]
	private LHBBFINHLJI FLBFEFNMFEK__BackingField;

	[CompilerGenerated]
	private CKJDBFBMLHE DCLJNJLPNEB__BackingField;

	public LHBBFINHLJI DCLAJKEOCMC
	{
		[CompilerGenerated]
		get
		{
			return FLBFEFNMFEK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FLBFEFNMFEK__BackingField = value;
		}
	}

	public CKJDBFBMLHE IONGNCKDGBP
	{
		[CompilerGenerated]
		get
		{
			return DCLJNJLPNEB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DCLJNJLPNEB__BackingField = value;
		}
	}

	public JEJFDBGEPFP()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	public override void MHNDHHHNDFB(string[] AGPGLEMOGIM, int BELBFACBIAH)
	{
		base.MHNDHHHNDFB(AGPGLEMOGIM, BELBFACBIAH);
		DCLAJKEOCMC = AGPGLEMOGIM[1].CDDOOMEOCPC<LHBBFINHLJI>();
		IONGNCKDGBP = AGPGLEMOGIM[2].CDDOOMEOCPC<CKJDBFBMLHE>();
	}
}
