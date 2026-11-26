using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class ReceiveDamageTransmitArgs : BaseTransmitArgs
{
	public Collider collider;

	public Vector3 dir;

	public float ratio;
}
