using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.EEP;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.CommonAction;

[Serializable]
public class EEPPositionFindData
{
	[Tooltip("开启后，使用指定实体组当前位置")]
	public bool useEntityGroupPos;

	[Tooltip("如果个体多于目标实体则循环分配")]
	public WorldConst.EEEPEntityGroup targetEntityGroup = WorldConst.EEEPEntityGroup.Group2;

	[Tooltip("开启后，每个个体指定不同的点位")]
	public bool useMultiplePoints;

	[Tooltip("目标Entity的位置上做偏移")]
	public Vector3 targetEntityOffset = Vector3.zero;

	public WorldConst.EEEPPoint targetPoint;

	[Tooltip("如果个体数多于点位数量则循环分配")]
	public List<WorldConst.EEEPPoint> targetPoints = new List<WorldConst.EEEPPoint>();

	[Tooltip("开启后，会在相应点位附近指定半径与角度范围内随机选点")]
	public bool useCircularRegion;

	public float minRadius;

	public float maxRadius = 5f;

	public bool isBasedOnEvenAngle;

	[Tooltip("在等角度间隔基础上浮动多少")]
	public float angleRandomness;

	public bool useNavMeshConstraint;

	[Tooltip("也包括浅水")]
	public bool allowGround = true;

	[Tooltip("不包括浅水")]
	public bool allowWaterSurface;

	public void GetTargetEntitiesPoses(IEEPFindEntity finder, List<Vector3> targetEntityPoses)
	{
		List<int> entityIDList = AzurCollectionPool<List<int>, int>.Get();
		if (!finder.GetEntity(targetEntityGroup, ref entityIDList) || entityIDList.Count == 0)
		{
			AzurCollectionPool<List<int>, int>.Release(entityIDList);
			return;
		}
		foreach (int item in entityIDList)
		{
			WorldEntity worldEntity = EntityManager.GetAliveEntity(item)?.GetEntity<WorldEntity>();
			if (worldEntity == null)
			{
				targetEntityPoses.Add(Vector3.zero + targetEntityOffset);
			}
			else
			{
				targetEntityPoses.Add(worldEntity.transform.position + targetEntityOffset);
			}
		}
		AzurCollectionPool<List<int>, int>.Release(entityIDList);
	}

	public bool FindPosition(IEEPFindPoint finder, int index, out Vector3 position, Vector3 overridePosition = default(Vector3), float angle = 0f, float agentWadeDepth = 1f)
	{
		if (useEntityGroupPos)
		{
			position = overridePosition;
		}
		else if (useMultiplePoints)
		{
			int count = targetPoints.Count;
			if (count == 0)
			{
				position = Vector3.zero;
				return false;
			}
			if (!finder.GetPoint(targetPoints.get_Item(index % count), out position))
			{
				return false;
			}
		}
		else if (!finder.GetPoint(targetPoint, out position))
		{
			return false;
		}
		if (useCircularRegion)
		{
			if (isBasedOnEvenAngle)
			{
				position += RandomHelper.RandomInsideCircularRingPolar(minRadius, maxRadius, angle - angleRandomness, angle + angleRandomness);
			}
			else
			{
				position += RandomHelper.RandomInsideCircularRingPolar(minRadius, maxRadius);
			}
		}
		if (useNavMeshConstraint)
		{
			PathFinder.ETagFlag eTagFlag = PathFinder.ETagFlag.None;
			if (allowGround)
			{
				eTagFlag |= PathFinder.ETagFlag.Ground;
			}
			if (allowWaterSurface)
			{
				eTagFlag |= PathFinder.ETagFlag.Water;
			}
			if (WorldSceneManager.FindNearestNavPointWithTag(position, out var nearestPos, 2f, eTagFlag, agentWadeDepth))
			{
				position = nearestPos;
			}
		}
		return true;
	}
}
