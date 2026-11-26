using System;
using System.Collections.Generic;
using Lens.Framework.Utility;
using UnityEngine;

namespace Lens.Framework.UI;

[Serializable]
public class UIStateSnapshot
{
	public string stateName;

	public List<NodeSnapshot> nodeEntries = new List<NodeSnapshot>();

	[NonSerialized]
	private Dictionary<Transform, NodeSnapshot> m_cache = new Dictionary<Transform, NodeSnapshot>();

	[NonSerialized]
	private bool m_isDirty = true;

	public NodeSnapshot Find(Transform target)
	{
		if (target == null)
		{
			return null;
		}
		RefreshCache();
		m_cache.TryGetValue(target, out var value);
		return value;
	}

	public void MarkDirty()
	{
		m_isDirty = true;
	}

	private void RefreshCache()
	{
		if (m_cache == null)
		{
			m_cache = new Dictionary<Transform, NodeSnapshot>();
			m_isDirty = true;
		}
		if (!m_isDirty)
		{
			return;
		}
		m_cache.Clear();
		foreach (NodeSnapshot nodeEntry in nodeEntries)
		{
			if (nodeEntry != null && !(nodeEntry.root == null))
			{
				m_cache.set_Item(nodeEntry.root, nodeEntry);
			}
		}
		m_isDirty = false;
	}
}
