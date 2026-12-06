using System;

namespace UnityEngine.Rendering.Universal;

[Serializable]
[VolumeComponentMenu("Post-processing/Color Grading/White Balance")]
public sealed class WhiteBalance : VolumeComponent, IPostProcessComponent
{
	[Tooltip("Sets the white balance to a custom color temperature.")]
	public ClampedFloatParameter temperature = new ClampedFloatParameter(0f, -100f, 100f);

	[Tooltip("Sets the white balance to compensate for a green or magenta tint.")]
	public ClampedFloatParameter tint = new ClampedFloatParameter(0f, -100f, 100f);

	public bool IsActive()
	{
		if (active)
		{
			if (temperature.value == 0f)
			{
				return tint.value != 0f;
			}
			return true;
		}
		return false;
	}

	public bool IsTileCompatible()
	{
		/*Error: Unknown opcode: 0x24*/;
	}

	public WhiteBalance()
	{
		displayName = "White Balance(Color Grading)";
	}
}
