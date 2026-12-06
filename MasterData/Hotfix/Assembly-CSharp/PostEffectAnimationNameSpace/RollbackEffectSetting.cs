using System;

namespace PostEffectAnimationNameSpace;

[Serializable]
public struct RollbackEffectSetting
{
	public BoolParam isActive;

	public BoolParam isEnabled;

	public Vector3Param intensity;

	public Vector4Param textureTiling;

	public Vector2Param texturePanner;
}
