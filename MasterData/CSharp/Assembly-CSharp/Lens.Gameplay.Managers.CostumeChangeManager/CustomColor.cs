using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

[Serializable]
public class CustomColor : CustomBase
{
	public Color value;

	public bool isHDRColor;

	public override void UpdateValue(Material mat)
	{
		mat.SetColor(key, value);
	}

	public override void UpdateValueBlock(MaterialPropertyBlock block)
	{
		block.SetColor(key, value);
	}

	public override CustomBase Copy()
	{
		return new CustomColor
		{
			partType = partType,
			key = key,
			rendererNames = new List<string>(rendererNames),
			isBlock = isBlock,
			value = value,
			isHDRColor = isHDRColor
		};
	}
}
