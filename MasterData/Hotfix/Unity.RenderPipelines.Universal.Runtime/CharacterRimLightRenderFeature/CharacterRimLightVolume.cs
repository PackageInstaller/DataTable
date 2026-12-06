using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace CharacterRimLightRenderFeature;

[Serializable]
[VolumeComponentMenu("GF2/CharacterRimLightVolume")]
public class CharacterRimLightVolume : VolumeComponent
{
	public BoolParameter enabled = new BoolParameter(value: false, overrideState: true);

	public ClampedFloatParameter angle = new ClampedFloatParameter(0f, 0f, 360f, overrideState: true);

	public ColorParameter color = new ColorParameter(Color.white, hdr: true, showAlpha: true, showEyeDropper: true, overrideState: true);

	public ClampedFloatParameter width = new ClampedFloatParameter(5f, 0f, 15f, overrideState: true);

	public ClampedFloatParameter depthThreshold = new ClampedFloatParameter(0.2f, 0.05f, 1f, overrideState: true);

	public ClampedFloatParameter fadeOutRange = new ClampedFloatParameter(5f, 0.5f, 100f, overrideState: true);

	public bool GetEnabledPackValue(out Color color, out Vector4 rimLightData)
	{
		bool result = active && enabled.overrideState && enabled.value;
		rimLightData = new Vector4(depthThreshold.value, fadeOutRange.value, width.value, angle.value);
		color = this.color.value;
		return result;
	}
}
