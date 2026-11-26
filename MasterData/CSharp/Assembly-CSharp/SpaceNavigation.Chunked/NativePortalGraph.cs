using System;
using TaggedAlloc;
using Unity.Collections;
using Unity.Mathematics;

namespace SpaceNavigation.Chunked;

public sealed class NativePortalGraph : IDisposable
{
	private NativeArray<ChunkPortalNode> _nodes;

	private NativeArray<int> _offsets;

	private NativeArray<ChunkPortalEdge> _edges;

	private float _metricScale;

	public ChunkPortalGraphView View => new ChunkPortalGraphView
	{
		Nodes = _nodes,
		Offsets = _offsets,
		Edges = _edges,
		MetricScale = _metricScale
	};

	public static NativePortalGraph Create(ChunkPortalGraph graph, Allocator allocator = Allocator.Persistent)
	{
		if (graph == null)
		{
			throw new ArgumentNullException("graph");
		}
		NativePortalGraph nativePortalGraph = new NativePortalGraph();
		try
		{
			nativePortalGraph._nodes = NativeTagFactory.CreateArray<ChunkPortalNode>(graph.Nodes.Length, allocator, NativeTagId.SpaceNavigation, NativeArrayOptions.UninitializedMemory);
			nativePortalGraph._offsets = NativeTagFactory.CreateArray<int>(graph.Offsets.Length, allocator, NativeTagId.SpaceNavigation, NativeArrayOptions.UninitializedMemory);
			nativePortalGraph._edges = NativeTagFactory.CreateArray<ChunkPortalEdge>(graph.Edges.Length, allocator, NativeTagId.SpaceNavigation, NativeArrayOptions.UninitializedMemory);
			nativePortalGraph._nodes.CopyFrom(graph.Nodes);
			nativePortalGraph._offsets.CopyFrom(graph.Offsets);
			nativePortalGraph._edges.CopyFrom(graph.Edges);
			nativePortalGraph._metricScale = CertifyMetric(graph);
			return nativePortalGraph;
		}
		catch
		{
			nativePortalGraph.Dispose();
			throw;
		}
	}

	private static float CertifyMetric(ChunkPortalGraph graph)
	{
		if (graph.Offsets.Length != graph.Nodes.Length + 1 || graph.Offsets[0] != 0 || graph.Offsets[graph.Nodes.Length] != graph.Edges.Length)
		{
			return 0f;
		}
		double num = 1.0;
		for (int i = 0; i < graph.Nodes.Length; i++)
		{
			double3 double5 = graph.Nodes[i].Position;
			if (!math.all(math.isfinite(double5)))
			{
				return 0f;
			}
			int num2 = graph.Offsets[i];
			int num3 = graph.Offsets[i + 1];
			if (num2 < 0 || num3 < num2 || num3 > graph.Edges.Length)
			{
				return 0f;
			}
			for (int j = num2; j < num3; j++)
			{
				ChunkPortalEdge chunkPortalEdge = graph.Edges[j];
				if ((uint)chunkPortalEdge.Target >= (uint)graph.Nodes.Length || !(chunkPortalEdge.Cost > 0f) || !math.isfinite(chunkPortalEdge.Cost))
				{
					return 0f;
				}
				double num4 = math.length(double5 - graph.Nodes[chunkPortalEdge.Target].Position);
				if (!math.isfinite(num4))
				{
					return 0f;
				}
				if (num4 > 0.0)
				{
					num = Math.Min(num, (double)chunkPortalEdge.Cost / num4);
				}
			}
		}
		float num5 = (float)(num * 0.99999);
		if (!(num5 >= 1.1754944E-38f) || !math.isfinite(num5))
		{
			return 0f;
		}
		return num5;
	}

	public void Dispose()
	{
		if (_nodes.IsCreated)
		{
			NativeTaggedDisposeExtensions.DisposeWithStat(ref _nodes);
		}
		if (_offsets.IsCreated)
		{
			NativeTaggedDisposeExtensions.DisposeWithStat(ref _offsets);
		}
		if (_edges.IsCreated)
		{
			NativeTaggedDisposeExtensions.DisposeWithStat(ref _edges);
		}
		_nodes = default;
		_offsets = default;
		_edges = default;
		_metricScale = 0f;
	}
}
