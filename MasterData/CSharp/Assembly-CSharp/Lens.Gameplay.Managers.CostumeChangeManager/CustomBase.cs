using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

[Serializable]
public abstract class CustomBase
{
	public PartAsset.PartType partType;

	public string key;

	public List<string> rendererNames = new List<string>();

	public bool isBlock = true;

	public abstract void UpdateValue(Material mat);

	public abstract void UpdateValueBlock(MaterialPropertyBlock block);

	public List<PartAsset.PartType> GetPartTypes()
	{
		List<PartAsset.PartType> list = new List<PartAsset.PartType>();
		foreach (PartAsset.PartType value in Enum.GetValues(typeof(PartAsset.PartType)))
		{
			if ((partType & value) == value)
			{
				list.Add(value);
			}
		}
		return list;
	}

	public abstract CustomBase Copy();
}
