using System.Collections.Generic;
using UnityEngine;

public class SlotItemConfig : MonoBehaviour
{
	public List<SlotItemProp> slotItems = new List<SlotItemProp>();

	public SlotItemProp APDIGJBJLDN(int BNDCKMLMFIF)
	{
		foreach (SlotItemProp slotItem in slotItems)
		{
			if (slotItem.soltType == (SlotType)BNDCKMLMFIF)
			{
				return slotItem;
			}
		}
		return null;
	}
}
