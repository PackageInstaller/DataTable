using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld.UI;

[Serializable]
public class ElementTextColorConfig : IDamageTextColor
{
	public List<ElementTextColor> elementTextColor;

	public TextColor GetTextColor(EDamageElementalType damageElementalType)
	{
		if (elementTextColor == null)
		{
			return TextColor.defaultColor;
		}
		for (int i = 0; i < elementTextColor.Count; i++)
		{
			if (elementTextColor.get_Item(i).elementColorType == damageElementalType)
			{
				return elementTextColor.get_Item(i).textColor;
			}
		}
		return TextColor.defaultColor;
	}
}
