using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class UpdateCollisionProbeOffsetArgs : BaseTransmitArgs
{
	public Vector3 offset;

	public override void OnReset()
	{
		base.OnReset();
		offset = Vector3.zero;
	}
}
