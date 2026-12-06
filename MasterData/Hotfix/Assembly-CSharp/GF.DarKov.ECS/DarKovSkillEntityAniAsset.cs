using System.ComponentModel;

namespace GF.DarKov.ECS;

[DisplayName("DarKov技能-播放动画")]
public class DarKovSkillEntityAniAsset : DarKovPlayableAssetBase<DarKovSkillEntityAniTask>
{
	public bool IsBySkillType = true;

	public NLAHACDPEJB DarKovSkillAniType;

	public string SkillAniClipPath;

	public override string ClipName => "播放动画";

	public override string NDOOMPLEEBK()
	{
		return $"{(int)DarKovSkillAniType},{SkillAniClipPath}";
	}
}
