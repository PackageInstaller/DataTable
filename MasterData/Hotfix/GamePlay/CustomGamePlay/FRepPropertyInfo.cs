using cfg.common;

namespace CustomGamePlay;

public struct FRepPropertyInfo
{
	public EPropertyEnum PropertyEnum;

	public float CurrentValue;

	public uint OwnerEntityId;

	public FRepPropertyInfo()
	{
		PropertyEnum = EPropertyEnum.None;
		CurrentValue = 0f;
		OwnerEntityId = 0u;
	}

	public FRepPropertyInfo(EPropertyEnum propertyEnum, float value)
	{
		PropertyEnum = propertyEnum;
		CurrentValue = value;
		OwnerEntityId = 0u;
	}
}
