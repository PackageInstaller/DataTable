using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class LeaveWallTransmitArgs : BaseTransmitArgs
{
	public float radius;

	public Vector3 centerPos;

	public bool setParentToEntity;

	public bool disableEffect;

	public string attachNode;

	public string airWallResPath;

	public ELeaveWallType leaveWallType;

	public bool isOneSide;

	public override void OnReset()
	{
		base.OnReset();
		leaveWallType = ELeaveWallType.Circle;
		radius = 0f;
		isOneSide = false;
		centerPos = Vector3.zero;
		setParentToEntity = false;
		disableEffect = false;
		attachNode = null;
		airWallResPath = "";
	}
}
