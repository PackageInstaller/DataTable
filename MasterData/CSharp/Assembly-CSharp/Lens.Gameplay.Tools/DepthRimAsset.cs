using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.Tools;

[Serializable]
public class DepthRimAsset : PlayableBehaviour
{
	public float thickness = 0.0035f;

	public float thicknessDark = 0.0015f;

	public Vector2 brightParams = new Vector2(1.5f, 0.1f);

	[ColorUsage(false, true)]
	public Color frontRimColor;

	[ColorUsage(false, true)]
	public Color backRimColor;

	public void Reset()
	{
		thickness = 0f;
		thicknessDark = 0f;
		brightParams = Vector2.zero;
		frontRimColor = Color.black;
		backRimColor = Color.clear;
	}

	public void Add(DepthRimAsset value, float weight)
	{
		thickness += value.thickness * weight;
		thicknessDark += value.thicknessDark * weight;
		brightParams += value.brightParams * weight;
		frontRimColor += value.frontRimColor * weight;
		backRimColor += value.backRimColor * weight;
	}

	public void Apply(VolumeTimelineContainer container)
	{
		if (container.fogComps.TryGetValue(typeof(DepthRim), out var value))
		{
			DepthRim depthRim = value as DepthRim;
			if (depthRim != null)
			{
				depthRim.thickness.value = thickness;
				depthRim.thicknessDark.value = thicknessDark;
				depthRim.brightParams.value = brightParams;
				depthRim.frontRimColor.value = frontRimColor;
				depthRim.backRimColor.value = backRimColor;
			}
		}
	}
}
