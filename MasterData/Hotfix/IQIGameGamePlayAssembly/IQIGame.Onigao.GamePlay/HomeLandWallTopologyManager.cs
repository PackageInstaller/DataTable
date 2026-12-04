using System;
using System.Collections.Generic;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public sealed class HomeLandWallTopologyManager
{
	private readonly Dictionary<int, HomeLandWallPieceRuntime> _pieces = new Dictionary<int, HomeLandWallPieceRuntime>();

	private readonly Dictionary<HomeLandWallPortId, HomeLandWallPortRuntime> _ports = new Dictionary<HomeLandWallPortId, HomeLandWallPortRuntime>();

	private readonly Dictionary<HomeLandWallPortLocationKey, List<HomeLandWallPortRuntime>> _portIndex = new Dictionary<HomeLandWallPortLocationKey, List<HomeLandWallPortRuntime>>();

	private readonly Dictionary<HomeLandWallConnectionKey, HomeLandVirtualWallConnection> _connections = new Dictionary<HomeLandWallConnectionKey, HomeLandVirtualWallConnection>();

	private readonly Dictionary<HomeLandWallPortId, HomeLandWallConnectionKey> _connectionKeyByPort = new Dictionary<HomeLandWallPortId, HomeLandWallConnectionKey>();

	private readonly Dictionary<HomeLandWallPortLocationKey, List<HomeLandWallConnectionKey>> _connectionsByLocation = new Dictionary<HomeLandWallPortLocationKey, List<HomeLandWallConnectionKey>>();

	private readonly Dictionary<HomeLandWallSpanId, HomeLandVirtualWallSpan> _allSpans = new Dictionary<HomeLandWallSpanId, HomeLandVirtualWallSpan>();

	private readonly Dictionary<HomeLandWallRouteNodeId, int> _networkIdByNode = new Dictionary<HomeLandWallRouteNodeId, int>();

	private readonly Dictionary<int, HomeLandVirtualWallNetwork> _networks = new Dictionary<int, HomeLandVirtualWallNetwork>();

	private readonly HashSet<HomeLandWallPortLocationKey> _dirtyPortLocations = new HashSet<HomeLandWallPortLocationKey>();

	private readonly HashSet<int> _dirtyPieceEntityIds = new HashSet<int>();

	private readonly HomeLandWallSurfaceIndex _surfaceIndex;

	private readonly HomeLandWallAttachmentManager _attachmentManager;

	private int _batchDepth;

	private int _version;

	private int _nextNetworkId = 1;

	public int Version => _version;

	public IReadOnlyDictionary<int, HomeLandWallPieceRuntime> Pieces => _pieces;

	public IReadOnlyDictionary<HomeLandWallConnectionKey, HomeLandVirtualWallConnection> Connections => _connections;

	public IReadOnlyDictionary<HomeLandWallSpanId, HomeLandVirtualWallSpan> ActiveSpans => _surfaceIndex.ActiveSpans;

	public IReadOnlyList<HomeLandVirtualWallSection> ActiveWallSections => _surfaceIndex.ActiveWallSections;

	public IReadOnlyDictionary<int, HomeLandVirtualWallNetwork> Networks => _networks;

	public event Action<HomeLandWallTopologyChangeSet> TopologyChanged;

	public HomeLandWallTopologyManager()
	{
		_surfaceIndex = new HomeLandWallSurfaceIndex();
		_attachmentManager = new HomeLandWallAttachmentManager(_surfaceIndex);
	}

	public void BeginBatchUpdate()
	{
		_batchDepth++;
	}

	public void EndBatchUpdate()
	{
		if (_batchDepth == 0)
		{
			throw new InvalidOperationException("EndBatchUpdate called without BeginBatchUpdate.");
		}
		_batchDepth--;
		if (_batchDepth == 0)
		{
			FlushTopologyChanges();
		}
	}

	public bool TryAddOrUpdatePiece(HomeLandWallPiecePlacement placement, out string error)
	{
		if (!TryBuildPieceRuntime(placement, out var runtime, out error))
		{
			return false;
		}
		if (_pieces.TryGetValue(placement.EntityId, out var value))
		{
			RemovePieceRuntime(value);
		}
		AddPieceRuntime(runtime);
		_dirtyPieceEntityIds.Add(placement.EntityId);
		FlushIfNeeded();
		return true;
	}

	public bool RemovePiece(int entityId)
	{
		if (!_pieces.TryGetValue(entityId, out var value))
		{
			return false;
		}
		RemovePieceRuntime(value);
		_dirtyPieceEntityIds.Add(entityId);
		FlushIfNeeded();
		return true;
	}

	public bool TryGetPiece(int entityId, out HomeLandWallPieceRuntime piece)
	{
		return _pieces.TryGetValue(entityId, out piece);
	}

	public bool TryGetConnection(HomeLandWallPortId portId, out HomeLandVirtualWallConnection connection)
	{
		if (_connectionKeyByPort.TryGetValue(portId, out var value) && _connections.TryGetValue(value, out connection))
		{
			return true;
		}
		connection = null;
		return false;
	}

	public bool TryGetNetworkBySpan(HomeLandWallSpanId spanId, out HomeLandVirtualWallNetwork network)
	{
		if (_surfaceIndex.TryGetActiveSpan(spanId, out var span) && _networks.TryGetValue(span.NetworkId, out network))
		{
			return true;
		}
		network = null;
		return false;
	}

	public bool TryGetActiveSpan(HomeLandWallSpanId spanId, out HomeLandVirtualWallSpan span)
	{
		return _surfaceIndex.TryGetActiveSpan(spanId, out span);
	}

	public bool TryCollectAttachmentSpanIds(HomeLandWallAttachmentRequest request, ISet<HomeLandWallSpanId> spanIds)
	{
		return _attachmentManager.TryCollectAttachmentSpanIds(request, spanIds);
	}

	public bool TryGetSpansAtUnitEdge(HomeLandWallUnitEdgeKey edgeKey, out IReadOnlyList<HomeLandWallSpanId> spanIds)
	{
		return _surfaceIndex.TryGetSpansAtUnitEdge(edgeKey, out spanIds);
	}

	public bool TryAttach(int decorationEntityId, HomeLandWallAttachmentRequest request, out string error)
	{
		return _attachmentManager.TryAttach(decorationEntityId, request, out error);
	}

	public bool TryRestoreAttachment(int decorationEntityId, HomeLandWallAttachmentRequest request, out string error)
	{
		return _attachmentManager.TryRestoreAttachment(decorationEntityId, request, out error);
	}

	public bool CanAttach(int decorationEntityId, HomeLandWallAttachmentRequest request, out string error)
	{
		return _attachmentManager.CanAttach(decorationEntityId, request, out error);
	}

	public bool CanPlaceOnSurface(HomeLandWallAttachmentRequest request, out string error)
	{
		return _attachmentManager.CanPlaceOnSurface(request, out error);
	}

	public bool CanAttachBatch(IReadOnlyDictionary<int, HomeLandWallAttachmentRequest> requests, out string error)
	{
		return _attachmentManager.CanAttachBatch(requests, out error);
	}

	public bool TryAttachBatch(IReadOnlyDictionary<int, HomeLandWallAttachmentRequest> requests, out string error)
	{
		return _attachmentManager.TryAttachBatch(requests, out error);
	}

	public void CollectRaycastCandidates(Ray ray, int floor, List<HomeLandVirtualWallSpan> candidates)
	{
		_surfaceIndex.CollectRaycastCandidates(ray, floor, candidates);
	}

	public bool Detach(int decorationEntityId)
	{
		return _attachmentManager.Detach(decorationEntityId);
	}

	public bool TryGetAttachment(int decorationEntityId, out HomeLandWallAttachmentRuntime attachment)
	{
		return _attachmentManager.TryGetAttachment(decorationEntityId, out attachment);
	}

	public void Clear()
	{
		List<HomeLandWallSpanId> removedSpans = new List<HomeLandWallSpanId>(_surfaceIndex.ActiveSpans.Keys);
		List<int> affectedPieceEntityIds = new List<int>(_pieces.Keys);
		List<int> invalidatedDecorationIds = _attachmentManager.Clear();
		_pieces.Clear();
		_ports.Clear();
		_portIndex.Clear();
		_connections.Clear();
		_connectionKeyByPort.Clear();
		_connectionsByLocation.Clear();
		_allSpans.Clear();
		_surfaceIndex.Clear();
		_networkIdByNode.Clear();
		_networks.Clear();
		_dirtyPortLocations.Clear();
		_dirtyPieceEntityIds.Clear();
		_batchDepth = 0;
		_version++;
		TopologyChanged?.Invoke(new HomeLandWallTopologyChangeSet
		{
			Version = _version,
			AddedSpans = Array.Empty<HomeLandWallSpanId>(),
			RemovedSpans = removedSpans,
			AffectedPieceEntityIds = affectedPieceEntityIds,
			InvalidatedDecorationIds = invalidatedDecorationIds,
			RevalidatedDecorationIds = Array.Empty<int>()
		});
	}

	private void AddPieceRuntime(HomeLandWallPieceRuntime runtime)
	{
		_pieces.Add(runtime.EntityId, runtime);
		foreach (HomeLandWallPortRuntime port in runtime.Ports)
		{
			_ports.Add(port.Id, port);
			HomeLandWallPortLocationKey homeLandWallPortLocationKey = new HomeLandWallPortLocationKey(port.Floor, port.WorldAnchor2);
			if (!_portIndex.TryGetValue(homeLandWallPortLocationKey, out var value))
			{
				value = new List<HomeLandWallPortRuntime>(2);
				_portIndex.Add(homeLandWallPortLocationKey, value);
			}
			value.Add(port);
			_dirtyPortLocations.Add(homeLandWallPortLocationKey);
		}
		foreach (HomeLandVirtualWallSpan span in runtime.Spans)
		{
			_allSpans.Add(span.Id, span);
		}
	}

	private void RemovePieceRuntime(HomeLandWallPieceRuntime runtime)
	{
		foreach (HomeLandWallPortRuntime port in runtime.Ports)
		{
			_ports.Remove(port.Id);
			HomeLandWallPortLocationKey homeLandWallPortLocationKey = new HomeLandWallPortLocationKey(port.Floor, port.WorldAnchor2);
			if (_portIndex.TryGetValue(homeLandWallPortLocationKey, out var value))
			{
				value.RemoveAll((HomeLandWallPortRuntime item) => item.Id.Equals(port.Id));
				if (value.Count == 0)
				{
					_portIndex.Remove(homeLandWallPortLocationKey);
				}
			}
			_dirtyPortLocations.Add(homeLandWallPortLocationKey);
		}
		foreach (HomeLandVirtualWallSpan span in runtime.Spans)
		{
			_allSpans.Remove(span.Id);
		}
		_pieces.Remove(runtime.EntityId);
	}

	private void FlushIfNeeded()
	{
		if (_batchDepth == 0)
		{
			FlushTopologyChanges();
		}
	}

	private void FlushTopologyChanges()
	{
		if (_dirtyPortLocations.Count == 0)
		{
			_dirtyPieceEntityIds.Clear();
			return;
		}
		HashSet<HomeLandWallSpanId> hashSet = new HashSet<HomeLandWallSpanId>(_surfaceIndex.ActiveSpans.Keys);
		List<int> affectedPieceEntityIds = new List<int>(_dirtyPieceEntityIds);
		_dirtyPieceEntityIds.Clear();
		foreach (HomeLandWallPortLocationKey dirtyPortLocation in _dirtyPortLocations)
		{
			RebuildConnectionsAt(dirtyPortLocation);
		}
		_dirtyPortLocations.Clear();
		RebuildNetworksAndSurfaceIndex();
		List<int> invalidatedDecorationIds = _attachmentManager.RebuildOccupancy(out var revalidatedDecorations);
		List<HomeLandWallSpanId> list = new List<HomeLandWallSpanId>();
		foreach (HomeLandWallSpanId key in _surfaceIndex.ActiveSpans.Keys)
		{
			if (!hashSet.Remove(key))
			{
				list.Add(key);
			}
		}
		List<HomeLandWallSpanId> removedSpans = new List<HomeLandWallSpanId>(hashSet);
		_version++;
		TopologyChanged?.Invoke(new HomeLandWallTopologyChangeSet
		{
			Version = _version,
			AddedSpans = list,
			RemovedSpans = removedSpans,
			AffectedPieceEntityIds = affectedPieceEntityIds,
			InvalidatedDecorationIds = invalidatedDecorationIds,
			RevalidatedDecorationIds = revalidatedDecorations
		});
	}

	private void RebuildConnectionsAt(HomeLandWallPortLocationKey location)
	{
		if (_connectionsByLocation.TryGetValue(location, out var value))
		{
			foreach (HomeLandWallConnectionKey item in value)
			{
				if (_connections.TryGetValue(item, out var value2))
				{
					_connectionKeyByPort.Remove(value2.PortA.Id);
					_connectionKeyByPort.Remove(value2.PortB.Id);
					_connections.Remove(item);
				}
			}
			_connectionsByLocation.Remove(location);
		}
		if (!_portIndex.TryGetValue(location, out var value3) || value3.Count < 2)
		{
			return;
		}
		value3.Sort((HomeLandWallPortRuntime left, HomeLandWallPortRuntime right) => left.Id.CompareTo(right.Id));
		HashSet<HomeLandWallPortId> hashSet = new HashSet<HomeLandWallPortId>();
		List<HomeLandWallConnectionKey> list = new List<HomeLandWallConnectionKey>();
		foreach (HomeLandWallPortRuntime item2 in value3)
		{
			if (hashSet.Contains(item2.Id))
			{
				continue;
			}
			HomeLandWallPortRuntime homeLandWallPortRuntime = null;
			foreach (HomeLandWallPortRuntime item3 in value3)
			{
				if (item3.Id.EntityId != item2.Id.EntityId && !hashSet.Contains(item3.Id) && ArePortsCompatible(item2, item3))
				{
					homeLandWallPortRuntime = item3;
					break;
				}
			}
			if (homeLandWallPortRuntime != null)
			{
				HomeLandVirtualWallConnection homeLandVirtualWallConnection = new HomeLandVirtualWallConnection(item2, homeLandWallPortRuntime);
				_connections.set_Item(homeLandVirtualWallConnection.Key, homeLandVirtualWallConnection);
				_connectionKeyByPort.set_Item(item2.Id, homeLandVirtualWallConnection.Key);
				_connectionKeyByPort.set_Item(homeLandWallPortRuntime.Id, homeLandVirtualWallConnection.Key);
				list.Add(homeLandVirtualWallConnection.Key);
				hashSet.Add(item2.Id);
				hashSet.Add(homeLandWallPortRuntime.Id);
			}
		}
		if (list.Count > 0)
		{
			_connectionsByLocation.Add(location, list);
		}
	}

	private static bool ArePortsCompatible(HomeLandWallPortRuntime left, HomeLandWallPortRuntime right)
	{
		if ((int)(left.Outward + 2) % 4 == (int)right.Outward)
		{
			return (left.ChannelMask & right.ChannelMask) != 0;
		}
		return false;
	}

	private void RebuildNetworksAndSurfaceIndex()
	{
		Dictionary<HomeLandWallRouteNodeId, int> oldNetworkIdByNode = new Dictionary<HomeLandWallRouteNodeId, int>(_networkIdByNode);
		_networkIdByNode.Clear();
		_networks.Clear();
		List<HomeLandVirtualWallSpan> list = new List<HomeLandVirtualWallSpan>();
		HashSet<HomeLandWallRouteNodeId> hashSet = new HashSet<HomeLandWallRouteNodeId>();
		foreach (HomeLandWallPortRuntime value3 in _ports.Values)
		{
			hashSet.Add(value3.RouteNodeId);
		}
		foreach (HomeLandVirtualWallSpan value4 in _allSpans.Values)
		{
			hashSet.Add(value4.RouteNodeId);
			value4.NetworkId = 0;
			value4.IsActive = false;
		}
		Dictionary<HomeLandWallRouteNodeId, HashSet<HomeLandWallRouteNodeId>> dictionary = new Dictionary<HomeLandWallRouteNodeId, HashSet<HomeLandWallRouteNodeId>>();
		foreach (HomeLandWallRouteNodeId item in hashSet)
		{
			dictionary.set_Item(item, new HashSet<HomeLandWallRouteNodeId>());
		}
		foreach (HomeLandVirtualWallConnection value5 in _connections.Values)
		{
			HomeLandWallRouteNodeId routeNodeId = value5.PortA.RouteNodeId;
			HomeLandWallRouteNodeId routeNodeId2 = value5.PortB.RouteNodeId;
			dictionary.get_Item(routeNodeId).Add(routeNodeId2);
			dictionary.get_Item(routeNodeId2).Add(routeNodeId);
		}
		List<HomeLandWallRouteNodeId> list2 = new List<HomeLandWallRouteNodeId>(hashSet);
		list2.Sort();
		HashSet<HomeLandWallRouteNodeId> hashSet2 = new HashSet<HomeLandWallRouteNodeId>();
		HashSet<int> hashSet3 = new HashSet<int>();
		foreach (HomeLandWallRouteNodeId item2 in list2)
		{
			if (!hashSet2.Add(item2))
			{
				continue;
			}
			List<HomeLandWallRouteNodeId> list3 = new List<HomeLandWallRouteNodeId>();
			Queue<HomeLandWallRouteNodeId> val = new Queue<HomeLandWallRouteNodeId>();
			val.Enqueue(item2);
			while (val.Count > 0)
			{
				HomeLandWallRouteNodeId homeLandWallRouteNodeId = val.Dequeue();
				list3.Add(homeLandWallRouteNodeId);
				foreach (HomeLandWallRouteNodeId item3 in dictionary.get_Item(homeLandWallRouteNodeId))
				{
					if (hashSet2.Add(item3))
					{
						val.Enqueue(item3);
					}
				}
			}
			int num = SelectNetworkId(list3, oldNetworkIdByNode, hashSet3);
			HomeLandVirtualWallNetwork homeLandVirtualWallNetwork = new HomeLandVirtualWallNetwork(num);
			_networks.Add(num, homeLandVirtualWallNetwork);
			hashSet3.Add(num);
			foreach (HomeLandWallRouteNodeId item4 in list3)
			{
				homeLandVirtualWallNetwork.AddNode(item4);
				_networkIdByNode.set_Item(item4, num);
			}
		}
		foreach (HomeLandVirtualWallConnection value6 in _connections.Values)
		{
			int key = _networkIdByNode.get_Item(value6.PortA.RouteNodeId);
			_networks.get_Item(key).AddConnection(value6.Key);
		}
		foreach (HomeLandVirtualWallSpan value7 in _allSpans.Values)
		{
			if (_networkIdByNode.TryGetValue(value7.RouteNodeId, out var value))
			{
				_networks.get_Item(value).AddSpan(value7.Id);
				value7.NetworkId = value;
			}
		}
		foreach (HomeLandVirtualWallSpan value8 in _allSpans.Values)
		{
			if (_networks.TryGetValue(value8.NetworkId, out var value2) && IsSpanActivated(value8) && (value2.FormsWall || value8.ActivationMode == HomeLandWallSurfaceActivationMode.Always))
			{
				value8.IsActive = true;
				list.Add(value8);
			}
		}
		_surfaceIndex.Rebuild(list);
	}

	private bool IsSpanActivated(HomeLandVirtualWallSpan span)
	{
		if (span.ActivationMode == HomeLandWallSurfaceActivationMode.Always)
		{
			return true;
		}
		if (span.ActivationPorts.Count == 0)
		{
			return false;
		}
		if (span.ActivationMode == HomeLandWallSurfaceActivationMode.AllConnectedPorts)
		{
			foreach (HomeLandWallPortId activationPort in span.ActivationPorts)
			{
				if (!_connectionKeyByPort.ContainsKey(activationPort))
				{
					return false;
				}
			}
			return true;
		}
		foreach (HomeLandWallPortId activationPort2 in span.ActivationPorts)
		{
			if (_connectionKeyByPort.ContainsKey(activationPort2))
			{
				return true;
			}
		}
		return false;
	}

	private int SelectNetworkId(IReadOnlyList<HomeLandWallRouteNodeId> nodes, IReadOnlyDictionary<HomeLandWallRouteNodeId, int> oldNetworkIdByNode, ISet<int> usedNetworkIds)
	{
		int num = int.MaxValue;
		foreach (HomeLandWallRouteNodeId node in nodes)
		{
			if (oldNetworkIdByNode.TryGetValue(node, out var value) && !usedNetworkIds.Contains(value))
			{
				num = Mathf.Min(num, value);
			}
		}
		if (num != int.MaxValue)
		{
			return num;
		}
		while (usedNetworkIds.Contains(_nextNetworkId))
		{
			_nextNetworkId++;
		}
		return _nextNetworkId++;
	}

	private static bool TryBuildPieceRuntime(HomeLandWallPiecePlacement placement, out HomeLandWallPieceRuntime runtime, out string error)
	{
		runtime = null;
		if (!ValidatePlacement(placement, out error))
		{
			return false;
		}
		HomeLandWallPieceTopologyConfig config = placement.Config;
		Vector2Int rotatedSize = GetRotatedSize(config.size, placement.QuarterTurnsClockwise);
		Vector2Int vector2Int = placement.Position * 2;
		List<HomeLandWallPortRuntime> list = new List<HomeLandWallPortRuntime>(config.ports.Length);
		HomeLandWallPortConfig[] ports = config.ports;
		foreach (HomeLandWallPortConfig homeLandWallPortConfig in ports)
		{
			Vector2Int vector2Int2 = RotatePoint2(homeLandWallPortConfig.localAnchor2, config.size, placement.QuarterTurnsClockwise);
			HomeLandWallPortId id = new HomeLandWallPortId(placement.EntityId, homeLandWallPortConfig.portIndex);
			HomeLandWallRouteNodeId routeNodeId = new HomeLandWallRouteNodeId(placement.EntityId, homeLandWallPortConfig.routeGroup);
			list.Add(new HomeLandWallPortRuntime(id, routeNodeId, placement.Floor, vector2Int + vector2Int2, RotateDirection(homeLandWallPortConfig.outward, placement.QuarterTurnsClockwise), homeLandWallPortConfig.channelMask));
		}
		List<HomeLandVirtualWallSpan> list2 = new List<HomeLandVirtualWallSpan>(config.surfaces.Length);
		HomeLandWallSurfaceConfig[] surfaces = config.surfaces;
		foreach (HomeLandWallSurfaceConfig homeLandWallSurfaceConfig in surfaces)
		{
			Vector2Int start = vector2Int + RotatePoint2(homeLandWallSurfaceConfig.localStart2, config.size, placement.QuarterTurnsClockwise);
			Vector2Int end = vector2Int + RotatePoint2(homeLandWallSurfaceConfig.localEnd2, config.size, placement.QuarterTurnsClockwise);
			List<HomeLandWallPortId> list3 = new List<HomeLandWallPortId>();
			if (homeLandWallSurfaceConfig.activationPortIndices.Length != 0)
			{
				byte[] activationPortIndices = homeLandWallSurfaceConfig.activationPortIndices;
				foreach (byte portIndex in activationPortIndices)
				{
					list3.Add(new HomeLandWallPortId(placement.EntityId, portIndex));
				}
			}
			else
			{
				ports = config.ports;
				foreach (HomeLandWallPortConfig homeLandWallPortConfig2 in ports)
				{
					if (homeLandWallPortConfig2.routeGroup == homeLandWallSurfaceConfig.routeGroup)
					{
						list3.Add(new HomeLandWallPortId(placement.EntityId, homeLandWallPortConfig2.portIndex));
					}
				}
			}
			list2.Add(new HomeLandVirtualWallSpan(new HomeLandWallSpanId(placement.EntityId, homeLandWallSurfaceConfig.surfaceIndex), new HomeLandWallRouteNodeId(placement.EntityId, homeLandWallSurfaceConfig.routeGroup), placement.Floor, start, end, homeLandWallSurfaceConfig.heightUnits, homeLandWallSurfaceConfig.sides, homeLandWallSurfaceConfig.activationMode, list3));
		}
		runtime = new HomeLandWallPieceRuntime(placement, rotatedSize, list, list2);
		return true;
	}

	private static bool ValidatePlacement(HomeLandWallPiecePlacement placement, out string error)
	{
		if (placement.EntityId <= 0)
		{
			error = "Wall piece entity id must be greater than zero.";
			return false;
		}
		if (placement.Floor <= 0)
		{
			error = "Wall piece floor must be greater than zero.";
			return false;
		}
		if (placement.Config == null)
		{
			error = "Wall piece topology config is null.";
			return false;
		}
		if (placement.Config.size.x <= 0 || placement.Config.size.y <= 0)
		{
			error = "Wall piece size must be positive.";
			return false;
		}
		HomeLandWallPortConfig[] array = placement.Config.ports ?? Array.Empty<HomeLandWallPortConfig>();
		HomeLandWallSurfaceConfig[] array2 = placement.Config.surfaces ?? Array.Empty<HomeLandWallSurfaceConfig>();
		placement.Config.ports = array;
		placement.Config.surfaces = array2;
		HashSet<byte> hashSet = new HashSet<byte>();
		HashSet<byte> hashSet2 = new HashSet<byte>();
		HomeLandWallPortConfig[] array3 = array;
		foreach (HomeLandWallPortConfig homeLandWallPortConfig in array3)
		{
			if (homeLandWallPortConfig == null || !hashSet.Add(homeLandWallPortConfig.portIndex))
			{
				error = "Wall piece contains a null or duplicate port.";
				return false;
			}
			if (homeLandWallPortConfig.channelMask == 0)
			{
				error = $"Port {homeLandWallPortConfig.portIndex} channel mask cannot be zero.";
				return false;
			}
			if (!IsPointInsideFootprint(homeLandWallPortConfig.localAnchor2, placement.Config.size) || !IsPortOnExpectedBoundary(homeLandWallPortConfig, placement.Config.size))
			{
				error = $"Port {homeLandWallPortConfig.portIndex} is not on its outward footprint boundary.";
				return false;
			}
			hashSet2.Add(homeLandWallPortConfig.routeGroup);
		}
		HashSet<byte> hashSet3 = new HashSet<byte>();
		Dictionary<byte, byte> dictionary = new Dictionary<byte, byte>();
		array3 = array;
		foreach (HomeLandWallPortConfig homeLandWallPortConfig2 in array3)
		{
			dictionary.set_Item(homeLandWallPortConfig2.portIndex, homeLandWallPortConfig2.routeGroup);
		}
		HomeLandWallSurfaceConfig[] array4 = array2;
		foreach (HomeLandWallSurfaceConfig homeLandWallSurfaceConfig in array4)
		{
			if (homeLandWallSurfaceConfig == null || !hashSet3.Add(homeLandWallSurfaceConfig.surfaceIndex))
			{
				error = "Wall piece contains a null or duplicate surface.";
				return false;
			}
			if (!hashSet2.Contains(homeLandWallSurfaceConfig.routeGroup))
			{
				error = $"Surface {homeLandWallSurfaceConfig.surfaceIndex} references a route group without ports.";
				return false;
			}
			HomeLandWallSurfaceConfig homeLandWallSurfaceConfig2 = homeLandWallSurfaceConfig;
			if (homeLandWallSurfaceConfig2.activationPortIndices == null)
			{
				homeLandWallSurfaceConfig2.activationPortIndices = Array.Empty<byte>();
			}
			HashSet<byte> hashSet4 = new HashSet<byte>();
			byte[] activationPortIndices = homeLandWallSurfaceConfig.activationPortIndices;
			foreach (byte b in activationPortIndices)
			{
				if (!hashSet4.Add(b) || !dictionary.TryGetValue(b, out var value) || value != homeLandWallSurfaceConfig.routeGroup)
				{
					error = $"Surface {homeLandWallSurfaceConfig.surfaceIndex} has an invalid activation port.";
					return false;
				}
			}
			if (!IsPointInsideFootprint(homeLandWallSurfaceConfig.localStart2, placement.Config.size) || !IsPointInsideFootprint(homeLandWallSurfaceConfig.localEnd2, placement.Config.size))
			{
				error = $"Surface {homeLandWallSurfaceConfig.surfaceIndex} is outside of the piece footprint.";
				return false;
			}
			Vector2Int vector2Int = homeLandWallSurfaceConfig.localEnd2 - homeLandWallSurfaceConfig.localStart2;
			if ((vector2Int.x != 0 && vector2Int.y != 0) || (vector2Int.x == 0 && vector2Int.y == 0) || homeLandWallSurfaceConfig.heightUnits <= 0 || homeLandWallSurfaceConfig.heightUnits % 2 != 0 || homeLandWallSurfaceConfig.sides == HomeLandWallSurfaceSide.None)
			{
				error = $"Surface {homeLandWallSurfaceConfig.surfaceIndex} must be a non-empty axis-aligned wall span.";
				return false;
			}
		}
		error = null;
		return true;
	}

	private static bool IsPointInsideFootprint(Vector2Int point2, Vector2Int size)
	{
		if (point2.x >= 0 && point2.y >= 0 && point2.x <= size.x * 2)
		{
			return point2.y <= size.y * 2;
		}
		return false;
	}

	private static bool IsPortOnExpectedBoundary(HomeLandWallPortConfig port, Vector2Int size)
	{
		return port.outward switch
		{
			HomeLandWallPortDirection.North => port.localAnchor2.y == size.y * 2, 
			HomeLandWallPortDirection.East => port.localAnchor2.x == size.x * 2, 
			HomeLandWallPortDirection.South => port.localAnchor2.y == 0, 
			HomeLandWallPortDirection.West => port.localAnchor2.x == 0, 
			_ => false, 
		};
	}

	private static Vector2Int GetRotatedSize(Vector2Int size, int quarterTurnsClockwise)
	{
		if (quarterTurnsClockwise % 2 != 0)
		{
			return new Vector2Int(size.y, size.x);
		}
		return size;
	}

	private static Vector2Int RotatePoint2(Vector2Int point2, Vector2Int size, int quarterTurnsClockwise)
	{
		return quarterTurnsClockwise switch
		{
			1 => new Vector2Int(point2.y, size.x * 2 - point2.x), 
			2 => new Vector2Int(size.x * 2 - point2.x, size.y * 2 - point2.y), 
			3 => new Vector2Int(size.y * 2 - point2.y, point2.x), 
			_ => point2, 
		};
	}

	private static HomeLandWallPortDirection RotateDirection(HomeLandWallPortDirection direction, int quarterTurnsClockwise)
	{
		return (HomeLandWallPortDirection)(((int)direction + quarterTurnsClockwise) % 4);
	}
}
