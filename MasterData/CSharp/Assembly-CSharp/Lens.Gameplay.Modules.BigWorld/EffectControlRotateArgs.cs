using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class EffectControlRotateArgs : BaseTransmitArgs
{
	public int effectId;

	public Quaternion rotation;

	public override void OnReset()
	{
		rotation = Quaternion.identity;
		effectId = -1;
	}
}
