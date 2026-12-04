using System;
using UnityEngine;

namespace Flux;

[Serializable]
public class XCSwitchEvent : XCEvent
{
	[NonSerialized]
	public GameObject self;

	public float blend;

	public int ToFrame;

	public float UnMoveTime;

	public InputEventType InputType;

	public KeyCode keyCode;

	public override void OnTrigger(float timeSinceTrigger, XCEventsRunnerContext context)
	{
		base.OnTrigger(timeSinceTrigger, context);
		if (InputType == InputEventType.Exit)
		{
			(SelfRunner as XCEventsRunner).BreakSkill();
		}
		else if (InputType == InputEventType.Finish)
		{
			(SelfRunner as XCEventsRunner).Finish();
		}
	}
}
