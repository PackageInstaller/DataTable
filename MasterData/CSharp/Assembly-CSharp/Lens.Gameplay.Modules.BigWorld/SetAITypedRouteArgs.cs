using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CharacterMovement;
using Lens.Gameplay.Modules.BigWorld.MoveSystem;

namespace Lens.Gameplay.Modules.BigWorld;

public class SetAITypedRouteArgs : BaseTransmitArgs
{
	public IReadOnlyList<WorldPathWaypoint> Route;

	public EWorldMoveSpeedType MoveSpeedType;

	public float MoveSpeed;

	public bool IgnoreY;

	public string GraphName;

	public float PathSampleSpacing = 0.5f;

	public float MaxCurveDeviation = 1f;

	public Action ArriveCallback;

	public Action<EAITypedRouteFailReason> FailCallback;

	public int AcceptedRequestId;

	public override void OnReset()
	{
		Route = null;
		MoveSpeedType = EWorldMoveSpeedType.Run;
		MoveSpeed = 0f;
		IgnoreY = false;
		GraphName = null;
		PathSampleSpacing = 0.5f;
		MaxCurveDeviation = 1f;
		ArriveCallback = null;
		FailCallback = null;
		AcceptedRequestId = 0;
	}
}
