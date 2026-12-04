using System;
using UnityEngine;

namespace CustomGamePlay;

[Serializable]
[CreateAssetMenu(fileName = "BaseIdleConfig.asset", menuName = "移动配置/基础移动配置/BaseIdleConfig")]
public class BaseIdleConfig : CommonMovementConfigBase
{
	public float casualWaitTime = 10f;

	public override byte eMoveState => 0;
}
