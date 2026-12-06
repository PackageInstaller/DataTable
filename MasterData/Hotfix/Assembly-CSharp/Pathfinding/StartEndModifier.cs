using System;
using System.Collections.Generic;
using UnityEngine;

namespace Pathfinding;

[Serializable]
public class StartEndModifier : PathModifier
{
	public enum Exactness
	{
		SnapToNode,
		Original,
		Interpolate,
		ClosestOnNode,
		NodeConnection
	}

	public bool addPoints;

	public Exactness exactStartPoint = Exactness.ClosestOnNode;

	public Exactness exactEndPoint = Exactness.ClosestOnNode;

	public Func<Vector3> adjustStartPoint;

	public bool useRaycasting;

	public LayerMask mask = -1;

	public bool useGraphRaycasting;

	private List<GraphNode> connectionBuffer;

	private Action<GraphNode> connectionBufferAddDelegate;

	public override int Order => 0;

	public override void Apply(Path _p)
	{
		if (_p is ABPath aBPath && aBPath.vectorPath.Count != 0)
		{
			if (aBPath.vectorPath.Count == 1 && !addPoints)
			{
				aBPath.vectorPath.Add(aBPath.vectorPath.get_Item(0));
			}
			Vector3 vector = Snap(aBPath, exactStartPoint, start: true, out var forceAddPoint);
			Vector3 vector2 = Snap(aBPath, exactEndPoint, start: false, out var forceAddPoint2);
			if ((forceAddPoint || addPoints) && exactStartPoint != Exactness.SnapToNode)
			{
				aBPath.vectorPath.Insert(0, vector);
			}
			else
			{
				aBPath.vectorPath.set_Item(0, vector);
			}
			if ((forceAddPoint2 || addPoints) && exactEndPoint != Exactness.SnapToNode)
			{
				aBPath.vectorPath.Add(vector2);
			}
			else
			{
				aBPath.vectorPath.set_Item(aBPath.vectorPath.Count - 1, vector2);
			}
		}
	}

	private Vector3 Snap(ABPath path, Exactness mode, bool start, out bool forceAddPoint)
	{
		int num = ((!start) ? (path.path.Count - 1) : 0);
		GraphNode graphNode = path.path.get_Item(num);
		Vector3 vector = (Vector3)graphNode.position;
		forceAddPoint = false;
		switch (mode)
		{
		case Exactness.ClosestOnNode:
			return GetClampedPoint(vector, start ? path.startPoint : path.endPoint, graphNode);
		case Exactness.SnapToNode:
			return vector;
		case Exactness.Original:
		case Exactness.Interpolate:
		case Exactness.NodeConnection:
		{
			Vector3 vector2;
			if (start)
			{
				vector2 = ((adjustStartPoint != null) ? adjustStartPoint() : path.originalStartPoint);
			}
			else
			{
				vector2 = path.originalEndPoint;
			}
			switch (mode)
			{
			case Exactness.Original:
				return GetClampedPoint(vector, vector2, graphNode);
			case Exactness.Interpolate:
			{
				Vector3 clampedPoint = GetClampedPoint(vector, vector2, graphNode);
				GraphNode graphNode2 = path.path.get_Item(Mathf.Clamp(num + (start ? 1 : (-1)), 0, path.path.Count - 1));
				return VectorMath.ClosestPointOnSegment(vector, (Vector3)graphNode2.position, clampedPoint);
			}
			case Exactness.NodeConnection:
			{
				connectionBuffer = connectionBuffer ?? new List<GraphNode>();
				connectionBufferAddDelegate = connectionBufferAddDelegate ?? new Action<GraphNode>(connectionBuffer.Add);
				GraphNode graphNode2 = path.path.get_Item(Mathf.Clamp(num + (start ? 1 : (-1)), 0, path.path.Count - 1));
				graphNode.GetConnections(connectionBufferAddDelegate);
				Vector3 result = vector;
				float num2 = float.PositiveInfinity;
				for (int num3 = connectionBuffer.Count - 1; num3 >= 0; num3--)
				{
					GraphNode graphNode3 = connectionBuffer.get_Item(num3);
					Vector3 vector3 = VectorMath.ClosestPointOnSegment(vector, (Vector3)graphNode3.position, vector2);
					float sqrMagnitude = (vector3 - vector2).sqrMagnitude;
					if (sqrMagnitude < num2)
					{
						result = vector3;
						num2 = sqrMagnitude;
						forceAddPoint = graphNode3 != graphNode2;
					}
				}
				connectionBuffer.Clear();
				return result;
			}
			default:
				throw new ArgumentException("Cannot reach this point, but the compiler is not smart enough to realize that.");
			}
		}
		default:
			throw new ArgumentException("Invalid mode");
		}
	}

	public Vector3 GetClampedPoint(Vector3 from, Vector3 to, GraphNode hint)
	{
		Vector3 vector = to;
		if (useRaycasting && Physics.Linecast(from, to, out var hitInfo, mask))
		{
			vector = hitInfo.point;
		}
		if (useGraphRaycasting && hint != null && AstarData.GetGraph(hint) is IRaycastableGraph raycastableGraph && raycastableGraph.Linecast(from, vector, hint, out var hit))
		{
			vector = hit.point;
		}
		return vector;
	}
}
