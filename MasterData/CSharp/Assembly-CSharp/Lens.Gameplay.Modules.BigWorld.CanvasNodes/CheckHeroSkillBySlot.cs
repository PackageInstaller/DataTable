using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("KiBo")]
[Description("检测特定槽位技能的ID是否和指定的技能ID一致，返回true/false;参数：槽位，要对比的技能ID")]
[Name("对比技能", 0)]
public class CheckHeroSkillBySlot : ConditionTask
{
	[Name("技能槽位", 0)]
	public BBParameter<int> skillSlot;

	[Name("技能ID", 0)]
	public BBParameter<int> skillId;

	protected override bool OnCheck()
	{
		if (entity != null && entity.IsValid())
		{
			SkillProperty.Skill skillBySlot = entity.GetEntity<AliveEntity>().data.skillProperty.GetSkillBySlot(skillSlot.value);
			if (skillBySlot == null)
			{
				return false;
			}
			if (skillBySlot.id == skillId.value)
			{
				return true;
			}
		}
		return false;
	}
}
