using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class PetResponsePeopertyChangeCondition : PetResponseConditionhBase
{
	public const int petSkillTagHp = 200;

	protected override bool OnCheckCondition(PetResponseConditionArgs args, out SkillProperty.Skill skill, out int eventId)
	{
		skill = null;
		eventId = 200;
		HeroEntity entity = m_petEntity.data.heroEntity.GetEntity<HeroEntity>();
		float hp = entity.data.aliveProperty.hp;
		float maxHp = entity.data.aliveProperty.maxHp;
		int petReponseSkillHpPer = BattleConfigManager.Data.petReponseSkillHpPer;
		if (Mathf.FloorToInt(hp / maxHp * 100f) < petReponseSkillHpPer)
		{
			skill = GetSkillByHeroSkillEvent(eventId);
		}
		return skill != null;
	}
}
