using System;
using UnityEngine;

namespace CustomGamePlay;

[Serializable]
public class VaultMoveInfo
{
	[Header("对齐起点阶段")]
	public VaultMoveTarget StartPositionAlignment = new VaultMoveTarget();

	[Header("对齐障碍物边缘阶段")]
	public VaultMoveTarget ObstacleEdgeAlignment = new VaultMoveTarget();

	[Header("对齐结束落点阶段")]
	public VaultMoveTarget EndPositionAlignment = new VaultMoveTarget();
}
