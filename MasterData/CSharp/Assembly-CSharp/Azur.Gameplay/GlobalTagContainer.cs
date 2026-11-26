using System;
using System.Collections.Generic;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay;

public class GlobalTagContainer : IClass
{
	private GameplayTagContainer m_container;

	private Dictionary<int, HashSet<object>> m_map = new Dictionary<int, HashSet<object>>();

	public uint objIndex { get; set; }

	public int version { get; set; }

	public event Action<GameplayTag> onAddTag;

	public event Action<GameplayTag> onRemoveTag;

	public void Init()
	{
		m_container = ClassManager.Get<GameplayTagContainer>();
	}

	private GameplayTagNode GetTagNode(string tagName)
	{
		return GameplayTagManager.Instance.GetTagNode(tagName);
	}

	public bool AddTag(string tagName, object o)
	{
		GameplayTagNode tagNode = GetTagNode(tagName);
		if (tagNode == null)
		{
			return false;
		}
		return AddTag(tagNode.GameplayTag, o);
	}

	public bool AddTag(GameplayTag tag, object o)
	{
		if (!m_map.TryGetValue(tag.HashCode, out var value))
		{
			value = new HashSet<object>();
			m_map.Add(tag.HashCode, value);
		}
		value.Add(o);
		bool flag = m_container.AddTag(tag);
		if (flag)
		{
			Action<GameplayTag> action = onAddTag;
			if (action == null)
			{
				return flag;
			}
			action(tag);
		}
		return flag;
	}

	public bool RemoveTag(string tagName, object o)
	{
		GameplayTagNode tagNode = GetTagNode(tagName);
		if (tagNode == null)
		{
			return false;
		}
		return RemoveTag(tagNode.GameplayTag, o);
	}

	public bool RemoveTag(GameplayTag tag, object o)
	{
		if (m_map.TryGetValue(tag.HashCode, out var value))
		{
			value.Remove(o);
		}
		bool flag = m_container.RemoveTag(tag);
		if (flag)
		{
			Action<GameplayTag> action = onRemoveTag;
			if (action == null)
			{
				return flag;
			}
			action(tag);
		}
		return flag;
	}

	public bool HasTag(GameplayTag tag)
	{
		return m_container.HasTag(tag);
	}

	public bool HasTag(string tag)
	{
		return m_container.HasTag(tag);
	}

	public void OnReset()
	{
		onAddTag = null;
		onRemoveTag = null;
		m_map.Clear();
		ClassManager.Free(m_container);
	}
}
