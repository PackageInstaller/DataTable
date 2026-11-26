using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.BevTree;

[Description("根据给定位置找点")]
[Name("向目标位置找点", 0)]
public class FindPointByPositionTask : CommonUpdateBaseAction
{
	private enum FindPointPhase
	{
		None,
		Primary,
		Fallback
	}

	public enum PositionType
	{
		[InspectorName("位置")]
		Vector3,
		[InspectorName("Entity")]
		Entity
	}

	public enum TowardType
	{
		[InspectorName("宠物前方")]
		Pet,
		[InspectorName("玩家前方")]
		Player
	}

	public BBParameter<float> radius = 4f;

	[Name("坐标来源", 0)]
	public PositionType positionType;

	[Name("目标位置", 0)]
	public BBParameter<Vector3> targetPosition;

	[Name("目标Entity", 0)]
	public BBParameter<EntityWrap> targetEntity;

	[Name("偏移角度", 0)]
	public BBParameter<float> angleOffset = 30f;

	[Name("Master", 0)]
	public BBParameter<EntityWrap> masterEntity;

	[Name("朝向", 0)]
	public TowardType toward;

	[Name("结果", 0)]
	[BlackboardOnly]
	[RequiredField]
	public BBParameter<Vector3> result;

	private Vector3 m_StandardVector;

	private Vector3 m_StartPosition;

	private Vector3 m_TargetPosition;

	private float m_AngleOffset;

	private FindPointManager.FindPointResult m_FindPointResult;

	private float m_ColliderRadius;

	private float m_ColliderHeight;

	private Vector3 m_ColliderCenter;

	private static readonly Vector3[] s_FallbackDirections = new Vector3[4]
	{
		Vector3.left,
		Vector3.right,
		Vector3.forward,
		Vector3.back
	};

	private Vector3 m_FallbackStandardVector;

	private int m_FallbackIndex;

	private int m_IterationMaxCount;

	private FindPointPhase m_PendingPhase;

	protected override bool OnPlay()
	{
		if (m_PendingPhase == FindPointPhase.None || PathFinder.IsApplying)
		{
			return true;
		}
		FindPointPhase pendingPhase = m_PendingPhase;
		m_PendingPhase = FindPointPhase.None;
		if (pendingPhase == FindPointPhase.Primary)
		{
			DoFindPoint(m_IterationMaxCount);
		}
		else
		{
			TryFallbackDirection();
		}
		return true;
	}

	protected override EStartStatus OnStart()
	{
		Vector3 vector = positionType switch
		{
			PositionType.Entity => GetEntityPosition(), 
			PositionType.Vector3 => targetPosition.value, 
			_ => Vector3.zero, 
		};
		if (positionType == PositionType.Entity && (targetEntity.value.entity == null || targetEntity.value.entity.entity == null))
		{
			result.value = entity.entity.transform.position;
			return EStartStatus.Failure;
		}
		if (angleOffset.value <= 0f)
		{
			result.value = entity.entity.transform.position;
			return EStartStatus.Failure;
		}
		m_StartPosition = masterEntity.value.entity.entity.transform.position;
		m_TargetPosition = vector;
		CapsuleCollider capsuleCollider = entity.GetEntity<AliveEntity>().characterMovement.collider as CapsuleCollider;
		m_ColliderCenter = Vector3.up * 0.5f;
		m_ColliderHeight = 1f;
		m_ColliderRadius = 0.5f;
		if ((bool)capsuleCollider)
		{
			m_ColliderCenter = capsuleCollider.center;
			m_ColliderHeight = capsuleCollider.height;
			m_ColliderRadius = capsuleCollider.radius;
		}
		float num = Mathf.Max(radius.value, m_ColliderRadius * 2f);
		m_StandardVector = m_StartPosition - m_TargetPosition;
		m_StandardVector.y = 0f;
		m_StandardVector = m_StandardVector.normalized * num;
		m_AngleOffset = angleOffset.value;
		m_IterationMaxCount = Mathf.Max(1, Mathf.FloorToInt(270f / m_AngleOffset));
		m_PendingPhase = FindPointPhase.Primary;
		return EStartStatus.Running;
	}

	protected override void OnEnd(bool interrupted)
	{
		Recycle();
	}

	private Vector3 GetEntityPosition()
	{
		if (targetEntity.value.entity == null || targetEntity.value.entity.entity == null)
		{
			return Vector3.zero;
		}
		return targetEntity.value.entity.entity.transform.position;
	}

	private void Recycle()
	{
		m_PendingPhase = FindPointPhase.None;
		if (m_FindPointResult.findPoint != null)
		{
			FindPointManager.StopFindPoint(m_FindPointResult);
			m_FindPointResult.findPoint = null;
		}
	}

	private void DoFindPoint(int iterationMaxCount)
	{
		AliveEntity aliveEntity = entity.GetEntity<AliveEntity>();
		CapsuleCollider collider = aliveEntity.characterMovement.collider as CapsuleCollider;
		FindPointCheckParam findPointCheckParam = FindPointUtility.CreateFindPointParam(m_StartPosition, m_TargetPosition + m_StandardVector, m_ColliderCenter, m_ColliderHeight, m_ColliderRadius, aliveEntity.data.characterControlProperty.MinSwimmingDepth(), (EColliderDefinitionType)aliveEntity.data.collisionType, 0.1f, iterationMaxCount);
		findPointCheckParam.SetCheckNavigatePathInfo(m_StartPosition);
		findPointCheckParam.SetCheckConnectivityInfo(m_StartPosition, EColliderDefinitionType.BigObstacle | EColliderDefinitionType.Terrain | EColliderDefinitionType.Wall);
		findPointCheckParam.collider = collider;
		findPointCheckParam.SetPlacePointIterationDelegate(PlacePointIterationDelegate);
		m_FindPointResult = FindPointManager.StartFindPoint(findPointCheckParam);
		m_FindPointResult.onCompleted += OnFindPoint;
	}

	private Vector3 PlacePointIterationDelegate(FindPointCheckParam param, int iterationCount)
	{
		int num = iterationCount / 2 + 1;
		float angle = ((iterationCount % 2 == 0) ? 1f : (-1f)) * (float)num * m_AngleOffset;
		return m_TargetPosition + Quaternion.AngleAxis(angle, Vector3.up) * m_StandardVector;
	}

	private void OnFindPoint(FindPointManager.FindPointResult findPointResult)
	{
		m_FindPointResult.findPoint = null;
		if (findPointResult.status == FindPointManager.FindPointStatus.Succeed)
		{
			result.value = findPointResult.point;
			OnEndPlay();
		}
		else if (PathFinder.IsApplying)
		{
			m_PendingPhase = FindPointPhase.Primary;
		}
		else
		{
			m_FallbackIndex = 0;
			m_PendingPhase = FindPointPhase.Fallback;
		}
	}

	private void TryFallbackDirection()
	{
		if (m_FallbackIndex >= s_FallbackDirections.Length)
		{
			result.value = entity.entity.transform.position;
			OnEndPlay(success: false);
			return;
		}
		Vector3 vector = s_FallbackDirections[m_FallbackIndex];
		m_FallbackStandardVector = vector * 2f;
		AliveEntity aliveEntity = entity.GetEntity<AliveEntity>();
		CapsuleCollider collider = aliveEntity.characterMovement.collider as CapsuleCollider;
		int iterationMaxCount = Mathf.Max(1, Mathf.FloorToInt(270f / m_AngleOffset));
		FindPointCheckParam findPointCheckParam = FindPointUtility.CreateFindPointParam(m_StartPosition, m_StartPosition + m_FallbackStandardVector, m_ColliderCenter, m_ColliderHeight, m_ColliderRadius, aliveEntity.data.characterControlProperty.MinSwimmingDepth(), (EColliderDefinitionType)aliveEntity.data.collisionType, 0.1f, iterationMaxCount);
		findPointCheckParam.SetCheckNavigatePathInfo(m_StartPosition);
		findPointCheckParam.SetCheckConnectivityInfo(m_StartPosition, EColliderDefinitionType.BigObstacle | EColliderDefinitionType.Terrain | EColliderDefinitionType.Wall);
		findPointCheckParam.collider = collider;
		findPointCheckParam.SetPlacePointIterationDelegate(FallbackPlacePointIterationDelegate);
		m_FindPointResult = FindPointManager.StartFindPoint(findPointCheckParam);
		m_FindPointResult.onCompleted += OnFallbackFindPoint;
	}

	private Vector3 FallbackPlacePointIterationDelegate(FindPointCheckParam param, int iterationCount)
	{
		int num = iterationCount / 2 + 1;
		float angle = ((iterationCount % 2 == 0) ? 1f : (-1f)) * (float)num * m_AngleOffset;
		return m_StartPosition + Quaternion.AngleAxis(angle, Vector3.up) * m_FallbackStandardVector;
	}

	private void OnFallbackFindPoint(FindPointManager.FindPointResult findPointResult)
	{
		m_FindPointResult.findPoint = null;
		if (findPointResult.status == FindPointManager.FindPointStatus.Succeed)
		{
			result.value = findPointResult.point;
			OnEndPlay();
		}
		else if (PathFinder.IsApplying)
		{
			m_PendingPhase = FindPointPhase.Fallback;
		}
		else
		{
			m_FallbackIndex++;
			m_PendingPhase = FindPointPhase.Fallback;
		}
	}
}
