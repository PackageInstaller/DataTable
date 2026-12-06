using System.Collections.Generic;
using UnityEngine;

public class JIOOIDKNHCO
{
	private Dictionary<Renderer, Material[]> HEDDKMMKOHD;

	private List<Renderer> BNPECOPAEHE;

	public void NIJCKENBIHJ()
	{
		foreach (Renderer item in BNPECOPAEHE)
		{
			if (item != null && HEDDKMMKOHD.get_Item(item) != null)
			{
				item.materials = HEDDKMMKOHD.get_Item(item);
			}
		}
		BNPECOPAEHE.Clear();
		HEDDKMMKOHD.Clear();
		HEDDKMMKOHD = null;
		BNPECOPAEHE = null;
	}

	public JIOOIDKNHCO(List<Renderer> AJIMMKEHFMD)
	{
		BNPECOPAEHE = AJIMMKEHFMD;
		HEDDKMMKOHD = new Dictionary<Renderer, Material[]>();
		foreach (Renderer item in AJIMMKEHFMD)
		{
			if (item != null)
			{
				HEDDKMMKOHD.set_Item(item, item.materials);
			}
		}
	}

	public void NNGHNNEAEMH(Material GBHHJDCNCLH)
	{
		if (GBHHJDCNCLH == null)
		{
			NKPCJIMOOLG.HCACLDKOOCC("WeaponMaterial is null");
			return;
		}
		foreach (Renderer item in BNPECOPAEHE)
		{
			if (item?.materials != null && item.materials.Length != 0)
			{
				Material[] array = new Material[item.materials.Length];
				for (int i = 0; i < array.Length; i++)
				{
					Material material = new Material(GBHHJDCNCLH);
					array[i] = material;
				}
				item.materials = array;
			}
		}
	}
}
