namespace Lens.Framework.Avatar;

public sealed class EffectAgentPropertyStore : EffectPropertyStore<EffectConst.EffectProperty, EffectConst.Sign, EffectConst.Priory, IEffectAgentDriver, EffectProperty, EffectConst.PropertyStoreConfig>
{
	public EffectAgentPropertyStore()
		: base(default(EffectConst.PropertyStoreConfig))
	{
	}
}
