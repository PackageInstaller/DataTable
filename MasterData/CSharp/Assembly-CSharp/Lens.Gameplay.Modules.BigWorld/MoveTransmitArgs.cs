using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class MoveTransmitArgs : BaseTransmitArgs
{
	public enum EMoveStatus
	{
		StartMove,
		MovingDirection,
		MovingJoyStick,
		StopMove,
		MoveToPoint,
		ClearMoveStatus
	}

	public bool isInput;

	public bool isFastRunning;

	public EMoveStatus moveStatus;

	public Vector2 dir;

	public Vector3 point;

	public override void OnReset()
	{
		isInput = false;
		dir = MyVector2.zero;
		point = MyVector3.zero;
		isFastRunning = false;
		base.OnReset();
	}
}
