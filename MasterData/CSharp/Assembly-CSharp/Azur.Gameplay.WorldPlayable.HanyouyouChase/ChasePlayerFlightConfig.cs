using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using UnityEngine;

namespace Azur.Gameplay.WorldPlayable.HanyouyouChase;

[Serializable]
public class ChasePlayerFlightConfig
{
	public EPlayerFlightMode playerFlightMode;

	[ShowIf("playerFlightMode", 0, false)]
	public int playerRailIndex = 1;

	[ShowIf("playerFlightMode", 1, false)]
	public List<Vector3> playerWaypoints;

	[ShowIf("playerFlightMode", 1, false)]
	public float playerFlightSpeed;

	[ShowIf("playerFlightMode", 2, false)]
	public int playerRailGroupId;

	[ShowIf("playerFlightMode", 2, false)]
	public int playerMountedRailId = 1;

	[ShowIf("playerFlightMode", 2, false)]
	public int playerMountId;

	public float playerFlightDelay;
}
