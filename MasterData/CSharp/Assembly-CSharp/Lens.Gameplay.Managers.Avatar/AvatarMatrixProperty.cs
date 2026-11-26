using System;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

[Serializable]
public class AvatarMatrixProperty : AvatarProperty
{
	public Matrix4x4 Value;

	public override void Apply(Material mpb)
	{
		mpb.SetMatrix(name, Value);
	}

	public override AvatarProperty Clone()
	{
		return new AvatarMatrixProperty
		{
			name = name,
			Value = Value
		};
	}

	public override string ToString()
	{
		return "Matrix" + AvatarProperty.splitter + name;
	}
}
