using System;

namespace PostEffectAnimationNameSpace;

[Serializable]
public struct PaniniProjectionSetting
{
	public BoolParam isActive;

	public FloatParam distance;

	public FloatParam cropToFit;
}
