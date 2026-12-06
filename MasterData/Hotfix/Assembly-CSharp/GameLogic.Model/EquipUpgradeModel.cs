using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using HttpProto;
using UnityEngine;

namespace GameLogic.Model;

public class EquipUpgradeModel : IDataModel
{
	private ProtoData_Item _currentEquip;

	private List<VecLongInt> _listSelectItem = new List<VecLongInt>();

	private List<IDynamicData> _listData = new List<IDynamicData>();

	private List<SortType> _listSortType;

	private SortOrder _sortOrder;

	public bool HideLock { get; set; }

	public List<IDynamicData> DataList => _listData;

	public List<VecLongInt> SelectItemList => _listSelectItem;

	public ProtoData_Item CurrentEquip
	{
		get
		{
			return _currentEquip;
		}
		set
		{
			_currentEquip = value;
		}
	}

	public void Dispose()
	{
		_listSelectItem = null;
		_listData = null;
	}

	public void Reset()
	{
		_listSelectItem.Clear();
		HideLock = false;
		_listSortType = new List<SortType>
		{
			SortType.Power,
			SortType.Level,
			SortType.Star
		};
		_sortOrder = SortOrder.Descend;
	}

	public void AddItem(long itemId, int num)
	{
		bool flag = false;
		for (int i = 0; i < _listSelectItem.Count; i++)
		{
			if (_listSelectItem.get_Item(i).x == itemId)
			{
				ProtoData_Item item = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItem(itemId);
				if (item != null && item.itemNum >= _listSelectItem.get_Item(i).y + num)
				{
					_listSelectItem.get_Item(i).y += num;
				}
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			ProtoData_Item item2 = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItem(itemId);
			if (item2 != null && item2.itemNum >= num)
			{
				_listSelectItem.Add(new VecLongInt(itemId, num));
			}
		}
	}

	public void AddRange(List<VecLongInt> listItem)
	{
		_listSelectItem.Clear();
		if (listItem == null)
		{
			return;
		}
		for (int i = 0; i < listItem.Count; i++)
		{
			if (listItem.get_Item(i).y > 0)
			{
				ProtoData_Item item = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItem(listItem.get_Item(i).x);
				if (item != null)
				{
					listItem.get_Item(i).y = Mathf.Min(listItem.get_Item(i).y, item.itemNum);
					_listSelectItem.Add(new VecLongInt(listItem.get_Item(i).x, listItem.get_Item(i).y));
				}
			}
		}
	}

	public void ReduceItem(long itemId, int num)
	{
		for (int i = 0; i < _listSelectItem.Count; i++)
		{
			if (_listSelectItem.get_Item(i).x == itemId)
			{
				_listSelectItem.get_Item(i).y -= num;
				_listSelectItem.get_Item(i).y = Mathf.Max(0, _listSelectItem.get_Item(i).y);
				break;
			}
		}
	}

	public void ReduceItem(long itemId)
	{
		for (int i = 0; i < _listSelectItem.Count; i++)
		{
			if (_listSelectItem.get_Item(i).x == itemId)
			{
				_listSelectItem.get_Item(i).y = 0;
				break;
			}
		}
	}

	public int GetSelectItemCount(long itemId)
	{
		int result = 0;
		for (int i = 0; i < _listSelectItem.Count; i++)
		{
			if (_listSelectItem.get_Item(i).x == itemId)
			{
				result = _listSelectItem.get_Item(i).y;
				break;
			}
		}
		return result;
	}

	public int GetSelectItemCount()
	{
		int num = 0;
		for (int i = 0; i < _listSelectItem.Count; i++)
		{
			num += _listSelectItem.get_Item(i).y;
		}
		return num;
	}

	public bool IsMax(long itemId)
	{
		bool result = false;
		for (int i = 0; i < _listSelectItem.Count; i++)
		{
			if (_listSelectItem.get_Item(i).x == itemId)
			{
				ProtoData_Item item = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItem(itemId);
				if (item != null && item.itemNum <= _listSelectItem.get_Item(i).y)
				{
					result = true;
				}
				break;
			}
		}
		return result;
	}

	public void RefreshItemListData()
	{
		if (_currentEquip == null)
		{
			return;
		}
		_listData.Clear();
		List<ProtoData_Item> listPlayerItem = Singleton<PlayerManager>.Get().Master.PackageSubSystem.ListPlayerItem;
		for (int i = 0; i < listPlayerItem.Count; i++)
		{
			if (listPlayerItem.get_Item(i) != null)
			{
				GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(listPlayerItem.get_Item(i).cItemId);
				if (data != null && (data.itemType == 22 || data.itemType == 101) && listPlayerItem.get_Item(i).itemId != _currentEquip.itemId && data.itemType == 22)
				{
					_listData.Add(new CompItemData(listPlayerItem.get_Item(i), data, callSell: false));
				}
			}
		}
		SortItemList();
	}

	private void InsertRawEquipData()
	{
		List<GameData_Item> itemsByType = DataMisc.GetItemsByType(22);
		for (int i = 0; i < itemsByType.Count; i++)
		{
			GameData_Item gameData_Item = itemsByType.get_Item(i);
			bool flag = false;
			for (int j = 0; j < _listData.Count; j++)
			{
				CompItemData compItemData = (CompItemData)(object)_listData.get_Item(j);
				if (gameData_Item.ID == compItemData.Item.ID)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				ProtoData_Item proto = new ProtoData_Item(gameData_Item.ID, 0);
				_listData.Add(new CompItemData(proto, gameData_Item, callSell: false));
			}
		}
	}

	public void RefreshSorter(List<SortType> type, SortOrder order)
	{
		_listSortType = type;
		_sortOrder = order;
	}

	private void SortItemList()
	{
		InsertRawEquipData();
		_ = _sortOrder;
		_listData?.Sort((IDynamicData left, IDynamicData right) =>
		{
			CompItemData compItemData = (CompItemData)(object)left;
			CompItemData compItemData2 = (CompItemData)(object)right;
			if (compItemData.Item.ID > compItemData2.Item.ID)
			{
				return 1;
			}
			return (compItemData.Item.ID != compItemData2.Item.ID) ? (-1) : 0;
		});
	}
}
