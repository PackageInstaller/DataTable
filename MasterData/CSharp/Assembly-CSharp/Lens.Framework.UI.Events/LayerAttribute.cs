using System;
using UnityEngine;

namespace Lens.Framework.UI.Events;

[AttributeUsage(AttributeTargets.Method | AttributeTargets.Parameter)]
public class LayerAttribute : PropertyAttribute
{
	public readonly int defaultValue;

	public LayerAttribute(int layerIndex = 0)
	{
		if (string.IsNullOrEmpty(LayerMask.LayerToName(layerIndex)))
		{
			layerIndex = 0;
		}
		defaultValue = layerIndex;
	}

	public LayerAttribute(string layerName)
	{
		int num = LayerMask.NameToLayer(layerName);
		defaultValue = ((num > -1) ? num : 0);
	}
}
