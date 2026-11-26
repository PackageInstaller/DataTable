using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.PetBreak;

public class PetFindPointAction : EntityAction
{
	private Vector3 m_attackTargetPosition;

	private Vector3 m_targetWorldPosition;

	private Vector3 m_playerPlacePosition;

	private Vector3 m_attackToPlayerDir;

	private Vector3 m_petPlacePosition;

	private FindPointManager.FindPointResult m_Result;

	private bool m_isFinished;

	public EntityHandle petEntity;

	public bool isFloatingGun;

	public override void OnEnter()
	{
		base.OnEnter();
		m_isFinished = false;
		m_playerPlacePosition = p_blackBoard.GetVector3Parameter("playerPlacePosition");
		m_targetWorldPosition = p_blackBoard.GetVector3Parameter("targetWorldPosition");
		m_attackTargetPosition = p_blackBoard.GetVector3Parameter("attackTargetPosition");
		m_attackToPlayerDir = new Vector3(m_playerPlacePosition.x - m_attackTargetPosition.x, 0f, m_playerPlacePosition.z - m_attackTargetPosition.z);
		m_petPlacePosition = Quaternion.Euler(0f, BattleConfigManager.Data.jointStrikeSkillRelativeAngle, 0f) * m_attackToPlayerDir + m_attackTargetPosition;
		if (isFloatingGun)
		{
			m_isFinished = true;
			p_blackBoard.SetVector3Parameter("petPlacePosition", m_petPlacePosition);
			return;
		}
		FindPointCheckParam param = FindPointUtility.CreateFindPointParam(m_petPlacePosition, m_petPlacePosition, petEntity.GetEntity<AliveEntity>().characterMovement.collider as CapsuleCollider, m_entity.GetEntity<AliveEntity>().data.characterControlProperty.MinSwimmingDepth(), (EColliderDefinitionType)petEntity.entity.data.collisionType, 0.2f, 5);
		param.SetCheckGroundInfo(BattleConfigManager.Data.jointStrikeSkillFindGroundHeight);
		param.SetPlacePointIterationDelegate(PlacePointIterationDelegate);
		m_Result = FindPointManager.StartFindPoint(param);
		FindPointOnCompleted(m_Result);
	}

	public Vector3 PlacePointIterationDelegate(FindPointCheckParam param, int iterationCount)
	{
		if (iterationCount == 0)
		{
			return param.startPoint;
		}
		if (iterationCount % 2 == 0)
		{
			return Quaternion.Euler(0f, (1f - param.iterationRatio * (float)iterationCount) * BattleConfigManager.Data.jointStrikeSkillRelativeAngle, 0f) * m_attackToPlayerDir + m_attackTargetPosition;
		}
		return Quaternion.Euler(0f, (param.iterationRatio - (float)iterationCount) * BattleConfigManager.Data.jointStrikeSkillRelativeAngle, 0f) * m_attackToPlayerDir + m_attackTargetPosition;
	}

	public void FindPointOnCompleted(FindPointManager.FindPointResult result)
	{
		m_isFinished = true;
		if (result.status == FindPointManager.FindPointStatus.Succeed)
		{
			p_blackBoard.SetVector3Parameter("petPlacePosition", result.point);
		}
		else if (result.status == FindPointManager.FindPointStatus.Failed)
		{
			p_blackBoard.SetVector3Parameter("petPlacePosition", m_playerPlacePosition);
		}
	}

	public override bool IsFinished()
	{
		return m_isFinished;
	}

	public override void OnReset()
	{
		base.OnReset();
		if (m_Result.isValid && m_Result.status != FindPointManager.FindPointStatus.Succeed && m_Result.status != FindPointManager.FindPointStatus.Failed)
		{
			FindPointManager.StopFindPoint(m_Result);
		}
	}
}
