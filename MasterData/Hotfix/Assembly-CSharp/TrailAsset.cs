using System.Collections.Generic;
using UnityEngine;

public class TrailAsset : ScriptableObject
{
	[Header("动画拖尾数据")]
	public List<TrailCurveData> trailDataList = new List<TrailCurveData>();
}
