namespace Lens.Framework.Avatar;

public abstract class AvatarEffectProperty<T> : EffectPropertyNodeBase<T, AvatarEffectConst.AvatarProperty, AvatarEffectConst.Sign, AvatarEffectConst.Priory, EffectAgent>, IAvatarEffectProperty, IEffectPropertyNode<AvatarEffectConst.AvatarProperty, AvatarEffectConst.Sign, AvatarEffectConst.Priory, EffectAgent>
{
	protected override int GetPriorityValue(AvatarEffectConst.Priory priority)
	{
		return (int)priority;
	}

	protected override bool CanApplyTo(EffectAgent effectAgent)
	{
		return effectAgent != null;
	}

	protected sealed override void ApplyToTarget(EffectAgent effectAgent, T value)
	{
		ApplyToEffect(effectAgent, value);
	}

	protected abstract void ApplyToEffect(EffectAgent effectAgent, T value);
}
