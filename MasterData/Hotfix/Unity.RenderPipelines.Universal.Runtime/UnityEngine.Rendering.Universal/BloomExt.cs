using System;

namespace UnityEngine.Rendering.Universal;

[Serializable]
[VolumeComponentMenu("Post-processing/BloomExt")]
public sealed class BloomExt : VolumeComponent, IPostProcessComponent
{
	public static bool s_GlobalEnable = true;

	[Tooltip("The type of settings to use for threshold. You can select a preset or provide your own texture by selecting Custom.")]
	public BloomExtLookupParameter type = new BloomExtLookupParameter(BloomExtLookup.Luminace);

	[Tooltip("Filters out pixels under this level of brightness. Value is in gamma-space.")]
	public MinFloatParameter threshold = new MinFloatParameter(0.9f, 0f);

	[Tooltip("Strength of the bloom filter.")]
	public MinFloatParameter intensity = new MinFloatParameter(0f, 0f);

	[Tooltip("Fillter the maxium clamp of the bloom filter.")]
	public MinFloatParameter clamp = new MinFloatParameter(1.8f, 1f);

	[Tooltip("Toon of the bloom.")]
	public BoolParameter toonbloom = new BoolParameter(value: true);

	[Tooltip("Exposure of the bloom.")]
	public MinFloatParameter exposure = new MinFloatParameter(20f, 0.01f);

	[Tooltip("Contrast of the bloom.")]
	public MinFloatParameter contrast = new MinFloatParameter(2f, 0.01f);

	[Tooltip("Origin color blend factor of the bloom.")]
	public MinFloatParameter srcblend = new MinFloatParameter(0.25f, 0f);

	[Tooltip("Bloom color blend factor of the bloom.")]
	public MinFloatParameter bloomblend = new MinFloatParameter(0.75f, 0f);

	[Tooltip("High quality bloom.")]
	public BoolParameter highQuality = new BoolParameter(value: true);

	[Tooltip("Global tint of the bloom upSample0 filter.")]
	public ColorParameter tint0 = new ColorParameter(new Color(0.138f, 0.138f, 0.138f, 0f), hdr: false, showAlpha: false, showEyeDropper: true);

	[Tooltip("Global tint of the bloom upSample1 filter.")]
	public ColorParameter tint1 = new ColorParameter(new Color(0.1176f, 0.1176f, 0.1176f, 0f), hdr: false, showAlpha: false, showEyeDropper: true);

	[Tooltip("Global tint of the bloom upSample2 filter.")]
	public ColorParameter tint2 = new ColorParameter(new Color(0.066f, 0.066f, 0.066f, 0f), hdr: false, showAlpha: false, showEyeDropper: true);

	public bool IsActive()
	{
		if (s_GlobalEnable && intensity.value > 0f)
		{
			return active;
		}
		return false;
	}

	public bool IsTileCompatible()
	{
		return false;
	}
}
