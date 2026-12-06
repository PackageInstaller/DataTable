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

public class BackPackSuitModel : IDataModel
{
	private SuitFilterData _filterData;

	private List<CompSuitData> _listSuitData = new List<CompSuitData>();

	private Dictionary<FiltType, List<int>> _filters = new Dictionary<FiltType, List<int>>();

	public int CurrentGroupId { get; private set; }

	public long CurrentSelectId { get; private set; }

	public int CurrentOwnSeat { get; set; }

	public Buddy CurrentBuddy => Singleton<DataModelManager>.Get().ReferModel<GrowupModel>()?.CurrentBuddy;

	public List<CompSuitData> SuitDataList => _listSuitData;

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
				if ((_filters.ContainsKey(FiltType.Seat) && _filters.get_Item(FiltType.Seat).Count > 0 && !_filters.get_Item(FiltType.Seat).Contains(equipSuit.seat)) || (_filters.ContainsKey(FiltType.Star) && _filters.get_Item(FiltType.Star).Count > 0 && !_filters.get_Item(FiltType.Star).Contains(data.rare)) || (_filters.ContainsKey(FiltType.Suit) && _filters.get_Item(FiltType.Suit).Count > 0 && !_filters.get_Item(FiltType.Suit).Contains(equipSuit.groupId)) || (CurrentGroupId > 0 && equipSuit.groupId != CurrentGroupId))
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

	public void SetFilter(List<int> localSeats, List<int> localStars, List<int> localSuits)
	{
		if (_filters.ContainsKey(FiltType.Seat))
		{
			_filters.set_Item(FiltType.Seat, localSeats);
		}
		else
		{
			_filters.Add(FiltType.Seat, localSeats);
		}
		if (_filters.ContainsKey(FiltType.Star))
		{
			_filters.set_Item(FiltType.Star, localStars);
		}
		else
		{
			_filters.Add(FiltType.Star, localStars);
		}
		if (_filters.ContainsKey(FiltType.Suit))
		{
			_filters.set_Item(FiltType.Suit, localSuits);
		}
		else
		{
			_filters.Add(FiltType.Suit, localSuits);
		}
		UpdateSuitDataList();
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
			_filterData = new SuitFilterData(new SortType[4]
			{
				SortType.Level,
				SortType.Seat,
				SortType.Star,
				SortType.Power
			}, new FiltType[2]
			{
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
