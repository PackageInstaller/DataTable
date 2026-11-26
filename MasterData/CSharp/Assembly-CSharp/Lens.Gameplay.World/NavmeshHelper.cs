using System;
using System.Collections.Generic;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.AI;

namespace Lens.Gameplay.World;

public class NavmeshHelper
{
	public static bool AStarPathfinding = true;

	public static bool AStarDemoUpdate = false;

	private static RaycastHit m_hit;

	private static NavMeshHit m_navHit;

	private static NavMeshPath m_path = new NavMeshPath();

	public static bool NeedSetDestination(Vector3 targetPos, Vector3 comparePos, float stoppingDis = 0.1f)
	{
		return Vector3.Distance(targetPos, comparePos) > stoppingDis;
	}

	public static int CalculatePath(Vector3 from, Vector3 to, Action<List<Vector3>> onPathFound, Action onPathNotFind = null, float agentRadius = 0f, float agentWadeDepth = 1f, PathFinder.GraphType graphType = PathFinder.GraphType.World, PathFinder.ETagFlag tag = PathFinder.ETagFlag.Ground, bool optimizedPath = true, float arrivalRadius = 0f, bool calculatePartial = true)
	{
		return NavMeshManager.CalculatePath(from, to, onPathFound, onPathNotFind, agentRadius, agentWadeDepth, graphType, tag, optimizedPath, arrivalRadius, calculatePartial);
	}

	public static void StopFind(int findID)
	{
		_ = -1;
	}

	public static bool VerticalSamplePosition(Vector3 sourcePos, out Vector3 hitPosition, int areaMask = -1, int calCount = 20, float radius = 0.5f)
	{
		Vector3 targetPos = sourcePos;
		float num = 1f;
		for (int i = 0; i <= calCount; i++)
		{
			if (SamplePosition(targetPos, out var nearest, num, areaMask) && new Vector3(nearest.x - sourcePos.x, 0f, nearest.z - sourcePos.z).magnitude <= radius)
			{
				hitPosition = nearest;
				return true;
			}
			targetPos.y -= num;
		}
		hitPosition = Vector3.zero;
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
}
