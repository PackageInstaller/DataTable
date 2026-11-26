using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class MoveToLocationTransmitArgs : BaseTransmitArgs
{
	public Vector3 pos;

	public ETrackTargetType trackTargetType;

	public Transform followTarget;

	public override void OnReset()
	{
		pos = Vector3.zero;
		trackTargetType = ETrackTargetType.None;
		followTarget = null;
		base.OnReset();
	}
}
