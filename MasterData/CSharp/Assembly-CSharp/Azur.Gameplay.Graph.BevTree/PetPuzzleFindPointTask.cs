using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.BevTree;

[Description("宠物解谜找点逻辑,较特殊可能多次改动,作为特化Task")]
[Name("宠物解谜找点", 0)]
public class PetPuzzleFindPointTask : CommonUpdateBaseAction
{
	[Name("目标Entity", 0)]
	public BBParameter<EntityWrap> targetEntity;

	[Name("半径", 0)]
	public BBParameter<float> radius = 4f;

	[Name("偏移角度", 0)]
	public BBParameter<float> angleOffset = 30f;

	[Name("检测阈值", 0)]
	public BBParameter<float> precision = 0.5f;

	[Name("结果", 0)]
	[BlackboardOnly]
	[RequiredField]
	public BBParameter<Vector3> result;

	private Vector3 m_CenterPosition;

	private Vector3 m_StartPosition;

	private Vector3 m_StandardVector;

	private List<float> m_NeedCheckAngleList;

	private int m_CheckIndex;

	private Vector3 m_CurTargetPosition;

	private FindPointManager.FindPointResult m_FindPointResult;

	private float m_ColliderRadius;

	private float m_ColliderHeight;

	private Vector3 m_ColliderCenter;

	private bool m_PendingFindPoint;

	protected override bool OnPlay()
	{
		if (m_PendingFindPoint && !PathFinder.IsApplying)
		{
			m_PendingFindPoint = false;
			DoFindPoint();
		}
		return true;
	}

	protected override EStartStatus OnStart()
	{
		if (targetEntity.value.entity == null || angleOffset.value <= 0f)
		{
			MJLog.LogError("{0}没有目标Entity", entity);
			result.value = entity.entity.transform.position;
			return EStartStatus.Failure;
		}
		m_CenterPosition = targetEntity.value.entity.entity.transform.position;
		m_StartPosition = entity.entity.transform.position;
		if (EntityManager.ControllingEntity != null)
		{
			m_StartPosition = EntityManager.ControllingEntity.entity.transform.position;
		}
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
		m_StandardVector = m_StartPosition - m_CenterPosition;
		m_StandardVector.y = 0f;
		float num = Mathf.Max(radius.value, m_ColliderRadius * 2f);
		m_StandardVector = m_StandardVector.normalized * num;
		if (m_NeedCheckAngleList == null)
		{
			m_NeedCheckAngleList = AzurCollectionPool<List<float>, float>.Get();
		}
		m_NeedCheckAngleList.Clear();
		int num2 = Mathf.FloorToInt(270f / angleOffset.value);
		for (int i = 0; i < num2; i++)
		{
			float num3 = (float)(i + 1) * angleOffset.value;
			m_NeedCheckAngleList.Add(num3);
			m_NeedCheckAngleList.Add(0f - num3);
		}
		m_CheckIndex = 0;
		m_PendingFindPoint = true;
		return EStartStatus.Running;
	}

	protected override void OnEnd(bool interrupted)
	{
		Recycle();
	}

	private void Recycle()
	{
		m_PendingFindPoint = false;
		if (m_FindPointResult.findPoint != null)
		{
			FindPointManager.StopFindPoint(m_FindPointResult);
			m_FindPointResult.findPoint = null;
		}
		if (m_NeedCheckAngleList != null)
		{
			m_NeedCheckAngleList.Clear();
			AzurCollectionPool<List<float>, float>.Release(m_NeedCheckAngleList);
			m_NeedCheckAngleList = null;
		}
	}

	private EStartStatus DoFindPoint()
	{
		if (m_CheckIndex >= m_NeedCheckAngleList.Count)
		{
			Quaternion quaternion = Quaternion.AngleAxis(10f, Vector3.up);
			result.value = m_CenterPosition + quaternion * m_StandardVector;
			OnEndPlay(success: false);
			return EStartStatus.Failure;
		}
		Quaternion quaternion2 = Quaternion.AngleAxis(m_NeedCheckAngleList.get_Item(m_CheckIndex), Vector3.up);
		m_CurTargetPosition = m_CenterPosition + quaternion2 * m_StandardVector;
		AliveEntity aliveEntity = entity.GetEntity<AliveEntity>();
		PetEntity petEntity = entity.GetEntity<PetEntity>();
		CapsuleCollider collider = aliveEntity.characterMovement.collider as CapsuleCollider;
		FindPointCheckParam findPointCheckParam = FindPointUtility.CreateFindPointParam(m_StartPosition, m_CurTargetPosition, m_ColliderCenter, m_ColliderHeight, m_ColliderRadius, aliveEntity.data.characterControlProperty.MinSwimmingDepth(), (EColliderDefinitionType)aliveEntity.data.collisionType);
		if (petEntity != null)
		{
			if (petEntity.data.controlProperty.CanAir)
			{
				findPointCheckParam.SetCheckAirInfo();
			}
			else
			{
				float height = aliveEntity.characterMovement.height;
				if (petEntity.data.controlProperty.CanGround)
				{
					findPointCheckParam.SetCheckGroundInfo(height + 3f, EColliderDefinitionType.BigObstacle | EColliderDefinitionType.Terrain | EColliderDefinitionType.Wall, 0.5f);
				}
			}
		}
		findPointCheckParam.SetCheckNavigatePathInfo(m_StartPosition);
		findPointCheckParam.SetCheckConnectivityInfo(m_StartPosition, EColliderDefinitionType.Default | EColliderDefinitionType.BigObstacle | EColliderDefinitionType.Terrain | EColliderDefinitionType.Wall);
		findPointCheckParam.collider = collider;
		m_FindPointResult = FindPointManager.StartFindPoint(findPointCheckParam);
		m_FindPointResult.onCompleted += OnFindPoint;
		return EStartStatus.Running;
	}

	private void OnFindPoint(FindPointManager.FindPointResult findPointResult)
	{
		m_FindPointResult.findPoint = null;
		if (findPointResult.status == FindPointManager.FindPointStatus.Succeed && Vector2.Distance(m_CurTargetPosition.ToVector2XZ(), findPointResult.point.ToVector2XZ()) < precision.value)
		{
			result.value = findPointResult.point;
			OnEndPlay();
		}
		else if (PathFinder.IsApplying)
		{
			m_PendingFindPoint = true;
		}
		else
		{
			m_CheckIndex++;
			DoFindPoint();
		}
	}
}
