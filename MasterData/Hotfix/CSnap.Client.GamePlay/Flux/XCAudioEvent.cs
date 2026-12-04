using System;
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.Math;
using CustomGamePlay;
using Entitas;
using FluxEnum;
using UnityEngine;

namespace Flux;

[Serializable]
public class XCAudioEvent : XCEvent
{
	public FAudioEventData Data;

	private uint _playingId;

	public XCAudioEvent(FAudioEvent audioEvent)
	{
		Data = audioEvent.Data;
	}

	public override void OnTrigger(float timeSinceTrigger, XCEventsRunnerContext context)
	{
		base.OnTrigger(timeSinceTrigger, context);
		skillOwner.OwnerWorld.GetService<IAudioService>(EServiceType.AudioService);
		Entity entity = skillOwner.OwnerWorld.GetEntity(skillOwner.OwnerEntityId);
		if (Data.FollowEntity)
		{
			_playingId = AudioUtil.PostEvent_u(skillOwner.OwnerWorld, skillOwner.OwnerEntityId, Data.AudioName);
		}
		else
		{
			if (entity == null || !(entity.GetEntityActor<IEntityActor>() is IViewExtend viewExtend))
			{
				return;
			}
			GameObject logicGameObject = viewExtend.GetLogicGameObject();
			float3 position = float3.zero;
			if ((bool)logicGameObject)
			{
				switch (Data.PlayType)
				{
				case EAudioPlayType.Foot:
					position = logicGameObject.transform.position.ToFloat3();
					break;
				case EAudioPlayType.Center:
					position = AIViewUtility.GetCenter(entity);
					break;
				case EAudioPlayType.Head:
					position = AIViewUtility.GetEyeHeightPoint(entity);
					break;
				}
				_playingId = AudioUtil.PostEvent_u(skillOwner.OwnerWorld, Data.AudioName, position);
			}
		}
	}

	private void StopAudio()
	{
		AudioUtil.StopPlayingID(skillOwner.OwnerWorld, _playingId);
		_playingId = 0u;
	}

	public override void OnFinish()
	{
		base.OnFinish();
		StopAudio();
	}

	public override void OnReset()
	{
		base.OnReset();
		StopAudio();
	}
}
