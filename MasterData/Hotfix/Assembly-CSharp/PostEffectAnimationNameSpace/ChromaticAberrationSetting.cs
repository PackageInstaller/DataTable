using System;

namespace PostEffectAnimationNameSpace;

[Serializable]
public struct ChromaticAberrationSetting
{
	public BoolParam isActive;

	public FloatParam intensity;
}
