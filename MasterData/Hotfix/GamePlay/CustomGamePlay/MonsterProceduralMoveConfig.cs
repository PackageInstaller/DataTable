using System;
using UnityEngine;

namespace CustomGamePlay;

[Serializable]
[CreateAssetMenu(fileName = "MonsterProceduralMoveConfig.asset", menuName = "移动配置/基础移动配置/MonsterProceduralMoveConfig")]
public class MonsterProceduralMoveConfig : DisplacementCurveMoveConfig
{
	public override byte eMoveState => 7;
}
