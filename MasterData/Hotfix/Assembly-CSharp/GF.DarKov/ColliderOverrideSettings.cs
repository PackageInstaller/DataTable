using System;
using UnityEngine;
using UnityEngine.Serialization;

namespace GF.DarKov;

[Serializable]
public struct ColliderOverrideSettings
{
	public IJAICGGAKAP strategy;

	[Tooltip("体积增益阈值，值越大盒子越多越贴合")]
	[Header("MVBB 参数（strategy=MVBB 或 Auto 闭合时生效）")]
	[Range(0.2f, 0.99f)]
	public float mvbbGain;

	[Tooltip("剔除体积占比：切分后体积占比 < 此值的小盒子不生成")]
	[Range(0f, 0.1f)]
	public float mvbbMinVolumeRatio;

	[Tooltip("体素格子边长（米）")]
	[Header("体素参数（strategy=Voxel 或 Auto 非闭合时生效）")]
	public float voxelSize;

	[Tooltip("顶点焊接精度（米）")]
	public float weldGridSize;

	[Tooltip("碎片阈值（千分比），占本物体体素总数。0=不过滤")]
	[FormerlySerializedAs("minBoxVoxels")]
	public int minBoxVoxelPermille;

	public static ColliderOverrideSettings Default => new ColliderOverrideSettings
	{
		strategy = IJAICGGAKAP.Auto,
		mvbbGain = 0.7f,
		mvbbMinVolumeRatio = 0.01f,
		voxelSize = 0.5f,
		weldGridSize = 0.05f,
		minBoxVoxelPermille = 0
	};
}
