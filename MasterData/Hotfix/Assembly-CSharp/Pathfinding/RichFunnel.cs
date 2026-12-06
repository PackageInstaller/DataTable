using System;
using System.Collections.Generic;
using Pathfinding.Util;
using UnityEngine;

namespace Pathfinding;

public class RichFunnel : RichPathPart
{
	private readonly List<Vector3> left;

	private readonly List<Vector3> right;

	private List<TriangleMeshNode> nodes;

	public Vector3 exactStart;

	public Vector3 exactEnd;

	private NavGraph graph;

	private int currentNode;

	private Vector3 currentPosition;

	private int checkForDestroyedNodesCounter;

	private RichPath path;

	private int[] triBuffer = new int[3];

	public bool funnelSimplification = true;

	public TriangleMeshNode CurrentNode
	{
		get
		{
			TriangleMeshNode triangleMeshNode = nodes.get_Item(currentNode);
			if (!triangleMeshNode.Destroyed)
			{
				return triangleMeshNode;
			}
			return null;
		}
	}

	public float DistanceToEndOfPath
	{
		get
		{
			Vector3 vector = CurrentNode?.ClosestPointOnNode(currentPosition) ?? currentPosition;
			return (exactEnd - vector).magnitude;
		}
	}

	public RichFunnel()
	{
		left = ListPool<Vector3>.Claim();
		right = ListPool<Vector3>.Claim();
		nodes = new List<TriangleMeshNode>();
		graph = null;
	}

	public RichFunnel Initialize(RichPath path, NavGraph graph)
	{
		if (graph == null)
		{
			throw new ArgumentNullException("graph");
		}
		if (this.graph != null)
		{
			throw new InvalidOperationException("Trying to initialize an already initialized object. " + graph);
		}
		this.graph = graph;
		this.path = path;
		return this;
	}

	public override void OnEnterPool()
	{
		left.Clear();
		right.Clear();
		nodes.Clear();
		graph = null;
		currentNode = 0;
		checkForDestroyedNodesCounter = 0;
	}

	public void BuildFunnelCorridor(List<GraphNode> nodes, int start, int end)
	{
		exactStart = (nodes.get_Item(start) as MeshNode).ClosestPointOnNode(exactStart);
		exactEnd = (nodes.get_Item(end) as MeshNode).ClosestPointOnNode(exactEnd);
		left.Clear();
		right.Clear();
		left.Add(exactStart);
		right.Add(exactStart);
		this.nodes.Clear();
		if (graph is IRaycastableGraph raycastableGraph && funnelSimplification)
		{
			List<GraphNode> list = ListPool<GraphNode>.Claim(end - start);
			SimplifyPath(raycastableGraph, nodes, start, end, list, exactStart, exactEnd);
			if (this.nodes.Capacity < list.Count)
			{
				this.nodes.Capacity = list.Count;
			}
			for (int i = 0; i < list.Count; i++)
			{
				if (list.get_Item(i) is TriangleMeshNode item)
				{
					this.nodes.Add(item);
				}
			}
			ListPool<GraphNode>.Release(list);
		}
		else
		{
			if (this.nodes.Capacity < end - start)
			{
				this.nodes.Capacity = end - start;
			}
			for (int j = start; j <= end; j++)
			{
				if (nodes.get_Item(j) is TriangleMeshNode item2)
				{
					this.nodes.Add(item2);
				}
			}
		}
		for (int k = 0; k < this.nodes.Count - 1; k++)
		{
			this.nodes.get_Item(k).GetPortal(this.nodes.get_Item(k + 1), left, right, backwards: false);
		}
		left.Add(exactEnd);
		right.Add(exactEnd);
	}

	private void SimplifyPath(IRaycastableGraph graph, List<GraphNode> nodes, int start, int end, List<GraphNode> result, Vector3 startPoint, Vector3 endPoint)
	{
		if (graph == null)
		{
			throw new ArgumentNullException("graph");
		}
		if (start > end)
		{
			throw new ArgumentException("start >= end");
		}
		int num = start;
		int num2 = 0;
		while (true)
		{
			if (num2++ > 1000)
			{
				Debug.LogError("Was the path really long or have we got cought in an infinite loop?");
				return;
			}
			if (start == end)
			{
				break;
			}
			int count = result.Count;
			int num3 = end + 1;
			int num4 = start + 1;
			bool flag = false;
			while (num3 > num4 + 1)
			{
				int num5 = (num3 + num4) / 2;
				Vector3 start2 = ((start == num) ? startPoint : ((Vector3)nodes.get_Item(start).position));
				Vector3 end2 = ((num5 == end) ? endPoint : ((Vector3)nodes.get_Item(num5).position));
				if (graph.Linecast(start2, end2, nodes.get_Item(start), out var _))
				{
					num3 = num5;
					continue;
				}
				flag = true;
				num4 = num5;
			}
			if (!flag)
			{
				result.Add(nodes.get_Item(start));
				start = num4;
				continue;
			}
			Vector3 start3 = ((start == num) ? startPoint : ((Vector3)nodes.get_Item(start).position));
			Vector3 end3 = ((num4 == end) ? endPoint : ((Vector3)nodes.get_Item(num4).position));
			graph.Linecast(start3, end3, nodes.get_Item(start), out var _, result);
			long num6 = 0L;
			long num7 = 0L;
			for (int i = start; i <= num4; i++)
			{
				num6 += nodes.get_Item(i).Penalty + ((path.seeker != null) ? path.seeker.tagPenalties[nodes.get_Item(i).Tag] : 0);
			}
			for (int j = count; j < result.Count; j++)
			{
				num7 += result.get_Item(j).Penalty + ((path.seeker != null) ? path.seeker.tagPenalties[result.get_Item(j).Tag] : 0);
			}
			if ((double)num6 * 1.4 * (double)(num4 - start + 1) < (double)(num7 * (result.Count - count)) || result.get_Item(result.Count - 1) != nodes.get_Item(num4))
			{
				result.RemoveRange(count, result.Count - count);
				result.Add(nodes.get_Item(start));
				start++;
			}
			else
			{
				result.RemoveAt(result.Count - 1);
				start = num4;
			}
		}
		result.Add(nodes.get_Item(end));
	}

	private void UpdateFunnelCorridor(int splitIndex, TriangleMeshNode prefix)
	{
		if (splitIndex > 0)
		{
			nodes.RemoveRange(0, splitIndex - 1);
			nodes.set_Item(0, prefix);
		}
		else
		{
			nodes.Insert(0, prefix);
		}
		left.Clear();
		right.Clear();
		left.Add(exactStart);
		right.Add(exactStart);
		for (int i = 0; i < nodes.Count - 1; i++)
		{
			nodes.get_Item(i).GetPortal(nodes.get_Item(i + 1), left, right, backwards: false);
		}
		left.Add(exactEnd);
		right.Add(exactEnd);
	}

	private bool CheckForDestroyedNodes()
	{
		int i = 0;
		for (int count = nodes.Count; i < count; i++)
		{
			if (nodes.get_Item(i).Destroyed)
			{
				return true;
			}
		}
		return false;
	}

	public Vector3 ClampToNavmesh(Vector3 position)
	{
		if (path.transform != null)
		{
			position = path.transform.InverseTransform(position);
		}
		ClampToNavmeshInternal(ref position);
		if (path.transform != null)
		{
			position = path.transform.Transform(position);
		}
		return position;
	}

	public Vector3 Update(Vector3 position, List<Vector3> buffer, int numCorners, out bool lastCorner, out bool requiresRepath)
	{
		if (path.transform != null)
		{
			position = path.transform.InverseTransform(position);
		}
		lastCorner = false;
		requiresRepath = false;
		if (checkForDestroyedNodesCounter >= 10)
		{
			checkForDestroyedNodesCounter = 0;
			requiresRepath |= CheckForDestroyedNodes();
		}
		else
		{
			checkForDestroyedNodesCounter++;
		}
		bool flag = ClampToNavmeshInternal(ref position);
		currentPosition = position;
		if (flag)
		{
			requiresRepath = true;
			lastCorner = false;
			buffer.Add(position);
		}
		else if (!FindNextCorners(position, currentNode, buffer, numCorners, out lastCorner))
		{
			Debug.LogError("Failed to find next corners in the path");
			buffer.Add(position);
		}
		if (path.transform != null)
		{
			for (int i = 0; i < buffer.Count; i++)
			{
				buffer.set_Item(i, path.transform.Transform(buffer.get_Item(i)));
			}
			position = path.transform.Transform(position);
		}
		return position;
	}

	private bool ClampToNavmeshInternal(ref Vector3 position)
	{
		if (nodes.get_Item(currentNode).Destroyed)
		{
			return true;
		}
		Int3 p = (Int3)position;
		if (nodes.get_Item(currentNode).ContainsPoint(p))
		{
			return false;
		}
		int i = currentNode + 1;
		for (int num = Math.Min(currentNode + 3, nodes.Count); i < num; i++)
		{
			if (nodes.get_Item(i).Destroyed)
			{
				return true;
			}
			if (nodes.get_Item(i).ContainsPoint(p))
			{
				currentNode = i;
				return false;
			}
		}
		int num2 = currentNode - 1;
		int num3 = Math.Max(currentNode - 3, 0);
		while (num2 > num3)
		{
			if (nodes.get_Item(num2).Destroyed)
			{
				return true;
			}
			if (nodes.get_Item(num2).ContainsPoint(p))
			{
				currentNode = num2;
				return false;
			}
			num2--;
		}
		return ClampToNavmeshInternalFull(ref position);
	}

	private bool ClampToNavmeshInternalFull(ref Vector3 position)
	{
		int index = 0;
		float closestDist = float.PositiveInfinity;
		bool closestIsInPath = false;
		TriangleMeshNode closestNode = null;
		checkForDestroyedNodesCounter = 0;
		int i = 0;
		for (int count = nodes.Count; i < count; i++)
		{
			if (nodes.get_Item(i).Destroyed)
			{
				return true;
			}
			float sqrMagnitude = (nodes.get_Item(i).ClosestPointOnNode(position) - position).sqrMagnitude;
			if (sqrMagnitude < closestDist)
			{
				closestDist = sqrMagnitude;
				index = i;
				closestNode = nodes.get_Item(i);
				closestIsInPath = true;
			}
		}
		Vector3 posCopy = position;
		int containingIndex = nodes.Count - 1;
		int closestIsNeighbourOf = 0;
		Action<GraphNode> action = (GraphNode node) =>
		{
			if ((containingIndex <= 0 || node != nodes.get_Item(containingIndex - 1)) && (containingIndex >= nodes.Count - 1 || node != nodes.get_Item(containingIndex + 1)) && node is TriangleMeshNode triangleMeshNode)
			{
				float sqrMagnitude2 = (triangleMeshNode.ClosestPointOnNode(posCopy) - posCopy).sqrMagnitude;
				if (sqrMagnitude2 < closestDist)
				{
					closestDist = sqrMagnitude2;
					closestIsNeighbourOf = containingIndex;
					closestNode = triangleMeshNode;
					closestIsInPath = false;
				}
			}
		};
		for (; containingIndex >= 0; containingIndex--)
		{
			nodes.get_Item(containingIndex).GetConnections(action);
		}
		if (closestIsInPath)
		{
			currentNode = index;
			position = nodes.get_Item(index).ClosestPointOnNodeXZ(position);
		}
		else
		{
			position = closestNode.ClosestPointOnNodeXZ(position);
			exactStart = position;
			UpdateFunnelCorridor(closestIsNeighbourOf, closestNode);
			currentNode = 0;
		}
		return false;
	}

	public void FindWalls(List<Vector3> wallBuffer, float range)
	{
		FindWalls(currentNode, wallBuffer, currentPosition, range);
	}

	private void FindWalls(int nodeIndex, List<Vector3> wallBuffer, Vector3 position, float range)
	{
		if (range <= 0f)
		{
			return;
		}
		bool flag = false;
		bool flag2 = false;
		range *= range;
		position.y = 0f;
		int num = 0;
		while (!flag || !flag2)
		{
			if (!((num < 0) & flag) && !((num > 0) & flag2))
			{
				if (num < 0 && nodeIndex + num < 0)
				{
					flag = true;
				}
				else if (num > 0 && nodeIndex + num >= nodes.Count)
				{
					flag2 = true;
				}
				else
				{
					TriangleMeshNode triangleMeshNode = ((nodeIndex + num - 1 < 0) ? null : nodes.get_Item(nodeIndex + num - 1));
					TriangleMeshNode triangleMeshNode2 = nodes.get_Item(nodeIndex + num);
					TriangleMeshNode triangleMeshNode3 = ((nodeIndex + num + 1 >= nodes.Count) ? null : nodes.get_Item(nodeIndex + num + 1));
					if (triangleMeshNode2.Destroyed)
					{
						break;
					}
					if ((triangleMeshNode2.ClosestPointOnNodeXZ(position) - position).sqrMagnitude > range)
					{
						if (num < 0)
						{
							flag = true;
						}
						else
						{
							flag2 = true;
						}
					}
					else
					{
						for (int i = 0; i < 3; i++)
						{
							triBuffer[i] = 0;
						}
						for (int j = 0; j < triangleMeshNode2.connections.Length; j++)
						{
							if (!(triangleMeshNode2.connections[j].node is TriangleMeshNode triangleMeshNode4))
							{
								continue;
							}
							int num2 = -1;
							for (int k = 0; k < 3; k++)
							{
								for (int l = 0; l < 3; l++)
								{
									if (triangleMeshNode2.GetVertex(k) == triangleMeshNode4.GetVertex((l + 1) % 3) && triangleMeshNode2.GetVertex((k + 1) % 3) == triangleMeshNode4.GetVertex(l))
									{
										num2 = k;
										k = 3;
										break;
									}
								}
							}
							if (num2 != -1)
							{
								triBuffer[num2] = ((triangleMeshNode4 != triangleMeshNode && triangleMeshNode4 != triangleMeshNode3) ? 1 : 2);
							}
						}
						for (int m = 0; m < 3; m++)
						{
							if (triBuffer[m] == 0)
							{
								wallBuffer.Add((Vector3)triangleMeshNode2.GetVertex(m));
								wallBuffer.Add((Vector3)triangleMeshNode2.GetVertex((m + 1) % 3));
							}
						}
					}
				}
			}
			num = ((num < 0) ? (-num) : (-num - 1));
		}
		if (path.transform != null)
		{
			for (int n = 0; n < wallBuffer.Count; n++)
			{
				wallBuffer.set_Item(n, path.transform.Transform(wallBuffer.get_Item(n)));
			}
		}
	}

	private bool FindNextCorners(Vector3 origin, int startIndex, List<Vector3> funnelPath, int numCorners, out bool lastCorner)
	{
		lastCorner = false;
		if (left == null)
		{
			throw new Exception("left list is null");
		}
		if (right == null)
		{
			throw new Exception("right list is null");
		}
		if (funnelPath == null)
		{
			throw new ArgumentNullException("funnelPath");
		}
		if (left.Count != right.Count)
		{
			throw new ArgumentException("left and right lists must have equal length");
		}
		int count = left.Count;
		if (count == 0)
		{
			throw new ArgumentException("no diagonals");
		}
		if (count - startIndex < 3)
		{
			funnelPath.Add(left.get_Item(count - 1));
			lastCorner = true;
			return true;
		}
		while (left.get_Item(startIndex + 1) == left.get_Item(startIndex + 2) && right.get_Item(startIndex + 1) == right.get_Item(startIndex + 2))
		{
			startIndex++;
			if (count - startIndex <= 3)
			{
				return false;
			}
		}
		Vector3 vector = left.get_Item(startIndex + 2);
		if (vector == left.get_Item(startIndex + 1))
		{
			vector = right.get_Item(startIndex + 2);
		}
		while (VectorMath.IsColinearXZ(origin, left.get_Item(startIndex + 1), right.get_Item(startIndex + 1)) || VectorMath.RightOrColinearXZ(left.get_Item(startIndex + 1), right.get_Item(startIndex + 1), vector) == VectorMath.RightOrColinearXZ(left.get_Item(startIndex + 1), right.get_Item(startIndex + 1), origin))
		{
			startIndex++;
			if (count - startIndex < 3)
			{
				funnelPath.Add(left.get_Item(count - 1));
				lastCorner = true;
				return true;
			}
			vector = left.get_Item(startIndex + 2);
			if (vector == left.get_Item(startIndex + 1))
			{
				vector = right.get_Item(startIndex + 2);
			}
		}
		Vector3 vector2 = origin;
		Vector3 vector3 = left.get_Item(startIndex + 1);
		Vector3 vector4 = right.get_Item(startIndex + 1);
		int num = startIndex + 1;
		int num2 = startIndex + 1;
		for (int i = startIndex + 2; i < count; i++)
		{
			if (funnelPath.Count >= numCorners)
			{
				return true;
			}
			if (funnelPath.Count > 2000)
			{
				break;
			}
			Vector3 vector5 = left.get_Item(i);
			Vector3 vector6 = right.get_Item(i);
			if (VectorMath.SignedTriangleAreaTimes2XZ(vector2, vector4, vector6) >= 0f)
			{
				if (!(vector2 == vector4) && !(VectorMath.SignedTriangleAreaTimes2XZ(vector2, vector3, vector6) <= 0f))
				{
					funnelPath.Add(vector3);
					vector2 = vector3;
					int num3 = num2;
					vector3 = vector2;
					vector4 = vector2;
					num2 = num3;
					num = num3;
					i = num3;
					continue;
				}
				vector4 = vector6;
				num = i;
			}
			if (VectorMath.SignedTriangleAreaTimes2XZ(vector2, vector3, vector5) <= 0f)
			{
				if (vector2 == vector3 || VectorMath.SignedTriangleAreaTimes2XZ(vector2, vector4, vector5) >= 0f)
				{
					vector3 = vector5;
					num2 = i;
					continue;
				}
				funnelPath.Add(vector4);
				vector2 = vector4;
				int num4 = num;
				vector3 = vector2;
				vector4 = vector2;
				num2 = num4;
				num = num4;
				i = num4;
			}
		}
		lastCorner = true;
		funnelPath.Add(left.get_Item(count - 1));
		return true;
	}
}
