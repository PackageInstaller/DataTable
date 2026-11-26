using System;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

[Serializable]
public class AvatarComputeBufferProperty : AvatarProperty
{
	public ComputeBuffer Value;

	public override void Apply(Material mpb)
	{
		mpb.SetBuffer(name, Value);
	}

	public override AvatarProperty Clone()
	{
		return new AvatarComputeBufferProperty
		{
			name = name,
			Value = Value
		};
	}

	public override string ToString()
	{
		return "ComputeBuffer" + AvatarProperty.splitter + name;
	}
}
