using System;
using UnityEngine;

namespace Flux;

[Serializable]
public class XCTriggerEvent : XCEvent
{
	[SerializeField]
	public CubeRange cubeRange;

	private ITriggerEventImpl _impl;

	public FTriggerInfo TriggerInfo;

	public override void Init(SkillOwner skillOwner, XCEventsTrack eventOwner)
	{
		base.Init(skillOwner, eventOwner);
		_impl = skillOwner.triggerImpl;
		_impl.Init(cubeRange, skillOwner, TriggerInfo);
	}

	public override void OnUpdateEvent(int frame, float timeSinceTrigger)
	{
		base.OnUpdateEvent(frame, timeSinceTrigger);
		_impl.OnUpdateEvent(frame, timeSinceTrigger);
	}

	public override void OnFinish()
	{
		base.OnFinish();
		_impl.OnFinish();
	}
}
