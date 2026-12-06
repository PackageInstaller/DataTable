using System.ComponentModel;

namespace GF.DarKov.ECS;

[DisplayName("DarKovTimeline-创建特效")]
public class ESEffectAsset : DarKovPlayableAssetBase<ESEffectTask>
{
	public uint EffectId;

	public override string ClipName => "创建特效";

	public override string NDOOMPLEEBK()
	{
		return $"{EffectId}";
	}
}
