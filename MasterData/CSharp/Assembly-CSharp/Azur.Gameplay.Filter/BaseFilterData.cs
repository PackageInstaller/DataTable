using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Core.Table;

namespace Azur.Gameplay.Filter;

[Serializable]
public abstract class BaseFilterData
{
	public FilterRegionData filterRegionData;

	public FilterTargetData filterTargetData;

	public FilterCollectionData filterCollectionData;

	public virtual void Deserialize(string str)
	{
		List<string> list = AzurCollectionPool<List<string>, string>.Get();
		list.Clear();
		str.ToListString(list, '#');
		switch (list.Count)
		{
		case 1:
			filterRegionData.Deserialize(list.get_Item(0));
			break;
		case 2:
			filterTargetData.Deserialize(list.get_Item(1));
			goto case 1;
		default:
			filterCollectionData.Deserialize(list.get_Item(2));
			goto case 2;
		case 0:
			break;
		}
		list.Clear();
		AzurCollectionPool<List<string>, string>.Release(list);
	}

	public virtual string Serialize()
	{
		return filterRegionData.Serialize() + "#" + filterTargetData.Serialize() + "#" + filterCollectionData.Serialize();
	}
}
