using Lens.Gameplay.Managers;

namespace Lens.Framework.Avatar;

public class EffectShow : EffectProperty<bool>
{
	public override EffectConst.EffectProperty propertyKey => EffectConst.EffectProperty.Show;

	protected override bool ResolveFinal(EnumSetter<bool, EffectConst.Sign> setter)
	{
		return setter.ResolveBoolFalsePreferredFinal(GetDefault());
	}

	protected override bool GetDefault(bool useOriginDefault = false)
	{
		return true;
	}

	protected override void ApplyToEffect(IEffectAgentDriver effect, bool value)
	{
		effect.SetEffectShow(value);
	}
}
