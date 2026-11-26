using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

[Serializable]
public class CustomFloat : CustomBase
{
	public float value;

	public override void UpdateValue(Material mat)
	{
		mat.SetFloat(key, value);
	}

	public override void UpdateValueBlock(MaterialPropertyBlock block)
	{
		block.SetFloat(key, value);
	}

	public override CustomBase Copy()
	{
		return new CustomFloat
		{
			partType = partType,
			key = key,
			rendererNames = new List<string>(rendererNames),
			isBlock = isBlock,
			value = value
		};
	}
}
