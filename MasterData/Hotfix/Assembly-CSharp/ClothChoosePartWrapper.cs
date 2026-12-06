using System;
using System.Collections.Generic;

[Serializable]
public class ClothChoosePartWrapper
{
	public List<ClothChoosePart> items = new List<ClothChoosePart>();

	public ClothChoosePartWrapper(Dictionary<uint, uint> CFFDCACHDKM)
	{
		foreach (KeyValuePair<uint, uint> item in CFFDCACHDKM)
		{
			items.Add(new ClothChoosePart
			{
				ClothId = item.Key,
				PartId = item.Value
			});
		}
	}

	public Dictionary<uint, uint> KBFLBPNCODD()
	{
		Dictionary<uint, uint> dictionary = new Dictionary<uint, uint>();
		foreach (ClothChoosePart item in items)
		{
			dictionary.set_Item(item.ClothId, item.PartId);
		}
		return dictionary;
	}
}
