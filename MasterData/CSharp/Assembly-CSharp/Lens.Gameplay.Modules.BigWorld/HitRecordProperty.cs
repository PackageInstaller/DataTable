using System.Collections.Generic;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Lens.Gameplay.Modules.BigWorld;

public class HitRecordProperty : BaseProperty
{
	public enum EClearEventType
	{
		None,
		SwitchHero,
		ExitBattle
	}

	private Dictionary<ulong, HitRecord> m_hitRecords = new Dictionary<ulong, HitRecord>();

	public override void Initialize(AliveData data)
	{
		base.Initialize(data);
		EntityManager.RemoveEntityOnRemoveHandler(OnEntityOnRemoveHandler);
		EntityManager.AddEntityOnRemoveHandler(OnEntityOnRemoveHandler);
	}

	private void OnEntityOnRemoveHandler(EntityHandle obj)
	{
		if (obj.entity is AliveEntity aliveEntity)
		{
			ulong sourceId = (Macro.IsBattleSimulator ? ((ulong)aliveEntity.data.entityId) : aliveEntity.data.UUID);
			RemoveHitRecord(sourceId, EClearEventType.None);
		}
	}

	public ulong SetSource(EntityHandle sourceAliveEntity, AccumulatedHitElement element)
	{
		AliveData data = sourceAliveEntity.GetEntity<AliveEntity>().data;
		ulong num = (Macro.IsBattleSimulator ? ((ulong)data.entityId) : data.UUID);
		if (!m_hitRecords.TryGetValue(num, out var value))
		{
			value = ClassManager.Get<HitRecord>();
			value.SetSourceId(num, element);
			m_hitRecords.Add(num, value);
		}
		if (sourceAliveEntity.entity is HeroEntity heroEntity)
		{
			heroEntity.handler.AddOnHeroExitHandler(OnHeroExitHandler);
			sourceAliveEntity.GetEntity<AliveEntity>().handler.onDeadHandler.Add(OnSourceDeadHandler);
		}
		return num;
	}

	private void OnSourceDeadHandler(EntityHandle obj)
	{
		RemoveHitRecord(obj.GetEntity<AliveEntity>().data, EClearEventType.None);
	}

	private void OnHeroExitHandler(EntityHandle heroEntity)
	{
		RemoveHitRecord(heroEntity.GetEntity<HeroEntity>().data, EClearEventType.SwitchHero);
	}

	public void AddHitRecord(AliveData sourceData, AliveData attackData, float hitValue)
	{
		ulong key = (Macro.IsBattleSimulator ? ((ulong)sourceData.entityId) : sourceData.UUID);
		ulong uuId = (Macro.IsBattleSimulator ? ((ulong)attackData.entityId) : attackData.UUID);
		if (m_hitRecords.TryGetValue(key, out var value))
		{
			value.AddHit(uuId, hitValue);
		}
	}

	public void RemoveElement(ulong sourceId)
	{
		if (m_hitRecords.TryGetValue(sourceId, out var value))
		{
			value.ClearElement();
		}
	}

	public void RemoveHitRecord(AliveData sourceData, EClearEventType clearEventType)
	{
		ulong sourceId = (Macro.IsBattleSimulator ? ((ulong)sourceData.entityId) : sourceData.UUID);
		RemoveHitRecord(sourceId, clearEventType);
	}

	public void RemoveHitRecord(ulong sourceId, EClearEventType clearEventType)
	{
		if (!m_hitRecords.TryGetValue(sourceId, out var value))
		{
			return;
		}
		switch (clearEventType)
		{
		case EClearEventType.SwitchHero:
			if (value.clearTypes.Contains(TAccumulatedHitElementParams.EHitEClearType.SwitchHeroClearElement) && value.element != null)
			{
				value.element.free = true;
			}
			if (value.clearTypes.Contains(TAccumulatedHitElementParams.EHitEClearType.SwitchHeroClearHitDamage))
			{
				BuffService.ClearHitRecord(aliveData.UUID, sourceId);
				m_hitRecords.Remove(sourceId);
				ClassManager.Free(value);
			}
			break;
		case EClearEventType.ExitBattle:
			if (value.clearTypes.Contains(TAccumulatedHitElementParams.EHitEClearType.ExitBattleClearElement) && value.element != null)
			{
				value.element.free = true;
			}
			if (value.clearTypes.Contains(TAccumulatedHitElementParams.EHitEClearType.ExitBattleClearHitDamage))
			{
				BuffService.ClearHitRecord(aliveData.UUID, sourceId);
				m_hitRecords.Remove(sourceId);
				ClassManager.Free(value);
			}
			break;
		case EClearEventType.None:
			BuffService.ClearHitRecord(aliveData.UUID, sourceId);
			if (value.element != null)
			{
				value.element.free = true;
			}
			m_hitRecords.Remove(sourceId);
			ClassManager.Free(value);
			break;
		}
	}

	public void ClearHitRecord()
	{
		foreach (HitRecord value in m_hitRecords.Values)
		{
			ClassManager.Free(value);
		}
		m_hitRecords.Clear();
	}

	public float GetHitValue(AliveData sourceData)
	{
		ulong key = (Macro.IsBattleSimulator ? ((ulong)sourceData.entityId) : sourceData.UUID);
		if (m_hitRecords.TryGetValue(key, out var value))
		{
			return value.hitValue;
		}
		return 0f;
	}

	public float GetHitValue(AliveData sourceData, AliveData attackData)
	{
		ulong key = (Macro.IsBattleSimulator ? ((ulong)sourceData.entityId) : sourceData.UUID);
		ulong attackId = (Macro.IsBattleSimulator ? ((ulong)attackData.entityId) : attackData.UUID);
		if (m_hitRecords.TryGetValue(key, out var value))
		{
			return value.GetAttackHitValue(attackId);
		}
		return 0f;
	}

	public override void OnReset()
	{
		foreach (HitRecord value in m_hitRecords.Values)
		{
			ClassManager.Free(value);
		}
		m_hitRecords.Clear();
		EntityManager.RemoveEntityOnRemoveHandler(OnEntityOnRemoveHandler, entityId);
		base.OnReset();
	}
}
