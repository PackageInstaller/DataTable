using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using CustomGamePlay;
using CustomGamePlay.Math;
using UnityEngine;
using UnityEngine.AI;

namespace CSnap.Gameplay.Service;

public class NavMeshService : INavMeshService, IService
{
	private float range = 2f;

	private Vector3 FromVec3 = Vector3.zero;

	private Vector3 ToVector3 = Vector3.zero;

	private Vector3[] _bufferVectors = new Vector3[128];

	private NavMeshPath _path;

	private const string endStr = "end";

	private const string startStr = "start";

	public EServiceType ServiceType => World.GetServiceType("NavmeshService");

	public void Initialize()
	{
		_path = new NavMeshPath();
	}

	public void PostInitialize()
	{
	}

	public void PreShutdown()
	{
	}

	public void Shutdown()
	{
	}

	public void Reset()
	{
	}

	public bool TryGetSpawnPoint(float3 NearByPoint, out float3 spawnPoint)
	{
		spawnPoint = float3.zero;
		Vector3 result = Vector3.zero;
		if (RandomPoint(CSnap.Core.MathAdapter.ToVector3(NearByPoint), range, out result))
		{
			spawnPoint = CustomGamePlay.Math.MathAdapter.ToFloat3(result);
			return true;
		}
		return false;
	}

	private bool RandomPoint(Vector3 center, float range, out Vector3 result)
	{
		NavMeshQueryFilter filter = new NavMeshQueryFilter
		{
			agentTypeID = 0,
			areaMask = -1
		};
		for (int i = 0; i < 4; i++)
		{
			if (NavMesh.SamplePosition(center + UnityEngine.Random.insideUnitSphere * range, out var hit, 1f, filter))
			{
				result = hit.position;
				if (IsSafePosition(result))
				{
					return true;
				}
			}
		}
		result = Vector3.zero;
		return false;
	}

	private bool IsSafePosition(Vector3 position)
	{
		float radius = 0.2f;
		int result = 0;
		PhysicsLayerDefine.AddTraceFlagTypeValue(ref result, PhysicTraceType.Monster);
		PhysicsLayerDefine.AddTraceFlagTypeValue(ref result, PhysicTraceType.Pawn);
		return Physics.OverlapSphere(position, radius, result).Length == 0;
	}

	public float3 GetClosetPoint(float3 point)
	{
		int areaMask = 1 << NavMesh.GetAreaFromName("Walkable");
		NavMeshQueryFilter filter = new NavMeshQueryFilter
		{
			agentTypeID = 0,
			areaMask = areaMask
		};
		if (NavMesh.SamplePosition(CSnap.Core.MathAdapter.ToVector3(point), out var hit, 2f, filter))
		{
			return CSnap.Core.MathAdapter.ToFloat3(hit.position);
		}
		if (NavMesh.FindClosestEdge(CSnap.Core.MathAdapter.ToVector3(point), out hit, filter))
		{
			return CSnap.Core.MathAdapter.ToFloat3(hit.position);
		}
		return point;
	}

	public bool SamplePosition(float3 sourcePosition, out float3 hitPosition, float maxDistance = 2f, int areaMask = 1)
	{
		NavMeshQueryFilter filter = new NavMeshQueryFilter
		{
			agentTypeID = 0,
			areaMask = areaMask
		};
		if (NavMesh.SamplePosition(CSnap.Core.MathAdapter.ToVector3(sourcePosition), out var hit, maxDistance, filter))
		{
			hitPosition = CSnap.Core.MathAdapter.ToFloat3(hit.position);
			return true;
		}
		hitPosition = sourcePosition;
		return false;
	}

	public bool CheckRayCastNavMesh(float3 _startPos, Vector3 _dir, float _distance, out NavMeshHit _hit)
	{
		NavMeshQueryFilter filter = new NavMeshQueryFilter
		{
			agentTypeID = 0,
			areaMask = 1
		};
		return NavMesh.Raycast(CSnap.Core.MathAdapter.ToVector3(_startPos), CSnap.Core.MathAdapter.ToVector3(_startPos) + _dir * _distance, out _hit, filter);
	}

	public bool CalculatePath(float3 from, float3 to, ref List<float3> paths, int areaMask = 5)
	{
		_ = float3.zero;
		if (CalculatePathInternal(from, to, ref paths, out var requiredStatus, areaMask))
		{
			return requiredStatus == NavMeshPathStatus.PathComplete;
		}
		return false;
	}

	public bool CalculateSamplePath(float3 from, float3 to, ref List<float3> paths, int areaMask = 5)
	{
		if (CalculatePathInternal(from, to, ref paths, out var requiredStatus, areaMask))
		{
			return requiredStatus != NavMeshPathStatus.PathInvalid;
		}
		return false;
	}

	private bool CalculatePathInternal(float3 from, float3 to, ref List<float3> paths, out NavMeshPathStatus requiredStatus, int areaMask, int agentType = 0)
	{
		requiredStatus = NavMeshPathStatus.PathInvalid;
		FromVec3.x = from.x;
		FromVec3.y = from.y;
		FromVec3.z = from.z;
		ToVector3.x = to.x;
		ToVector3.y = to.y;
		ToVector3.z = to.z;
		NavMeshQueryFilter filter = new NavMeshQueryFilter
		{
			agentTypeID = agentType,
			areaMask = areaMask
		};
		if (!SamplePosition(ref ToVector3, filter, "end", debugLog: false))
		{
			return false;
		}
		if (!SamplePosition(ref FromVec3, filter, "start", debugLog: false))
		{
			return false;
		}
		_path = _path ?? new NavMeshPath();
		NavMeshPath path = _path;
		bool flag = NavMesh.CalculatePath(FromVec3, ToVector3, filter, path);
		flag = NavMesh.CalculatePath(FromVec3, ToVector3, filter, path);
		paths.Clear();
		int cornersNonAlloc = path.GetCornersNonAlloc(_bufferVectors);
		if (flag && path.status != NavMeshPathStatus.PathInvalid)
		{
			for (int i = 0; i < cornersNonAlloc; i++)
			{
				paths.Add(CSnap.Core.MathAdapter.ToFloat3(_bufferVectors[i]));
			}
		}
		requiredStatus = path.status;
		if (flag)
		{
			return paths.Count >= 2;
		}
		return false;
	}

	private bool SamplePosition(ref Vector3 position, NavMeshQueryFilter filter, string positionName = "", bool debugLog = true)
	{
		if (NavMesh.SamplePosition(position, out var hit, 2f, filter))
		{
			position = hit.position;
			return true;
		}
		return false;
	}

	public bool GetClosePoint(ref float3 point)
	{
		int areaMask = 1 << NavMesh.GetAreaFromName("Walkable");
		NavMeshQueryFilter filter = new NavMeshQueryFilter
		{
			agentTypeID = 0,
			areaMask = areaMask
		};
		if (NavMesh.SamplePosition(CSnap.Core.MathAdapter.ToVector3(point), out var hit, 2f, filter))
		{
			point = CSnap.Core.MathAdapter.ToFloat3(hit.position);
			return true;
		}
		if (NavMesh.FindClosestEdge(CSnap.Core.MathAdapter.ToVector3(point), out hit, filter))
		{
			point = CSnap.Core.MathAdapter.ToFloat3(hit.position);
			return true;
		}
		return false;
	}
}
