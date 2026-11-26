using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class SetAIDestinationAutoRunTestArgs : BaseTransmitArgs
{
	public Vector3 destination;

	public PathFinder.GraphType graphType;

	public List<Vector3> waypoints = new List<Vector3>();

	public bool slidingMove;

	public Action arriveCallback;

	public override void OnReset()
	{
		slidingMove = false;
		destination = Vector3.zero;
		arriveCallback = null;
		waypoints.Clear();
	}
}
