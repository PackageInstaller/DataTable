using System.ComponentModel;

namespace GF.DarKov.ECS;

[DisplayName("DarKov技能-前摇")]
public class DarKovSkillWindUpAsset : DarKovPlayableAssetBase<DarKovSkillWindUpTask>
{
	public override string ClipName => "技能前摇";

	public override string NDOOMPLEEBK()
	{
		return "";
	}
}
