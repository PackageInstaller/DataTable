using System.Collections.Generic;

namespace Azur.Gameplay;

public class MutexGroupController
{
	private Dictionary<string, MutexGroup> m_groups = new Dictionary<string, MutexGroup>();

	private AudioConfig m_config;

	public void Initialize(AudioConfig config)
	{
		m_config = config;
		m_groups.Clear();
		if (m_config.groups == null)
		{
			return;
		}
		foreach (AudioStateGroup group in m_config.groups)
		{
			MutexGroup mutexGroup = new MutexGroup();
			mutexGroup.Initialize(group);
			m_groups.set_Item(mutexGroup.groupName, mutexGroup);
		}
	}

	public bool SetState(string groupName, string state, object token)
	{
		if (token == null)
		{
			return false;
		}
		if (string.IsNullOrEmpty(state) || !m_groups.TryGetValue(groupName, out var value))
		{
			return false;
		}
		return value.SetState(state, token);
	}

	public bool RemoveState(string groupName, string state, object token)
	{
		if (token == null)
		{
			return false;
		}
		if (string.IsNullOrEmpty(state) || !m_groups.TryGetValue(groupName, out var value))
		{
			return false;
		}
		return value.RemoveState(state, token);
	}

	public AudioState GetCurState(string groupName)
	{
		if (!m_groups.TryGetValue(groupName, out var value))
		{
			return null;
		}
		return value.currentState;
	}

	public void ClearState(string groupName)
	{
		if (m_groups.TryGetValue(groupName, out var value))
		{
			value.ClearState();
		}
	}

	public void ClearAllStates()
	{
		foreach (MutexGroup value in m_groups.Values)
		{
			value.ClearState();
		}
	}

	public bool HasGroup(string groupName)
	{
		return m_groups.ContainsKey(groupName);
	}

	public int GetStateReferenceCount(string groupName, string stateName)
	{
		if (!m_groups.TryGetValue(groupName, out var value))
		{
			return 0;
		}
		return value.GetStateReferenceCount(stateName);
	}
}
