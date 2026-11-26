using System;
using System.Collections.Generic;
using Azur.Gameplay.Units.World;

namespace Lens.Gameplay.Modules.BigWorld;

public sealed class WorldUnitTypeDegradeItem<T> : IWorldUnitTypeDegradeItem, IWorldDegradeItem where T : WorldUnit
{
	private readonly HashSet<T> m_units = new HashSet<T>();

	private int m_degradeParam = 100;

	public string name { get; }

	public Macro.EWorldDegradeSlot slot { get; }

	public EWorldDegradeTiming timing { get; }

	public bool isDegrading { get; private set; }

	public Type worldUnitType => typeof(T);

	public WorldUnitTypeDegradeItem(string name, Macro.EWorldDegradeSlot slot, EWorldDegradeTiming timing = EWorldDegradeTiming.EnterBattle)
	{
		this.name = name;
		this.slot = slot;
		this.timing = timing;
	}

	public void Add(WorldUnit unit)
	{
		if (unit != null && !(unit.GetType() != worldUnitType))
		{
			T val = (T)unit;
			if (m_units.Add(val) && isDegrading)
			{
				val.SetDegradeParam(m_degradeParam);
			}
		}
	}

	public void Remove(WorldUnit unit)
	{
		if (unit != null && !(unit.GetType() != worldUnitType))
		{
			T val = (T)unit;
			if (m_units.Remove(val))
			{
				val.ClearDegradeParam();
			}
		}
	}

	public void Clear()
	{
		foreach (T unit in m_units)
		{
			unit?.ClearDegradeParam();
		}
		m_units.Clear();
	}

	public void EnterDegrade(int degradeParam)
	{
		if (isDegrading)
		{
			return;
		}
		m_degradeParam = WorldDegradeParam.Clamp(degradeParam);
		isDegrading = true;
		foreach (T unit in m_units)
		{
			unit?.SetDegradeParam(m_degradeParam);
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
		foreach (T unit in m_units)
		{
			unit?.ClearDegradeParam();
		}
	}
}
