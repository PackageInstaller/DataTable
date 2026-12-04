using CSnap.Core;
using CSnap.Gameplay;
using CSnap.Math;
using Entitas;
using FluxEnum;
using UnityEngine;

namespace CustomGamePlay;

[TimelineEvent(ELogicTimelineEventType.AudioInstantEvent, typeof(LogicTimelineAudioTrack), 20)]
public class TimelineAudioEvent : LogicTimelineInstantEventBase
{
	public string AudioEventName = string.Empty;

	public string AudioEventName_3P = string.Empty;

	public bool FollowEntity;

	public EAudioPlayType PlayType;

	public bool IsOnlyAutonomous;

	protected override void OnInit(World world, LogicTimelineInstantEventArgs instantArgs)
	{
	}

	protected override LogicTimelineInstantEventBase? OnCopyLogicTimelineEventBase()
	{
		TimelineAudioEvent oneObject = CommonObjectPool.Instance().GetOneObject<TimelineAudioEvent>();
		oneObject.AudioEventName = AudioEventName;
		oneObject.AudioEventName_3P = AudioEventName_3P;
		oneObject.FollowEntity = FollowEntity;
		oneObject.IsOnlyAutonomous = IsOnlyAutonomous;
		oneObject.PlayType = PlayType;
		return oneObject;
	}

	protected override void OnExecute(float curFrameIndex)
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
			AudioUtil.PostEvent_u(OwnerWorld, OwnerEntityID, audio);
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
				AudioUtil.PostEvent_u(OwnerWorld, audio, position);
			}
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
	}
}
