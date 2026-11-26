using UnityEngine;

namespace Lens.Gameplay.Story;

public enum QTELogicType
{
	[InspectorName("None(无)")]
	None,
	[InspectorName("Play Story(播放剧情)")]
	PlayStory,
	[InspectorName("Battle Victory(战斗胜利)")]
	BattleVictory,
	[InspectorName("Battle Failure(战斗失败)")]
	BattleFailure,
	[InspectorName("Invalidate Speed Track(无效化变速轨道)")]
	InvalidateSpeedTrack,
	[InspectorName("Broadcast(广播)")]
	Broadcast
}
