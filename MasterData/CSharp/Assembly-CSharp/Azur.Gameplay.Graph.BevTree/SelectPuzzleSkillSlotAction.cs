using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.BevTree;

[Name("根据解谜目标选择对应技能槽位", 0)]
[Description("根据解谜目标选择对应技能槽位")]
public class SelectPuzzleSkillSlotAction : CommonOneBaseAction
{
	[Name("解谜目标", 0)]
	[BlackboardOnly]
	public BBParameter<EntityWrap> puzzleTarget;

	[Name("槽位列表", 0)]
	public List<int> slotList;

	[Name("施法距离列表", 0)]
	public List<BBParameter<float>> lengthList;

	[Name("匹配的槽位结果", 0)]
	[BlackboardOnly]
	public BBParameter<int> resultSlot;

	[Name("匹配的施法距离结果", 0)]
	[BlackboardOnly]
	public BBParameter<float> resultLength;

	protected override bool OnPlay()
	{
		if (puzzleTarget.value.entity == null || slotList == null || slotList.Count == 0 || lengthList == null || lengthList.Count == 0 || slotList.Count != lengthList.Count)
		{
			return false;
		}
		if (!(puzzleTarget.value.entity.entity is AliveEntity aliveEntity))
		{
			return false;
		}
		ElementProperty elementProperty = aliveEntity.data.elementProperty;
		for (int i = 0; i < slotList.Count; i++)
		{
			int num = slotList.get_Item(i);
			SkillProperty.Skill skillBySlot = entity.GetEntity<AliveEntity>().data.skillProperty.GetSkillBySlot(num);
			if (skillBySlot == null || skillBySlot.config == null)
			{
				continue;
			}
			List<int> skillTag = skillBySlot.config.GetSkillTag();
			for (int j = 0; j < skillTag.Count; j++)
			{
				int damageElementalType = skillTag.get_Item(j) - 100;
				if (elementProperty.HasTargetElementType((EDamageElementalType)damageElementalType))
				{
					resultSlot.value = num;
					resultLength.value = lengthList.get_Item(i).value;
					return true;
				}
			}
		}
		resultSlot.value = slotList.get_Item(0);
		resultLength.value = lengthList.get_Item(0).value;
		return true;
	}
}
