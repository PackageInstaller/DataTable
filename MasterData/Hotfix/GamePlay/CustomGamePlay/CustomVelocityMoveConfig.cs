using System;
using UnityEngine;

namespace CustomGamePlay;

[Serializable]
[CreateAssetMenu(fileName = "CustomVelocityMoveConfig.asset", menuName = "移动配置/基础移动配置/CustomVelocityMoveConfig")]
public class CustomVelocityMoveConfig : CommonMovementConfigBase
{
	public CustomVelocityConfig customVelocity;

	public override byte eMoveState => 12;
}
