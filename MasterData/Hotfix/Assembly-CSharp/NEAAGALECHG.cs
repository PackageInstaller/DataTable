using System.Runtime.CompilerServices;
using GF2.FixedMath;

public readonly struct NEAAGALECHG
{
	[CompilerGenerated]
	private readonly AHENNGEPPEJ BPIDOPKGMCK__BackingField;

	[CompilerGenerated]
	private readonly uint FFLLOJAGBFA__BackingField;

	[CompilerGenerated]
	private readonly fixV3 EKEELAFAIHB__BackingField;

	public AHENNGEPPEJ BFPDEPBEOAK
	{
		[CompilerGenerated]
		get
		{
			return BPIDOPKGMCK__BackingField;
		}
	}

	public uint EAAJCAGDKEI
	{
		[CompilerGenerated]
		get
		{
			return FFLLOJAGBFA__BackingField;
		}
	}

	public fixV3 BMPKMJAHGJB
	{
		[CompilerGenerated]
		get
		{
			return EKEELAFAIHB__BackingField;
		}
	}

	public bool FLLNDMIMMII
	{
		get
		{
			if (BFPDEPBEOAK == AHENNGEPPEJ.LiveEntity)
			{
				return EAAJCAGDKEI != 0;
			}
			return false;
		}
	}

	public bool PFOLMIGKEDF => BFPDEPBEOAK == AHENNGEPPEJ.FrozenPosition;

	public NEAAGALECHG(AHENNGEPPEJ GDOKHMHOCKH, uint ILDCIGJCOKA, fixV3 OPADFCOKLIM)
	{
		BPIDOPKGMCK__BackingField = GDOKHMHOCKH;
		FFLLOJAGBFA__BackingField = ILDCIGJCOKA;
		EKEELAFAIHB__BackingField = OPADFCOKLIM;
	}
}
