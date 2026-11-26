using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.PetBreak;

public class PlayerFindPointAction : EntityAction
{
	private Vector3 m_targetWorldPosition;

	private Vector3 m_playerWorldPosition;

	private float m_useDirection;

	private float m_targetColliderRadius;

	private Vector3 m_playerPlacePosition;

	private FindPointManager.FindPointResult m_Result;

	private bool m_isFinished;

	public EntityHandle petEntity;

	public EntityHandle monsterEntity;

	public override void OnEnter()
	{
		base.OnEnter();
		m_isFinished = false;
		m_playerWorldPosition = p_blackBoard.GetVector3Parameter("playerWorldPosition");
		m_targetWorldPosition = p_blackBoard.GetVector3Parameter("targetWorldPosition");
		m_targetColliderRadius = p_blackBoard.GetFloatParameter("targetColliderRadius");
		m_useDirection = p_blackBoard.GetFloatParameter("useDirection");
		if (monsterEntity != null)
		{
			FindPointCheckParam param = FindPointUtility.CreateFindPointParam(m_targetWorldPosition, m_targetWorldPosition, monsterEntity.GetEntity<AliveEntity>().characterMovement.collider as CapsuleCollider, m_entity.GetEntity<AliveEntity>().data.characterControlProperty.MinSwimmingDepth(), (EColliderDefinitionType)monsterEntity.entity.data.collisionType, 0.1f, 1);
			param.SetCheckGroundInfo(10f);
			FindPointManager.FindPointResult findPointResult = FindPointManager.StartFindPoint(param);
			if (findPointResult.status == FindPointManager.FindPointStatus.Succeed)
			{
				m_targetWorldPosition = findPointResult.point;
			}
		}
		m_playerPlacePosition = Vector3.ProjectOnPlane(m_playerWorldPosition - m_targetWorldPosition, Vector3.up) * ((m_useDirection + m_targetColliderRadius) / Vector2.Distance(m_targetWorldPosition.ToVector2XZ(), m_playerWorldPosition.ToVector2XZ())) + m_targetWorldPosition;
		FindPointCheckParam param2 = FindPointUtility.CreateFindPointParam(m_playerPlacePosition, m_playerPlacePosition, m_entity.GetEntity<AliveEntity>().characterMovement.collider as CapsuleCollider, m_entity.GetEntity<AliveEntity>().data.characterControlProperty.MinSwimmingDepth(), (EColliderDefinitionType)m_entity.entity.data.collisionType, 0.1f, 12);
		param2.SetCheckGroundInfo(BattleConfigManager.Data.jointStrikeSkillFindGroundHeight);
		param2.SetCheckConnectivityInfo(m_targetWorldPosition, EColliderDefinitionType.BigObstacle | EColliderDefinitionType.Terrain | EColliderDefinitionType.Wall);
		param2.SetCheckAirWall(Mathf.Sin(BattleConfigManager.Data.jointStrikeSkillRelativeAngle / 57.29578f * 0.5f) * m_useDirection * 2f);
		param2.SetPlacePointIterationDelegate(PlacePointIterationDelegate);
		m_Result = FindPointManager.StartFindPoint(param2);
		FindPointOnCompleted(m_Result);
	}

	public Vector3 PlacePointIterationDelegate(FindPointCheckParam param, int iterationCount)
	{
		if (iterationCount == 0)
		{
			return param.startPoint;
		}
		float num = (float)(iterationCount / 6) * BattleConfigManager.Data.jointStrikeSkillFindGroundHeight;
		int num2 = iterationCount % 6 * 60;
		return Quaternion.Euler(0f, num2, 0f) * (param.startPoint - param.targetPoint) + param.targetPoint + num * Vector3.up;
	}

	public void FindPointOnCompleted(FindPointManager.FindPointResult result)
	{
		if (result.status == FindPointManager.FindPointStatus.Succeed)
		{
			m_isFinished = true;
			p_blackBoard.SetVector3Parameter("playerPlacePosition", result.point);
			p_blackBoard.SetVector3Parameter("attackTargetPosition", (result.point - m_targetWorldPosition).normalized * m_targetColliderRadius + m_targetWorldPosition);
			p_blackBoard.SetBoolParameter("isFront", Vector3.Dot(result.point - m_playerWorldPosition, m_targetWorldPosition - m_playerWorldPosition) > 0f);
		}
		else if (result.status == FindPointManager.FindPointStatus.Failed)
		{
			m_isFinished = true;
			p_blackBoard.SetVector3Parameter("playerPlacePosition", m_playerPlacePosition);
			p_blackBoard.SetVector3Parameter("attackTargetPosition", (m_playerPlacePosition - m_targetWorldPosition).normalized * m_targetColliderRadius + m_targetWorldPosition);
			p_blackBoard.SetBoolParameter("isFront", Vector3.Dot(m_playerPlacePosition - m_playerWorldPosition, m_targetWorldPosition - m_playerWorldPosition) > 0f);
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
