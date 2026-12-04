using System;
using UnityEngine;

namespace CustomGamePlay;

[Serializable]
[CreateAssetMenu(fileName = "AbilityJumpMoveConfig.asset", menuName = "移动配置/基础移动配置/AbilityJumpMoveConfig")]
public class AbilityJumpMoveConfig : JumpMoveConfig
{
	public override byte eMoveState => 8;
}
