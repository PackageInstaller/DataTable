using System.Collections.Generic;
using UnityEngine;

namespace Lens.RenderPipeline.Splines;

public class Spline_Linear : ISpline
{
	public Vector3 GetPoint(Spline data, float f)
	{
		return data.GetBakePoint(f);
	}

	public Vector3 GetTanIn(Spline data, float f)
	{
		Vector3 bakePoint = data.GetBakePoint(f - 0.001f);
		Vector3 bakePoint2 = data.GetBakePoint(f);
		return (bakePoint - bakePoint2).normalized * 0.2f;
	}

	public Vector3 GetTanout(Spline data, float f)
	{
		Vector3 bakePoint = data.GetBakePoint(f + 0.001f);
		Vector3 bakePoint2 = data.GetBakePoint(f);
		return (bakePoint - bakePoint2).normalized * 0.2f;
	}

	public List<BakeNode> Bake(List<Node> nodes, int divCount, bool close)
	{
		if (!close)
		{
			_ = nodes.Count;
		}
		else
		{
			_ = nodes.Count;
		}
		List<BakeNode> list = new List<BakeNode>();
		float dis = 0f;
		Vector3 point = nodes.get_Item(0).point;
		for (int i = 0; i < nodes.Count; i++)
		{
			BakeNode bakeNode = GetBakeNode(nodes.get_Item(i), point, dis);
			dis = bakeNode.disFromStart;
			point = bakeNode.point;
			list.Add(bakeNode);
		}
		if (close)
		{
			BakeNode bakeNode2 = GetBakeNode(nodes.get_Item(0), point, dis);
			list.Add(bakeNode2);
		}
		return list;
	}

	private BakeNode GetBakeNode(Node p, Vector3 lastPos, float dis)
	{
		float num = Vector3.Distance(p.point, lastPos);
		return new BakeNode
		{
			disFromStart = dis + num,
			point = p.point,
			rotate = p.rotate,
			scale = p.scale
		};
	}
}
