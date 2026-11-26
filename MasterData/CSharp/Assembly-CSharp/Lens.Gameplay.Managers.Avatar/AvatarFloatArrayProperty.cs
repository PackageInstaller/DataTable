using System;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

[Serializable]
public class AvatarFloatArrayProperty : AvatarProperty
{
	public float[] Value;

	public override void Apply(Material mpb)
	{
		mpb.SetFloatArray(name, Value);
	}

	public override AvatarProperty Clone()
	{
		return new AvatarFloatArrayProperty
		{
			name = name,
			Value = (Value.Clone() as float[])
		};
	}

	public override string ToString()
	{
		return "FloatArray" + AvatarProperty.splitter + name;
	}
}
