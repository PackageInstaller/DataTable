using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld.ResoucesStrategy;

public abstract class ResStrategyModule
{
	public Dictionary<int, IResStrategyProperty> m_Propertires { get; set; } = new Dictionary<int, IResStrategyProperty>();

	public abstract void InitProperty();

	protected ResStrategyProperty<T> AddChangeProperty<T>(int key, T low, T mid, T high, string name) where T : struct
	{
		m_Propertires.set_Item(key, (IResStrategyProperty)new ResStrategyProperty<T>(low, mid, high, name));
		return m_Propertires.get_Item(key) as ResStrategyProperty<T>;
	}

	public T GetValue<T>(int key) where T : struct
	{
		if (m_Propertires.TryGetValue(key, out var value) && value is ResStrategyProperty<T> resStrategyProperty)
		{
			return resStrategyProperty.currentValue;
		}
		return default;
	}

	public T SetOverrideValue<T>(int key, T value) where T : struct
	{
		if (m_Propertires.TryGetValue(key, out var value2) && value2 is ResStrategyProperty<T> resStrategyProperty)
		{
			resStrategyProperty.SetOverride(value);
		}
		return default;
	}

	public void OnMemoryLevelChange()
	{
		foreach (IResStrategyProperty value in m_Propertires.Values)
		{
			value.OnMemoryLevelChange();
		}
	}

	public void Connect2UI()
	{
	}
}
