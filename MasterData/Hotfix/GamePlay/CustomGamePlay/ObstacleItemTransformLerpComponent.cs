using CSnap.Core;
using CSnap.Math;

namespace CustomGamePlay;

[Game]
[DontSerialize]
public class ObstacleItemTransformLerpComponent : BaseComponent
{
	public float3 LastLogicPosition;

	public float3 CurrentLogicPosition;

	public float3 CurrentPosition;

	public quaternion CurrentRotation;

	public bool FinishInit;

	public bool FinishInitFollow;

	public float ElapsedTime;

	public uint FollowEntityId;

	public float3 FollowOffset;

	public override void OnReset()
	{
		LastLogicPosition = float3.zero;
		CurrentPosition = float3.zero;
		CurrentLogicPosition = float3.zero;
		CurrentRotation = quaternion.identity;
		FinishInit = false;
		FinishInitFollow = false;
		ElapsedTime = 0f;
		FollowEntityId = 0u;
		FollowOffset = float3.zero;
	}
}
