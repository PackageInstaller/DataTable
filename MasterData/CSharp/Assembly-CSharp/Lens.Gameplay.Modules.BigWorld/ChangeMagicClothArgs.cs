using System;

namespace Lens.Gameplay.Modules.BigWorld;

public class ChangeMagicClothArgs : BaseTransmitArgs
{
	public float weight = 1f;

	public int blendTime = 200;

	public float[] clothTypeWeights = Array.Empty<float>();

	public override void OnReset()
	{
		clothTypeWeights = Array.Empty<float>();
		base.OnReset();
	}
}
