using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

[Serializable]
public class CustomKeyWord : CustomBase
{
	public bool value;

	public override void UpdateValue(Material mat)
	{
		if (value)
		{
			mat.EnableKeyword(key);
		}
		else
		{
			mat.DisableKeyword(key);
		}
	}

	public override void UpdateValueBlock(MaterialPropertyBlock block)
	{
		block.SetFloat(key, value ? 1 : 0);
	}

	public override CustomBase Copy()
	{
		return new CustomKeyWord
		{
			partType = partType,
			key = key,
			rendererNames = new List<string>(rendererNames),
			isBlock = isBlock,
			value = value
		};
	}
}
