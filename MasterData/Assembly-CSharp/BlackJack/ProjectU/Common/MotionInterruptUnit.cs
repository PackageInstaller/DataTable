using System;
using BlackJack.ConfigData;
using UnityEngine;

namespace BlackJack.ProjectU.Common;

[Serializable]
public class MotionInterruptUnit
{
	public static readonly MotionInterruptUnit empty = new MotionInterruptUnit();

	[Header("击退")]
	public float m_motionDistance;

	[Header("高度")]
	public float m_motionAirDistance;

	[Header("击飞帧数")]
	public float m_motionAirFrame;

	[Header("重力")]
	public float m_motionGravityFactory;

	[Header("最高")]
	public float m_motionMaxAirDistance;

	[Header("伤害")]
	public int m_damagePercentage;

	[Header("特效")]
	public int m_hitEffect;

	[Header("武器")]
	public WeaponType m_attackWeapon;

	[Header("招式")]
	public AttackAngleType m_attackAngle;

	[Header("轻重")]
	public AttackStrengthType m_attackStrength;
}
