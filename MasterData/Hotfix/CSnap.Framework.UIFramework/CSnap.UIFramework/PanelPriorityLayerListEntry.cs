using System;
using UnityEngine;

namespace CSnap.UIFramework;

[Serializable]
public class PanelPriorityLayerListEntry
{
	[SerializeField]
	[Tooltip("The panel priority type for a given target para-layer")]
	private PanelPriority priority;

	[SerializeField]
	[Tooltip("The GameObject that should house all Panels tagged with this priority")]
	private Transform targetParent;

	public Transform TargetParent
	{
		get
		{
			return targetParent;
		}
		set
		{
			targetParent = value;
		}
	}

	public PanelPriority Priority
	{
		get
		{
			return priority;
		}
		set
		{
			priority = value;
		}
	}

	public PanelPriorityLayerListEntry(PanelPriority prio, Transform parent)
	{
		priority = prio;
		targetParent = parent;
	}
}
