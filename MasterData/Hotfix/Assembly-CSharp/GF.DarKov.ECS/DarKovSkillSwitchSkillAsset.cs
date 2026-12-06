using System.ComponentModel;

namespace GF.DarKov.ECS;

[DisplayName("DarKov技能-切换技能")]
public class DarKovSkillSwitchSkillAsset : DarKovPlayableAssetBase<DarKovSkillSwitchSkillTask>
{
	public uint RelateSkillId;

	public uint TriggerId;

	public bool TriggerOnEnd;

	public override string ClipName => "切换技能";

	public override string NDOOMPLEEBK()
	{
		return $"{RelateSkillId},{TriggerId},{(TriggerOnEnd ? 1 : 0)}";
	}
}
