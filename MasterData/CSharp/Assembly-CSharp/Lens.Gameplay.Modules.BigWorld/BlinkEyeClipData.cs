using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class BlinkEyeClipData
{
	public float length;

	public List<BlinkEyeBlendShapeChannel> blendShapes = new List<BlinkEyeBlendShapeChannel>();

	public List<BlinkEyeBoneChannel> bones = new List<BlinkEyeBoneChannel>();

	public BlinkEyePupilChannel pupil = new BlinkEyePupilChannel();
}
