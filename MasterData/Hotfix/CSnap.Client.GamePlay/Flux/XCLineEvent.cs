using System;
using DG.Tweening;
using UnityEngine;
using XCTools;

namespace Flux;

[Serializable]
public class XCLineEvent : XCEvent
{
	public Vector3 startVec;

	public Vector3 endVec;

	[NonSerialized]
	public float lastTime;

	public Ease easeType = Ease.Linear;

	public Vector3 move => endVec - startVec;

	public override void OnTrigger(float timeSinceTrigger, XCEventsRunnerContext context)
	{
		base.OnTrigger(timeSinceTrigger, context);
		lastTime = 0f;
	}

	public override void OnUpdateEvent(int frame, float timeSinceTrigger)
	{
		base.OnUpdateEvent(frame, timeSinceTrigger);
		float t = timeSinceTrigger / LengthTime;
		Vector3 detalMove = GetVec3Value(t) - GetVec3Value(lastTime);
		lastTime = t;
		ApplyDetalVec(detalMove);
	}

	public virtual void ApplyDetalVec(Vector3 detalMove)
	{
	}

	public virtual Vector3 GetVec3Value(float t)
	{
		float t2 = DOVirtual.EasedValue(0f, 1f, t, easeType);
		return MathTool.LinearVec3(startVec, endVec, t2);
	}

	public void ChageDir(float angle)
	{
		startVec = MathTool.ChageDir(startVec, angle);
		endVec = MathTool.ChageDir(endVec, angle);
	}

	public void ChangeOffset(Vector3 offset)
	{
		startVec += offset;
		endVec += offset;
	}

	public Vector3 RotateRound(Vector3 position, Vector3 center, Vector3 axis, float angle)
	{
		return Quaternion.AngleAxis(angle, axis) * (position - center) + center;
	}
}
