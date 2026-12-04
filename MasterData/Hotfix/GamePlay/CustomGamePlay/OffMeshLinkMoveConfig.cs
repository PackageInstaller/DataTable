using System;
using UnityEngine;

namespace CustomGamePlay;

[Serializable]
[CreateAssetMenu(fileName = "OffMeshLinkMoveConfig.asset", menuName = "移动配置/基础移动配置/OffMeshLinkMoveConfig")]
public class OffMeshLinkMoveConfig : CommonMovementConfigBase
{
	[Header("水平速度")]
	public float Speed = 5f;

	public override byte eMoveState => 14;
}
