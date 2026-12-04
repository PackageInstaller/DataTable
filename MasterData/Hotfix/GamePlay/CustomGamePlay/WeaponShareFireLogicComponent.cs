using CSnap.Core;
using CSnap.Math;

namespace CustomGamePlay;

[Game]
[DontSerialize]
public class WeaponShareFireLogicComponent : BaseComponent
{
	public float3 m_lastAimAngle = float3.zero;

	public float3 m_PunchAngle = float3.zero;

	public float3 m_punchAngleVel = float3.zero;

	public float3 m_nextPunchAngle = float3.zero;

	public override void OnReset()
	{
		m_PunchAngle = float3.zero;
		m_lastAimAngle = float3.zero;
		m_punchAngleVel = float3.zero;
		m_nextPunchAngle = float3.zero;
	}
}
