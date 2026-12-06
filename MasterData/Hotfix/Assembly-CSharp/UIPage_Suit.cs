using System.Collections.Generic;
using Framework.Helper;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.UI;
using UnityEngine;

public class UIPage_Suit : UIPageBase
{
	[Header("魂迹列表")]
	public DList_BackPackSuit DListBackPackSuit;

	private Ctrl_BackPackSuit _ctrlBackPackSuit;

	private bool[] _seats = new bool[GlobalConfig.SUIT_SEAT_MAX + 1];

	private bool[] _stars = new bool[GlobalConfig.ITEM_RARITY_MAX + 1];

	private List<int> _suits = new List<int>();

	private List<CompSuitData> _suitData = new List<CompSuitData>();

	private BackPackSuitFilterData _suitFilter;

	private SortType _type = SortType.Star;

	private SortOrder _order;

	public BackPackSuitFilterData SuitFilter => _suitFilter;

	public SortType SortType => _type;

	public SortOrder Order => _order;

	public bool NowOrder => _order == GameLogic.UI.SortOrder.Descend;

	public override string PageLabel { get; }

	public override byte UniqueID { get; }

	public void SetInit()
	{
		_ctrlBackPackSuit = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_BackPackSuit>();
		ResetFilter();
		_suitFilter = new BackPackSuitFilterData(null, new FiltType[3]
		{
			FiltType.Suit,
			FiltType.Seat,
			FiltType.Star
		}, null, () =>
		{
			SetFilter(_suitFilter.Filters);
			RefreshData();
		});
		_suitFilter.SetStarCount(4);
	}

	public void RefreshInit()
	{
		RefreshData();
		RefreshOneKeyBtn();
	}

	private void RefreshData()
	{
		_suitData = _ctrlBackPackSuit.GetSuitDatas(_seats, _stars, _suits);
		SortOrder();
		DListBackPackSuit.PreInitData(_suitData);
		DListBackPackSuit.InitList();
	}

	public void RP_SetOrder(SortType type, SortOrder order)
	{
		_type = type;
		_order = order;
		RefreshData();
	}

	public void UnlockAllSuit()
	{
		_ctrlBackPackSuit.RP_LockOrUnlockAllSuit();
	}

	public void RefreshOneKeyBtn()
	{
		_ctrlBackPackSuit.RP_RefreshOneKeyBtn();
	}

	public void SetFilter(Dictionary<FiltType, List<int>> dicFilter)
	{
		ResetFilter();
		foreach (KeyValuePair<FiltType, List<int>> item in dicFilter)
		{
			if (item.Key == FiltType.Star)
			{
				for (int i = 0; i < item.Value.Count; i++)
				{
					_stars[item.Value.get_Item(i)] = true;
					_stars[0] = false;
				}
			}
			else if (item.Key == FiltType.Seat)
			{
				for (int j = 0; j < item.Value.Count; j++)
				{
					_seats[item.Value.get_Item(j)] = true;
					_seats[0] = false;
				}
			}
			else if (item.Key == FiltType.Suit)
			{
				_suits = item.Value;
			}
		}
	}

	private void SortOrder()
	{
		bool localOrder = _order == GameLogic.UI.SortOrder.Ascend;
		if (_type == SortType.Star)
		{
			_suitData.Sort((CompSuitData left, CompSuitData right) =>
			{
				if (left.Item.rare > right.Item.rare)
				{
					if (!localOrder)
					{
						return -1;
					}
					return 1;
				}
				if (left.Item.rare == right.Item.rare)
				{
					if (left.Proto.level > right.Proto.level)
					{
						if (!localOrder)
						{
							return -1;
						}
						return 1;
					}
					if (left.Proto.level == right.Proto.level)
					{
						if (left.Item.ID != right.Item.ID)
						{
							if (left.Item.ID <= right.Item.ID)
							{
								return -1;
							}
							return 1;
						}
						if (left.Proto.itemId <= right.Proto.itemId)
						{
							return -1;
						}
						return 1;
					}
					if (!localOrder)
					{
						return 1;
					}
					return -1;
				}
				return (!localOrder) ? 1 : (-1);
			});
		}
		else if (_type == SortType.Level)
		{
			_suitData.Sort((CompSuitData left, CompSuitData right) =>
			{
				if (left.Proto.level > right.Proto.level)
				{
					if (!localOrder)
					{
						return -1;
					}
					return 1;
				}
				if (left.Proto.level == right.Proto.level)
				{
					if (left.Item.rare > right.Item.rare)
					{
						if (!localOrder)
						{
							return -1;
						}
						return 1;
					}
					if (left.Item.rare == right.Item.rare)
					{
						if (left.Item.ID != right.Item.ID)
						{
							if (left.Item.ID <= right.Item.ID)
							{
								return -1;
							}
							return 1;
						}
						if (left.Proto.itemId <= right.Proto.itemId)
						{
							return -1;
						}
						return 1;
					}
					if (!localOrder)
					{
						return 1;
					}
					return -1;
				}
				return (!localOrder) ? 1 : (-1);
			});
		}
		else
		{
			if (_type != SortType.Seat)
			{
				return;
			}
			_suitData.Sort((CompSuitData left, CompSuitData right) =>
			{
				if (left.Suit.seat > right.Suit.seat)
				{
					if (!localOrder)
					{
						return -1;
					}
					return 1;
				}
				if (left.Suit.seat == right.Suit.seat)
				{
					return 0;
				}
				return (!localOrder) ? 1 : (-1);
			});
		}
	}

	public void CB_Refresh()
	{
		ResetFilter();
	}

	private void ResetFilter()
	{
		for (int i = 0; i < _stars.Length; i++)
		{
			_stars[i] = false;
		}
		for (int j = 0; j < _seats.Length; j++)
		{
			_seats[j] = false;
		}
		_stars[0] = true;
		_seats[0] = true;
	}

	public void ChangeQuality()
	{
		_suitFilter.SetType(_type);
	}

	public int GetItemsNum()
	{
		return _suitData.Count;
	}

	public void RefreshSuitData(long itemId)
	{
		DListBackPackSuit.RefreshSuitData(itemId);
	}
}
