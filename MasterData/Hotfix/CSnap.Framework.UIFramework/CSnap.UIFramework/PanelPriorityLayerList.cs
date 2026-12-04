using System;
using System.Collections.Generic;
using UnityEngine;

namespace CSnap.UIFramework;

[Serializable]
public class PanelPriorityLayerList
{
	[SerializeField]
	[Tooltip("A lookup of GameObjects to store panels depending on their Priority. Render priority is set by the hierarchy order of these GameObjects")]
	private List<PanelPriorityLayerListEntry> paraLayers;

	private Dictionary<PanelPriority, Transform> lookup;

	public Dictionary<PanelPriority, Transform> ParaLayerLookup
	{
		get
		{
			if (lookup == null || lookup.Count == 0)
			{
				CacheLookup();
			}
			return lookup;
		}
	}

	private void CacheLookup()
	{
		lookup = new Dictionary<PanelPriority, Transform>();
		for (int i = 0; i < paraLayers.Count; i++)
		{
			lookup.Add(paraLayers.get_Item(i).Priority, paraLayers.get_Item(i).TargetParent);
		}
	}

	public PanelPriorityLayerList(List<PanelPriorityLayerListEntry> entries)
	{
		paraLayers = entries;
	}
}
