using CSnap.Core;
using CSnap.Math;

[Game]
[DontSerialize]
public class TransformPosition4LerpComponent : BaseComponent
{
	public float3 LastPosition;

	public float3 TargetPosition;

	public float3 ViewPosition;

	public float LastLerpTime;

	public float LerpTime;

	public bool NeedLerp;

	public bool IsHide;

	public float3 BeginLerpPosition;

	public float3 CurrentLerpPosition;

	public override void OnReset()
	{
		LastPosition = float3.zero;
		TargetPosition = float3.zero;
		ViewPosition = float3.zero;
		LerpTime = 0f;
		LastLerpTime = 0f;
		NeedLerp = false;
		IsHide = false;
		BeginLerpPosition = float3.zero;
		CurrentLerpPosition = float3.zero;
	}
}
