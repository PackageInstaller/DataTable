using System.ComponentModel;

namespace GF.DarKov.ECS;

[DisplayName("DarKov技能-创建技能特效")]
public class DarKovSkillEffectAsset : DarKovPlayableAssetBase<DarKovSkillEffectTask>
{
	public HIJEKOINHIL TargetType;

	public uint EffectId;

	public EJEILNKLEGM EffectPlayType;

	public bool ScaleWithRange;

	public override string ClipName => "创建技能特效";

	public override string NDOOMPLEEBK()
	{
		return $"{EffectId},{(int)TargetType},{(int)EffectPlayType},{(ScaleWithRange ? 1 : 0)}";
	}
}
