using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace Azur.Gameplay.UI;

public class UpdateSystem
{
	private struct UpdateEntry
	{
		public IUpdateSystem system;

		public string className;
	}

	private Dictionary<IUIEntity, UpdateEntry> m_map = new Dictionary<IUIEntity, UpdateEntry>(256);

	private bool m_isInUpdate;

	private Dictionary<IUIEntity, UpdateEntry> m_addMap = new Dictionary<IUIEntity, UpdateEntry>(256);

	private Dictionary<IUIEntity, UpdateEntry> m_delMap = new Dictionary<IUIEntity, UpdateEntry>(256);

	private StringBuilder _sb = new StringBuilder(64);

	private int _modUpdateInterval = 1;

	public void Add(IUIEntity entity, IUpdateSystem system)
	{
		UpdateEntry value = new UpdateEntry
		{
			system = system
		};
		if (m_isInUpdate)
		{
			m_addMap.TryAdd(entity, value);
			m_delMap.Remove(entity);
		}
		else
		{
			m_map.TryAdd(entity, value);
		}
	}

	[Conditional("ENABLE_PROFILER")]
	private void GetName(IUIEntity entity, IUpdateSystem system, ref UpdateEntry entry)
	{
		if (entity.parent != null)
		{
			_sb.Clear();
			entry.className = _sb.Append(system.GetType().Name).Append("/").Append(entity.parent.GetType().Name)
				.ToString();
		}
		else
		{
			entry.className = system.GetType().Name;
		}
	}

	public void Remove(IUIEntity entity, IUpdateSystem system = null)
	{
		UpdateEntry value;
		if (m_isInUpdate)
		{
			m_delMap.TryAdd(entity, default);
			m_addMap.Remove(entity);
		}
		else if (m_map.TryGetValue(entity, out value) && system != null)
		{
			m_map.Remove(entity);
		}
	}

	public void OnUpdate(float deltaTime)
	{
		m_isInUpdate = true;
		foreach (KeyValuePair<IUIEntity, UpdateEntry> item in m_map)
		{
			item.Value.system.OnUpdate(deltaTime);
		}
		m_isInUpdate = false;
		foreach (KeyValuePair<IUIEntity, UpdateEntry> item2 in m_delMap)
		{
			m_map.Remove(item2.Key);
		}
		foreach (KeyValuePair<IUIEntity, UpdateEntry> item3 in m_addMap)
		{
			m_map.TryAdd(item3.Key, item3.Value);
		}
		m_delMap.Clear();
		m_addMap.Clear();
	}

	public void ChangeModUpdateInterval(int modUpdateInterval)
	{
		_modUpdateInterval = modUpdateInterval;
	}
}
