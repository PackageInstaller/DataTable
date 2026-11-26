using Lens.Gameplay.Managers;

namespace Lens.Framework.Avatar;

public class EffectPause : EffectProperty<bool>
{
	public override EffectConst.EffectProperty propertyKey => EffectConst.EffectProperty.Pause;

	protected override bool ResolveFinal(EnumSetter<bool, EffectConst.Sign> setter)
	{
		return setter.ResolveBoolTruePreferredFinal(GetDefault());
	}

	protected override bool GetDefault(bool useOriginDefault = false)
	{
		return false;
	}

	protected override void ApplyToEffect(IEffectAgentDriver effect, bool value)
	{
		effect.SetPause(value);
	}
}
