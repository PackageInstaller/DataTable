using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Framework.Utility;

[Serializable]
public class PlatformSnapshot
{
	public EPlatform platformName;

	public List<NodeSnapshot> nodes = new List<NodeSnapshot>();

	private Dictionary<Transform, NodeSnapshot> m_cacheDict = new Dictionary<Transform, NodeSnapshot>();

	[NonSerialized]
	public bool isDirty = true;

	public NodeSnapshot Find(Transform transform)
	{
		if ((object)transform == null)
		{
			return null;
		}
		RefreshCache();
		m_cacheDict.TryGetValue(transform, out var value);
		return value;
	}

	private void RefreshCache()
	{
		if (!isDirty)
		{
			return;
		}
		m_cacheDict.Clear();
		foreach (NodeSnapshot node in nodes)
		{
			if (node != null && !(node.root == null))
			{
				m_cacheDict.set_Item(node.root, node);
			}
		}
		isDirty = false;
	}
}
