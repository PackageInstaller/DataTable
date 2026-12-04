using System;
using UnityEngine;

namespace CustomGamePlay;

[Serializable]
[CreateAssetMenu(fileName = "CommonProceduralMoveConfig.asset", menuName = "移动配置/基础移动配置/CommonProceduralMoveConfig")]
public class CommonProceduralMoveConfig : DisplacementCurveMoveConfig
{
	public override byte eMoveState => 11;
}
