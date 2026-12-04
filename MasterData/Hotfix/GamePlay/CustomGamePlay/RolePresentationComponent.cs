using CSnap.Core;
using CSnap.Math;

namespace CustomGamePlay;

[Game]
[DontSerialize]
public class RolePresentationComponent : BaseComponent
{
	public float lerpTime = 0.3f;

	public float positionFollowSpeed = 10f;

	public float rotationFollowSpeed = 10f;

	public float positionLerpTime = 0.05f;

	public ELerpMode lerpMode;

	public bool ignoreLerpOnY;

	public float3 curVelocity = float3.zero;

	public float maxDiffer = 10f;

	public float maxSpeed = 100f;

	public override void OnReset()
	{
		lerpTime = 0.3f;
		positionFollowSpeed = 10f;
		rotationFollowSpeed = 10f;
		positionLerpTime = 0.05f;
		lerpMode = ELerpMode.SmoothDamp;
		ignoreLerpOnY = false;
		curVelocity = float3.zero;
		maxDiffer = 10f;
		maxSpeed = 100f;
	}
}
