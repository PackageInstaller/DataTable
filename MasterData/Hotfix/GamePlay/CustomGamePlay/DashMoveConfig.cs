using System;
using UnityEngine;

namespace CustomGamePlay;

[Serializable]
[CreateAssetMenu(fileName = "DashMoveConfig.asset", menuName = "移动配置/基础移动配置/DashMoveConfig")]
public class DashMoveConfig : DisplacementCurveMoveConfig
{
	[Tooltip("CD时间")]
	public float cooldownTime;

	[Tooltip("是否持续时间结束再进入CD")]
	public bool cdAfterDuration;

	[Tooltip("空中能否进入位移运动")]
	public bool canMoveInAir;

	public override byte eMoveState => 6;
}
