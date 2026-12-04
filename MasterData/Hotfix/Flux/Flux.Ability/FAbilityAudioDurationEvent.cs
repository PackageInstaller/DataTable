using CustomGamePlay;
using Flux.AbilityTrack;
using FluxEnum;
using UnityEngine;

namespace Flux.Ability;

[FEvent("Ability/AudioEffect (持续型)", typeof(FAbilityAudioDurationTrack))]
public class FAbilityAudioDurationEvent : FAbilityDurationEvent
{
	[Header("Audio事件的名称")]
	public string AudioEventName = string.Empty;

	[Header("role使用时, 在3p的Audio事件")]
	public string AudioEventName_3P = string.Empty;

	[Header("Audio事件是否随轨道被中断")]
	public bool InterruptAudioEventsWithTrack;

	[Header("FollowEntity为True时， PlayType无效")]
	public bool FollowEntity;

	public EAudioPlayType PlayType;

	[Header("角色语音枚举 (不要在AudioEventName上面配置角色语音事件)")]
	public ERoleAudioType RoleAudioType;

	[Header("role技能, 是否只在主控播放")]
	public bool IsOnlyAutonomous;

	public override string Text => AudioEventName;

	public override LogicTimelineDurationEventBase GetLogicTimelineEvent()
	{
		return new TimelineAudioDurationEvent
		{
			StartFrame = Start,
			EndFrame = End,
			AudioEventName = AudioEventName,
			AudioEventName_3P = AudioEventName_3P,
			FollowEntity = FollowEntity,
			PlayType = PlayType,
			RoleAudioType = RoleAudioType,
			IsOnlyAutonomous = IsOnlyAutonomous,
			InterruptAudioEventsWithTrack = InterruptAudioEventsWithTrack
		};
	}
}
