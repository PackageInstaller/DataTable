using System;
using UnityEngine;

namespace CustomGamePlay;

[Serializable]
[CreateAssetMenu(fileName = "FlyMoveConfig.asset", menuName = "移动配置/基础移动配置/FlyMoveConfig")]
public class FlyMoveConfig : CommonMovementConfigBase
{
	[Header("上升速度")]
	public float RisingSpeed = 5f;

	[Header("下降速度")]
	public float LandingSpeed = -5f;

	[Header("最大飞行高度")]
	public float Height = 3f;

	[Header("起跳时间")]
	public float JumpTime = 1f;

	[Header("落地时间")]
	public float LandTime = 0.4f;

	[Header("落地动画时长")]
	public float LandAnimationLength = 0.4f;

	public override byte eMoveState => 10;
}
