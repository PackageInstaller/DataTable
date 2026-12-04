using System;
using UnityEngine;
using UnityEngine.Serialization;

namespace CustomGamePlay;

[Serializable]
[CreateAssetMenu(fileName = "AdditiveCustomVelocityMoveConfig.asset", menuName = "移动配置/Additive移动配置/AdditiveCustomVelocityMoveConfig")]
public class AdditiveCustomVelocityMoveConfig : AdditiveMovementConfigBase
{
	[FormerlySerializedAs("customVelocityMove")]
	public CustomVelocityConfig customVelocity;

	public override byte eMoveState => 1;
}
