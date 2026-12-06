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

public class SuitMergeModel : IDataModel
{
	private bool _merging;

	private ProtoData_SuitEntry[] _entrys;

	private CompSuitData _currentSuit = new CompSuitData(null);

	private bool _hideWear;

	private List<SortType> _listSortType;

	private SortOrder _sortOrder;

	private bool[] _arrSeatNumber = new bool[GlobalConfig.SUIT_SEAT_MAX + 1];

	private bool[] _arrStarNumber = new bool[GlobalConfig.ITEM_RARITY_MAX + 1];

	private List<CompSuitData> _listSuitData = new List<CompSuitData>();

	private List<CompSuitGroupData> _listSuitGroupData = new List<CompSuitGroupData>();

	public int CurrentGroupId { get; private set; }

	public int CurrentSelectIndex { get; private set; }

	public int CurrentOwnSeat { get; set; }

	public bool Merging => _merging;

	public CompSuitData CurrentSuit
	{
		get
		{
			return _currentSuit;
		}
		set
		{
			_currentSuit = value;
			if (CurrentSuit.Valid())
			{
				_merging = Singleton<EquipManager>.Get().CheckSuitEmptyEntry(CurrentSuit.Proto.entrys, CurrentSuit.Item.rare);
				if (_merging)
				{
					_entrys = CurrentSuit.Proto.entrys;
				}
			}
			else
			{
				_entrys = null;
				_merging = false;
			}
		}
	}

	public bool[] SeatFilterArr => _arrSeatNumber;

	public bool[] StarFilterArr => _arrStarNumber;

	public List<CompSuitData> SuitDataList => _listSuitData;

	public List<CompSuitGroupData> GroupDataList => _listSuitGroupData;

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

	public void SetGroupId(int groupId)
	{
		if (CurrentGroupId != groupId)
		{
			CurrentGroupId = groupId;
			UpdateSuitDataList();
		}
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

	public void SetCurrentSelectIndex(int index)
	{
		CurrentSelectIndex = index;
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

	public CompSuitData GetCurrentSelect()
	{
		CompSuitData result = new CompSuitData(null);
		if (CurrentSelectIndex >= 0 && CurrentSelectIndex < _listSuitData.Count)
		{
			return _listSuitData.get_Item(CurrentSelectIndex);
		}
		return result;
	}

	public CompSuitData GetDataByIndex(int index)
	{
		CompSuitData result = new CompSuitData(null);
		if (index >= 0 && index < _listSuitData.Count)
		{
			return _listSuitData.get_Item(index);
		}
		return result;
	}

	public void UpdateGroupDataList()
	{
		_listSuitGroupData.Clear();
		List<ProtoData_Item> itemOfType = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemOfType(103);
		Singleton<DataHub>.Get().GetDataList(out List<GameData_EquipSuitGroup> dataList);
		Dictionary<GameData_EquipSuitGroup, int> dictionary = new Dictionary<GameData_EquipSuitGroup, int>();
		for (int i = 0; i < dataList.Count; i++)
		{
			dictionary.Add(dataList.get_Item(i), 0);
		}
		for (int j = 0; j < itemOfType.Count; j++)
		{
			if (itemOfType.get_Item(j) == null)
			{
				continue;
			}
			GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(itemOfType.get_Item(j).cItemId);
			if (data == null)
			{
				continue;
			}
			GameData_EquipSuit equipSuit = DataMisc.GetEquipSuit(itemOfType.get_Item(j).cItemId);
			if (equipSuit == null)
			{
				continue;
			}
			bool flag = false;
			if (_merging)
			{
				if (_currentSuit.Proto.itemId == itemOfType.get_Item(j).itemId || _currentSuit.Item.rare != data.rare || _currentSuit.Suit.seat != equipSuit.seat)
				{
					continue;
				}
				if (_entrys != null)
				{
					ProtoData_SuitEntry[] entrys = itemOfType.get_Item(j).entrys;
					for (int k = 0; k < entrys.Length; k++)
					{
						for (int l = 0; l < _entrys.Length; l++)
						{
							if (entrys[k].id == _entrys[l].id)
							{
								flag = true;
								break;
							}
						}
						if (flag)
						{
							break;
						}
					}
				}
			}
			else
			{
				flag = !Singleton<EquipManager>.Get().CheckSuitEmptyEntry(itemOfType.get_Item(j).entrys, data.rare);
			}
			GameData_EquipSuitGroup equipSuitGroupData = DataMisc.GetEquipSuitGroupData(equipSuit.groupId);
			if (equipSuitGroupData != null)
			{
				dictionary.get_Item(equipSuitGroupData)++;
			}
		}
		int num = 0;
		foreach (KeyValuePair<GameData_EquipSuitGroup, int> item in dictionary)
		{
			if (item.Value > 0)
			{
				_listSuitGroupData.Add(new CompSuitGroupData(item.Key, 0, item.Value));
				num += item.Value;
			}
		}
		_listSuitGroupData.Insert(0, new CompSuitGroupData(num));
	}

	public void UpdateSuitDataList()
	{
		_listSuitData.Clear();
		CurrentSelectIndex = -1;
		List<ProtoData_Item> itemOfType = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemOfType(103);
		for (int i = 0; i < itemOfType.Count; i++)
		{
			GameData_EquipSuit equipSuit = DataMisc.GetEquipSuit(itemOfType.get_Item(i).cItemId);
			GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(itemOfType.get_Item(i).cItemId);
			GameData_EquipSuitLevel level = null;
			if (equipSuit != null && data != null)
			{
				if ((!_merging && !_arrSeatNumber[0] && !_arrSeatNumber[equipSuit.seat]) || (CurrentGroupId > 0 && equipSuit.groupId != CurrentGroupId))
				{
					continue;
				}
				level = DataMisc.GetEquipSuitLevelData(data.rare, itemOfType.get_Item(i).level);
			}
			bool flag = false;
			if (_merging)
			{
				if (_currentSuit.Proto.itemId == itemOfType.get_Item(i).itemId || _currentSuit.Item.rare != data.rare || _currentSuit.Suit.seat != equipSuit.seat)
				{
					continue;
				}
				if (_entrys != null)
				{
					ProtoData_SuitEntry[] entrys = itemOfType.get_Item(i).entrys;
					for (int j = 0; j < entrys.Length; j++)
					{
						for (int k = 0; k < _entrys.Length; k++)
						{
							if (entrys[j].id == _entrys[k].id)
							{
								flag = true;
								break;
							}
						}
						if (flag)
						{
							break;
						}
					}
				}
			}
			else
			{
				flag = !Singleton<EquipManager>.Get().CheckSuitEmptyEntry(itemOfType.get_Item(i).entrys, data.rare);
			}
			if (flag || (!_arrStarNumber[0] && !_arrStarNumber[data.rare]))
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

	public void SortSuitList()
	{
		int order = ((_sortOrder == SortOrder.Descend) ? 1 : (-1));
		_listSuitData?.Sort((CompSuitData x, CompSuitData y) =>
		{
			if (y.Owner != null)
			{
				return 1;
			}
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
			return (int)((x.Suit.seat != y.Suit.seat) ? (x.Suit.seat - y.Suit.seat) : (x.Proto.itemId - y.Proto.itemId));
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
		CurrentOwnSeat = 1;
		CurrentSelectIndex = -1;
		CurrentGroupId = 0;
		ResetFilter();
		HideWear = false;
	}

	public void Dispose()
	{
		_listSortType.Clear();
		_arrSeatNumber = null;
		_arrStarNumber = null;
		_listSuitData = null;
		_entrys = null;
	}
}
