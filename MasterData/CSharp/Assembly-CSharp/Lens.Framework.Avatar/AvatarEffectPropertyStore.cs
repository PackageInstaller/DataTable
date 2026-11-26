namespace Lens.Framework.Avatar;

public sealed class AvatarEffectPropertyStore : EffectPropertyStore<AvatarEffectConst.AvatarProperty, AvatarEffectConst.Sign, AvatarEffectConst.Priory, EffectAgent, IAvatarEffectProperty, AvatarEffectConst.PropertyStoreConfig>
{
	public AvatarEffectPropertyStore()
		: base(default(AvatarEffectConst.PropertyStoreConfig))
	{
	}
}
