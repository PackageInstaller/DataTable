using CSnap.Core;
using CSnap.Math;

namespace CustomGamePlay;

public class WeaponFireLogicInstantComponent : BaseFireLogicComponent
{
	public bool m_bReachUpMax;

	public bool m_bReachSideMax;

	public AcInt m_CurrentRecoilDirection = 0;

	public bool m_bRecoverRecoilByGetHit;

	public float m_ShotSpreadX;

	public float m_ShotSpreadY;

	public float m_CurrentCrosshairInaccuracy;

	public AcInt m_LastStateIdx = 0;

	public EScopeMode MEScopeMode;

	public float m_remainShotFireAmount;

	public AcInt m_currRealShotFireAmount = 0;

	public float3 m_lastPunchAngle;

	public float2 m_punchAngleOffset;

	public bool m_SetPunchAngleValue;

	public float m_mirrorOpenSpread;

	public float m_CurrPowerValue;
}
