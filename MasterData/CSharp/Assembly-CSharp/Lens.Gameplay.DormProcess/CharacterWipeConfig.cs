using System;

namespace Lens.Gameplay.DormProcess;

[Serializable]
public class CharacterWipeConfig
{
	public float Screen2WipeDistanceCoefficient = 0.02f;

	public float WipeDistanceThreshold = 100f;

	public int exitBtnJumpFragId = 2;

	public float decreaseWetNess = 0.1f;
}
