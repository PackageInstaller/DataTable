using System;
using UnityEngine;

namespace CustomGamePlay;

[Serializable]
[CreateAssetMenu(fileName = "DropMoveConfig.asset", menuName = "移动配置/基础移动配置/DropMoveConfig")]
public class DropMoveConfig : CommonMovementConfigBase
{
	[Header("随机抛出垂直范围")]
	public Vector2 dropVerticalRange;

	[Header("随机抛出水平范围")]
	public Vector2 dropHorizontalRange;

	public override byte eMoveState => 9;
}
