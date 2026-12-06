using System.Collections.Generic;
using Framework.Helper;
using GameLogic;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using HttpProto;

public class BackPackModel : IDataModel
{
	private List<CompItemData> _listItemDatas = new List<CompItemData>();

	public void Reset()
	{
		_listItemDatas.Clear();
	}

	public void Dispose()
	{
	}

	public void SetGetDatas(PageLabel pageLabel)
	{
		if (!Singleton<PlayerManager>.Valid())
		{
			return;
		}
		List<ProtoData_Item> listPlayerItem = Singleton<PlayerManager>.Get().Master.PackageSubSystem.ListPlayerItem;
		_listItemDatas = new List<CompItemData>();
		for (int i = 0; i < listPlayerItem.Count; i++)
		{
			ProtoData_Item protoData_Item = listPlayerItem.get_Item(i);
			if (protoData_Item == null)
			{
				continue;
			}
			CompItemData item = new CompItemData(protoData_Item, callSell: false);
			switch (pageLabel)
			{
			case PageLabel.Item:
				if (item.Item.itemSort == 1 || item.Item.itemSort == 2 || item.Item.itemSort == 3)
				{
					_listItemDatas.Add(item);
				}
				break;
			case PageLabel.Gift:
				if (item.Item.itemType == 101)
				{
					_listItemDatas.Add(item);
				}
				break;
			}
		}
		_listItemDatas = SortBySortType(_listItemDatas);
	}

	private List<CompItemData> SortBySortType(List<CompItemData> listItems)
	{
		listItems.Sort((CompItemData left, CompItemData right) =>
		{
			if (left.Item.itemSortType > right.Item.itemSortType)
			{
				return 1;
			}
			return (left.Item.itemSortType != right.Item.itemSortType) ? (-1) : 0;
		});
		return listItems;
	}

	public List<CompItemData> GetFromItemPage(List<BackPackItemType> backPackItemType)
	{
		List<CompItemData> list = new List<CompItemData>();
		if (backPackItemType.Count == 1 && backPackItemType.get_Item(0) == BackPackItemType.All)
		{
			return _listItemDatas;
		}
		for (int i = 0; i < _listItemDatas.Count; i++)
		{
			CompItemData item = _listItemDatas.get_Item(i);
			if (backPackItemType.IndexOf((BackPackItemType)item.Item.itemSort) > -1)
			{
				list.Add(item);
			}
		}
		return list;
	}

	public List<CompWeaponData> GetFromGiftPage()
	{
		return GLMisc.GetAllCoreDataList();
	}
}
