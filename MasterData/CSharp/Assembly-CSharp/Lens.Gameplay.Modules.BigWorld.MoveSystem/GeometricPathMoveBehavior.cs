using Azur.Gameplay.GeometricPathFramework;
using Lens.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.MoveSystem;

public class GeometricPathMoveBehavior : WorldMoveBehavior
{
	protected GeometricPath m_Path;

	protected float m_PathLength;

	protected int m_SegIndex;

	protected float m_Coverage;

	public override void Init(EntityHandle entity, DoMoveSystem _system)
	{
		base.Init(entity, _system);
		Priority = 1;
		m_SegIndex = 0;
		m_Coverage = 0f;
	}

	public override void OnReset()
	{
		base.OnReset();
		if (m_Path != null)
		{
			ClassManager.Free(m_Path);
			m_Path = null;
		}
		m_PathLength = 0f;
		m_SegIndex = 0;
		m_Coverage = 0f;
	}

	public override bool IsFinished()
	{
		if (m_Path == null)
		{
			return false;
		}
		return IsPathFinished();
	}

	public virtual bool IsPathFinished()
	{
		return m_Coverage >= m_PathLength;
	}

	public override void Decorate(DoMoveState state)
	{
		base.Decorate(state);
		if (m_Path == null)
		{
			return;
		}
		state.FsmStateType = EFsmStateType.Run;
		float deltaTime = m_system.CurrentDeltaTime;
		if (!(deltaTime < 1E-06f))
		{
			UpdateCoverage(deltaTime);
			m_Path.Advance(ref m_SegIndex, m_Coverage, (BasePathSegment segment, float coverage) =>
			{
				StateUpdator(segment, coverage, deltaTime, state);
			});
		}
	}

	protected virtual void UpdateCoverage(float deltaTime)
	{
		m_Coverage += m_MoveSpeed * deltaTime;
	}

	protected virtual void StateUpdator(BasePathSegment segment, float coverage, float deltaTime, DoMoveState state)
	{
		segment.ComputePositionAndRotation(coverage, out var position, out var direction);
		state.TargetVelocity = (position - m_entity.entity.transform.position) / deltaTime;
		state.TargetDirection = direction;
		Vector3 forward = direction.toXZ();
		if ((double)forward.sqrMagnitude > 1E-06)
		{
			state.TargetRotation = Quaternion.LookRotation(forward);
		}
	}
}
