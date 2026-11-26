using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.Tools;

[Serializable]
public class DOFAsset : PlayableBehaviour
{
	public float start;

	public float end;

	[Range(0f, 15f)]
	public float radius = 0.5f;

	public float transit;

	public void Reset()
	{
		start = 0f;
		end = 0f;
		radius = 0f;
		transit = 0f;
	}

	public void Add(DOFAsset value, float weight)
	{
		start += value.start * weight;
		end += value.end * weight;
		radius += value.radius * weight;
		transit += value.transit * weight;
	}

	public void Apply(VolumeTimelineContainer container)
	{
		if (container.comps.TryGetValue(typeof(DepthOfField), out var value))
		{
			DepthOfField depthOfField = value as DepthOfField;
			if (depthOfField != null)
			{
				depthOfField.gaussianStart.value = start;
				depthOfField.gaussianEnd.value = end;
				depthOfField.gaussianMaxRadius.value = radius;
				depthOfField.transit.value = transit;
			}
		}
	}
}
