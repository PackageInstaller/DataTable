using System;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public static class HomeLandWallTopologyConfigFactory
{
	public static HomeLandWallPieceTopologyConfig CreateStraight(int cid, Vector2Int size, int heightUnits, int channelMask = -1, bool activateWithoutConnections = false)
	{
		ValidateArguments(size, heightUnits);
		Vector2Int portAnchor = GetPortAnchor(size, HomeLandWallPortDirection.North);
		Vector2Int portAnchor2 = GetPortAnchor(size, HomeLandWallPortDirection.South);
		HomeLandWallSurfaceActivationMode activationMode = (activateWithoutConnections ? HomeLandWallSurfaceActivationMode.Always : HomeLandWallSurfaceActivationMode.AnyConnectedPort);
		HomeLandWallPieceTopologyConfig homeLandWallPieceTopologyConfig = new HomeLandWallPieceTopologyConfig();
		homeLandWallPieceTopologyConfig.cid = cid;
		homeLandWallPieceTopologyConfig.size = size;
		homeLandWallPieceTopologyConfig.ports = new HomeLandWallPortConfig[2]
		{
			CreatePort(0, portAnchor, HomeLandWallPortDirection.North, 0, channelMask),
			CreatePort(1, portAnchor2, HomeLandWallPortDirection.South, 0, channelMask)
		};
		homeLandWallPieceTopologyConfig.surfaces = new HomeLandWallSurfaceConfig[2]
		{
			CreateSurfaceWithActivation(0, 0, size, portAnchor, heightUnits, activationMode, 0, 1),
			CreateSurfaceWithActivation(1, 0, size, portAnchor2, heightUnits, activationMode, 0, 1)
		};
		return homeLandWallPieceTopologyConfig;
	}

	public static HomeLandWallPieceTopologyConfig CreateCorner(int cid, Vector2Int size, int heightUnits, int channelMask = -1, bool activateWithoutConnections = false)
	{
		ValidateArguments(size, heightUnits);
		Vector2Int portAnchor = GetPortAnchor(size, HomeLandWallPortDirection.North);
		Vector2Int portAnchor2 = GetPortAnchor(size, HomeLandWallPortDirection.East);
		HomeLandWallSurfaceActivationMode activationMode = (activateWithoutConnections ? HomeLandWallSurfaceActivationMode.Always : HomeLandWallSurfaceActivationMode.AnyConnectedPort);
		HomeLandWallPieceTopologyConfig homeLandWallPieceTopologyConfig = new HomeLandWallPieceTopologyConfig();
		homeLandWallPieceTopologyConfig.cid = cid;
		homeLandWallPieceTopologyConfig.size = size;
		homeLandWallPieceTopologyConfig.ports = new HomeLandWallPortConfig[2]
		{
			CreatePort(0, portAnchor, HomeLandWallPortDirection.North, 0, channelMask),
			CreatePort(1, portAnchor2, HomeLandWallPortDirection.East, 0, channelMask)
		};
		homeLandWallPieceTopologyConfig.surfaces = new HomeLandWallSurfaceConfig[2]
		{
			CreateSurfaceWithActivation(0, 0, size, portAnchor, heightUnits, activationMode, new byte[1]),
			CreateSurfaceWithActivation(1, 0, size, portAnchor2, heightUnits, activationMode, 1)
		};
		return homeLandWallPieceTopologyConfig;
	}

	public static HomeLandWallPieceTopologyConfig CreateTJunction(int cid, Vector2Int size, int heightUnits, int channelMask = -1, bool activateWithoutConnections = false)
	{
		ValidateArguments(size, heightUnits);
		Vector2Int portAnchor = GetPortAnchor(size, HomeLandWallPortDirection.North);
		Vector2Int portAnchor2 = GetPortAnchor(size, HomeLandWallPortDirection.East);
		Vector2Int portAnchor3 = GetPortAnchor(size, HomeLandWallPortDirection.West);
		HomeLandWallSurfaceActivationMode activationMode = (activateWithoutConnections ? HomeLandWallSurfaceActivationMode.Always : HomeLandWallSurfaceActivationMode.AnyConnectedPort);
		HomeLandWallPieceTopologyConfig homeLandWallPieceTopologyConfig = new HomeLandWallPieceTopologyConfig();
		homeLandWallPieceTopologyConfig.cid = cid;
		homeLandWallPieceTopologyConfig.size = size;
		homeLandWallPieceTopologyConfig.ports = new HomeLandWallPortConfig[3]
		{
			CreatePort(0, portAnchor, HomeLandWallPortDirection.North, 0, channelMask),
			CreatePort(1, portAnchor2, HomeLandWallPortDirection.East, 0, channelMask),
			CreatePort(2, portAnchor3, HomeLandWallPortDirection.West, 0, channelMask)
		};
		homeLandWallPieceTopologyConfig.surfaces = new HomeLandWallSurfaceConfig[3]
		{
			CreateSurfaceWithActivation(0, 0, size, portAnchor, heightUnits, activationMode, new byte[1]),
			CreateSurfaceWithActivation(1, 0, size, portAnchor2, heightUnits, activationMode, 1),
			CreateSurfaceWithActivation(2, 0, size, portAnchor3, heightUnits, activationMode, 2)
		};
		return homeLandWallPieceTopologyConfig;
	}

	public static HomeLandWallPieceTopologyConfig CreateCross(int cid, Vector2Int size, int heightUnits, bool connectedAtCenter, int channelMask = -1, bool activateWithoutConnections = false)
	{
		ValidateArguments(size, heightUnits);
		Vector2Int portAnchor = GetPortAnchor(size, HomeLandWallPortDirection.North);
		Vector2Int portAnchor2 = GetPortAnchor(size, HomeLandWallPortDirection.East);
		Vector2Int portAnchor3 = GetPortAnchor(size, HomeLandWallPortDirection.South);
		Vector2Int portAnchor4 = GetPortAnchor(size, HomeLandWallPortDirection.West);
		byte routeGroup = ((!connectedAtCenter) ? ((byte)1) : ((byte)0));
		HomeLandWallSurfaceActivationMode activationMode = (activateWithoutConnections ? HomeLandWallSurfaceActivationMode.Always : HomeLandWallSurfaceActivationMode.AnyConnectedPort);
		HomeLandWallPieceTopologyConfig homeLandWallPieceTopologyConfig = new HomeLandWallPieceTopologyConfig();
		homeLandWallPieceTopologyConfig.cid = cid;
		homeLandWallPieceTopologyConfig.size = size;
		homeLandWallPieceTopologyConfig.ports = new HomeLandWallPortConfig[4]
		{
			CreatePort(0, portAnchor, HomeLandWallPortDirection.North, 0, channelMask),
			CreatePort(1, portAnchor2, HomeLandWallPortDirection.East, routeGroup, channelMask),
			CreatePort(2, portAnchor3, HomeLandWallPortDirection.South, 0, channelMask),
			CreatePort(3, portAnchor4, HomeLandWallPortDirection.West, routeGroup, channelMask)
		};
		homeLandWallPieceTopologyConfig.surfaces = new HomeLandWallSurfaceConfig[4]
		{
			CreateSurfaceWithActivation(0, 0, size, portAnchor, heightUnits, activationMode, new byte[1]),
			CreateSurfaceWithActivation(1, routeGroup, size, portAnchor2, heightUnits, activationMode, 1),
			CreateSurfaceWithActivation(2, 0, size, portAnchor3, heightUnits, activationMode, 2),
			CreateSurfaceWithActivation(3, routeGroup, size, portAnchor4, heightUnits, activationMode, 3)
		};
		return homeLandWallPieceTopologyConfig;
	}

	private static HomeLandWallPortConfig CreatePort(byte portIndex, Vector2Int anchor, HomeLandWallPortDirection direction, byte routeGroup, int channelMask)
	{
		return new HomeLandWallPortConfig
		{
			portIndex = portIndex,
			localAnchor2 = anchor,
			outward = direction,
			routeGroup = routeGroup,
			channelMask = channelMask
		};
	}

	private static HomeLandWallSurfaceConfig CreateSurface(byte surfaceIndex, byte routeGroup, Vector2Int start2, Vector2Int end2, int heightUnits, params byte[] activationPorts)
	{
		return CreateSurfaceWithActivation(surfaceIndex, routeGroup, start2, end2, heightUnits, HomeLandWallSurfaceActivationMode.AnyConnectedPort, activationPorts);
	}

	private static HomeLandWallSurfaceConfig CreateSurfaceWithActivation(byte surfaceIndex, byte routeGroup, Vector2Int start2, Vector2Int end2, int heightUnits, HomeLandWallSurfaceActivationMode activationMode, params byte[] activationPorts)
	{
		return new HomeLandWallSurfaceConfig
		{
			surfaceIndex = surfaceIndex,
			routeGroup = routeGroup,
			localStart2 = start2,
			localEnd2 = end2,
			heightUnits = heightUnits,
			sides = HomeLandWallSurfaceSide.Both,
			activationMode = activationMode,
			activationPortIndices = activationPorts
		};
	}

	private static Vector2Int GetPortAnchor(Vector2Int size, HomeLandWallPortDirection direction)
	{
		return direction switch
		{
			HomeLandWallPortDirection.North => new Vector2Int(size.x, size.y * 2), 
			HomeLandWallPortDirection.East => new Vector2Int(size.x * 2, size.y), 
			HomeLandWallPortDirection.South => new Vector2Int(size.x, 0), 
			HomeLandWallPortDirection.West => new Vector2Int(0, size.y), 
			_ => throw new ArgumentOutOfRangeException("direction", direction, null), 
		};
	}

	private static void ValidateArguments(Vector2Int size, int heightUnits)
	{
		if (size.x <= 0 || size.y <= 0)
		{
			throw new ArgumentOutOfRangeException("size");
		}
		if (heightUnits <= 0 || heightUnits % 2 != 0)
		{
			throw new ArgumentOutOfRangeException("heightUnits");
		}
	}
}
