using System;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

[Serializable]
public class AvatarMatrixArrayProperty : AvatarProperty
{
	public Matrix4x4[] Value;

	public override void Apply(Material mpb)
	{
		mpb.SetMatrixArray(name, Value);
	}

	public override AvatarProperty Clone()
	{
		return new AvatarMatrixArrayProperty
		{
			name = name,
			Value = (Value.Clone() as Matrix4x4[])
		};
	}

	public override string ToString()
	{
		return "MatrixArray" + AvatarProperty.splitter + name;
	}
}
