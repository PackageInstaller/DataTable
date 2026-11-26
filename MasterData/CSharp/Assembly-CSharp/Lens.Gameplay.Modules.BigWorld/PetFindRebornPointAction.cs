using UnityEngine;
using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.Modules.BigWorld;

public class PetFindRebornPointAction : EntityAction
{
	public Vector3 m_startPos;

	public Vector3 m_targetPos;

	private FindPointManager.FindPointResult m_Result;

	private bool m_isFinished;

	public override void OnEnter()
	{
		base.OnEnter();
		m_isFinished = false;
		FindPointCheckParam param = FindPointUtility.CreateFindPointParam(m_startPos, m_startPos, m_entity.GetEntity<AliveEntity>().characterMovement.collider as CapsuleCollider, m_entity.GetEntity<AliveEntity>().data.characterControlProperty.MinSwimmingDepth(), (EColliderDefinitionType)m_entity.entity.data.collisionType);
		param.SetCheckConnectivityInfo(m_targetPos, EColliderDefinitionType.Terrain | EColliderDefinitionType.Wall | EColliderDefinitionType.AirWall);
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
		return Quaternion.Euler(0f, iterationCount * 60, 0f) * (param.startPoint - param.targetPoint).toXZ() + param.targetPoint;
	}

	public void FindPointOnCompleted(FindPointManager.FindPointResult result)
	{
		if (result.status == FindPointManager.FindPointStatus.Succeed)
		{
			p_blackBoard.SetVector3Parameter("targetPos", result.point - UniversalRenderPipeline.rootNode.position);
		}
		else
		{
			p_blackBoard.SetVector3Parameter("targetPos", m_targetPos - UniversalRenderPipeline.rootNode.position);
		}
		m_isFinished = true;
	}

	public override bool IsFinished()
	{
		return m_isFinished;
	}

	public override void OnReset()
	{
		base.OnReset();
		if (m_Result.findPoint != null && m_Result.status != FindPointManager.FindPointStatus.Succeed && m_Result.status != FindPointManager.FindPointStatus.Failed)
		{
			FindPointManager.StopFindPoint(m_Result);
		}
	}
}
