using System;
using System.Collections.Generic;
using Pathfinding.Util;
using UnityEngine;

namespace Pathfinding.RVO;

[AddComponentMenu("Pathfinding/Local Avoidance/RVO Navmesh")]
[HelpURL("http://arongranberg.com/astar/docs/class_pathfinding_1_1_r_v_o_1_1_r_v_o_navmesh.php")]
public class RVONavmesh : GraphModifier
{
	public float wallHeight = 5f;

	private readonly List<ObstacleVertex> obstacles = new List<ObstacleVertex>();

	private Simulator lastSim;

	public override void OnPostCacheLoad()
	{
		OnLatePostScan();
	}

	public override void OnGraphsPostUpdate()
	{
		OnLatePostScan();
	}

	public override void OnLatePostScan()
	{
		if (!Application.isPlaying)
		{
			return;
		}
		RemoveObstacles();
		NavGraph[] graphs = AstarPath.active.graphs;
		RVOSimulator active = RVOSimulator.active;
		if (active == null)
		{
			throw new NullReferenceException("No RVOSimulator could be found in the scene. Please add one to any GameObject");
		}
		lastSim = active.GetSimulator();
		for (int i = 0; i < graphs.Length; i++)
		{
			RecastGraph recastGraph = graphs[i] as RecastGraph;
			INavmesh navmesh = graphs[i] as INavmesh;
			GridGraph gridGraph = graphs[i] as GridGraph;
			if (recastGraph != null)
			{
				NavmeshTile[] tiles = recastGraph.GetTiles();
				foreach (NavmeshTile ng in tiles)
				{
					AddGraphObstacles(lastSim, ng);
				}
			}
			else if (navmesh != null)
			{
				AddGraphObstacles(lastSim, navmesh);
			}
			else if (gridGraph != null)
			{
				AddGraphObstacles(lastSim, gridGraph);
			}
		}
	}

	public void RemoveObstacles()
	{
		if (lastSim != null)
		{
			for (int i = 0; i < obstacles.Count; i++)
			{
				lastSim.RemoveObstacle(obstacles.get_Item(i));
			}
			lastSim = null;
		}
		obstacles.Clear();
	}

	private void AddGraphObstacles(Simulator sim, GridGraph grid)
	{
		FindAllContours(grid, (Vector3[] vertices, bool cycle) =>
		{
			obstacles.Add(sim.AddObstacle(vertices, wallHeight));
		});
	}

	private static void FindAllContours(GridGraph grid, Action<Vector3[], bool> callback, GridNodeBase[] nodes = null)
	{
		if (grid is LayerGridGraph)
		{
			nodes = nodes ?? (grid as LayerGridGraph).nodes;
		}
		nodes = nodes ?? grid.nodes;
		int[] neighbourXOffsets = grid.neighbourXOffsets;
		int[] neighbourZOffsets = grid.neighbourZOffsets;
		int[] array = ((grid.neighbours == NumNeighbours.Six) ? GridGraph.hexagonNeighbourIndices : new int[4] { 0, 1, 2, 3 });
		float num = ((grid.neighbours == NumNeighbours.Six) ? (1f / 3f) : 0.5f);
		if (nodes == null)
		{
			return;
		}
		Dictionary<Int3, int> dictionary = new Dictionary<Int3, int>();
		Dictionary<int, int> dictionary2 = new Dictionary<int, int>();
		HashSet<int> hashSet = new HashSet<int>();
		List<Vector3> vertices = ListPool<Vector3>.Claim();
		foreach (GridNodeBase gridNodeBase in nodes)
		{
			if (gridNodeBase == null || !gridNodeBase.Walkable || gridNodeBase.HasConnectionsToAllEightNeighbours)
			{
				continue;
			}
			for (int j = 0; j < array.Length; j++)
			{
				int num2 = array[j];
				if (gridNodeBase.GetNeighbourAlongDirection(num2) == null)
				{
					int num3 = array[(j - 1 + array.Length) % array.Length];
					int num4 = array[(j + 1) % array.Length];
					Vector3 vector = new Vector3((float)gridNodeBase.XCoordinateInGrid + 0.5f, 0f, (float)gridNodeBase.ZCoordinateInGrid + 0.5f);
					vector.x += (float)neighbourXOffsets[num2] * num;
					vector.z += (float)neighbourZOffsets[num2] * num;
					vector.y = grid.transform.InverseTransform((Vector3)gridNodeBase.position).y;
					Vector3 vector3;
					Vector3 vector2 = (vector3 = vector);
					vector2.x += (float)neighbourXOffsets[num3] * num;
					vector2.z += (float)neighbourZOffsets[num3] * num;
					vector3.x += (float)neighbourXOffsets[num4] * num;
					vector3.z += (float)neighbourZOffsets[num4] * num;
					Int3 key = (Int3)vector2;
					Int3 key2 = (Int3)vector3;
					if (dictionary.TryGetValue(key, out var value))
					{
						dictionary.Remove(key);
					}
					else
					{
						int count;
						dictionary.set_Item(key, count = vertices.Count);
						value = count;
						vertices.Add(vector2);
					}
					if (dictionary.TryGetValue(key2, out var value2))
					{
						dictionary.Remove(key2);
					}
					else
					{
						int count;
						dictionary.set_Item(key2, count = vertices.Count);
						value2 = count;
						vertices.Add(vector3);
					}
					dictionary2.Add(value, value2);
					hashSet.Add(value2);
				}
			}
		}
		GraphTransform transform = grid.transform;
		List<Vector3> vertexBuffer = ListPool<Vector3>.Claim();
		CompressContour(dictionary2, hashSet, (List<int> chain, bool cycle) =>
		{
			vertexBuffer.Clear();
			Vector3 vector4 = vertices.get_Item(chain.get_Item(0));
			vertexBuffer.Add(vector4);
			for (int k = 1; k < chain.Count - 1; k++)
			{
				Vector3 vector5 = vertices.get_Item(chain.get_Item(k));
				Vector3 vector6 = vector5 - vector4;
				Vector3 vector7 = vertices.get_Item(chain.get_Item(k + 1)) - vector4;
				if (((Mathf.Abs(vector6.x) > 0.01f || Mathf.Abs(vector7.x) > 0.01f) && (Mathf.Abs(vector6.z) > 0.01f || Mathf.Abs(vector7.z) > 0.01f)) || Mathf.Abs(vector6.y) > 0.01f || Mathf.Abs(vector7.y) > 0.01f)
				{
					vertexBuffer.Add(vector5);
				}
				vector4 = vector5;
			}
			vertexBuffer.Add(vertices.get_Item(chain.get_Item(chain.Count - 1)));
			Vector3[] array2 = vertexBuffer.ToArray();
			transform.Transform(array2);
			callback(array2, cycle);
		});
		ListPool<Vector3>.Release(vertexBuffer);
		ListPool<Vector3>.Release(vertices);
	}

	private void AddGraphObstacles(Simulator sim, INavmesh ng)
	{
		int[] uses = new int[3];
		Dictionary<int, int> outline = new Dictionary<int, int>();
		Dictionary<int, Int3> vertexPositions = new Dictionary<int, Int3>();
		HashSet<int> hasInEdge = new HashSet<int>();
		ng.GetNodes((GraphNode _node) =>
		{
			TriangleMeshNode triangleMeshNode = _node as TriangleMeshNode;
			uses[0] = (uses[1] = (uses[2] = 0));
			if (triangleMeshNode != null)
			{
				for (int i = 0; i < triangleMeshNode.connections.Length; i++)
				{
					if (triangleMeshNode.connections[i].node is TriangleMeshNode other)
					{
						int num = triangleMeshNode.SharedEdge(other);
						if (num != -1)
						{
							uses[num] = 1;
						}
					}
				}
				for (int j = 0; j < 3; j++)
				{
					if (uses[j] == 0)
					{
						int i2 = j;
						int i3 = (j + 1) % triangleMeshNode.GetVertexCount();
						outline.set_Item(triangleMeshNode.GetVertexIndex(i2), triangleMeshNode.GetVertexIndex(i3));
						hasInEdge.Add(triangleMeshNode.GetVertexIndex(i3));
						vertexPositions.set_Item(triangleMeshNode.GetVertexIndex(i2), triangleMeshNode.GetVertex(i2));
						vertexPositions.set_Item(triangleMeshNode.GetVertexIndex(i3), triangleMeshNode.GetVertex(i3));
					}
				}
			}
		});
		List<Vector3> vertices = ListPool<Vector3>.Claim();
		CompressContour(outline, hasInEdge, (List<int> chain, bool cycle) =>
		{
			for (int i = 0; i < chain.Count; i++)
			{
				vertices.Add((Vector3)vertexPositions.get_Item(chain.get_Item(i)));
			}
			obstacles.Add(sim.AddObstacle(vertices.ToArray(), wallHeight, cycle));
			vertices.Clear();
		});
		ListPool<Vector3>.Release(vertices);
	}

	private static void CompressContour(Dictionary<int, int> outline, HashSet<int> hasInEdge, Action<List<int>, bool> results)
	{
		List<int> list = ListPool<int>.Claim();
		List<int> list2 = ListPool<int>.Claim();
		list2.AddRange(outline.Keys);
		for (int i = 0; i <= 1; i++)
		{
			bool flag = i == 1;
			for (int j = 0; j < list2.Count; j++)
			{
				int num = list2.get_Item(j);
				if (!flag && hasInEdge.Contains(num))
				{
					continue;
				}
				int num2 = num;
				list.Clear();
				list.Add(num2);
				while (outline.ContainsKey(num2))
				{
					int num3 = outline.get_Item(num2);
					outline.Remove(num2);
					list.Add(num3);
					if (num3 == num)
					{
						break;
					}
					num2 = num3;
				}
				if (list.Count > 1)
				{
					results(list, flag);
				}
			}
		}
		ListPool<int>.Release(list2);
		ListPool<int>.Release(list);
	}
}
