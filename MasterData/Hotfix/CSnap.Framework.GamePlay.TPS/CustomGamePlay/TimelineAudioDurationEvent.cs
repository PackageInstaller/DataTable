using CSnap.Core;
using CSnap.Gameplay;
using CSnap.Math;
using Entitas;
using FluxEnum;
using UnityEngine;

namespace CustomGamePlay;

[TimelineEvent(ELogicTimelineEventType.AudioDurationEvent, typeof(LogicTimelineAudioDurationTrack), 10)]
public class TimelineAudioDurationEvent : LogicTimelineDurationEventBase
{
	public string AudioEventName = string.Empty;

	public string AudioEventName_3P = string.Empty;

	public bool FollowEntity;

	public EAudioPlayType PlayType;

	public ERoleAudioType RoleAudioType;

	public bool InterruptAudioEventsWithTrack;

	public bool IsOnlyAutonomous;

	private uint _playingId;

	protected override void OnInit(World world, LogicTimelineDurationEventArgs durationEventArgs)
	{
	}

	protected override LogicTimelineDurationEventBase? OnCopyLogicTimelineEventBase()
	{
		TimelineAudioDurationEvent oneObject = CommonObjectPool.Instance().GetOneObject<TimelineAudioDurationEvent>();
		oneObject.AudioEventName = AudioEventName;
		oneObject.AudioEventName_3P = AudioEventName_3P;
		oneObject.FollowEntity = FollowEntity;
		oneObject.PlayType = PlayType;
		oneObject.RoleAudioType = RoleAudioType;
		oneObject.InterruptAudioEventsWithTrack = InterruptAudioEventsWithTrack;
		oneObject.IsOnlyAutonomous = IsOnlyAutonomous;
		return oneObject;
	}

	protected override void OnTrigger(float curFrameIndex)
	{
		Entity entity = OwnerWorld.GetEntity(OwnerEntityID);
		if (entity != null)
		{
			if (PawnUtil.CheckEntityType(entity, GameTagEnumExtend.MonsterTag))
			{
				PlayAudioEvent_Monster(entity);
			}
			else
			{
				PlayAudioEvent_Player(entity);
			}
			PlayRoleAudio(entity);
		}
	}

	private void PlayRoleAudio(Entity targetEntity)
	{
		IAudioService service = OwnerWorld.GetService<IAudioService>(EServiceType.AudioService);
		if (service != null && targetEntity != null)
		{
			VoiceType voiceType = VoiceType.Skill;
			switch (RoleAudioType)
			{
			case ERoleAudioType.Skill:
				voiceType = VoiceType.Skill;
				break;
			case ERoleAudioType.Dodge:
				voiceType = VoiceType.Dodge;
				break;
			}
			if (RoleAudioType != ERoleAudioType.None)
			{
				service.PostVoiceEx(OwnerWorld, targetEntity.ID, voiceType);
			}
		}
	}

	private void PlayAudioEvent_Monster(Entity targetEntity)
	{
		PlayAudioEvent(targetEntity, AudioEventName);
	}

	private void PlayAudioEvent_Player(Entity targetEntity)
	{
		if (CameraUtil.IsCameraOwnerEntity(OwnerWorld, targetEntity.ID))
		{
			PlayAudioEvent(targetEntity, AudioEventName);
		}
		else if (!string.IsNullOrEmpty(AudioEventName_3P))
		{
			PlayAudioEvent(targetEntity, AudioEventName_3P);
		}
		else if (!IsOnlyAutonomous)
		{
			PlayAudioEvent(targetEntity, AudioEventName);
		}
	}

	private void PlayAudioEvent(Entity targetEntity, string audio)
	{
		if (FollowEntity)
		{
			_playingId = AudioUtil.PostEvent_u(OwnerWorld, OwnerEntityID, audio);
		}
		else
		{
			if (!(targetEntity.GetEntityActor<IEntityActor>() is IViewExtend viewExtend))
			{
				return;
			}
			GameObject logicGameObject = viewExtend.GetLogicGameObject();
			float3 position = float3.zero;
			if ((bool)logicGameObject)
			{
				switch (PlayType)
				{
				case EAudioPlayType.Foot:
					position = logicGameObject.transform.position.ToFloat3();
					break;
				case EAudioPlayType.Center:
					position = AIViewUtility.GetCenter(targetEntity);
					break;
				case EAudioPlayType.Head:
					position = AIViewUtility.GetEyeHeightPoint(targetEntity);
					break;
				}
				_playingId = AudioUtil.PostEvent_u(OwnerWorld, audio, position);
			}
		}
	}

	protected override void OnFinish()
	{
		if (InterruptAudioEventsWithTrack && _playingId != 0)
		{
			AudioUtil.StopPlayingID(OwnerWorld, _playingId);
			_playingId = 0u;
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		AudioEventName = string.Empty;
		AudioEventName_3P = string.Empty;
		FollowEntity = false;
		PlayType = EAudioPlayType.Center;
		IsOnlyAutonomous = false;
		_playingId = 0u;
	}
}
