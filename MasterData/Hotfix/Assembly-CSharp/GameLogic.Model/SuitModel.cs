using System.Collections.Generic;
using Framework.Helper;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.UI;
using HttpProto;

namespace GameLogic.Model;

public class SuitModel : IDataModel
{
	private List<SortType> _listSortType;

	private SortOrder _sortOrder;

	private bool[] _arrSeatNumber = new bool[GlobalConfig.SUIT_SEAT_MAX];

	private bool[] _arrStarNumber = new bool[GlobalConfig.ITEM_RARITY_MAX];

	private bool[] _arrSeatNumberCache = new bool[GlobalConfig.SUIT_SEAT_MAX];

	private bool[] _arrStarNumberCache = new bool[GlobalConfig.ITEM_RARITY_MAX];

	private List<CompSuitData> _listSuitData = new List<CompSuitData>();

	private List<CompSuitGroupData> _listSuitGroupData = new List<CompSuitGroupData>();

	private bool _dirty;

	private CompSuitData[] _arrSuitData = new CompSuitData[GlobalConfig.SUIT_SEAT_MAX];

	public int CurrentGroupId { get; private set; }

	public int CurrentSelectIndex { get; private set; }

	public int CurrentSeat { get; set; }

	public bool HideUsing { get; set; }

	public bool HideUsingCache { get; set; }

	public bool[] SeatFilterArr => _arrSeatNumber;

	public bool[] StarFilterArr => _arrStarNumber;

	public List<CompSuitData> SuitDataList => _listSuitData;

	public List<CompSuitGroupData> GroupDataList => _listSuitGroupData;

	public Buddy CurrentBuddy => Singleton<DataModelManager>.Get().ReferModel<GrowupModel>()?.CurrentBuddy;

	public CompSuitData[] ArrSuitData => _arrSuitData;

	private void CacheSetting()
	{
		if (!_dirty)
		{
			for (int i = 0; i < _arrSeatNumber.Length; i++)
			{
				_arrSeatNumberCache[i] = _arrSeatNumber[i];
			}
			for (int j = 0; j < _arrStarNumber.Length; j++)
			{
				_arrStarNumberCache[j] = _arrStarNumber[j];
			}
			HideUsingCache = HideUsing;
			_dirty = true;
		}
	}

	public CompSuitData[] RefreshSuitData()
	{
		GrowupModel growupModel = Singleton<DataModelManager>.Get().ReferModel<GrowupModel>();
		if (growupModel == null || growupModel.CurrentBuddy == null)
		{
			return _arrSuitData;
		}
		PackageSystem packageSubSystem = Singleton<PlayerManager>.Get().Master.PackageSubSystem;
		for (int i = 0; i < GlobalConfig.SUIT_SEAT_MAX; i++)
		{
			long num = growupModel.CurrentBuddy.EquipWear[(EnumSuitSlot)(i + 1)];
			ProtoData_Item item = packageSubSystem.GetItem(num);
			if (item != null)
			{
				_arrSuitData[i].Refresh(item);
				continue;
			}
			item = Singleton<EquipManager>.Get().GetVirtualEquip(num);
			if (item != null)
			{
				_arrSuitData[i].Refresh(item);
			}
			else
			{
				_arrSuitData[i].Dispose();
			}
		}
		return _arrSuitData;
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
		CurrentSeat = 0;
		CurrentSelectIndex = -1;
		HideUsing = false;
		CurrentGroupId = 0;
		_dirty = false;
	}

	public void Dispose()
	{
		_listSortType.Clear();
		_arrSeatNumber = null;
		_arrStarNumber = null;
		_listSuitData = null;
	}
}
