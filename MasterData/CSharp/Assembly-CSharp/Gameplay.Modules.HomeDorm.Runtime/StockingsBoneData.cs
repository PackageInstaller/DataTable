using System;
using UnityEngine;

namespace Gameplay.Modules.HomeDorm.Runtime;

[Serializable]
public class StockingsBoneData
{
	[Tooltip("骨骼 Transform 数组（固定 4 个）")]
	public string[] boneTransforms = new string[4];

	[Tooltip("骨骼占比")]
	public float t;

	[Tooltip("缩放比例（应用到目标骨骼）")]
	public Vector3 scale;
}
