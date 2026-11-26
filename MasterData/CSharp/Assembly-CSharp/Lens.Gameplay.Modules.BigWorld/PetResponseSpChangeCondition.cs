using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld;

public class PetResponseSpChangeCondition : PetResponseConditionhBase
{
	public const int petSkillTagSp = 150;

	protected override bool OnCheckCondition(PetResponseConditionArgs args, out SkillProperty.Skill skill, out int eventTag)
	{
		if (!(args is PetResponseSpChangeConditionArgs))
		{
			skill = null;
			eventTag = -2;
			return false;
		}
		skill = GetSkill();
		if (skill != null)
		{
			eventTag = 150;
			return true;
		}
		skill = null;
		eventTag = -2;
		return false;
	}

	protected SkillProperty.Skill GetSkill()
	{
		SkillProperty.Skill result = null;
		List<SkillProperty.Skill> skills = m_petEntity.data.skillProperty.skills;
		if (skills == null || skills.Count == 0)
		{
			return result;
		}
		int num = int.MaxValue;
		for (int i = 0; i < skills.Count; i++)
		{
			SkillProperty.Skill skill = skills.get_Item(i);
			int slotBySkillID = m_petEntity.data.skillProperty.GetSlotBySkillID(skill.id);
			if (skill != null && !(skill.config == null) && !skill.config.GetPetSkillLogicTag().ContainsKey(-1) && skill.config.GetPetSkillLogicTag().ContainsKey(150) && slotBySkillID < num && skill.coolDown.Ready() && m_petEntity.data.skillSyncInfo.curSkillId != skill.id && skill.petResponseSp >= skill.config.GetPetSkillLogicTag().get_Item(150))
			{
				result = skill;
				num = slotBySkillID;
			}
		}
		return result;
	}
}
