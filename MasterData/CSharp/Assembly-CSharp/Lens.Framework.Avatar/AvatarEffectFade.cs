using Lens.Gameplay.Managers;

namespace Lens.Framework.Avatar;

public class AvatarEffectFade : AvatarEffectProperty<float>
{
	public override AvatarEffectConst.AvatarProperty propertyKey => AvatarEffectConst.AvatarProperty.Alpha;

	protected override bool CanApplyTo(EffectAgent effectAgent)
	{
		if (base.CanApplyTo(effectAgent))
		{
			return !effectAgent.ignoreAvatarFade;
		}
		return false;
	}

	protected override float ResolveFinal(EnumSetter<float, AvatarEffectConst.Sign> setter)
	{
		return setter.ResolveFloatMultiplyFinal(GetDefault());
	}

	protected override float GetDefault(bool useOriginDefault = false)
	{
		return 1f;
	}

	protected override void ApplyToEffect(EffectAgent effectAgent, float value)
	{
		effectAgent.SetAlpha(value, EffectConst.Sign.AvatarEffect);
	}
}
