using System;
using UnityEngine;

namespace Azur.Gameplay.UI;

public sealed class PageFarmOneStrokeOptions : UIOptions
{
	public string buttonText;

	public Func<bool> canShovel;

	public Func<Vector3> getWorldPosition;

	public float horizontalOffsetPixels;

	public Action onShovel;

	public override void OnReset()
	{
		buttonText = null;
		canShovel = null;
		getWorldPosition = null;
		horizontalOffsetPixels = 0f;
		onShovel = null;
		base.OnReset();
	}
}
