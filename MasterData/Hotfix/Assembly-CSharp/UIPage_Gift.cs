using System.Collections.Generic;
using Framework.Helper;
using GameLogic.GameModules.MessageModule;
using GameLogic.UI;
using UnityEngine;

public class UIPage_Gift : UIPageBase
{
	[Header("按钮")]
	public DList_BackPackItem _dListBackPackItem;

	private List<CompWeaponData> _compItemData = new List<CompWeaponData>();

	private List<int> _weaponTypes = new List<int> { 0 };

	private List<int> _listFilterStars = new List<int> { 0 };

	private BackPackGiftFilterData _giftFilter;

	private SortType _type = SortType.Star;

	private SortOrder _order;

	public override string PageLabel { get; }

	public override byte UniqueID { get; }

	public BackPackGiftFilterData GiftFilter => _giftFilter;

	public SortType SortType => _type;

	public SortOrder Order => _order;

	public bool NowOrder => _order == SortOrder.Descend;

	public void SetInit()
	{
		_giftFilter = new BackPackGiftFilterData(null, new FiltType[2]
		{
			FiltType.Trait,
			FiltType.Star
		}, null, () =>
		{
			RP_SetFilter(_giftFilter.Filters);
			RefreshData();
		});
		_giftFilter.SetStarCount(3);
	}

	public void RefreshInit()
	{
		RefreshData();
	}

	private void RefreshData()
	{
		BackPackModel model = Singleton<DataModelManager>.Get().GetModel<BackPackModel>();
		model.SetGetDatas(global::PageLabel.Gift);
		_compItemData = model.GetFromGiftPage();
		List<CompWeaponData> list = new List<CompWeaponData>();
		for (int i = 0; i < _compItemData.Count; i++)
		{
			if (_weaponTypes.Count == 1)
			{
				if (_weaponTypes.get_Item(0) != 0 && _weaponTypes.get_Item(0) != _compItemData.get_Item(i).Weapon.charType)
				{
					continue;
				}
			}
			else if (!_weaponTypes.Contains(_compItemData.get_Item(i).Weapon.charType))
			{
				continue;
			}
			if (_listFilterStars.Count == 1)
			{
				if (_listFilterStars.get_Item(0) != 0 && _listFilterStars.get_Item(0) != _compItemData.get_Item(i).Item.rare)
				{
					continue;
				}
			}
			else if (!_listFilterStars.Contains(_compItemData.get_Item(i).Item.rare))
			{
				continue;
			}
			list.Add(_compItemData.get_Item(i));
		}
		GiftOrder(list);
		_dListBackPackItem.PreSetItemData(list);
		_dListBackPackItem.InitList();
	}

	private void GiftOrder(List<CompWeaponData> compWeaponData)
	{
		bool localOrder = _order == SortOrder.Ascend;
		if (_type == SortType.Star)
		{
			compWeaponData.Sort((CompWeaponData left, CompWeaponData right) =>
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
		else if (_type == SortType.Awake)
		{
			compWeaponData.Sort((CompWeaponData left, CompWeaponData right) =>
			{
				if (left.Proto.awake > right.Proto.awake)
				{
					if (!localOrder)
					{
						return -1;
					}
					return 1;
				}
				if (left.Proto.awake == right.Proto.awake)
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
				return (!localOrder) ? 1 : (-1);
			});
		}
		else
		{
			if (_type != SortType.Level)
			{
				return;
			}
			compWeaponData.Sort((CompWeaponData left, CompWeaponData right) =>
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
	}

	public void RP_SetOrder(SortType type, SortOrder order)
	{
		_type = type;
		_order = order;
		RefreshData();
	}

	public void RP_SetFilter(Dictionary<FiltType, List<int>> dicFilter)
	{
		foreach (KeyValuePair<FiltType, List<int>> item in dicFilter)
		{
			if (item.Key == FiltType.Trait)
			{
				_weaponTypes = item.Value;
				if (_weaponTypes.Count == 0)
				{
					_weaponTypes.Add(0);
				}
			}
			else if (item.Key == FiltType.Star)
			{
				_listFilterStars = item.Value;
				if (_listFilterStars.Count == 0)
				{
					_listFilterStars.Add(0);
				}
			}
		}
	}

	public void ChangeQuality()
	{
		_giftFilter.SetType(_type);
	}

	public int GetItemsNum()
	{
		return _compItemData.Count;
	}
}
