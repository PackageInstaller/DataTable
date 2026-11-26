using System;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

[Serializable]
public class AvatarIntProperty : AvatarProperty
{
	public int Value;

	public override void Apply(Material mpb)
	{
		mpb.SetInt(name, Value);
	}

	public override AvatarProperty Clone()
	{
		return new AvatarIntProperty
		{
			name = name,
			Value = Value
		};
	}

	public override string ToString()
	{
		return "Int" + AvatarProperty.splitter + Value + AvatarProperty.splitter + name + "***";
	}
}
