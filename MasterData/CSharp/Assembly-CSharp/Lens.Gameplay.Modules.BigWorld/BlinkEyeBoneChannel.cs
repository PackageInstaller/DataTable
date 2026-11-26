using System;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class BlinkEyeBoneChannel
{
	public string boneName;

	public BlinkEyeBoneProperty property;

	public AnimationCurve deltaX = new AnimationCurve();

	public AnimationCurve deltaY = new AnimationCurve();

	public AnimationCurve deltaZ = new AnimationCurve();

	public AnimationCurve deltaW = new AnimationCurve();
}
