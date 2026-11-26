using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class CommonMapInfoArgs : BaseEventArgs
{
	public Vector3 pos;

	public Vector3 rot;

	public override void OnReset()
	{
		pos = Vector3.zero;
		rot = Vector3.zero;
		base.OnReset();
	}
}
