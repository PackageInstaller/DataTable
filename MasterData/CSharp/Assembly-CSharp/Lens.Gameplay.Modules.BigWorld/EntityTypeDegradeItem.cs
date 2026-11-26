using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld;

public sealed class EntityTypeDegradeItem<T> : IEntityTypeDegradeItem, IWorldDegradeItem where T : Entity
{
	private readonly HashSet<T> m_entities = new HashSet<T>();

	private readonly Func<T, bool> m_shouldExclude;

	private int m_degradeParam = 100;

	public string name { get; }

	public Macro.EWorldDegradeSlot slot { get; }

	public EWorldDegradeTiming timing { get; }

	public bool isDegrading { get; private set; }

	public Type entityType => typeof(T);

	public EntityTypeDegradeItem(string name, Macro.EWorldDegradeSlot slot, EWorldDegradeTiming timing = EWorldDegradeTiming.StartBattle, Func<T, bool> shouldExclude = null)
	{
		this.name = name;
		this.slot = slot;
		this.timing = timing;
		m_shouldExclude = shouldExclude;
	}

	private bool IsExcluded(T entity)
	{
		if (m_shouldExclude != null)
		{
			return m_shouldExclude(entity);
		}
		return false;
	}

	public void Add(Entity entity)
	{
		if (entity != null && !(entity.GetType() != entityType))
		{
			T val = (T)entity;
			if (m_entities.Add(val) && isDegrading && !IsExcluded(val))
			{
				val.SetDegradeParam(m_degradeParam);
			}
		}
	}

	public void Remove(Entity entity)
	{
		if (entity != null && !(entity.GetType() != entityType))
		{
			T val = (T)entity;
			if (m_entities.Remove(val))
			{
				val.ClearDegradeParam();
			}
		}
	}

	public void Clear()
	{
		foreach (T entity in m_entities)
		{
			entity?.ClearDegradeParam();
		}
		m_entities.Clear();
	}

	public void EnterDegrade(int degradeParam)
	{
		if (isDegrading)
		{
			return;
		}
		m_degradeParam = WorldDegradeParam.Clamp(degradeParam);
		isDegrading = true;
		foreach (T entity in m_entities)
		{
			if (entity != null && !IsExcluded(entity))
			{
				entity.SetDegradeParam(m_degradeParam);
			}
		}
	}

	public void ExitDegrade()
	{
		if (!isDegrading)
		{
			return;
		}
		isDegrading = false;
		m_degradeParam = 100;
		foreach (T entity in m_entities)
		{
			entity?.ClearDegradeParam();
		}
	}

	public void RefreshEntity(Entity entity)
	{
		if (!isDegrading || entity == null || entity.GetType() != entityType)
		{
			return;
		}
		T val = (T)entity;
		if (m_entities.Contains(val))
		{
			if (IsExcluded(val))
			{
				val.ClearDegradeParam();
			}
			else
			{
				val.SetDegradeParam(m_degradeParam);
			}
		}
	}
}
