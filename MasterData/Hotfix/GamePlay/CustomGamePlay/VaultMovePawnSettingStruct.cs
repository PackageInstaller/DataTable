using System;
using UnityEngine;

namespace CustomGamePlay;

[Serializable]
public struct VaultMovePawnSettingStruct
{
	[Header("翻越时容许落点比起点最高高多少")]
	public float MaxVaultStepHeight = 0.4f;

	[Header("开始检测障碍的最大距离")]
	public float DetectedObstacleDistance = 1.5f;

	[Header("开始翻越的最大距离")]
	public float ObstacleStraightLineDistance = 0.5f;

	[Header("可以翻越的角度范围,小于80度,过大会导致性能开销问题")]
	public float StartVaultAngle = 45f;

	[Header("确定手扶的边缘点距离射线检测命中点的距离，不会加上角色raidus半径")]
	public float EdgeOffset = 0.1f;

	[Header("确定落点时偏移的距离,会加上角色raidus半径作为最终落点")]
	public float EndOffset = 0.1f;

	[Header("角色身体半径")]
	public float BodyRadius = 0.4f;

	[Header("确定起点时向下探测的距离")]
	public float DownRayLength = 10f;

	[Header("确定起点时最多容许起点比当前Y少多少")]
	public float StartPointYMaxOffset = 0.5f;

	[Header("障碍类型与配置的字典，其中Top并不直接使用，只是作为天花板来向下做射线")]
	public GamePlaySerializableDictionary<ObstacleHeight, ObstacleTypeConfig> ObstacleTypeDict = new GamePlaySerializableDictionary<ObstacleHeight, ObstacleTypeConfig>();

	public VaultMovePawnSettingStruct()
	{
		ObstacleTypeDict.AddKeyAndValue(ObstacleHeight.Low, new ObstacleTypeConfig
		{
			IsVaultable = true,
			Height = 0.5f,
			VaultalbeWidth = 1f
		});
		ObstacleTypeDict.AddKeyAndValue(ObstacleHeight.Medium, new ObstacleTypeConfig
		{
			IsVaultable = true,
			Height = 1f,
			VaultalbeWidth = 1f
		});
		ObstacleTypeDict.AddKeyAndValue(ObstacleHeight.High, new ObstacleTypeConfig
		{
			IsVaultable = false,
			Height = 1.5f,
			VaultalbeWidth = 1f
		});
		ObstacleTypeDict.AddKeyAndValue(ObstacleHeight.Top, new ObstacleTypeConfig
		{
			IsVaultable = false,
			Height = 2.5f,
			VaultalbeWidth = 1f
		});
	}
}
