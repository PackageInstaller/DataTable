using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld;

public sealed class EntitySystemTypeDegradeItem<T> : IEntitySystemTypeDegradeItem, IWorldDegradeItem where T : BaseManualUpdateSystem
{
	private readonly HashSet<Entity> m_entities = new HashSet<Entity>();

	private int m_degradeParam = 100;

	public string name { get; }

	public Macro.EWorldDegradeSlot slot { get; }

	public EWorldDegradeTiming timing { get; }

	public bool isDegrading { get; private set; }

	public Type systemType => typeof(T);

	public EntitySystemTypeDegradeItem(string name, Macro.EWorldDegradeSlot slot, EWorldDegradeTiming timing = EWorldDegradeTiming.StartBattle)
	{
		this.name = name;
		this.slot = slot;
		this.timing = timing;
	}

	public void Add(Entity entity)
	{
		if (entity != null && m_entities.Add(entity) && isDegrading)
		{
			entity.SetSystemDegradeParam<T>(m_degradeParam);
		}
	}

	public void Remove(Entity entity)
	{
		if (entity != null && m_entities.Remove(entity))
		{
			entity.ClearSystemDegradeParam<T>();
		}
	}

	public void Clear()
	{
		foreach (Entity entity in m_entities)
		{
			entity?.ClearSystemDegradeParam<T>();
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
		foreach (Entity entity in m_entities)
		{
			entity?.SetSystemDegradeParam<T>(m_degradeParam);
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
		foreach (Entity entity in m_entities)
		{
			entity?.ClearSystemDegradeParam<T>();
		}
	}
}
