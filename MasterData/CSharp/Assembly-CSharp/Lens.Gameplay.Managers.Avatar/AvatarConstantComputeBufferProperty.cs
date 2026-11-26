using System;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

[Serializable]
public class AvatarConstantComputeBufferProperty : AvatarProperty
{
	public ComputeBuffer Value;

	public int offset;

	public int size;

	public override void Apply(Material mpb)
	{
		mpb.SetConstantBuffer(name, Value, offset, size);
	}

	public override AvatarProperty Clone()
	{
		return new AvatarConstantComputeBufferProperty
		{
			name = name,
			Value = Value,
			offset = offset,
			size = size
		};
	}

	public override string ToString()
	{
		return "ConstantComputeBuffer" + AvatarProperty.splitter + name;
	}
}
