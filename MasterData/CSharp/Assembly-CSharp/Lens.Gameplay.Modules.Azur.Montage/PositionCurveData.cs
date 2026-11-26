using System;

namespace Lens.Gameplay.Modules.Azur.Montage;

[Serializable]
public class PositionCurveData
{
	public float duration;

	public PositionKeyframe[] keyframes;

	public bool IsValid
	{
		get
		{
			if (keyframes != null)
			{
				return keyframes.Length != 0;
			}
			return false;
		}
	}
}
