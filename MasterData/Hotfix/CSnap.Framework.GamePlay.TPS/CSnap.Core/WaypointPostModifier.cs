using System;
using ParadoxNotion.Design;
using UnityEngine;

namespace CSnap.Core;

[Serializable]
public struct WaypointPostModifier
{
	[UnityEngine.Header("圆形范围")]
	[Name("圆形半径", 0)]
	public float SphereRadius;

	[Name("圆形分数添加（可为负数）", 0)]
	public float SphereScoreAdd;

	[UnityEngine.Header("扇形范围")]
	[Name("扇形半径", 0)]
	public float SectorRadius;

	[Name("扇形角度", 0)]
	public float SectorAbsAngleDegree;

	[Name("扇形分数添加（可为负数）", 0)]
	public float SectorScoreAdd;
}
