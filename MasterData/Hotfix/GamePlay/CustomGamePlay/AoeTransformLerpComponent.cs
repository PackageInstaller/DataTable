using CSnap.Core;
using CSnap.Math;

namespace CustomGamePlay;

[Game]
[DontSerialize]
public class AoeTransformLerpComponent : BaseComponent
{
	public float3 LastLogicPosition;

	public float3 CurrentLogicPosition;

	public float3 CurrentPosition;

	public float3 ExecuteCurrentPosition;

	public bool FinishInit;

	public bool FinishInitFollow;

	public float ElapsedTime;

	public override void OnReset()
	{
		LastLogicPosition = float3.zero;
		CurrentPosition = float3.zero;
		CurrentLogicPosition = float3.zero;
		ExecuteCurrentPosition = float3.zero;
		FinishInit = false;
		FinishInitFollow = false;
		ElapsedTime = 0f;
	}
}
