using System;
using System.Collections.Generic;
using Pathfinding.Util;
using UnityEngine;

namespace Pathfinding;

public class RichPath
{
	private int currentPart;

	private readonly List<RichPathPart> parts = new List<RichPathPart>();

	public Seeker seeker;

	public ITransform transform;

	public bool CompletedAllParts => currentPart >= parts.Count;

	public bool IsLastPart => currentPart >= parts.Count - 1;

	public void Clear()
	{
		parts.Clear();
		currentPart = 0;
	}

	public void Initialize(Seeker s, Path p, bool mergePartEndpoints, bool simplificationMode)
	{
		if (p.error)
		{
			throw new ArgumentException("Path has an error");
		}
		List<GraphNode> path = p.path;
		if (path.Count == 0)
		{
			throw new ArgumentException("Path traverses no nodes");
		}
		seeker = s;
		for (int i = 0; i < parts.Count; i++)
		{
			RichFunnel obj = parts.get_Item(i) as RichFunnel;
			RichSpecial obj2 = parts.get_Item(i) as RichSpecial;
			if (obj != null)
			{
				ObjectPool<RichFunnel>.Release(ref obj);
			}
			else if (obj2 != null)
			{
				ObjectPool<RichSpecial>.Release(ref obj2);
			}
		}
		parts.Clear();
		currentPart = 0;
		for (int j = 0; j < path.Count; j++)
		{
			if (path.get_Item(j) is TriangleMeshNode)
			{
				NavGraph graph = AstarData.GetGraph(path.get_Item(j));
				RichFunnel richFunnel = ObjectPool<RichFunnel>.Claim().Initialize(this, graph);
				richFunnel.funnelSimplification = simplificationMode;
				int num = j;
				for (uint graphIndex = path.get_Item(num).GraphIndex; j < path.Count && (path.get_Item(j).GraphIndex == graphIndex || path.get_Item(j) is NodeLink3Node); j++)
				{
				}
				j--;
				if (num == 0)
				{
					richFunnel.exactStart = p.vectorPath.get_Item(0);
				}
				else
				{
					richFunnel.exactStart = (Vector3)path.get_Item(mergePartEndpoints ? (num - 1) : num).position;
				}
				if (j == path.Count - 1)
				{
					richFunnel.exactEnd = p.vectorPath.get_Item(p.vectorPath.Count - 1);
				}
				else
				{
					richFunnel.exactEnd = (Vector3)path.get_Item(mergePartEndpoints ? (j + 1) : j).position;
				}
				richFunnel.BuildFunnelCorridor(path, num, j);
				parts.Add(richFunnel);
			}
			else if (NodeLink2.GetNodeLink(path.get_Item(j)) != null)
			{
				NodeLink2 nodeLink = NodeLink2.GetNodeLink(path.get_Item(j));
				int num2 = j;
				uint graphIndex2 = path.get_Item(num2).GraphIndex;
				for (j++; j < path.Count && path.get_Item(j).GraphIndex == graphIndex2; j++)
				{
				}
				j--;
				if (j - num2 > 1)
				{
					throw new Exception("NodeLink2 path length greater than two (2) nodes. " + (j - num2));
				}
				if (j - num2 != 0)
				{
					RichSpecial item = ObjectPool<RichSpecial>.Claim().Initialize(nodeLink, path.get_Item(num2));
					parts.Add(item);
				}
			}
		}
	}

	public void NextPart()
	{
		currentPart = Mathf.Min(currentPart + 1, parts.Count);
	}

	public RichPathPart GetCurrentPart()
	{
		if (parts.Count == 0)
		{
			return null;
		}
		if (currentPart >= parts.Count)
		{
			return parts.get_Item(parts.Count - 1);
		}
		return parts.get_Item(currentPart);
	}
}
