using System;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class BlinkEyeBlendShapeChannel
{
	public string rendererName;

	public string shapeName;

	public AnimationCurve delta = new AnimationCurve();
}
