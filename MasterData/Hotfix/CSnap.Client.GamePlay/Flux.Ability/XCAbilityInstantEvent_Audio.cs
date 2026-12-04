using System;
using CustomGamePlay;
using FluxEnum;
using UnityEngine;

namespace Flux.Ability;

[Serializable]
[XCAbilityEventBindLogicTimelineEvent(typeof(TimelineAudioEvent))]
public class XCAbilityInstantEvent_Audio : XCAbilityInstantEvent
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
		FAbilityAudioEvent fAbilityAudioEvent = fae as FAbilityAudioEvent;
		AudioEventName = fAbilityAudioEvent.AudioEventName;
		AudioEventName_3P = fAbilityAudioEvent.AudioEventName_3P;
		FollowEntity = fAbilityAudioEvent.FollowEntity;
		PlayType = fAbilityAudioEvent.PlayType;
		IsOnlyAutonomous = fAbilityAudioEvent.IsOnlyAutonomous;
	}

	public override LogicTimelineEventBase GetLogicTimelineEvent()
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
