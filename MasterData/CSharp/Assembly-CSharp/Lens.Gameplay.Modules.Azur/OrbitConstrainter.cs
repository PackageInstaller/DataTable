using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CharacterMovement;
using Unity.Mathematics;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public class OrbitConstrainter : Constrainter
{
	public struct FixedContext
	{
		public bool enable;

		public float accelerate;

		public float curVel;

		public float velMax;

		public float fixedDisSqrThresh;

		public float fixedTimeThresh;

		public float fixedTimeCur;
	}

	private WorldNavigateGpsInfo m_GpsInfo;

	private Vector3 m_NearestPoint;

	private FixedContext m_VertContext;

	private FixedContext m_ParaContext;

	public override ItemMoveConst.ConstraintType Type => ItemMoveConst.ConstraintType.OrbitFixed;

	public override void Reset()
	{
		m_VertContext = default;
		m_ParaContext = default;
		m_NearestPoint = Vector3.zero;
		m_GpsInfo = default;
	}

	public override void Init(EntityHandle entity, ConstrainterData data)
	{
		base.Init(entity, data);
		OrbitConstrainterData orbitConstrainterData = data as OrbitConstrainterData;
		m_VertContext = orbitConstrainterData.VerticalParam;
		m_ParaContext = orbitConstrainterData.m_ParalledParam;
	}

	public override Vector3 ModifyDisplacement(ItemMoveNavigator navigator, Vector3 displacement, ItemMoveConst.ConstraintStage stage)
	{
		if (stage == ItemMoveConst.ConstraintStage.Main)
		{
			m_GpsInfo = navigator.GpsInfo;
			m_NearestPoint = navigator.GetOrbitNearestPoint(m_GpsInfo.CurrentPos);
		}
		return displacement;
	}

	public override Vector3 TickAndGetDisplacement(float delTime)
	{
		Vector3 zero = Vector3.zero;
		Vector3 vector = m_NearestPoint - m_GpsInfo.CurrentPos;
		Vector3 vector2 = vector.projectedOn(m_GpsInfo.CurrentVelocity);
		Vector3 vector3 = vector - vector2;
		float sqrMagnitude = vector3.sqrMagnitude;
		if (m_VertContext.enable)
		{
			if (sqrMagnitude > m_VertContext.fixedDisSqrThresh)
			{
				if (m_VertContext.fixedTimeCur > m_VertContext.fixedTimeThresh)
				{
					m_VertContext.curVel += m_VertContext.accelerate * delTime;
					m_VertContext.curVel = math.min(m_VertContext.curVel, m_VertContext.velMax);
				}
				else
				{
					m_VertContext.fixedTimeCur += delTime;
				}
				Vector3 zero2 = Vector3.zero;
				zero2 = m_VertContext.curVel * vector3.normalized * delTime;
				if (zero2.sqrMagnitude > sqrMagnitude)
				{
					zero2 = vector3;
				}
				zero += zero2;
			}
			else
			{
				m_VertContext.fixedTimeCur = 0f;
				m_VertContext.curVel = 0f;
			}
		}
		_ = m_ParaContext.enable;
		return zero;
	}
}
