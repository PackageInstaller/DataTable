namespace CustomGamePlay;

public interface IShaderEffectAbilityHolder
{
	uint OuterSetShaderEffectAbility(TimelineShaderEffectDurationEventParam param);

	void AddRemovalShaderEffectAbility(uint effectHandleID);
}
