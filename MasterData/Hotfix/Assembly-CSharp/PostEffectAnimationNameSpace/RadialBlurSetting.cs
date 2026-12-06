using System;

namespace PostEffectAnimationNameSpace;

[Serializable]
public struct RadialBlurSetting
{
	public BoolParam isActive;

	public FloatParam intensity;

	public VectorParam center;
}
