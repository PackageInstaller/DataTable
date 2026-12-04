using CSnap.Core;
using CSnap.Math;

namespace CustomGamePlay;

[Game]
[DontSerialize]
public class BulletTransformLerpComponent : BaseComponent
{
	public float3 LastLogicPosition;

	public float3 CurrentLogicPosition;

	public float3 CurrentPosition;

	public float ElapsedTime;

	public override void OnReset()
	{
		LastLogicPosition = float3.zero;
		CurrentPosition = float3.zero;
		CurrentLogicPosition = float3.zero;
		ElapsedTime = 0f;
	}
}
