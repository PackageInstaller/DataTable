using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;

namespace CustomGamePlay;

public class BaseFireLogicComponent
{
	public FireMode m_FireMode;

	public EWeaponFireLogicType FireLogicType;

	public WeaponType WeaponType;

	public AcInt m_ShotFired = 0;

	public float m_FireContinueTime;

	public float m_GetHitPunchAngleXInUse;

	public float m_GetHitPunchAngleXDecreseSpeedInUse;

	public float m_Accumulate;

	public float m_TotalSpread;

	public float m_TotalSpread_Final;

	public bool m_InAir;

	public float m_LandSpreadValue;

	public float m_FireSpreadValue;

	public float m_AimSpreadValue;

	public float m_PunchAngleRadius;

	public float m_CrosshairSpread;

	public float m_CrosshairBaseSpreadCoeff;

	public float m_CrosshairBaseInterval;

	public float3 m_BulletHitLocation;

	public bool m_CrosshairHitEnemyEtc;

	public bool m_CrossHairCenterPointFollowHitLocation;

	public Queue<float> SpreadList = new Queue<float>();

	public Queue<float> DistanceList = new Queue<float>();
}
