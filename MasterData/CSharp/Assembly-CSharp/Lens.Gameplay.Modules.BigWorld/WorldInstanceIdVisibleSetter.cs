using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld;

public class WorldInstanceIdVisibleSetter
{
	private Dictionary<int, HashSet<EEntityHideSource>> m_HideSourceMap;

	public void Init()
	{
		m_HideSourceMap = new Dictionary<int, HashSet<EEntityHideSource>>();
	}

	public void Dispose()
	{
		m_HideSourceMap.Clear();
		m_HideSourceMap = null;
	}

	public void Add(int worldInstanceId, EEntityHideSource source)
	{
		if (!m_HideSourceMap.TryGetValue(worldInstanceId, out var value))
		{
			value = new HashSet<EEntityHideSource>();
			m_HideSourceMap.set_Item(worldInstanceId, value);
		}
		value.Add(source);
	}

	public void Remove(int worldInstanceId, EEntityHideSource source)
	{
		if (m_HideSourceMap.TryGetValue(worldInstanceId, out var value))
		{
			value.Remove(source);
		}
	}

	public bool CanShow(int worldInstanceId)
	{
		if (m_HideSourceMap.TryGetValue(worldInstanceId, out var value))
		{
			return value.Count == 0;
		}
		return true;
	}

	public IReadOnlyCollection<EEntityHideSource> GetHideSources(int worldInstanceId)
	{
		if (!m_HideSourceMap.TryGetValue(worldInstanceId, out var value))
		{
			return null;
		}
		return value;
	}
}
