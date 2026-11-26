using System;
using UnityEngine;

namespace Lens.Gameplay.Story;

[Serializable]
public class QTELogicItem
{
	public QTELogicType logicType;

	[Tooltip("剧情ID")]
	public int storyId;

	[Tooltip("PlayStory：Callback=抑制后续 QTE + 当前剧情真正结束（storyRealEndCallback）后再播 storyId，不当帧 Stop；Interrupt=当帧 Stop 后 RealEnd 接龙。BattleVictory：Callback=剧情 RealEnd 后派发胜利（不当帧 Stop）；Interrupt=当帧 Stop+派发。BattleFailure：Callback=剧情 RealEnd 后派发失败事件；Interrupt=当帧派发。子类型含义见 failureSubType。")]
	public PlayStoryMode playMode;

	[Tooltip("Battle Failure：ReturnWorld=弹 PageQTEFailureSettlement（仅返回向）+ PauseOnReview，关页 Interrupt=Stop 回大世界、Callback=ContinueFragEnd。ReplayStory=不弹失败结算，直接按 replayStoryId+playMode 重播剧情。FailureSettlementThenReplay=弹失败结算，关页后按 replayStoryId 重播（重新挑战）。")]
	public BattleFailureSubType failureSubType;

	[Tooltip("Battle Failure：ReplayStory/FailureSettlementThenReplay 时为要重播的剧情 ID（<=0 仅打日志并清理，不播片）。ReturnWorld 时事件仍会带上该字段，Handler 不读，可不填。")]
	public int replayStoryId;

	[Tooltip("变速轨道ID，与 StoryTimeScaleClip.trackId 一致")]
	public int speedTrackId;

	[Tooltip("广播目标")]
	public string broadcastTarget = "";

	[Tooltip("目标序号或ID")]
	public int broadcastIndexOrId;

	[Tooltip("QTEStoryEnd=接龙链最后一幕 RealEnd 后派发；其它=成功/失败当帧立即派发。")]
	public QTEBroadcastEventType broadcastEventType;

	[Tooltip("整型参数")]
	public int broadcastIntParam;

	[Tooltip("浮点参数")]
	public float broadcastFloatParam;

	[Tooltip("布尔参数")]
	public bool broadcastBoolParam;

	[Tooltip("字符串参数")]
	public string broadcastStringParam = "";
}
