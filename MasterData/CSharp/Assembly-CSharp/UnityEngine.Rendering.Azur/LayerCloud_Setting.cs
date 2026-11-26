using System;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class LayerCloud_Setting
{
	[Tooltip("用来判断是否开启这个cloud")]
	public bool active;

	[Tooltip("用来显示的云朵编号索引, 详情看文档")]
	[Range(0f, 255f)]
	public int indexMask = 255;

	[Tooltip("开启动画的编号索引, 详情看文档")]
	[Range(0f, 255f)]
	public int fadeMask;

	[Tooltip("噪声动画流动速度")]
	public float noiseSpeed;

	[Tooltip("噪声动画扭曲强度")]
	public float noisePower;

	public bool useFog;

	public bool useColorLinear { get; set; }

	public bool lastColorLinear { get; set; }
}
