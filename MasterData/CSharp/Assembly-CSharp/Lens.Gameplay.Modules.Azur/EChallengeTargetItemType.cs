using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public enum EChallengeTargetItemType
{
	[InspectorName("数量目标")]
	Counter = 0,
	[InspectorName("限时目标")]
	TimeLimit = 1,
	[InspectorName("限时数量目标")]
	TimeLimitCounter = 2,
	[InspectorName("副本内目标")]
	Dungeon = 3,
	[InspectorName("血量目标")]
	TargetHp = 4,
	[InspectorName("玩法数量目标")]
	PlayableCounter = 5,
	[InspectorName("通用目标")]
	Comm = 1000
}
