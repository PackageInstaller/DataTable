using System;

namespace PostEffectAnimationNameSpace;

[Serializable]
public struct ColorAdjustmentsSetting
{
	public BoolParam isActive;

	public Vector1Param postExposure;

	public Vector1Param contrast;

	public ColorParam colorFilter;

	public Vector1Param hueShift;

	public Vector1Param saturation;
}
