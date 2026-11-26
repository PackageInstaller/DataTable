using System;
using System.Collections.Generic;
using UnityEngine;

namespace WorldPartition;

[CreateAssetMenu(fileName = "DebugVisualConfig", menuName = "WorldPartition/DebugVisualConfig")]
public class DebugVisualConfig : ScriptableObject
{
	public List<DebugVisualEntry> Entries = new List<DebugVisualEntry>();

	[NonSerialized]
	private Dictionary<string, DebugVisualEntry> entryCache;

	[NonSerialized]
	private bool cacheBuilt;

	public DebugVisualEntry? GetEntry(string dataLayerName)
	{
		EnsureCache();
		if (entryCache.TryGetValue(dataLayerName, out var value))
		{
			return value;
		}
		return null;
	}

	public void InvalidateCache()
	{
		cacheBuilt = false;
		entryCache = null;
	}

	private void EnsureCache()
	{
		if (cacheBuilt && entryCache != null)
		{
			return;
		}
		entryCache = new Dictionary<string, DebugVisualEntry>();
		if (Entries != null)
		{
			for (int i = 0; i < Entries.Count; i++)
			{
				DebugVisualEntry value = Entries.get_Item(i);
				if (!string.IsNullOrEmpty(value.DataLayerName))
				{
					entryCache.set_Item(value.DataLayerName, value);
				}
			}
		}
		cacheBuilt = true;
	}
}
