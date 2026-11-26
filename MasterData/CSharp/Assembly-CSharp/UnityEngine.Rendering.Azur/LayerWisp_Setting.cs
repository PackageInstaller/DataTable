using System;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class LayerWisp_Setting
{
	[Tooltip("判断是否激活")]
	public bool active;

	[Range(-5f, 5f)]
	[Tooltip("水平旋转的速度")]
	public float rotateSpeed;

	[Range(0f, 2f)]
	[Tooltip("流动噪声的速度")]
	public float noiseSpeed;
}
