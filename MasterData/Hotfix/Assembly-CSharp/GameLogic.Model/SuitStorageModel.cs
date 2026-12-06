using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using HttpProto;

namespace GameLogic.Model;

public class SuitStorageModel : IDataModel
{
	private SuitFilterData _filterData;

	private CompSuitData[] _arrSuitData = new CompSuitData[GlobalConfig.SUIT_SEAT_MAX];

	private List<CompSuitData> _listSuitData = new List<CompSuitData>();

	private List<CompSuitGroupData> _listSuitGroupData = new List<CompSuitGroupData>();

	public int CurrentGroupId { get; private set; }

	public CompSuitData CurrentSelect
	{
		get
		{
			CompSuitData result = new CompSuitData(null);
			for (int i = 0; i < _listSuitData.Count; i++)
			{
				if (_listSuitData.get_Item(i).Valid() && _listSuitData.get_Item(i).Proto.itemId == CurrentSelectId)
				{
					return _listSuitData.get_Item(i);
				}
			}
			return result;
		}
	}

	public long CurrentSelectId { get; private set; }

	public int CurrentOwnSeat { get; set; }

	public Buddy CurrentBuddy => Singleton<DataModelManager>.Get().ReferModel<GrowupModel>()?.CurrentBuddy;

	public long CurrentSuit
	{
		get
		{
			if (CurrentBuddy == null)
			{
				return 0L;
			}
			return CurrentBuddy.EquipWear[(EnumSuitSlot)CurrentOwnSeat];
		}
	}

	public CompSuitData CurrentSuitData
	{
		get
		{
			if (CurrentOwnSeat <= 0 || CurrentOwnSeat >= GlobalConfig.SUIT_SEAT_MAX)
			{
				return new CompSuitData(null);
			}
			return _arrSuitData[CurrentOwnSeat - 1];
		}
	}

	public List<CompSuitData> SuitDataList => _listSuitData;

	public List<CompSuitGroupData> GroupDataList => _listSuitGroupData;

	public SuitFilterData FilterData => _filterData;

	public CompSuitData[] GetSuitData()
	{
		PackageSystem packageSubSystem = Singleton<PlayerManager>.Get().Master.PackageSubSystem;
		for (int i = 0; i < GlobalConfig.SUIT_SEAT_MAX; i++)
		{
			ProtoData_Item item = packageSubSystem.GetItem(CurrentBuddy.EquipWear[(EnumSuitSlot)(i + 1)]);
			if (item != null)
			{
				_arrSuitData[i] = new CompSuitData(item);
			}
			else
			{
				_arrSuitData[i].Dispose();
			}
		}
		return _arrSuitData;
	}

	public CompSuitData GetSuitData(int seat)
	{
		ProtoData_Item item = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItem(CurrentBuddy.EquipWear[(EnumSuitSlot)seat]);
		if (item != null)
		{
			return new CompSuitData(item);
		}
		return new CompSuitData(null);
	}

	public void SetGroupId(int groupId)
	{
		if (CurrentGroupId != groupId)
		{
			CurrentGroupId = groupId;
		}
	}

	public void SetCurrentSelect(int index)
	{
		if (index >= 0 && index < _listSuitData.Count)
		{
			CompSuitData compSuitData = _listSuitData.get_Item(index);
			if (compSuitData.Valid())
			{
				if (CurrentSelectId != compSuitData.Proto.itemId)
				{
					CurrentSelectId = compSuitData.Proto.itemId;
					CurrentOwnSeat = compSuitData.Suit.seat;
				}
				else
				{
					CurrentSelectId = 0L;
				}
			}
			else
			{
				CurrentSelectId = 0L;
			}
		}
		else
		{
			CurrentSelectId = 0L;
		}
	}

	public CompSuitData GetSelectData()
	{
		CompSuitData result = new CompSuitData(null);
		for (int i = 0; i < _listSuitData.Count; i++)
		{
			if (_listSuitData.get_Item(i).Valid() && _listSuitData.get_Item(i).Proto.itemId == CurrentSelectId)
			{
				return _listSuitData.get_Item(i);
			}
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
			GameData_EquipSuit equipSuit = DataMisc.GetEquipSuit(itemOfType.get_Item(j).cItemId);
			if (equipSuit != null)
			{
				GameData_EquipSuitGroup equipSuitGroupData = DataMisc.GetEquipSuitGroupData(equipSuit.groupId);
				if (equipSuitGroupData != null)
				{
					dictionary.get_Item(equipSuitGroupData)++;
				}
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
		List<ProtoData_Item> itemOfType = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemOfType(103);
		Dictionary<FiltType, List<int>> filters = _filterData.Filters;
		for (int i = 0; i < itemOfType.Count; i++)
		{
			Character equipOwner = Singleton<EquipManager>.Get().GetEquipOwner(itemOfType.get_Item(i).itemId);
			if (equipOwner != null && CurrentBuddy != null && equipOwner == CurrentBuddy.BindChar)
			{
				continue;
			}
			GameData_EquipSuit equipSuit = DataMisc.GetEquipSuit(itemOfType.get_Item(i).cItemId);
			GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(itemOfType.get_Item(i).cItemId);
			GameData_EquipSuitLevel level = null;
			if (equipSuit != null && data != null)
			{
				if ((filters.ContainsKey(FiltType.Seat) && filters.get_Item(FiltType.Seat).Count > 0 && !filters.get_Item(FiltType.Seat).Contains(equipSuit.seat)) || (filters.ContainsKey(FiltType.Star) && filters.get_Item(FiltType.Star).Count > 0 && !filters.get_Item(FiltType.Star).Contains(data.rare)) || (filters.ContainsKey(FiltType.Suit) && filters.get_Item(FiltType.Suit).Count > 0 && !filters.get_Item(FiltType.Suit).Contains(equipSuit.groupId)) || (CurrentGroupId > 0 && equipSuit.groupId != CurrentGroupId))
				{
					continue;
				}
				level = DataMisc.GetEquipSuitLevelData(data.rare, itemOfType.get_Item(i).level);
			}
			GameData_EquipSuitGroup gameData_EquipSuitGroup = null;
			if (equipSuit != null)
			{
				gameData_EquipSuitGroup = DataMisc.GetEquipSuitGroupData(equipSuit.groupId);
			}
			_listSuitData.Add(new CompSuitData(itemOfType.get_Item(i), data, equipSuit, gameData_EquipSuitGroup, level));
		}
		SortSuitList();
	}

	public void SortSuitList()
	{
		int order = ((_filterData.Order == SortOrder.Descend) ? 1 : (-1));
		_listSuitData?.Sort((CompSuitData x, CompSuitData y) =>
		{
			if (x.Owner != null && x.Owner == CurrentBuddy?.BindChar && (y.Owner == null || y.Owner != CurrentBuddy?.BindChar))
			{
				return -1;
			}
			if (y.Owner != null && y.Owner == CurrentBuddy?.BindChar && (x.Owner == null || x.Owner != CurrentBuddy?.BindChar))
			{
				return 1;
			}
			for (int i = 0; i < _filterData.Types.Count; i++)
			{
				int compareFactor = x.GetCompareFactor(_filterData.Types.get_Item(i));
				int compareFactor2 = y.GetCompareFactor(_filterData.Types.get_Item(i));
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
		CurrentSelectId = 0L;
		CurrentGroupId = 0;
		if (_filterData == null)
		{
			_filterData = new SuitFilterData(new SortType[2]
			{
				SortType.Level,
				SortType.Star
			}, new FiltType[3]
			{
				FiltType.Suit,
				FiltType.Seat,
				FiltType.Star
			}, () =>
			{
				SortSuitList();
				Singleton<SignalManager>.Get().Find<Signal_Flush_SuitStorage_UpdateSuitList>()?.Invoke();
			}, () =>
			{
				UpdateSuitDataList();
				Singleton<SignalManager>.Get().Find<Signal_Flush_SuitStorage_UpdateSuitList>()?.Invoke();
			});
		}
		SuitModel suitModel = Singleton<DataModelManager>.Get().ReferModel<SuitModel>();
		if (suitModel != null)
		{
			CurrentOwnSeat = suitModel.CurrentSeat;
		}
		_filterData.Reset();
	}

	public void Dispose()
	{
		_listSuitData = null;
		CurrentSelectId = 0L;
		_filterData.Dispose();
	}
}
