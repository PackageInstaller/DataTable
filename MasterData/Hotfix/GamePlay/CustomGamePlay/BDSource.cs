namespace CustomGamePlay;

public struct BDSource
{
	public uint BDSourceId;

	public EBDSourceType SourceType;

	public EPassiveGroupSource PassiveSourceType;

	public bool IsEmpty()
	{
		return BDSourceId == 0;
	}

	public bool IsFromStore()
	{
		return PassiveSourceType == EPassiveGroupSource.Store;
	}

	public bool IsFromInteract()
	{
		return PassiveSourceType == EPassiveGroupSource.Interact;
	}

	public bool IsAbility()
	{
		return SourceType == EBDSourceType.Ability;
	}

	public static BDSource GetPassiveSource(uint bdSourceId)
	{
		return new BDSource
		{
			BDSourceId = bdSourceId,
			SourceType = EBDSourceType.PassiveGroup,
			PassiveSourceType = EPassiveGroupSource.Default
		};
	}

	public static BDSource GetPassiveSource(uint bdSourceId, EPassiveGroupSource passiveSourceType)
	{
		return new BDSource
		{
			BDSourceId = bdSourceId,
			SourceType = EBDSourceType.PassiveGroup,
			PassiveSourceType = passiveSourceType
		};
	}

	public static BDSource GetAbilitySource(uint bdSourceId)
	{
		return new BDSource
		{
			BDSourceId = bdSourceId,
			SourceType = EBDSourceType.Ability
		};
	}

	public bool Equals(BDSource other)
	{
		if (BDSourceId == other.BDSourceId)
		{
			return SourceType == other.SourceType;
		}
		return false;
	}

	public string GetDebugString()
	{
		return $"[BDSource]{SourceType}-{BDSourceId}-{PassiveSourceType}";
	}
}
