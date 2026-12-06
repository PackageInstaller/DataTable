using System.ComponentModel;

namespace GF.DarKov.ECS;

[DisplayName("DarKov技能-注入技能结果")]
public class DarKovSkillResultAsset : DarKovPlayableAssetBase<DarKovSkillResultTask>
{
	public HIJEKOINHIL TargetType;

	public uint ResultId;

	public override string ClipName => "注入技能结果";

	public override string NDOOMPLEEBK()
	{
		return $"{ResultId},{(int)TargetType}";
	}
}
