using CSnap.Core;
using CSnap.Math;

[Game]
[DontSerialize]
public class WeaponShareFireLogicLerpComponent : BaseComponent
{
	public float3 LastPunchAngle;

	public float3 TargetPunchAngle;

	public float3 PunchAngle;

	public float3 m_lastLerpAimAngle;

	public float LerpTime;

	public float LastLerpTime;

	public float3 BeginLerpAngle;

	public float3 CurrentLerpAngle;

	public override void OnReset()
	{
		LastPunchAngle = float3.zero;
		TargetPunchAngle = float3.zero;
		PunchAngle = float3.zero;
		m_lastLerpAimAngle = float3.zero;
		LerpTime = 0f;
		LastLerpTime = 0f;
		BeginLerpAngle = float3.zero;
		CurrentLerpAngle = float3.zero;
	}
}
