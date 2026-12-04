using System.Collections.Generic;
using System.Linq;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UD_PortableItem : UIBaseData
{
	private List<ItemPortableData> _portableItems = new List<ItemPortableData>();

	public ItemPortableData defaultItemData { get; private set; }

	public IReadOnlyList<ItemPortableData> portableItems => _portableItems;

	public void UpdatePortableItems(long itemId)
	{
		_portableItems.Clear();
		defaultItemData = null;
		IReadOnlyList<CfgQuickBarItem> dataList = TableCenter.quickBarItem.DataList;
		for (int i = 0; i < dataList.Count; i++)
		{
			ItemData itemOneByCid = Singleton<ItemModule>.Instance.GetItemOneByCid(dataList.get_Item(i).ItemId);
			if (itemOneByCid is ItemPortableData itemPortableData && itemOneByCid.num > 0)
			{
				_portableItems.Add(itemPortableData);
				if (itemPortableData.id == itemId)
				{
					defaultItemData = itemPortableData;
				}
			}
		}
		if (defaultItemData == null)
		{
			defaultItemData = _portableItems.FirstOrDefault();
		}
	}

	public override void OnPoolReset()
	{
		_portableItems.Clear();
		defaultItemData = null;
	}

	public static UD_PortableItem Create()
	{
		return ClassPool<UD_PortableItem>.Get();
	}
}
