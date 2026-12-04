using cfg.common;

namespace CustomGamePlay;

public struct BodyPartStruct(EPropertyEnum hurtRateProperty, EPropertyEnum healthProperty, EPropertyEnum maxHealthProperty)
{
	public EPropertyEnum HurtRateProperty = hurtRateProperty;

	public EPropertyEnum HealthProperty = healthProperty;

	public EPropertyEnum MaxHealthProperty = maxHealthProperty;
}
