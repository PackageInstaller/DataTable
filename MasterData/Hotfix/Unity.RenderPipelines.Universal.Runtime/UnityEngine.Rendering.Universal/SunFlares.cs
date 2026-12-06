using System;

namespace UnityEngine.Rendering.Universal;

[Serializable]
[VolumeComponentMenu("Post-processing/Sun Flares")]
public sealed class SunFlares : VolumeComponent, IPostProcessComponent
{
	[DisplayName("Global Intensity")]
	[DisplayConditionBool("stripBeautifyBloom", false)]
	public ClampedFloatParameter sunFlaresIntensity = new ClampedFloatParameter(0f, 0f, 1f);

	[DisplayName("Global Sun Direction")]
	public BoolParameter globalSunDirection = new BoolParameter(value: true);

	[DisplayName("Sun Direction")]
	public Vector3Parameter sunDirection = new Vector3Parameter(Vector3.forward);

	[DisplayName("Tint Color")]
	public ColorParameter sunFlaresTint = new ColorParameter(new Color(1f, 1f, 1f));

	[DisplayName("Solar Wind Speed")]
	public ClampedFloatParameter sunFlaresSolarWindSpeed = new ClampedFloatParameter(0.01f, 0f, 1f);

	[DisplayName("Rotation Dead Zone")]
	public BoolParameter sunFlaresRotationDeadZone = new BoolParameter(value: false);

	[DisplayName("Downsampling")]
	public ClampedIntParameter sunFlaresDownsampling = new ClampedIntParameter(1, 1, 5);

	[DisplayName("Use Layer Mask")]
	[Tooltip("Speficies if occluding objects will be detected by raycasting.")]
	public BoolParameter sunFlaresUseLayerMask = new BoolParameter(value: false);

	[DisplayName("Occluding Layer Mask")]
	[DisplayConditionBool("sunFlaresUseLayerMask", true)]
	public FlareLayerMaskParameter sunFlaresLayerMask = new FlareLayerMaskParameter
	{
		value = -1
	};

	[DisplayName("Attenuation Speed")]
	[DisplayConditionBool("sunFlaresUseLayerMask", true)]
	public FloatParameter sunFlaresAttenSpeed = new FloatParameter(30f);

	[Header("Sun")]
	[DisplayName("Intensity")]
	public ClampedFloatParameter sunFlaresSunIntensity = new ClampedFloatParameter(0.1f, 0f, 1f);

	[DisplayName("Disk Size")]
	public ClampedFloatParameter sunFlaresSunDiskSize = new ClampedFloatParameter(0.05f, 0f, 1f);

	[DisplayName("Diffraction Intensity")]
	public ClampedFloatParameter sunFlaresSunRayDiffractionIntensity = new ClampedFloatParameter(3.5f, 0f, 25f);

	[DisplayName("Diffraction Threshold")]
	public ClampedFloatParameter sunFlaresSunRayDiffractionThreshold = new ClampedFloatParameter(0.13f, 0f, 1f);

	[Header("Corona Rays Group 1")]
	[DisplayName("Length")]
	public ClampedFloatParameter sunFlaresCoronaRays1Length = new ClampedFloatParameter(0.02f, 0f, 0.2f);

	[DisplayName("Streaks")]
	public ClampedIntParameter sunFlaresCoronaRays1Streaks = new ClampedIntParameter(12, 2, 30);

	[DisplayName("Spread")]
	public ClampedFloatParameter sunFlaresCoronaRays1Spread = new ClampedFloatParameter(0.001f, 0f, 0.1f);

	[DisplayName("Angle Offset")]
	public ClampedFloatParameter sunFlaresCoronaRays1AngleOffset = new ClampedFloatParameter(0f, 0f, (float)Math.PI * 2f);

	[Header("Corona Rays Group 2")]
	[DisplayName("Length")]
	public ClampedFloatParameter sunFlaresCoronaRays2Length = new ClampedFloatParameter(0.05f, 0f, 0.2f);

	[DisplayName("Streaks")]
	public ClampedIntParameter sunFlaresCoronaRays2Streaks = new ClampedIntParameter(12, 2, 30);

	[DisplayName("Spread")]
	public ClampedFloatParameter sunFlaresCoronaRays2Spread = new ClampedFloatParameter(0.1f, 0f, 0.1f);

	[DisplayName("Angle Offset")]
	public ClampedFloatParameter sunFlaresCoronaRays2AngleOffset = new ClampedFloatParameter(0f, 0f, (float)Math.PI * 2f);

	[Header("Ghost 1")]
	[DisplayName("Size")]
	public ClampedFloatParameter sunFlaresGhosts1Size = new ClampedFloatParameter(0.03f, 0f, 1f);

	[DisplayName("Offset")]
	public ClampedFloatParameter sunFlaresGhosts1Offset = new ClampedFloatParameter(1.04f, -3f, 3f);

	[DisplayName("Brightness")]
	public ClampedFloatParameter sunFlaresGhosts1Brightness = new ClampedFloatParameter(0.037f, 0f, 1f);

	[DisplayName("Ghost Color")]
	public ColorParameter sunFlaresGhosts1Color = new ColorParameter(new Color(1f, 1f, 1f));

	[Header("Ghost 2")]
	[DisplayName("Size")]
	public ClampedFloatParameter sunFlaresGhosts2Size = new ClampedFloatParameter(0.1f, 0f, 1f);

	[DisplayName("Offset")]
	public ClampedFloatParameter sunFlaresGhosts2Offset = new ClampedFloatParameter(0.71f, -3f, 3f);

	[DisplayName("Brightness")]
	public ClampedFloatParameter sunFlaresGhosts2Brightness = new ClampedFloatParameter(0.03f, 0f, 1f);

	[DisplayName("Ghost Color")]
	public ColorParameter sunFlaresGhosts2Color = new ColorParameter(new Color(1f, 1f, 1f));

	[Header("Ghost 3")]
	[DisplayName("Size")]
	public ClampedFloatParameter sunFlaresGhosts3Size = new ClampedFloatParameter(0.24f, 0f, 1f);

	[DisplayName("Offset")]
	public ClampedFloatParameter sunFlaresGhosts3Offset = new ClampedFloatParameter(0.31f, -3f, 3f);

	[DisplayName("Brightness")]
	public ClampedFloatParameter sunFlaresGhosts3Brightness = new ClampedFloatParameter(0.025f, 0f, 1f);

	[DisplayName("Ghost Color")]
	public ColorParameter sunFlaresGhosts3Color = new ColorParameter(new Color(1f, 1f, 1f));

	[Header("Ghost 4")]
	[DisplayName("Size")]
	public ClampedFloatParameter sunFlaresGhosts4Size = new ClampedFloatParameter(0.016f, 0f, 1f);

	[DisplayName("Offset")]
	public ClampedFloatParameter sunFlaresGhosts4Offset = new ClampedFloatParameter(0f, -3f, 3f);

	[DisplayName("Brightness")]
	public ClampedFloatParameter sunFlaresGhosts4Brightness = new ClampedFloatParameter(0.017f, 0f, 1f);

	[DisplayName("Ghost Color")]
	public ColorParameter sunFlaresGhosts4Color = new ColorParameter(new Color(1f, 1f, 1f));

	[Header("Ghost 5")]
	[DisplayName("Size")]
	public ClampedFloatParameter sunFlaresGhosts5Size = new ClampedFloatParameter(0f, 0f, 1f);

	[DisplayName("Offset")]
	public ClampedFloatParameter sunFlaresGhosts5Offset = new ClampedFloatParameter(0f, -3f, 3f);

	[DisplayName("Brightness")]
	public ClampedFloatParameter sunFlaresGhosts5Brightness = new ClampedFloatParameter(0f, 0f, 1f);

	[DisplayName("Ghost Color")]
	public ColorParameter sunFlaresGhosts5Color = new ColorParameter(new Color(1f, 1f, 1f));

	[Header("Ghost 6")]
	[DisplayName("Size")]
	public ClampedFloatParameter sunFlaresGhosts6Size = new ClampedFloatParameter(0f, 0f, 1f);

	[DisplayName("Offset")]
	public ClampedFloatParameter sunFlaresGhosts6Offset = new ClampedFloatParameter(0f, -3f, 3f);

	[DisplayName("Brightness")]
	public ClampedFloatParameter sunFlaresGhosts6Brightness = new ClampedFloatParameter(0f, 0f, 1f);

	[DisplayName("Ghost Color")]
	public ColorParameter sunFlaresGhosts6Color = new ColorParameter(new Color(1f, 1f, 1f));

	[Header("Ghost 7")]
	[DisplayName("Size")]
	public ClampedFloatParameter sunFlaresGhosts7Size = new ClampedFloatParameter(0f, 0f, 1f);

	[DisplayName("Offset")]
	public ClampedFloatParameter sunFlaresGhosts7Offset = new ClampedFloatParameter(0f, -3f, 3f);

	[DisplayName("Brightness")]
	public ClampedFloatParameter sunFlaresGhosts7Brightness = new ClampedFloatParameter(0f, 0f, 1f);

	[DisplayName("Ghost Color")]
	public ColorParameter sunFlaresGhosts7Color = new ColorParameter(new Color(1f, 1f, 1f));

	[Header("Halo")]
	[DisplayName("Offset")]
	public ClampedFloatParameter sunFlaresHaloOffset = new ClampedFloatParameter(0.22f, 0f, 1f);

	[DisplayName("Amplitude")]
	public ClampedFloatParameter sunFlaresHaloAmplitude = new ClampedFloatParameter(15.1415f, 0f, 50f);

	[DisplayName("Intensity")]
	public ClampedFloatParameter sunFlaresHaloIntensity = new ClampedFloatParameter(0.01f, 0f, 1f);

	public bool IsActive()
	{
		if (sunFlaresIntensity.value > 0f)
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
