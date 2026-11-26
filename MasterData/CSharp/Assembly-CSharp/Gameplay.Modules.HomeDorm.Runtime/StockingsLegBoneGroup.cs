using System;
using System.Collections.Generic;
using UnityEngine;

namespace Gameplay.Modules.HomeDorm.Runtime;

[Serializable]
public class StockingsLegBoneGroup
{
	[Tooltip("腿部来源骨骼列表")]
	public string[] secBones = new string[4];

	[Tooltip("腿部来源骨骼列表")]
	public List<StockingsBoneData> sourceBones = new List<StockingsBoneData>();

	[Tooltip("腿部目标骨骼列表")]
	public List<StockingsBoneData> targetBones = new List<StockingsBoneData>();
}
