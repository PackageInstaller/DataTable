using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Entity/技能")]
[Name("目标Entity正在施放技能", 0)]
[Description("检查单位是否在施放技能，仅在技能期间返回成功")]
public class CheckDoesEntityCastingSkill : ConditionTask
{
	public enum CheckType
	{
		[InspectorName("任意技能")]
		AnySkill,
		[InspectorName("指定技能槽位")]
		SpecificSkillInSlot,
		[InspectorName("指定技能Tag")]
		SpecificSkillTag
	}

	[BlackboardOnly]
	[RequiredField]
	[Name("目标Entity", 0)]
	public BBParameter<EntityWrap> targetEntity;

	[Name("检查技能类型", 0)]
	public CheckType checkType;

	[Name("判断普攻打断", 0)]
	public bool isNormalAttackInterrupt;

	[ShowIf("checkType", 1, false)]
	public BBParameter<int> skillSlot;

	[ShowIf("checkType", 2, false)]
	public BBParameter<ESkillTagType> skillTag;

	protected override string info => checkType switch
	{
		CheckType.AnySkill => $"[{targetEntity}]正在施放任意技能", 
		CheckType.SpecificSkillInSlot => $"[{targetEntity}]正在施放技能[{skillSlot}]", 
		CheckType.SpecificSkillTag => $"[{targetEntity}]正在施放技能[{skillTag}]", 
		_ => "尚未选择技能检查类型", 
	};

	protected override bool OnCheck()
	{
		if (!(targetEntity.value.entity?.entity is AliveEntity aliveEntity))
		{
			return false;
		}
		switch (checkType)
		{
		case CheckType.AnySkill:
			return aliveEntity.data.skillSyncInfo.curSkillId > 0;
		case CheckType.SpecificSkillInSlot:
		{
			int curSkillId2 = aliveEntity.data.skillSyncInfo.curSkillId;
			if (curSkillId2 > 0)
			{
				SkillProperty.Skill skillBySlot = aliveEntity.data.skillProperty.GetSkillBySlot(skillSlot.value);
				if (curSkillId2 == skillBySlot.id)
				{
					if (isNormalAttackInterrupt)
					{
						return !aliveEntity.data.skillSyncInfo.IsNormalAttackInterrupt;
					}
					return true;
				}
				return false;
			}
			return false;
		}
		case CheckType.SpecificSkillTag:
		{
			int curSkillId = aliveEntity.data.skillSyncInfo.curSkillId;
			if (curSkillId > 0)
			{
				return TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetData(curSkillId).GetSkillTag().Contains((int)skillTag.value);
			}
			return false;
		}
		default:
			return false;
		}
	}
}
