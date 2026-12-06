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

public class EquipAwakeModel : IDataModel
{
	private List<VecLongInt> _listSelectItem = new List<VecLongInt>();

	private List<CompWeaponData> _listItem = new List<CompWeaponData>();

	private List<SortType> _listSortType;

	private SortOrder _sortOrder;

	public List<CompWeaponData> ItemList => _listItem;

	public List<VecLongInt> SelectItemList => _listSelectItem;

	public bool HideLock { get; set; }

	public ProtoData_Item CurrentEquip { get; set; }

	public void Dispose()
	{
		_listSelectItem = null;
		_listItem = null;
	}

	public void Reset()
	{
		HideLock = false;
		_listSortType = new List<SortType>
		{
			SortType.Power,
			SortType.Level,
			SortType.Star
		};
		_sortOrder = SortOrder.Descend;
	}

	public void FlushItemListAfterAwake()
	{
		for (int i = 0; i < _listSelectItem.Count; i++)
		{
			for (int j = 0; j < _listItem.Count; j++)
			{
				if (_listItem.get_Item(j).Proto.itemId == _listSelectItem.get_Item(i).x)
				{
					_listItem.RemoveAt(j);
					j--;
				}
			}
		}
		_listSelectItem.Clear();
	}

	public void AddItem(long itemId, int num, int type)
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

	public void RefreshSorter(List<SortType> type, SortOrder order)
	{
		_listSortType = type;
		_sortOrder = order;
		SortItemList();
	}

	public void ReduceItem(long itemId, int num)
	{
		for (int i = 0; i < _listSelectItem.Count; i++)
		{
			if (_listSelectItem.get_Item(i).x == itemId)
			{
				_listSelectItem.get_Item(i).y -= num;
				if (_listSelectItem.get_Item(i).y <= 0)
				{
					_listSelectItem.RemoveAt(i);
				}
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
		int result = 0;
		for (int i = 0; i < _listSelectItem.Count; i++)
		{
			result = _listSelectItem.get_Item(i).y;
		}
		return result;
	}

	public bool IfSelectAwakenedItem()
	{
		PackageSystem packageSubSystem = Singleton<PlayerManager>.Get().Master.PackageSubSystem;
		for (int i = 0; i < _listSelectItem.Count; i++)
		{
			ProtoData_Item item = packageSubSystem.GetItem(_listSelectItem.get_Item(i).x);
			if (item != null && (item.level > 1 || item.awake > 0))
			{
				return true;
			}
		}
		return false;
	}

	public void RefreshItemListData()
	{
		_listSelectItem.Clear();
		_listItem.Clear();
		List<ProtoData_Item> listPlayerItem = Singleton<PlayerManager>.Get().Master.PackageSubSystem.ListPlayerItem;
		for (int i = 0; i < listPlayerItem.Count; i++)
		{
			if (listPlayerItem.get_Item(i) == null)
			{
				continue;
			}
			GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(listPlayerItem.get_Item(i).cItemId);
			if (data != null && data.itemType == 102 && listPlayerItem.get_Item(i).itemId != CurrentEquip.itemId && listPlayerItem.get_Item(i).cItemId == CurrentEquip.cItemId)
			{
				Character equipOwner = Singleton<EquipManager>.Get().GetEquipOwner(listPlayerItem.get_Item(i).itemId);
				if (!HideLock || (listPlayerItem.get_Item(i).locked != 1 && !(equipOwner != null)))
				{
					_listItem.Add(new CompWeaponData(listPlayerItem.get_Item(i)));
				}
			}
		}
		SortItemList();
	}

	private void SortItemList()
	{
		int order = ((_sortOrder == SortOrder.Descend) ? 1 : (-1));
		_listItem?.Sort((CompWeaponData x, CompWeaponData y) =>
		{
			for (int i = 0; i < _listSortType.Count; i++)
			{
				int compareFactor = x.GetCompareFactor(_listSortType.get_Item(i));
				int compareFactor2 = y.GetCompareFactor(_listSortType.get_Item(i));
				if (compareFactor != compareFactor2)
				{
					return (compareFactor2 - compareFactor) * order;
				}
			}
			if (x.Proto.locked != y.Proto.locked)
			{
				return x.Proto.locked - y.Proto.locked;
			}
			return (int)((x.Proto.cItemId != y.Proto.cItemId) ? (x.Proto.cItemId - y.Proto.cItemId) : (x.Proto.itemId - y.Proto.itemId));
		});
	}
}
