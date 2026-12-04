using System.Collections.Generic;
using Entitas;
using UnityEngine;
using UnityEngine.AI;

namespace CSnap.Core;

public class EnvQueryItem : IResetable
{
	public float Score;

	public bool IsValid;

	public List<float> TestResults;

	private Vector3 cacheCenterOfItems;

	private Vector3 location;

	private Vector3 projectionLocation;

	private EnvQuery query;

	public void Reset()
	{
		query = null;
		Score = 0f;
		IsValid = false;
		location = Vector3.zero;
		projectionLocation = Vector3.zero;
		cacheCenterOfItems = Vector3.zero;
	}

	public EnvQueryItem()
	{
		TestResults = new List<float>();
	}

	public static EnvQueryItem Alloc(int numTests, Vector3 location, EnvQuery inQuery)
	{
		EnvQueryItem oneObject = CommonObjectPool.Instance().GetOneObject<EnvQueryItem>();
		oneObject.location = location;
		oneObject.query = inQuery;
		oneObject.projectionLocation = location;
		oneObject.TestResults.Clear();
		for (int i = 0; i < numTests; i++)
		{
			oneObject.TestResults.Add(0f);
		}
		return oneObject;
	}

	public static void Recycle(ref EnvQueryItem item)
	{
		if (item != null)
		{
			CommonObjectPool.Instance().RecycleToPool(ref item);
		}
	}

	public void UpdateCacheCenter(Vector3 inLocation)
	{
		cacheCenterOfItems = inLocation;
	}

	public Vector3 GetWorldPosition()
	{
		return cacheCenterOfItems + projectionLocation;
	}

	public Vector3 GetWorldPositionNoProjection()
	{
		return cacheCenterOfItems + location;
	}

	public void UpdateProjection()
	{
		if (query.queryTraceMode == EnvQueryTraceMode.NavMesh)
		{
			UpdateNavMeshProjection();
		}
	}

	public void UpdateNavMeshProjection()
	{
		IsValid = true;
		Vector3 sourcePosition = cacheCenterOfItems + location;
		NavMesh.SamplePosition(sourcePosition, out var hit, 3f, 1 << NavMesh.GetAreaFromName("Walkable"));
		_ = hit.position;
		_ = hit.position;
		_ = hit.position;
		_ = hit.position;
		if (hit.hit)
		{
			IsValid = true;
			projectionLocation = hit.position - cacheCenterOfItems;
		}
		else
		{
			IsValid = false;
			projectionLocation = location;
		}
	}
}
