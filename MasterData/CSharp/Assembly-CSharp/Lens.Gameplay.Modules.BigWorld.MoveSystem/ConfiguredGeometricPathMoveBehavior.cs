using System.Collections.Generic;
using Azur.Gameplay.GeometricPathFramework;
using Lens.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.MoveSystem;

public class ConfiguredGeometricPathMoveBehavior : GeometricPathMoveBehavior
{
	private AliveEntity m_PathEntity;

	private bool m_PreviousGroundCheck;

	public float Coverage => m_Coverage;

	public float PathLength => m_PathLength;

	public int SegmentIndex => m_SegIndex;

	public override void OnStart()
	{
		base.OnStart();
		if (m_Path != null && m_PathEntity == null)
		{
			AliveEntity entity = m_entity.GetEntity<AliveEntity>();
			if (!(entity?.characterMovement == null))
			{
				m_PathEntity = entity;
				m_PreviousGroundCheck = entity.characterMovement.enableGroundCheck;
				entity.characterMovement.SetIgnoreNavMeshLimit(enable: true);
				entity.characterMovement.enableGroundCheck = false;
				entity.data.controlProperty.SetCanUseGravity(canUseGravity: false);
			}
		}
	}

	public override void OnReset()
	{
		if (m_PathEntity != null)
		{
			if (m_PathEntity.characterMovement != null)
			{
				m_PathEntity.characterMovement.enableGroundCheck = m_PreviousGroundCheck;
				m_PathEntity.characterMovement.SetIgnoreNavMeshLimit(enable: false);
			}
			m_PathEntity.data?.controlProperty?.SetCanUseGravity(canUseGravity: true);
		}
		m_PathEntity = null;
		m_PreviousGroundCheck = false;
		base.OnReset();
	}

	public void SetupPath(List<Vector3> positions, List<Vector3> forwardDirs, List<PathSegmentType> incomingSegmentTypes, float startCoverage = 0f)
	{
		m_Path = ClassManager.Get<GeometricPath>();
		m_Path.Initialize(positions, forwardDirs, incomingSegmentTypes);
		m_PathLength = m_Path.pathLength;
		m_Coverage = Mathf.Clamp(startCoverage, 0f, m_PathLength);
		m_SegIndex = 0;
		m_Path.Advance(ref m_SegIndex, m_Coverage, null);
	}

	protected override void UpdateCoverage(float deltaTime)
	{
		base.UpdateCoverage(deltaTime);
		m_Coverage = Mathf.Min(m_Coverage, m_PathLength);
	}
}
