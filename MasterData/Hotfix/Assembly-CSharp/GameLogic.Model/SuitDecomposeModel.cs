using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using HttpProto;

namespace GameLogic.Model;

public class SuitDecomposeModel : IDataModel
{
	private bool _hideWear;

	private bool[] _arrSeatNumber = new bool[UI_SuitDecompose.SEAT_FILT_MAX];

	private bool[] _arrStarNumber = new bool[UI_SuitDecompose.STAR_FILT_MAX];

	private List<CompSuitData> _listSuitData = new List<CompSuitData>();

	private List<VecLongInt> _listSelectItem = new List<VecLongInt>();

	private List<SortType> _listSortType;

	private SortOrder _sortOrder;

	public bool HideWear
	{
		get
		{
			return _hideWear;
		}
		set
		{
			_hideWear = value;
			UpdateSuitDataList();
		}
	}

	public bool[] SeatFilterArr => _arrSeatNumber;

	public bool[] StarFilterArr => _arrStarNumber;

	public List<CompSuitData> SuitDataList => _listSuitData;

	public List<VecLongInt> SelectItemList => _listSelectItem;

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
		int num = 0;
		for (int i = 0; i < _listSelectItem.Count; i++)
		{
			if (_listSelectItem.get_Item(i).x > 0 && _listSelectItem.get_Item(i).y > 0)
			{
				num += _listSelectItem.get_Item(i).y;
			}
		}
		return num;
	}

	public void RefreshSorter(List<SortType> type, SortOrder order)
	{
		_listSortType = type;
		_sortOrder = order;
		SortSuitList();
	}

	public void SingleSetSeatFilter(int number)
	{
		if (number >= 0 && number < _arrSeatNumber.Length)
		{
			for (int i = 0; i < _arrSeatNumber.Length; i++)
			{
				_arrSeatNumber[i] = number == i;
			}
			UpdateSuitDataList();
		}
	}

	public void MultiSetSeatFilter(int number)
	{
		if (number < 0 || number >= _arrSeatNumber.Length)
		{
			return;
		}
		if (number == 0)
		{
			for (int i = 0; i < _arrSeatNumber.Length; i++)
			{
				_arrSeatNumber[i] = i == number;
			}
		}
		else
		{
			_arrSeatNumber[number] = !_arrSeatNumber[number];
			bool flag = true;
			bool flag2 = true;
			for (int j = 1; j < _arrSeatNumber.Length; j++)
			{
				if (!_arrSeatNumber[j])
				{
					flag = false;
				}
				else
				{
					flag2 = false;
				}
			}
			if (flag)
			{
				_arrSeatNumber[0] = true;
				for (int k = 1; k < _arrSeatNumber.Length; k++)
				{
					_arrSeatNumber[k] = false;
				}
			}
			else
			{
				if (flag2)
				{
					_arrSeatNumber[number] = true;
				}
				_arrSeatNumber[0] = false;
			}
		}
		UpdateSuitDataList();
	}

	public void SetStarFilter(int number)
	{
		if (number < 0 || number >= _arrStarNumber.Length)
		{
			return;
		}
		if (number == 0)
		{
			for (int i = 0; i < _arrStarNumber.Length; i++)
			{
				_arrStarNumber[i] = i == number;
			}
		}
		else
		{
			_arrStarNumber[number] = !_arrStarNumber[number];
			bool flag = true;
			bool flag2 = true;
			for (int j = 1; j < _arrStarNumber.Length; j++)
			{
				if (!_arrStarNumber[j])
				{
					flag = false;
				}
				else
				{
					flag2 = false;
				}
			}
			if (flag)
			{
				_arrStarNumber[0] = true;
				for (int k = 1; k < _arrStarNumber.Length; k++)
				{
					_arrStarNumber[k] = false;
				}
			}
			else
			{
				if (flag2)
				{
					_arrStarNumber[number] = true;
				}
				_arrStarNumber[0] = false;
			}
		}
		UpdateSuitDataList();
	}

	public void SetFilterForce(bool[] seats, bool[] stars, bool hideWear)
	{
		if (seats == null || stars == null)
		{
			return;
		}
		for (int i = 0; i < _arrSeatNumber.Length; i++)
		{
			if (i < seats.Length)
			{
				_arrSeatNumber[i] = seats[i];
			}
			else
			{
				_arrSeatNumber[i] = true;
			}
		}
		for (int j = 0; j < _arrStarNumber.Length; j++)
		{
			if (j < stars.Length)
			{
				_arrStarNumber[j] = stars[j];
			}
			else
			{
				_arrStarNumber[j] = true;
			}
		}
		_hideWear = hideWear;
		UpdateSuitDataList();
	}

	public void ResetFilter()
	{
		for (int i = 0; i < _arrSeatNumber.Length; i++)
		{
			_arrSeatNumber[i] = i == 0;
		}
		for (int j = 0; j < _arrStarNumber.Length; j++)
		{
			_arrStarNumber[j] = j == 0;
		}
		UpdateSuitDataList();
	}

	public void UpdateSuitDataList()
	{
		_listSuitData.Clear();
		List<ProtoData_Item> itemOfType = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemOfType(103);
		for (int i = 0; i < itemOfType.Count; i++)
		{
			GameData_EquipSuit equipSuit = DataMisc.GetEquipSuit(itemOfType.get_Item(i).cItemId);
			GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(itemOfType.get_Item(i).cItemId);
			GameData_EquipSuitLevel level = null;
			if (equipSuit != null && data != null)
			{
				if (!_arrSeatNumber[0] && !_arrSeatNumber[equipSuit.seat])
				{
					continue;
				}
				level = DataMisc.GetEquipSuitLevelData(data.rare, itemOfType.get_Item(i).level);
			}
			if (!_arrStarNumber[0] && !_arrStarNumber[data.rare])
			{
				continue;
			}
			Character equipOwner = Singleton<EquipManager>.Get().GetEquipOwner(itemOfType.get_Item(i).itemId);
			if (!HideWear || (!(equipOwner != null) && itemOfType.get_Item(i).locked != 1))
			{
				GameData_EquipSuitGroup gameData_EquipSuitGroup = null;
				if (equipSuit != null)
				{
					gameData_EquipSuitGroup = DataMisc.GetEquipSuitGroupData(equipSuit.groupId);
				}
				_listSuitData.Add(new CompSuitData(itemOfType.get_Item(i), data, equipSuit, gameData_EquipSuitGroup, level));
			}
		}
		SortSuitList();
	}

	private void SortSuitList()
	{
		int order = ((_sortOrder == SortOrder.Descend) ? 1 : (-1));
		_listSuitData?.Sort((CompSuitData x, CompSuitData y) =>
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

	public void Reset()
	{
		_listSortType = new List<SortType>
		{
			SortType.Seat,
			SortType.Level,
			SortType.Star
		};
		_sortOrder = SortOrder.Descend;
		ResetFilter();
		HideWear = false;
		_listSelectItem.Clear();
	}

	public void Dispose()
	{
		_listSortType.Clear();
		_arrSeatNumber = null;
		_arrStarNumber = null;
		_listSuitData = null;
		_listSelectItem = null;
	}
}
