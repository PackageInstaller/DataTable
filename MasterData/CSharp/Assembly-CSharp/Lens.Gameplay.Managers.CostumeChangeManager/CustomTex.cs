using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

[Serializable]
public class CustomTex : CustomBase
{
	public Texture value;

	public override void UpdateValue(Material mat)
	{
		mat.SetTexture(key, value);
	}

	public override void UpdateValueBlock(MaterialPropertyBlock block)
	{
		if (value != null)
		{
			block.SetTexture(key, value);
		}
	}

	public override CustomBase Copy()
	{
		return new CustomTex
		{
			partType = partType,
			key = key,
			rendererNames = new List<string>(rendererNames),
			isBlock = isBlock,
			value = value
		};
	}
}
