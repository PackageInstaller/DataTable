using System;
using UnityEngine;

namespace CustomGamePlay;

[Serializable]
[CreateAssetMenu(fileName = "VaultMoveConfig.asset", menuName = "移动配置/基础移动配置/VaultMoveConfig")]
public class VaultMoveConfig : CommonMovementConfigBase
{
	[Header("翻越动画基准高度")]
	public float animBaseHeight = 0.9f;

	[Header("翻越检测持续时间，用来防误触的")]
	public float detectedVaultContinuousTime = 0.25f;

	public VaultMovePawnSetting pawnSetting;

	[HideInInspector]
	public VaultMoveType moveType;

	[HideInInspector]
	public ObstacleHeight obstacleType;

	[Header("翻越运动配置")]
	public VaultMoveInfo vaultMoveInfo = new VaultMoveInfo();

	[HideInInspector]
	[Header("攀爬运动配置")]
	public VaultMoveInfo climbMoveInfo = new VaultMoveInfo();

	public override byte eMoveState => 13;

	public VaultMoveInfo GetCurrentMoveInfo()
	{
		return moveType switch
		{
			VaultMoveType.VaultMove => vaultMoveInfo, 
			VaultMoveType.ClimbMove => climbMoveInfo, 
			_ => null, 
		};
	}

	public void SetTargetInfo(VaultMoveTargetInfo info)
	{
		moveType = info.VaultMoveType;
		obstacleType = info.ObstacleType;
		VaultMoveInfo currentMoveInfo = GetCurrentMoveInfo();
		currentMoveInfo.StartPositionAlignment.targetPoint = info.StartPoint;
		currentMoveInfo.ObstacleEdgeAlignment.targetPoint = info.EdgePoint;
		currentMoveInfo.EndPositionAlignment.targetPoint = info.EndPoint;
	}
}
