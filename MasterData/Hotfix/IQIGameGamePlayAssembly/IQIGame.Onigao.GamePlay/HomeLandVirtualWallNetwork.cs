using System.Collections.Generic;

namespace IQIGame.Onigao.GamePlay;

public sealed class HomeLandVirtualWallNetwork
{
	private readonly List<HomeLandWallRouteNodeId> _nodes = new List<HomeLandWallRouteNodeId>();

	private readonly List<HomeLandWallConnectionKey> _connections = new List<HomeLandWallConnectionKey>();

	private readonly List<HomeLandWallSpanId> _spans = new List<HomeLandWallSpanId>();

	public int Id { get; }

	public IReadOnlyList<HomeLandWallRouteNodeId> Nodes => _nodes;

	public IReadOnlyList<HomeLandWallConnectionKey> Connections => _connections;

	public IReadOnlyList<HomeLandWallSpanId> Spans => _spans;

	public bool FormsWall => _connections.Count > 0;

	internal HomeLandVirtualWallNetwork(int id)
	{
		Id = id;
	}

	internal void AddNode(HomeLandWallRouteNodeId nodeId)
	{
		_nodes.Add(nodeId);
	}

	internal void AddConnection(HomeLandWallConnectionKey connectionKey)
	{
		_connections.Add(connectionKey);
	}

	internal void AddSpan(HomeLandWallSpanId spanId)
	{
		_spans.Add(spanId);
	}
}
