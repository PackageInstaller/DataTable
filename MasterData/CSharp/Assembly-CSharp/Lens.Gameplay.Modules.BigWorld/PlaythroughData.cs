using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld;

public class PlaythroughData : AliveData
{
	private List<string> m_fsmPaths = new List<string>();

	public string this[int index]
	{
		get
		{
			if (index >= m_fsmPaths.Count || m_fsmPaths.Count < 0)
			{
				return string.Empty;
			}
			return m_fsmPaths.get_Item(index);
		}
	}

	public void SetFsmPath(string path)
	{
		if (!m_fsmPaths.Contains(path))
		{
			m_fsmPaths.Add(path);
		}
	}

	public void SetFsmPath(List<string> paths)
	{
		if (paths == null)
		{
			return;
		}
		if (m_fsmPaths.Count <= 0)
		{
			m_fsmPaths.AddRange(paths);
			return;
		}
		int i = 0;
		for (int count = paths.Count; i < count; i++)
		{
			if (!m_fsmPaths.Contains(paths.get_Item(i)))
			{
				m_fsmPaths.Add(paths.get_Item(i));
			}
		}
	}

	public int GetFsmPathCount()
	{
		return m_fsmPaths.Count;
	}

	public List<string> GetFsmPaths(List<string> result, bool isClear = true)
	{
		if (result == null)
		{
			return null;
		}
		if (isClear)
		{
			result.Clear();
		}
		int i = 0;
		for (int count = m_fsmPaths.Count; i < count; i++)
		{
			result.Add(m_fsmPaths.get_Item(i));
		}
		return result;
	}

	public override void OnReset()
	{
		m_fsmPaths.Clear();
		base.OnReset();
	}
}
