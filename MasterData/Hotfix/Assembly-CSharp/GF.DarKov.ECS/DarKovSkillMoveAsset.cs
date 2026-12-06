using System.ComponentModel;

namespace GF.DarKov.ECS;

[DisplayName("DarKov技能-位移")]
public class DarKovSkillMoveAsset : DarKovPlayableAssetBase<DarKovSkillMoveTask>
{
	public float Speed;

	public LCIBJCCBOGH MoveType;

	public override string ClipName => "位移";

	public override string NDOOMPLEEBK()
	{
		return $"{(int)(Speed * 100f)},{(int)MoveType}";
	}
}
