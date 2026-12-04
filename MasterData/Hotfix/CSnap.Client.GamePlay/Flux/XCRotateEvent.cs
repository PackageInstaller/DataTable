using System;
using UnityEngine;

namespace Flux;

[Serializable]
public class XCRotateEvent : XCLineEvent
{
	private Vector3 angle;

	public override void OnTrigger(float timeSinceTrigger, XCEventsRunnerContext context)
	{
		base.OnTrigger(timeSinceTrigger, context);
		OwnerTF.eulerAngles = angle;
	}

	public override void ApplyDetalVec(Vector3 detalMove)
	{
		angle += detalMove;
		OwnerTF.eulerAngles = angle;
	}
}
