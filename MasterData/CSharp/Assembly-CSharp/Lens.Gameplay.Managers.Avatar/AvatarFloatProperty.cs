using System;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

[Serializable]
public class AvatarFloatProperty : AvatarProperty
{
	public float Value;

	public override void Apply(Material mpb)
	{
		mpb.SetFloat(name, Value);
	}

	public override AvatarProperty Clone()
	{
		return new AvatarFloatProperty
		{
			name = name,
			Value = Value
		};
	}

	public override string ToString()
	{
		return "Float" + AvatarProperty.splitter + Value.ToString(AvatarProperty.precision) + AvatarProperty.splitter + name;
	}
}
