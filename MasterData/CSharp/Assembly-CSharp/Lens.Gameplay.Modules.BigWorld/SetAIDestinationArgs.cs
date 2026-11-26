using System;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class SetAIDestinationArgs : BaseTransmitArgs
{
	public Vector3 destination;

	public PathFinder.GraphType graphType;

	public bool slidingMove;

	public Action arriveCallback;

	public Action failCallback;

	public Action stuckCallback;

	public override void OnReset()
	{
		slidingMove = false;
		destination = Vector3.zero;
		arriveCallback = null;
		failCallback = null;
		stuckCallback = null;
	}
}
