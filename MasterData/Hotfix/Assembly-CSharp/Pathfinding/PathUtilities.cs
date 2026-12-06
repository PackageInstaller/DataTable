using System;
using System.Collections.Generic;
using Pathfinding.Util;
using UnityEngine;

namespace Pathfinding;

public static class PathUtilities
{
	private static Queue<GraphNode> BFSQueue;

	private static Dictionary<GraphNode, int> BFSMap;

	public static bool IsPathPossible(GraphNode n1, GraphNode n2)
	{
		if (n1.Walkable && n2.Walkable)
		{
			return n1.Area == n2.Area;
		}
		return false;
	}

	public static bool IsPathPossible(List<GraphNode> nodes)
	{
		if (nodes.Count == 0)
		{
			return true;
		}
		uint area = nodes.get_Item(0).Area;
		for (int i = 0; i < nodes.Count; i++)
		{
			if (!nodes.get_Item(i).Walkable || nodes.get_Item(i).Area != area)
			{
				return false;
			}
		}
		return true;
	}

	public static bool IsPathPossible(List<GraphNode> nodes, int tagMask)
	{
		if (nodes.Count == 0)
		{
			return true;
		}
		if (((tagMask >> (int)nodes.get_Item(0).Tag) & 1) == 0)
		{
			return false;
		}
		if (!IsPathPossible(nodes))
		{
			return false;
		}
		List<GraphNode> reachableNodes = GetReachableNodes(nodes.get_Item(0), tagMask);
		bool result = true;
		for (int i = 1; i < nodes.Count; i++)
		{
			if (!reachableNodes.Contains(nodes.get_Item(i)))
			{
				result = false;
				break;
			}
		}
		ListPool<GraphNode>.Release(reachableNodes);
		return result;
	}

	public static List<GraphNode> GetReachableNodes(GraphNode seed, int tagMask = -1)
	{
		Stack<GraphNode> stack = StackPool<GraphNode>.Claim();
		List<GraphNode> list = ListPool<GraphNode>.Claim();
		HashSet<GraphNode> map = new HashSet<GraphNode>();
		Action<GraphNode> action = ((tagMask != -1) ? ((Action<GraphNode>)((GraphNode node) =>
		{
			if (node.Walkable && ((tagMask >> (int)node.Tag) & 1) != 0 && map.Add(node))
			{
				list.Add(node);
				stack.Push(node);
			}
		})) : ((Action<GraphNode>)((GraphNode node) =>
		{
			if (node.Walkable && map.Add(node))
			{
				list.Add(node);
				stack.Push(node);
			}
		})));
		action(seed);
		while (stack.Count > 0)
		{
			stack.Pop().GetConnections(action);
		}
		StackPool<GraphNode>.Release(stack);
		return list;
	}

	public static List<GraphNode> BFS(GraphNode seed, int depth, int tagMask = -1)
	{
		BFSQueue = BFSQueue ?? new Queue<GraphNode>();
		Queue<GraphNode> que = BFSQueue;
		BFSMap = BFSMap ?? new Dictionary<GraphNode, int>();
		Dictionary<GraphNode, int> map = BFSMap;
		que.Clear();
		map.Clear();
		List<GraphNode> result = ListPool<GraphNode>.Claim();
		int currentDist = -1;
		Action<GraphNode> action = ((tagMask != -1) ? ((Action<GraphNode>)((GraphNode node) =>
		{
			if (node.Walkable && ((tagMask >> (int)node.Tag) & 1) != 0 && !map.ContainsKey(node))
			{
				map.Add(node, currentDist + 1);
				result.Add(node);
				que.Enqueue(node);
			}
		})) : ((Action<GraphNode>)((GraphNode node) =>
		{
			if (node.Walkable && !map.ContainsKey(node))
			{
				map.Add(node, currentDist + 1);
				result.Add(node);
				que.Enqueue(node);
			}
		})));
		action(seed);
		while (que.Count > 0)
		{
			GraphNode graphNode = que.Dequeue();
			currentDist = map.get_Item(graphNode);
			if (currentDist >= depth)
			{
				break;
			}
			graphNode.GetConnections(action);
		}
		que.Clear();
		map.Clear();
		return result;
	}

	public static List<Vector3> GetSpiralPoints(int count, float clearance)
	{
		List<Vector3> list = ListPool<Vector3>.Claim(count);
		float num = clearance / (MathF.PI * 2f);
		float num2 = 0f;
		list.Add(InvoluteOfCircle(num, num2));
		for (int i = 0; i < count; i++)
		{
			Vector3 vector = list.get_Item(list.Count - 1);
			float num3 = (0f - num2) / 2f + Mathf.Sqrt(num2 * num2 / 4f + 2f * clearance / num);
			float num4 = num2 + num3;
			float num5 = num2 + 2f * num3;
			while (num5 - num4 > 0.01f)
			{
				float num6 = (num4 + num5) / 2f;
				if ((InvoluteOfCircle(num, num6) - vector).sqrMagnitude < clearance * clearance)
				{
					num4 = num6;
				}
				else
				{
					num5 = num6;
				}
			}
			list.Add(InvoluteOfCircle(num, num5));
			num2 = num5;
		}
		return list;
	}

	private static Vector3 InvoluteOfCircle(float a, float t)
	{
		return new Vector3(a * (Mathf.Cos(t) + t * Mathf.Sin(t)), 0f, a * (Mathf.Sin(t) - t * Mathf.Cos(t)));
	}

	public static void GetPointsAroundPointWorld(Vector3 p, IRaycastableGraph g, List<Vector3> previousPoints, float radius, float clearanceRadius)
	{
		if (previousPoints.Count != 0)
		{
			Vector3 zero = Vector3.zero;
			for (int i = 0; i < previousPoints.Count; i++)
			{
				zero += previousPoints.get_Item(i);
			}
			zero /= (float)previousPoints.Count;
			for (int j = 0; j < previousPoints.Count; j++)
			{
				previousPoints.get_Item(j) -= zero;
			}
			GetPointsAroundPoint(p, g, previousPoints, radius, clearanceRadius);
		}
	}

	public static void GetPointsAroundPoint(Vector3 p, IRaycastableGraph g, List<Vector3> previousPoints, float radius, float clearanceRadius)
	{
		if (g == null)
		{
			throw new ArgumentNullException("g");
		}
		NNInfoInternal nearestForce = ((g as NavGraph) ?? throw new ArgumentException("g is not a NavGraph")).GetNearestForce(p, NNConstraint.Default);
		p = nearestForce.clampedPosition;
		if (nearestForce.node == null)
		{
			return;
		}
		radius = Mathf.Max(radius, 1.4142f * clearanceRadius * Mathf.Sqrt(previousPoints.Count));
		clearanceRadius *= clearanceRadius;
		for (int i = 0; i < previousPoints.Count; i++)
		{
			Vector3 vector = previousPoints.get_Item(i);
			float magnitude = vector.magnitude;
			if (magnitude > 0f)
			{
				vector /= magnitude;
			}
			float num = radius;
			vector *= num;
			int num2 = 0;
			while (true)
			{
				Vector3 vector2 = p + vector;
				if (g.Linecast(p, vector2, nearestForce.node, out var hit))
				{
					if (hit.point == Vector3.zero)
					{
						num2++;
						if (num2 > 8)
						{
							previousPoints.set_Item(i, vector2);
							break;
						}
					}
					else
					{
						vector2 = hit.point;
					}
				}
				bool flag = false;
				for (float num3 = 0.1f; num3 <= 1f; num3 += 0.05f)
				{
					Vector3 vector3 = Vector3.Lerp(p, vector2, num3);
					flag = true;
					for (int j = 0; j < i; j++)
					{
						if ((previousPoints.get_Item(j) - vector3).sqrMagnitude < clearanceRadius)
						{
							flag = false;
							break;
						}
					}
					if (flag || num2 > 8)
					{
						flag = true;
						previousPoints.set_Item(i, vector3);
						break;
					}
				}
				if (flag)
				{
					break;
				}
				clearanceRadius *= 0.9f;
				vector = UnityEngine.Random.onUnitSphere * Mathf.Lerp(num, radius, num2 / 5);
				vector.y = 0f;
				num2++;
			}
		}
	}

	public static List<Vector3> GetPointsOnNodes(List<GraphNode> nodes, int count, float clearanceRadius = 0f)
	{
		if (nodes == null)
		{
			throw new ArgumentNullException("nodes");
		}
		if (nodes.Count == 0)
		{
			throw new ArgumentException("no nodes passed");
		}
		List<Vector3> list = ListPool<Vector3>.Claim(count);
		clearanceRadius *= clearanceRadius;
		if (clearanceRadius > 0f || nodes.get_Item(0) is TriangleMeshNode || nodes.get_Item(0) is GridNode)
		{
			List<float> list2 = ListPool<float>.Claim(nodes.Count);
			float num = 0f;
			for (int i = 0; i < nodes.Count; i++)
			{
				float num2 = nodes.get_Item(i).SurfaceArea();
				num2 += 0.001f;
				num += num2;
				list2.Add(num);
			}
			for (int j = 0; j < count; j++)
			{
				int num3 = 0;
				int num4 = 10;
				bool flag = false;
				while (!flag)
				{
					flag = true;
					if (num3 >= num4)
					{
						clearanceRadius *= 0.80999994f;
						num4 += 10;
						if (num4 > 100)
						{
							clearanceRadius = 0f;
						}
					}
					float item = UnityEngine.Random.value * num;
					int num5 = list2.BinarySearch(item);
					if (num5 < 0)
					{
						num5 = ~num5;
					}
					if (num5 >= nodes.Count)
					{
						flag = false;
						continue;
					}
					Vector3 vector = nodes.get_Item(num5).RandomPointOnSurface();
					if (clearanceRadius > 0f)
					{
						for (int k = 0; k < list.Count; k++)
						{
							if ((list.get_Item(k) - vector).sqrMagnitude < clearanceRadius)
							{
								flag = false;
								break;
							}
						}
					}
					if (flag)
					{
						list.Add(vector);
						break;
					}
					num3++;
				}
			}
			ListPool<float>.Release(list2);
		}
		else
		{
			for (int l = 0; l < count; l++)
			{
				list.Add(nodes.get_Item(UnityEngine.Random.Range(0, nodes.Count)).RandomPointOnSurface());
			}
		}
		return list;
	}
}
