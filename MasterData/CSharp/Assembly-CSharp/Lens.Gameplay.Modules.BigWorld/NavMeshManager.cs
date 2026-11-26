using System;
using System.Collections.Generic;
using Lens.Framework.Core;
using Lens.Gameplay.Managers.WorldScene;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class NavMeshManager : Singleton<NavMeshManager>
{
	private static RaycastHit m_hit;

	public static bool NeedSetDestination(Vector3 targetPos, Vector3 comparePos, float stoppingDis = 0.1f)
	{
		return Vector3.Distance(targetPos, comparePos) > stoppingDis;
	}

	public static int CalculatePath(in PathFinder.PathFindingParam param)
	{
		return PathFinder.SearchPath(param);
	}

	public static int CalculatePath(Vector3 from, Vector3 to, Action<List<Vector3>> onPathFound, Action onPathNotFind = null, float agentRadius = 0f, float agentWadeDepth = 1f, PathFinder.GraphType graphType = PathFinder.GraphType.World, PathFinder.ETagFlag tag = PathFinder.ETagFlag.Ground, bool optimizedPath = true, float arrivalRadius = 0f, bool calculatePartial = true)
	{
		PathFinder.PathFindingParam param = new PathFinder.PathFindingParam
		{
			Start = from,
			End = to,
			OnPathFound = onPathFound,
			OnPathNotFind = onPathNotFind,
			Radius = agentRadius,
			WadeDepth = agentWadeDepth,
			GraphType = graphType,
			Tag = tag,
			OptimizedPath = optimizedPath,
			ArrivalRadius = arrivalRadius,
			CalculatePartial = calculatePartial
		};
		return CalculatePath(in param);
	}

	public static void StopFind(int findID)
	{
		_ = -1;
	}

	public static bool VerticalSamplePosition(Vector3 sourcePos, out Vector3 hitPosition, int areaMask = -1, int calCount = 20, float radius = 0.5f)
	{
		if (Physics.Raycast(new Ray(sourcePos, Vector3.down), out m_hit, calCount, 1))
		{
			hitPosition = m_hit.point;
			return true;
		}
		hitPosition = default;
		return false;
	}

	public static bool SamplePosition(Vector3 targetPos, out Vector3 nearest, float maxDis = 1f, int areaMask = -1)
	{
		return WorldSceneManager.FindNearestNavPoint(targetPos, out nearest, maxDis, maxDis, areaMask);
	}

	public static bool SampleCollisionPosition(Vector3 samplePos, out Vector3 hit, float maxDis, int mask = -1)
	{
		bool flag = SamplePosition(samplePos, out hit, maxDis, mask);
		if (flag)
		{
			hit = AlignCollisionPosition(hit);
		}
		return flag;
	}

	public static Vector3 AlignCollisionPosition(Vector3 postition, int mask = -1)
	{
		Vector3 origin = postition;
		if (Physics.Raycast(new Ray(origin, Vector3.down), out m_hit, 1.5f, mask))
		{
			postition.y = m_hit.point.y;
		}
		return postition;
	}

	public static bool VerticalSamplePositionCollisionFirst(Vector3 worldPos, float maxHeight, out Vector3 hitPosition)
	{
		if (Physics.Raycast(new Ray(worldPos + Vector3.up * maxHeight, Vector3.down), out var hitInfo, maxHeight, 2101249, QueryTriggerInteraction.Ignore))
		{
			hitPosition = hitInfo.point;
			return true;
		}
		return VerticalSamplePositionNavmesh(worldPos, maxHeight, out hitPosition);
	}

	public static bool VerticalSamplePositionNavmesh(Vector3 worldPos, float maxHeight, out Vector3 hitPosition)
	{
		hitPosition = worldPos;
		Vector3 position = worldPos + new Vector3(0f, maxHeight, 0f);
		if (PathFinder.FindNearest(position, out hitPosition, onlyXZ: true, PathFinder.GraphType.Thumbnail))
		{
			return true;
		}
		if (!PathFinder.IsAreaLoaded(PathFinder.GraphType.World, worldPos))
		{
			return false;
		}
		return PathFinder.FindNearest(position, out hitPosition, onlyXZ: true);
	}
}
