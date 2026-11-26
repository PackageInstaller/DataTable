using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class ChararcterOutLineArgs : BaseTransmitArgs
{
	public bool isOpenOutLine;

	public float outlineWidth;

	public Color outlineColor;

	public override void OnReset()
	{
		isOpenOutLine = false;
		outlineWidth = 0f;
	}
}
