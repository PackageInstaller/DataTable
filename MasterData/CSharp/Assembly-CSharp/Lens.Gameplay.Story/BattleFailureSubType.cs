using UnityEngine;

namespace Lens.Gameplay.Story;

public enum BattleFailureSubType
{
	[InspectorName("Return World(返回大世界)")]
	ReturnWorld,
	[InspectorName("Replay Story(重播剧情)")]
	ReplayStory,
	[InspectorName("Failure Settlement Then Replay(玩法失败)")]
	FailureSettlementThenReplay
}
