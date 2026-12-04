using System;
using System.Collections.Generic;
using CSnap.Math;
using UnityEngine;

namespace CustomGamePlay;

[Serializable]
[CreateAssetMenu(fileName = "PathMoveConfig.asset", menuName = "移动配置/基础移动配置/PathMoveConfig")]
public class PathMoveConfig : CommonMovementConfigBase
{
	public AnimationCurve speedCurve;

	public List<float3> followPath;

	public override byte eMoveState => 5;

	public PathMoveConfig(List<float3> followPath, AnimationCurve speedCurve)
	{
		this.followPath = followPath;
		this.speedCurve = speedCurve;
	}
}
