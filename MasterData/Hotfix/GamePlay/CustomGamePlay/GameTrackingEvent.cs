using System.Collections.Generic;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class GameTrackingEvent : GameEvent
{
	public eTrackingEventType TrackingEvent;

	public override void Initialize()
	{
		EventType = GAME_EVENT_TYPE.TrackingEvent;
	}

	public override void ProcessEvent(World world, GameStaticsDetailComponent gameStaticsDetailComp)
	{
		bool flag = GameModeUtils.IsPVEMode(world);
		foreach (KeyValuePair<uint, PlayerPermanentStaticsDetail> item in gameStaticsDetailComp.PlayerPermanentStaticsDetail)
		{
			if (!flag)
			{
				Entity entity = world.GetEntity(item.Key);
				TrackingUtils.AddTrackingEvent(world, TrackingEvent, gameStaticsDetailComp, entity, null, out TrackingData _);
			}
		}
	}

	public override void Reset()
	{
		TrackingEvent = eTrackingEventType.None;
	}
}
