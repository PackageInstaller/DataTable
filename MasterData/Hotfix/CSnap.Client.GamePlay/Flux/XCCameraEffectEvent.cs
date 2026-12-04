using System;
using CustomGamePlay;
using Entitas;
using UnityEngine;

namespace Flux;

[Serializable]
public class XCCameraEffectEvent : XCEvent
{
	[Header("效果名")]
	public string EffectName;

	[Header("可选，默认 -1")]
	public float ShakeScaleCurveX = -1f;

	public XCCameraEffectEvent(FCameraEffectEvent cameraEffectEvent)
	{
		EffectName = cameraEffectEvent.EffectName;
		ShakeScaleCurveX = cameraEffectEvent.ShakeScaleCurveX;
	}

	public override void OnTrigger(float timeSinceTrigger, XCEventsRunnerContext context)
	{
		base.OnTrigger(timeSinceTrigger, context);
		Entity entity = PawnUtil.LocalRoleEntity(skillOwner.OwnerWorld);
		if (entity != null)
		{
			CameraUtil.AddCameraEffect(entity, EffectName);
		}
	}
}
