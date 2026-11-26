using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class KiboCatchAimIKTransmitArgs : BaseTransmitArgs
{
	public Vector3 handTargetOffset;

	public NormalIKSystem.ShootHandType shootHandType;

	public override void OnReset()
	{
		base.OnReset();
		handTargetOffset = Vector3.zero;
		shootHandType = NormalIKSystem.ShootHandType.None;
	}
}
