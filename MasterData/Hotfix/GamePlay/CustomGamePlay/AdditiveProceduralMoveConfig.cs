using System;
using UnityEngine;

namespace CustomGamePlay;

[Serializable]
[CreateAssetMenu(fileName = "AdditiveProceduralMoveConfig.asset", menuName = "移动配置/Additive移动配置/AdditiveProceduralMoveConfig")]
public class AdditiveProceduralMoveConfig : AdditiveMovementConfigBase
{
	[SerializeField]
	public DisplacementCurveConfig CurveConfig;

	[Header("落地时停止")]
	public bool stopOnGroundHit;

	public override byte eMoveState => 2;
}
