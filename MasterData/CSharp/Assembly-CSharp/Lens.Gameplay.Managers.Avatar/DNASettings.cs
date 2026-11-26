using System;

namespace Lens.Gameplay.Managers.Avatar;

[Serializable]
public class DNASettings
{
	public string name;

	public byte value;

	public DNASettings()
	{
	}

	public DNASettings(string _name, byte _value)
	{
		name = _name;
		value = _value;
	}
}
