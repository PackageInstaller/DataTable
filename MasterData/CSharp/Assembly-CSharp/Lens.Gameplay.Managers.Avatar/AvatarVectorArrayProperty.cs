using System;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

[Serializable]
public class AvatarVectorArrayProperty : AvatarProperty
{
	public Vector4[] Value;

	public override void Apply(Material mpb)
	{
		mpb.SetVectorArray(name, Value);
	}

	public override AvatarProperty Clone()
	{
		return new AvatarVectorArrayProperty
		{
			name = name,
			Value = (Value.Clone() as Vector4[])
		};
	}

	public override string ToString()
	{
		return "VectorArray" + AvatarProperty.splitter + name;
	}
}
