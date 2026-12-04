using CSnap.Core;

namespace CustomGamePlay;

[Game]
[DontSerialize]
public class WeaponScopeLocalComponent : BaseComponent
{
	public float OriginFov;

	public float TargetFov;

	public float ZoomInFovSpeed;

	public float ZoomOutFovSpeed;

	public bool IsZoomFinished;

	public bool IsZoomRecoverEntered;

	public override void OnReset()
	{
		OriginFov = 0f;
		TargetFov = 0f;
		ZoomInFovSpeed = 0f;
		ZoomOutFovSpeed = 0f;
		IsZoomFinished = false;
		IsZoomRecoverEntered = false;
	}
}
