using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class InputTransmitArgs : BaseTransmitArgs
{
	public EInputEventType inputEventType;

	public Vector2 currentInputDir;

	public bool isKeyUp;

	public override void OnReset()
	{
		isKeyUp = false;
		base.OnReset();
	}
}
