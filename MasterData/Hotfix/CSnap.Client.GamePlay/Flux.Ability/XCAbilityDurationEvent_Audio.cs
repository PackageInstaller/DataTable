using System;
using CustomGamePlay;
using FluxEnum;
using UnityEngine;

namespace Flux.Ability;

[Serializable]
[XCAbilityEventBindLogicTimelineEvent(typeof(TimelineAudioDurationEvent))]
public class XCAbilityDurationEvent_Audio : XCAbilityDurationEvent
{
	[Header("音频事件的名称")]
	public string AudioEventName = string.Empty;

	[Header("role使用时, 在3p的Audio事件")]
	public string AudioEventName_3P = string.Empty;

	[Header("FollowEntity为True时， PlayType无效")]
	public bool FollowEntity;

	public EAudioPlayType PlayType;

	public bool IsOnlyAutonomous;

	public override void InitializeFrom(FAbilityEvent fae)
	{
		FAbilityAudioDurationEvent fAbilityAudioDurationEvent = fae as FAbilityAudioDurationEvent;
		AudioEventName = fAbilityAudioDurationEvent.AudioEventName;
		AudioEventName_3P = fAbilityAudioDurationEvent.AudioEventName_3P;
		FollowEntity = fAbilityAudioDurationEvent.FollowEntity;
		PlayType = fAbilityAudioDurationEvent.PlayType;
		IsOnlyAutonomous = fAbilityAudioDurationEvent.IsOnlyAutonomous;
	}

	public override LogicTimelineEventBase GetLogicTimelineEvent()
	{
		return new TimelineAudioDurationEvent
		{
			StartFrame = Start,
			EndFrame = End,
			AudioEventName = AudioEventName,
			AudioEventName_3P = AudioEventName_3P,
			FollowEntity = FollowEntity,
			PlayType = PlayType,
			IsOnlyAutonomous = IsOnlyAutonomous
		};
	}
}
