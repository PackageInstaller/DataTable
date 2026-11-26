using System;

namespace Lens.Gameplay.Managers.Avatar;

[Serializable]
public class DnaValue
{
	public string Name;

	public float Value;

	public DnaValue(string name, float value)
	{
		Name = name;
		Value = value;
	}
}
