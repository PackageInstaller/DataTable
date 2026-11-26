using System;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class StartMoveToCutStoneArgs : BaseTransmitArgs
{
	public Vector3 destination;

	public int weaponId;

	public ECollectType collectType;

	public int stoneId;

	public bool slidingMove;

	public Action arriveCallback;

	public override void OnReset()
	{
		slidingMove = false;
		weaponId = 0;
		stoneId = 0;
		destination = Vector3.zero;
		collectType = ECollectType.None;
		arriveCallback = null;
	}
}
