using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.BevTree;

[Description("获取NavMesh指定的寻路地点，返回寻路的最终点")]
[Name("获取NavMesh寻路最终坐标", 0)]
[Icon("WheelchairMove", false, "")]
public class GetNavPosition : EntityUpdateBaseAction
{
	public enum PositionType
	{
		[InspectorName("位置")]
		Vector3,
		[InspectorName("Entity")]
		Entity
	}

	[Name("坐标来源", 0)]
	public PositionType positionType;

	[ShowIf("positionType", 0, false)]
	[Name("坐标", 0)]
	public BBParameter<Vector3> targetPosition;

	[ShowIf("positionType", 1, false)]
	[Name("Entity", 0)]
	public BBParameter<EntityWrap> targetEntity;

	public bool autoFinish;

	[Name("目标位置向自己偏移(米)", 0)]
	public BBParameter<float> offset;

	[Name("坐标值", 0)]
	[BlackboardOnly]
	[RequiredField]
	public BBParameter<Vector3> result;

	public float precision = 0.1f;

	private Vector3 m_targetPos;

	private FindPointManager.FindPointResult m_FindPointResult;

	protected override string info => $"保存寻路的坐标值至[{result}]";

	protected override bool OnPlay()
	{
		return true;
	}

	protected override EStartStatus OnStart()
	{
		Vector3 position = entity.GetEntity<AliveEntity>().transform.position;
		float betweenDistancePrecent = GetBetweenDistancePrecent(position, GetPosition());
		m_targetPos = GetBetweenPoint(position, GetPosition(), betweenDistancePrecent);
		CapsuleCollider capsuleCollider = entity.GetEntity<AliveEntity>().characterMovement.collider as CapsuleCollider;
		Vector3 colliderCenter = Vector3.up * 0.5f;
		float capsuleHeight = 1f;
		float capsuleRadius = 0.5f;
		if ((bool)capsuleCollider)
		{
			colliderCenter = capsuleCollider.center;
			capsuleHeight = capsuleCollider.height;
			capsuleRadius = capsuleCollider.radius;
		}
		FindPointCheckParam findPointCheckParam = FindPointUtility.CreateFindPointParam(position, m_targetPos, colliderCenter, capsuleHeight, capsuleRadius, entity.GetEntity<AliveEntity>().data.characterControlProperty.MinSwimmingDepth(), (EColliderDefinitionType)entity.GetEntity<AliveEntity>().data.collisionType);
		findPointCheckParam.SetCheckNavigatePathInfo(position);
		findPointCheckParam.SetCheckConnectivityInfo(position, EColliderDefinitionType.BigObstacle | EColliderDefinitionType.Terrain | EColliderDefinitionType.Wall);
		findPointCheckParam.collider = capsuleCollider;
		m_FindPointResult = FindPointManager.StartFindPoint(findPointCheckParam);
		m_FindPointResult.onCompleted += OnFindPoint;
		return EStartStatus.Running;
	}

	protected override void OnEnd(bool interrupted)
	{
		if (m_FindPointResult.findPoint != null)
		{
			FindPointManager.StopFindPoint(m_FindPointResult);
			m_FindPointResult.findPoint = null;
		}
	}

	private Vector3 GetPosition()
	{
		Vector3 vector = Vector3.zero;
		switch (positionType)
		{
		case PositionType.Vector3:
			vector = targetPosition.value;
			break;
		case PositionType.Entity:
		{
			EntityHandle entityHandle = targetEntity.value.entity;
			if (entityHandle == null)
			{
				return entity.GetEntity<AliveEntity>().transform.position;
			}
			vector = entityHandle.entity.transform.position;
			break;
		}
		}
		return vector;
	}

	private Vector3 GetBetweenPoint(Vector3 start, Vector3 end, float percent = 0.5f)
	{
		Vector3 normalized = (end - start).normalized;
		float num = Vector3.Distance(start, end);
		return normalized * (num * (1f - percent)) + start;
	}

	private float GetBetweenDistancePrecent(Vector3 start, Vector3 end)
	{
		float num = Vector3.Distance(start, end);
		return offset.value / num;
	}

	private void OnPathFindFail()
	{
		result.value = m_targetPos;
		EndAction(success: false);
	}

	private void OnPathFinded(Vector3 lastPos)
	{
		result.value = lastPos;
		EndAction(success: true);
	}

	private void OnFindPoint(FindPointManager.FindPointResult findPointResult)
	{
		m_FindPointResult.findPoint = null;
		if (findPointResult.status == FindPointManager.FindPointStatus.Succeed)
		{
			OnPathFinded(findPointResult.point);
		}
		else
		{
			OnPathFindFail();
		}
	}
}
