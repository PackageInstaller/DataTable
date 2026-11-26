using System;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class ReflectionSetting : FunctionSetting
{
	public bool isEnabled;

	[Tooltip("反射位置")]
	public Vector3 reflectionPos = Vector3.zero;

	[Tooltip("反射方向")]
	public Vector3 reflectionNormal = Vector3.up;

	[Tooltip("相机反射LayerMask层")]
	public LayerMask layerMask = -1;
}
