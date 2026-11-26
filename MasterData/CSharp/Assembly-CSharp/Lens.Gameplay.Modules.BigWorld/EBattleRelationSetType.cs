using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public enum EBattleRelationSetType
{
	[InspectorName("非法")]
	Invalid,
	[InspectorName("怪物组")]
	EnemyGroup,
	[InspectorName("玩家")]
	Player
}
