using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.Tools;

[Serializable]
public class BloomBehaviour : PlayableBehaviour
{
	public float intensity;

	public float threshold;

	[Range(0f, 1f)]
	public float scatter;

	public float clamp;

	public Color tint;

	public void Reset()
	{
		intensity = 0f;
		threshold = 0f;
		scatter = 0f;
		clamp = 0f;
		tint = Color.black;
	}

	public void Add(BloomBehaviour value, float weight)
	{
		intensity += value.intensity * weight;
		threshold += value.threshold * weight;
		scatter += value.scatter * weight;
		clamp += value.clamp * weight;
		tint += value.tint * weight;
	}

	public void Apply(VolumeTimelineContainer container)
	{
		if (container.comps.TryGetValue(typeof(Uber), out var value))
		{
			Uber uber = value as Uber;
			if (uber != null)
			{
				uber.bloomIntensity.value = intensity;
				uber.bloomTint.value = tint;
			}
		}
		if (container.settings.TryGetValue(typeof(BloomScatterFeatureSetting), out var value2))
		{
			BloomScatterFeatureSetting bloomScatterFeatureSetting = value2 as BloomScatterFeatureSetting;
			if (bloomScatterFeatureSetting != null)
			{
				bloomScatterFeatureSetting.bloomParam.bloomClamp = clamp;
				bloomScatterFeatureSetting.bloomParam.bloomScatter = scatter;
				bloomScatterFeatureSetting.bloomParam.bloomThreshold = threshold;
			}
		}
	}
}
