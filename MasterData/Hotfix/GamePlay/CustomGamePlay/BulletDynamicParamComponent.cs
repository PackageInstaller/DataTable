using CSnap.Core;
using CSnap.Math;

namespace CustomGamePlay;

[Game]
[DontSerialize]
public class BulletDynamicParamComponent : BaseComponent
{
	public float3 EndPosition;

	public uint TargetEntityId;

	public float ProjectilePitchAngle;

	public float ProjectileGravity;

	public float3 ProjectileInitVelocity;

	public float3 InitialForwardVector;

	public override void OnReset()
	{
		EndPosition = 0;
		TargetEntityId = 0u;
		ProjectilePitchAngle = 0f;
		ProjectileGravity = 0f;
		ProjectileInitVelocity = 0;
		InitialForwardVector = 0;
	}
}
