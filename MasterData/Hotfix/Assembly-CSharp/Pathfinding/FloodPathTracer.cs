using System;
using UnityEngine;

namespace Pathfinding;

public class FloodPathTracer : ABPath
{
	protected FloodPath flood;

	protected override bool hasEndPoint => false;

	public static FloodPathTracer Construct(Vector3 start, FloodPath flood, OnPathDelegate callback = null)
	{
		FloodPathTracer floodPathTracer = PathPool.GetPath<FloodPathTracer>();
		floodPathTracer.Setup(start, flood, callback);
		return floodPathTracer;
	}

	protected void Setup(Vector3 start, FloodPath flood, OnPathDelegate callback)
	{
		this.flood = flood;
		if (flood == null || flood.PipelineState < PathState.Returned)
		{
			throw new ArgumentException("You must supply a calculated FloodPath to the 'flood' argument");
		}
		Setup(start, flood.originalStartPoint, callback);
		nnConstraint = new FloodPathConstraint(flood);
	}

	protected override void Reset()
	{
		base.Reset();
		flood = null;
	}

	protected override void Initialize()
	{
		if (startNode != null && flood.HasPathTo(startNode))
		{
			Trace(startNode);
			CompleteState = PathCompleteState.Complete;
		}
		else
		{
			Error();
			LogError("Could not find valid start node");
		}
	}

	protected override void CalculateStep(long targetTick)
	{
		if (!IsDone())
		{
			Error();
			LogError("Something went wrong. At this point the path should be completed");
		}
	}

	public void Trace(GraphNode from)
	{
		GraphNode graphNode = from;
		int num = 0;
		while (graphNode != null)
		{
			path.Add(graphNode);
			vectorPath.Add((Vector3)graphNode.position);
			graphNode = flood.GetParent(graphNode);
			num++;
			if (num > 1024)
			{
				break;
			}
		}
	}
}
