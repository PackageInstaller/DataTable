using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class GuideInputActionArgs : BaseEventArgs
{
	public string inputEventType;

	public bool isPress;

	public Vector2 axis;

	public float singleAxis;

	public void Reset()
	{
		inputEventType = "";
		isPress = false;
		axis = Vector2.zero;
		singleAxis = 0f;
	}

	public override void OnReset()
	{
		inputEventType = "";
		isPress = false;
		axis = Vector2.zero;
		singleAxis = 0f;
		base.OnReset();
	}
}
