using System;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class MoonDiskOutput
{
	[Header("Moon Disk")]
	[ColorUsage(true, true)]
	public Color moonColor;

	[Range(0f, 5f)]
	public float moonRadius;

	[Range(0f, 1f)]
	public float moonContrast;

	public float moonIntensity;

	[Header("Moon Atmos")]
	[ColorUsage(true, true)]
	public Color moonAtmosColor;

	[Range(0f, 5f)]
	public float moonAtmosSpread;

	[Range(0f, 5f)]
	public float moonAtmosIntensity;
}
