using System.Runtime.CompilerServices;

public class PBPJMBBPAPM : HCJBDCOCNMO
{
	[CompilerGenerated]
	private uint NLKFMKKFOJC__BackingField;

	[CompilerGenerated]
	private MKHLBGPDBIJ PHCBMPKLAAM__BackingField;

	public uint MGGDMKMDIJE
	{
		[CompilerGenerated]
		get
		{
			return NLKFMKKFOJC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NLKFMKKFOJC__BackingField = value;
		}
	}

	public MKHLBGPDBIJ LGDMANAOKBA
	{
		[CompilerGenerated]
		get
		{
			return PHCBMPKLAAM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PHCBMPKLAAM__BackingField = value;
		}
	}

	public override void MHNDHHHNDFB(string[] AGPGLEMOGIM, int BELBFACBIAH)
	{
		base.MHNDHHHNDFB(AGPGLEMOGIM, BELBFACBIAH);
		int result2;
		if (uint.TryParse(AGPGLEMOGIM[1], out var result))
		{
			MGGDMKMDIJE = result;
		}
		else if (int.TryParse(AGPGLEMOGIM[1], out result2))
		{
			MGGDMKMDIJE = (uint)result2;
		}
		LGDMANAOKBA = AGPGLEMOGIM[2].CDDOOMEOCPC<MKHLBGPDBIJ>();
	}

	public PBPJMBBPAPM()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
	}
}
