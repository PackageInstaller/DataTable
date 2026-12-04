using System;
using UnityEngine;

namespace CustomGamePlay;

[Serializable]
[CreateAssetMenu(fileName = "AdditiveIdleConfig.asset", menuName = "移动配置/Additive移动配置/AdditiveIdleConfig")]
public class AdditiveIdleConfig : AdditiveMovementConfigBase
{
	public override byte eMoveState => 0;
}
