using Lens.Gameplay.Managers;

namespace Lens.Framework.Avatar;

public interface EffectProperty : IEffectPropertyNode<EffectConst.EffectProperty, EffectConst.Sign, EffectConst.Priory, IEffectAgentDriver>
{
	void Copy2(EffectAgent agent);

	ISetter DebugGetSetter();
}
public abstract class EffectProperty<T> : EffectPropertyNodeBase<T, EffectConst.EffectProperty, EffectConst.Sign, EffectConst.Priory, IEffectAgentDriver>, EffectProperty, IEffectPropertyNode<EffectConst.EffectProperty, EffectConst.Sign, EffectConst.Priory, IEffectAgentDriver>
{
	public void Copy2(EffectAgent agent)
	{
		EnumSetter<T, EffectConst.Sign> setter = GetSetter();
		if (setter.hasValue)
		{
			if (setter.isValid)
			{
				agent.SetEffectProperty(propertyKey, setter.value, setter.layer, (EffectConst.Priory)setter.priority);
			}
			foreach (SetterData<T, EffectConst.Sign> conflict in setter.conflicts)
			{
				agent.SetEffectProperty(propertyKey, conflict.value, conflict.layer, (EffectConst.Priory)conflict.priority);
			}
		}
	}

	public ISetter DebugGetSetter()
	{
		return GetSetter();
	}

	protected override int GetPriorityValue(EffectConst.Priory priority)
	{
		return (int)priority;
	}

	protected sealed override void ApplyToTarget(IEffectAgentDriver effect, T value)
	{
		ApplyToEffect(effect, value);
	}

	protected abstract void ApplyToEffect(IEffectAgentDriver effect, T value);
}
