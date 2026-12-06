using System;

namespace PostEffectAnimationNameSpace;

[Serializable]
public struct LensDistortionSetting
{
	public BoolParam isActive;

	public Vector1Param intensity;

	public FloatParam xMultiplier;

	public FloatParam yMultiplier;

	public Vector2Param center;

	public Vector1Param scale;
}
