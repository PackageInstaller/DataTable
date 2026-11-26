using System;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class BlinkEyePupilChannel
{
	public AnimationCurve rotateAngle1 = new AnimationCurve();

	public AnimationCurve rotateAngle2 = new AnimationCurve();
}
