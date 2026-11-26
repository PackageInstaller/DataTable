using System;
using System.Collections.Generic;
using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class SkillValidityConditionArrayObject : IClass
{
	protected Dictionary<ESkillValidityConditionType, SkillValidityConditionBaseObject> m_conditions = new Dictionary<ESkillValidityConditionType, SkillValidityConditionBaseObject>();

	public Action onConditionCallBack;

	protected int m_castCount;

	protected EntityHandle m_entity;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public bool exected { get; private set; }

	public void SetExected(bool _exected)
	{
		exected = _exected;
	}

	public void OnReset()
	{
		foreach (SkillValidityConditionBaseObject value in m_conditions.Values)
		{
			ClassManager.Free(value);
		}
		exected = false;
		m_conditions.Clear();
	}

	public void SetEntity(EntityHandle aliveEntity)
	{
		m_entity = aliveEntity;
	}

	public void Init(List<int> conditionTypes)
	{
		for (int i = 0; i < conditionTypes.Count; i++)
		{
			SkillValidityConditionBaseObject skillValidityConditionObject = GetSkillValidityConditionObject();
			if (skillValidityConditionObject != null)
			{
				ESkillValidityConditionType eSkillValidityConditionType = (ESkillValidityConditionType)conditionTypes.get_Item(i);
				skillValidityConditionObject.SetAliveEntity(m_entity);
				skillValidityConditionObject.SetSkillValidityConditionType(eSkillValidityConditionType);
				m_conditions.Add(eSkillValidityConditionType, skillValidityConditionObject);
			}
		}
	}

	public bool CheckCondition()
	{
		if (m_conditions.Count == 0)
		{
			return false;
		}
		foreach (SkillValidityConditionBaseObject value in m_conditions.Values)
		{
			if (!value.ChecklValidityCondition())
			{
				return false;
			}
		}
		return true;
	}

	protected SkillValidityConditionBaseObject GetSkillValidityConditionObject()
	{
		if (!m_entity.IsValid())
		{
			return null;
		}
		SkillValidityConditionBaseObject result = null;
		switch (m_entity.entity.data.entityType)
		{
		case EEntityType.Hero:
			result = ClassManager.Get<SkillValidityConditionHeroObject>();
			break;
		case EEntityType.Item:
			result = ClassManager.Get<SkillValidityConditionMonsterObject>();
			break;
		case EEntityType.Summon:
			result = ClassManager.Get<SkillValidityConditionMonsterObject>();
			break;
		case EEntityType.Pet:
			result = ClassManager.Get<SkillValidityConditionPetMountObject>();
			break;
		case EEntityType.Mount:
			result = ClassManager.Get<SkillValidityConditionPetMountObject>();
			break;
		case EEntityType.Monster:
			result = ClassManager.Get<SkillValidityConditionMonsterObject>();
			break;
		case EEntityType.BigWorldPet:
			result = ClassManager.Get<SkillValidityConditionPetMountObject>();
			break;
		case EEntityType.WorldItem:
			result = ClassManager.Get<SkillValidityConditionMonsterObject>();
			break;
		case EEntityType.HomePet:
			result = ClassManager.Get<SkillValidityConditionPetMountObject>();
			break;
		case EEntityType.KiBo:
			result = ClassManager.Get<SkillValidityConditionKiboObject>();
			break;
		case EEntityType.KiBoMonster:
			result = ClassManager.Get<SkillValidityConditionKiboObject>();
			break;
		}
		return result;
	}
}
