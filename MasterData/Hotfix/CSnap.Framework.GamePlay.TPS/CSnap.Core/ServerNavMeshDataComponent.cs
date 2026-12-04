using System.Collections.Generic;
using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.Experimental.AI;

namespace CSnap.Core;

[Game]
[DontSerialize]
[Singleton]
public class ServerNavMeshDataComponent : BaseComponent
{
	public NavMeshSurface HumanoidNavMeshSurface;

	public List<NavMeshSurface> NavMeshSurfaces = new List<NavMeshSurface>();

	public List<FOctreeCoverData> CoverPointList = new List<FOctreeCoverData>();

	public Queue<int> FreeCoverPointIndexList = new Queue<int>();

	public HashSet<FNavMeshEdge> LineSet = new HashSet<FNavMeshEdge>();

	public HashSet<FNavMeshEdge> BoundaryLineSet = new HashSet<FNavMeshEdge>();

	public List<FOctreeRaycastData> RaycastData = new List<FOctreeRaycastData>();

	public List<Vector3> PointList = new List<Vector3>();

	public List<FNavMeshEdge> PerpendicularTraceDebugList = new List<FNavMeshEdge>();

	public Dictionary<int, List<Bounds>> ObjectCollection = new Dictionary<int, List<Bounds>>();

	public List<Bounds> UpdateBounds = new List<Bounds>();

	public List<Vector3> FilteredVertices = new List<Vector3>();

	public HashSet<PolygonId> PolySet = new HashSet<PolygonId>();

	public Bounds LevelBound;

	public Bounds LastCoverUpdateBound;

	public bool Prepared;

	public BoundsOctree<FOctreeCoverData> Octree;

	public Dictionary<Vector3, int> CoverPositionMap = new Dictionary<Vector3, int>();

	public float TraceEndSampleMaxDistance = 2f;

	public float CoverPointMinDistance = 0.5f;

	public float SmallestAgentHeight = 0.2f;

	public float CoverPointGroundOffset = 0.1f;

	public float PerpendicularScanLength = 1f;

	public float NavmeshHoleCheckReach = 0.05f;

	public bool NeedBake;

	public override void OnReset()
	{
		CoverPointList.Clear();
		LineSet.Clear();
		BoundaryLineSet.Clear();
		PointList.Clear();
		PerpendicularTraceDebugList.Clear();
		foreach (List<Bounds> value in ObjectCollection.Values)
		{
			CollectionPool<List<Bounds>, Bounds>.Release(value);
		}
		ObjectCollection.Clear();
		UpdateBounds.Clear();
		FilteredVertices.Clear();
		RaycastData.Clear();
		NavMeshSurfaces.Clear();
		PolySet.Clear();
		FreeCoverPointIndexList.Clear();
		CoverPositionMap.Clear();
		Octree = null;
		LevelBound = default;
		LastCoverUpdateBound = default;
		Prepared = false;
		NeedBake = false;
	}
}
