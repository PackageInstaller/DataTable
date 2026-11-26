using System.Collections.Generic;
using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public abstract class PetResponseConditionhBase : IClass
{
	protected EntityHandle m_petEntityHandle;

	protected PetEntity m_petEntity => m_petEntityHandle.GetEntity<PetEntity>();

	public uint objIndex { get; set; }

	public int version { get; set; }

	public virtual void OnReset()
	{
	}

	public void SetPet(EntityHandle petEntity)
	{
		m_petEntityHandle = petEntity;
	}

	public virtual bool CheckCondition(PetResponseConditionArgs args, out SkillProperty.Skill skill, out int eventTag)
	{
		skill = null;
		eventTag = -1;
		if (!m_petEntity.IsValid())
		{
			return false;
		}
		if (m_petEntity.data.entityType == EEntityType.Mount)
		{
			return false;
		}
		if (m_petEntity.data.aliveState != EEntityAliveState.Alive)
		{
			return false;
		}
		if (!m_petEntity.data.IsPresent())
		{
			return false;
		}
		HeroEntity heroEntity = m_petEntity.data.heroEntity?.GetEntity<HeroEntity>();
		if (heroEntity == null || !heroEntity.IsValid())
		{
			return false;
		}
		int curSkillSlot = m_petEntity.data.skillSyncInfo.curSkillSlot;
		if (curSkillSlot == 206 || curSkillSlot == 601 || curSkillSlot == 501 || curSkillSlot == 205)
		{
			return false;
		}
		EntityHandle controllingHeroEntity = EntityManager.ControllingHeroEntity;
		if (controllingHeroEntity == null || !controllingHeroEntity.IsValid())
		{
			return false;
		}
		if (heroEntity.data.entityId != controllingHeroEntity.entity.data.entityId)
		{
			return false;
		}
		return OnCheckCondition(args, out skill, out eventTag);
	}

	protected abstract bool OnCheckCondition(PetResponseConditionArgs args, out SkillProperty.Skill skill, out int eventTag);

	protected SkillProperty.Skill GetSkillByHeroSkillEvent(int eventId)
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
			if (skill != null && !(skill.config == null) && !skill.config.GetPetSkillLogicTag().ContainsKey(-1) && skill.config.GetPetSkillLogicTag().ContainsKey(eventId) && slotBySkillID < num && skill.coolDown.Ready() && m_petEntity.data.skillSyncInfo.curSkillId != skill.id)
			{
				result = skill;
				num = slotBySkillID;
			}
		}
		return result;
	}

	public virtual void Update()
	{
	}
}
