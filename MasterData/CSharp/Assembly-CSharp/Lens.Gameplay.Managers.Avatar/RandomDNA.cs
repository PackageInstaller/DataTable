using System;

namespace Lens.Gameplay.Managers.Avatar;

[Serializable]
public class RandomDNA
{
	public string DnaName;

	public float MinValue;

	public float MaxValue;

	public RandomDNA(string name)
	{
		DnaName = name;
		MinValue = 0f;
		MaxValue = 1f;
	}
}
