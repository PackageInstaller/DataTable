using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

[Serializable]
public class CustomMaterial : CustomBase
{
	public Material value;

	public override void UpdateValue(Material mat)
	{
	}

	public override void UpdateValueBlock(MaterialPropertyBlock block)
	{
	}

	public override CustomBase Copy()
	{
		return new CustomMaterial
		{
			partType = partType,
			key = key,
			rendererNames = new List<string>(rendererNames),
			isBlock = isBlock,
			value = value
		};
	}
}
