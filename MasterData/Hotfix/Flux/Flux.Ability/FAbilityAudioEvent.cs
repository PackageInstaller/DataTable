using CustomGamePlay;
using Flux.AbilityTrack;
using FluxEnum;
using UnityEngine;

namespace Flux.Ability;

[FEvent("Ability/AudioEffect (触发型)", typeof(FAbilityAudioTrack))]
public class FAbilityAudioEvent : FAbilityInstantEvent
{
	[Header("Audio事件的名称")]
	public string AudioEventName = string.Empty;

	[Header("role使用时, 在3p的Audio事件")]
	public string AudioEventName_3P = string.Empty;

	[Header("FollowEntity为True时， PlayType无效")]
	public bool FollowEntity;

	public EAudioPlayType PlayType;

	[Header("role技能, 是否只在主控播放")]
	public bool IsOnlyAutonomous;

	public override string Text => AudioEventName;

	public override LogicTimelineInstantEventBase GetLogicTimelineEvent()
	{
		return new TimelineAudioEvent
		{
			ExecuteFrame = Start,
			AudioEventName = AudioEventName,
			AudioEventName_3P = AudioEventName_3P,
			FollowEntity = FollowEntity,
			PlayType = PlayType,
			IsOnlyAutonomous = IsOnlyAutonomous
		};
	}
}
