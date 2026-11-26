using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class OnMountArgs : BaseTransmitArgs
{
	public Vector3 position;

	public Quaternion rotation;

	public override void OnReset()
	{
		position = Vector3.zero;
		rotation = Quaternion.identity;
		base.OnReset();
	}
}
