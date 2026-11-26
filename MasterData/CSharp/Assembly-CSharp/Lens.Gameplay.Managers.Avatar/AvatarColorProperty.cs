using System;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

[Serializable]
public class AvatarColorProperty : AvatarProperty
{
	public Color Value;

	public override void Apply(Material mpb)
	{
		mpb.SetColor(name, Value);
	}

	public override AvatarProperty Clone()
	{
		return new AvatarColorProperty
		{
			name = name,
			Value = Value
		};
	}

	public override string ToString()
	{
		return "Color" + AvatarProperty.splitter + "#" + ColorUtility.ToHtmlStringRGBA(Value) + AvatarProperty.splitter + name;
	}
}
