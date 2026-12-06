using System;

namespace UnityEngine.Rendering.Universal;

[Serializable]
[VolumeComponentMenu("Post-processing/Color Grading/Lift, Gamma, Gain")]
public sealed class LiftGammaGain : VolumeComponent, IPostProcessComponent
{
	[Tooltip("Controls the darkest portions of the render.")]
	public Vector4Parameter lift = new Vector4Parameter(new Vector4(1f, 1f, 1f, 0f));

	[Tooltip("Power function that controls mid-range tones.")]
	public Vector4Parameter gamma = new Vector4Parameter(new Vector4(1f, 1f, 1f, 0f));

	[Tooltip("Controls the lightest portions of the render.")]
	public Vector4Parameter gain = new Vector4Parameter(new Vector4(1f, 1f, 1f, 0f));

	public bool IsActive()
	{
		Vector4 vector = new Vector4(1f, 1f, 1f, 0f);
		if (active)
		{
			if (!(lift != vector) && !(gamma != vector))
			{
				return gain != vector;
			}
			return true;
		}
		return false;
	}

	public bool IsTileCompatible()
	{
		/*Error: Unknown opcode: 0x24*/;
	}

	public LiftGammaGain()
	{
		displayName = "Lift Gamma Gain(Color Grading)";
	}
}
