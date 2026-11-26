using System;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

[Serializable]
public class AvatarTextureProperty : AvatarProperty
{
	public Texture Value;

	public override void Apply(Material mpb)
	{
		mpb.SetTexture(name, Value);
	}

	public override AvatarProperty Clone()
	{
		return new AvatarTextureProperty
		{
			name = name,
			Value = Value
		};
	}

	public override string ToString()
	{
		return "Texture" + AvatarProperty.splitter + name;
	}
}
