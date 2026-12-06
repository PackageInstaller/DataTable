using System;

namespace UnityEngine.Rendering.Universal;

[Serializable]
[VolumeComponentMenu("Post-processing/Color Grading/Tone mapping")]
public sealed class Tonemapping : VolumeComponent, IPostProcessComponent
{
	[Tooltip("Select a tonemapping algorithm to use for the color grading process.")]
	public TonemappingModeParameter mode = new TonemappingModeParameter(TonemappingMode.None);

	public ClampedFloatParameter filmSlope = new ClampedFloatParameter(0.91f, 0f, 1f);

	public ClampedFloatParameter filmToe = new ClampedFloatParameter(0.53f, 0f, 1f);

	public ClampedFloatParameter filmShoulder = new ClampedFloatParameter(0.23f, 0f, 1f);

	public ClampedFloatParameter filmBlackClip = new ClampedFloatParameter(0f, 0f, 1f);

	public ClampedFloatParameter filmWhiteClip = new ClampedFloatParameter(0.035f, 0f, 1f);

	public bool IsActive()
	{
		if (active)
		{
			return mode.value != TonemappingMode.None;
		}
		return false;
	}

	public bool IsTileCompatible()
	{
		/*Error: Unknown opcode: 0x24*/;
	}

	public Tonemapping()
	{
		displayName = "Tone mapping(Color Grading)";
	}
}
