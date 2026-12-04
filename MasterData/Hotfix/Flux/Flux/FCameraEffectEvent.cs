using UnityEngine;

namespace Flux;

[FEvent("Camera/CameraEffect", typeof(FCameraTrack))]
public class FCameraEffectEvent : FEvent
{
	[Header("效果名")]
	public string EffectName;

	[Header("可选，默认 -1")]
	public float ShakeScaleCurveX = -1f;
}
