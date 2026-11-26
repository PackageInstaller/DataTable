using System;
using Azur.Gameplay.Core;
using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class PuzzleDamageTrigger : IClass
{
	private EntityHandle m_EntityHandle;

	private EEntityType m_AttackerEntityType;

	private EElementTag m_ElementTag;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public event Action<VarList> EventOnTakeDamage;

	public void OnReset()
	{
		RemoveListener();
		m_EntityHandle = null;
		EventOnTakeDamage = null;
	}

	public void Init(EntityHandle handle, EEntityType attackerType, EElementTag elementTag)
	{
		m_EntityHandle = handle;
		m_AttackerEntityType = attackerType;
		m_ElementTag = elementTag;
		AddListener();
	}

	private void AddListener()
	{
		if (m_EntityHandle != null && m_EntityHandle.IsValid())
		{
			m_EntityHandle.GetEntity<AliveEntity>().handler.onCommonDamageRecordHandler.Add(OnTakeDamage);
		}
	}

	private void RemoveListener()
	{
		if (m_EntityHandle != null && m_EntityHandle.IsValid())
		{
			m_EntityHandle.GetEntity<AliveEntity>().handler.onCommonDamageRecordHandler.Remove(OnTakeDamage);
		}
	}

	private void OnTakeDamage(DamageRecord record)
	{
		VarList varList = VarList.Get() < record;
		if (record.attacker.entity.data.entityType != m_AttackerEntityType)
		{
			EventOnTakeDamage?.Invoke(varList < 3);
		}
		else if (!record.tags.Contains((int)m_ElementTag))
		{
			EventOnTakeDamage?.Invoke(varList < 2);
		}
		else if (m_EntityHandle != null && m_EntityHandle.IsValid())
		{
			if (!m_EntityHandle.GetEntity<AliveEntity>().data.elementProperty.HasTargetElementType(record.damageElementalType))
			{
				EventOnTakeDamage?.Invoke(varList < 1);
			}
			else
			{
				EventOnTakeDamage?.Invoke(varList < 0);
			}
		}
	}
}
