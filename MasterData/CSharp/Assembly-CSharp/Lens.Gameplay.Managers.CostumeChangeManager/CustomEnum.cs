using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

[Serializable]
public class CustomEnum : CustomBase
{
	public string[] enumNames;

	public int[] enumInts;

	public int selectValue;

	public override void UpdateValue(Material mat)
	{
	}

	public override void UpdateValueBlock(MaterialPropertyBlock block)
	{
	}

	public override CustomBase Copy()
	{
		return new CustomEnum
		{
			partType = partType,
			key = key,
			rendererNames = new List<string>(rendererNames),
			enumNames = enumNames.ToArray(),
			enumInts = enumInts.ToArray(),
			selectValue = selectValue
		};
	}
}
