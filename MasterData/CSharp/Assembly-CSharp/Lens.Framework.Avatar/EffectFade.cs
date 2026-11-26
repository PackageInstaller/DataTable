using Lens.Gameplay.Managers;

namespace Lens.Framework.Avatar;

public class EffectFade : EffectProperty<float>
{
	public override EffectConst.EffectProperty propertyKey => EffectConst.EffectProperty.Alpha;

	protected override float ResolveFinal(EnumSetter<float, EffectConst.Sign> setter)
	{
		return setter.ResolveFloatMultiplyFinal(GetDefault());
	}

	protected override float GetDefault(bool useOriginDefault = false)
	{
		return 1f;
	}

	protected override void ApplyToEffect(IEffectAgentDriver effect, float value)
	{
		effect.SetFade(value);
	}
}
