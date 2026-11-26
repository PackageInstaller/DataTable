using System;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class Satellite
{
	[Tooltip("速度")]
	public int speed = 3;

	[SerializeField]
	[Range(0f, 360f)]
	[Tooltip("水平位置")]
	public float angle;

	[SerializeField]
	[Range(0f, 1f)]
	[Tooltip("轨道偏移")]
	public float orbitOffset;

	[SerializeField]
	[Range(-85f, 85f)]
	[Tooltip("轨道倾斜")]
	public float inclination = 35f;

	[SerializeField]
	[Range(0.01f, 1f)]
	[Tooltip("卫星大小")]
	public float size = 0.1f;

	public Color color = Color.white;

	[SerializeField]
	[Range(0f, 10f)]
	public float brightness = 1f;
}
