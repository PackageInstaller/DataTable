using System;

namespace PostEffectAnimationNameSpace;

[Serializable]
public struct BarrelDistortionSetting
{
	public BoolParam isActive;

	public BoolParam enabled;

	public FloatParam intensity;

	public FloatParam keepWidth;

	public FloatParam k1;

	public FloatParam k2;

	public FloatParam k3;
}
