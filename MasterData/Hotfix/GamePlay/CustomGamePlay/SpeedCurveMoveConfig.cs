using System;
using CSnap.Math;
using UnityEngine;

namespace CustomGamePlay;

[Serializable]
[CreateAssetMenu(fileName = "SpeedCurveMoveConfig.asset", menuName = "移动配置/基础移动配置/SpeedCurveMoveConfig")]
public class SpeedCurveMoveConfig : CommonMovementConfigBase
{
	public AnimationCurve speedCurve;

	public float3 moveDir;

	public override byte eMoveState => 4;

	public SpeedCurveMoveConfig(AnimationCurve speedCurve, float3 moveDir)
	{
		this.speedCurve = speedCurve;
		this.moveDir = moveDir;
	}
}
