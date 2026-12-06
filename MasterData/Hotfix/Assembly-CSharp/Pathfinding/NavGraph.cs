using System;
using System.Collections.Generic;
using Pathfinding.Serialization;
using Pathfinding.Util;
using UnityEngine;

namespace Pathfinding;

public abstract class NavGraph
{
	public AstarPath active;

	[JsonMember]
	public Pathfinding.Util.Guid guid;

	[JsonMember]
	public uint initialPenalty;

	[JsonMember]
	public bool open;

	public uint graphIndex;

	[JsonMember]
	public string name;

	[JsonMember]
	public bool drawGizmos = true;

	[JsonMember]
	public bool infoScreenOpen;

	[Obsolete("Use the transform field (only available on some graph types) instead", true)]
	public Matrix4x4 matrix = Matrix4x4.identity;

	[Obsolete("Use the transform field (only available on some graph types) instead", true)]
	public Matrix4x4 inverseMatrix = Matrix4x4.identity;

	internal bool exists => active != null;

	public virtual int CountNodes()
	{
		int count = 0;
		GetNodes((GraphNode node) =>
		{
			count++;
		});
		return count;
	}

	public void GetNodes(Func<GraphNode, bool> action)
	{
		bool cont = true;
		GetNodes((GraphNode node) =>
		{
			if (cont)
			{
				cont &= action(node);
			}
		});
	}

	public abstract void GetNodes(Action<GraphNode> action);

	[Obsolete("Use the transform field (only available on some graph types) instead", true)]
	public void SetMatrix(Matrix4x4 m)
	{
		matrix = m;
		inverseMatrix = m.inverse;
	}

	[Obsolete("Use RelocateNodes(Matrix4x4) instead. To keep the same behavior you can call RelocateNodes(newMatrix * oldMatrix.inverse).")]
	public void RelocateNodes(Matrix4x4 oldMatrix, Matrix4x4 newMatrix)
	{
		RelocateNodes(newMatrix * oldMatrix.inverse);
	}

	public virtual void RelocateNodes(Matrix4x4 deltaMatrix)
	{
		GetNodes((GraphNode node) =>
		{
			node.position = (Int3)deltaMatrix.MultiplyPoint((Vector3)node.position);
		});
	}

	public NNInfoInternal GetNearest(Vector3 position)
	{
		return GetNearest(position, NNConstraint.None);
	}

	public NNInfoInternal GetNearest(Vector3 position, NNConstraint constraint)
	{
		return GetNearest(position, constraint, null);
	}

	public virtual NNInfoInternal GetNearest(Vector3 position, NNConstraint constraint, GraphNode hint)
	{
		float maxDistSqr = ((constraint == null || constraint.constrainDistance) ? AstarPath.active.maxNearestNodeDistanceSqr : float.PositiveInfinity);
		float minDist = float.PositiveInfinity;
		GraphNode minNode = null;
		float minConstDist = float.PositiveInfinity;
		GraphNode minConstNode = null;
		GetNodes((GraphNode node) =>
		{
			float sqrMagnitude = (position - (Vector3)node.position).sqrMagnitude;
			if (sqrMagnitude < minDist)
			{
				minDist = sqrMagnitude;
				minNode = node;
			}
			if (sqrMagnitude < minConstDist && sqrMagnitude < maxDistSqr && (constraint == null || constraint.Suitable(node)))
			{
				minConstDist = sqrMagnitude;
				minConstNode = node;
			}
		});
		NNInfoInternal result = new NNInfoInternal(minNode);
		result.constrainedNode = minConstNode;
		if (minConstNode != null)
		{
			result.constClampedPosition = (Vector3)minConstNode.position;
		}
		else if (minNode != null)
		{
			result.constrainedNode = minNode;
			result.constClampedPosition = (Vector3)minNode.position;
		}
		return result;
	}

	public virtual NNInfoInternal GetNearestForce(Vector3 position, NNConstraint constraint)
	{
		return GetNearest(position, constraint);
	}

	public virtual void OnDestroy()
	{
		DestroyAllNodesInternal();
	}

	internal virtual void DestroyAllNodesInternal()
	{
		GetNodes((GraphNode node) =>
		{
			node.Destroy();
		});
	}

	public void ScanGraph()
	{
		if (AstarPath.OnPreScan != null)
		{
			AstarPath.OnPreScan(AstarPath.active);
		}
		if (AstarPath.OnGraphPreScan != null)
		{
			AstarPath.OnGraphPreScan(this);
		}
		IEnumerator<Progress> enumerator = ScanInternal().GetEnumerator();
		while (enumerator.MoveNext())
		{
		}
		if (AstarPath.OnGraphPostScan != null)
		{
			AstarPath.OnGraphPostScan(this);
		}
		if (AstarPath.OnPostScan != null)
		{
			AstarPath.OnPostScan(AstarPath.active);
		}
	}

	[Obsolete("Please use AstarPath.active.Scan or if you really want this.ScanInternal which has the same functionality as this method had")]
	public void Scan()
	{
		throw new Exception("This method is deprecated. Please use AstarPath.active.Scan or if you really want this.ScanInternal which has the same functionality as this method had.");
	}

	public abstract IEnumerable<Progress> ScanInternal();

	public virtual void SerializeExtraInfo(GraphSerializationContext ctx)
	{
	}

	public virtual void DeserializeExtraInfo(GraphSerializationContext ctx)
	{
	}

	public virtual void PostDeserialization()
	{
	}

	public virtual void DeserializeSettingsCompatibility(GraphSerializationContext ctx)
	{
		guid = new Pathfinding.Util.Guid(ctx.reader.ReadBytes(16));
		initialPenalty = ctx.reader.ReadUInt32();
		open = ctx.reader.ReadBoolean();
		name = ctx.reader.ReadString();
		drawGizmos = ctx.reader.ReadBoolean();
		infoScreenOpen = ctx.reader.ReadBoolean();
	}

	public virtual void OnDrawGizmos(RetainedGizmos gizmos, bool drawNodes)
	{
		if (!drawNodes)
		{
			return;
		}
		RetainedGizmos.Hasher hasher = new RetainedGizmos.Hasher(active);
		GetNodes((GraphNode node) =>
		{
			hasher.HashNode(node);
		});
		if (!gizmos.Draw(hasher))
		{
			using GraphGizmoHelper graphGizmoHelper = gizmos.GetGizmoHelper(active, hasher);
			GetNodes((Action<GraphNode>)graphGizmoHelper.DrawConnections);
		}
		if (active.showUnwalkableNodes)
		{
			DrawUnwalkableNodes(active.unwalkableNodeDebugSize);
		}
	}

	protected void DrawUnwalkableNodes(float size)
	{
		Gizmos.color = AstarColor.UnwalkableNode;
		GetNodes((GraphNode node) =>
		{
			if (!node.Walkable)
			{
				Gizmos.DrawCube((Vector3)node.position, Vector3.one * size);
			}
		});
	}

	internal virtual void UnloadGizmoMeshes()
	{
	}
}
