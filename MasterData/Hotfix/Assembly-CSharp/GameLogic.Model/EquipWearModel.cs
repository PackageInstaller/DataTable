using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.UI;
using HttpProto;

namespace GameLogic.Model;

public class EquipWearModel : IDataModel
{
	private ProtoData_Item _selectEquip;

	private Buddy _currentBuddy;

	private List<CompWeaponData> _listWeapon = new List<CompWeaponData>();

	private List<SortType> _listSortType;

	private SortOrder _sortOrder;

	private byte _soulType;

	private byte _starNum;

	public List<CompWeaponData> WeaponList
	{
		get
		{
			if (_soulType == 0)
			{
				if (_starNum == 0)
				{
					return _listWeapon;
				}
				List<CompWeaponData> list = new List<CompWeaponData>();
				for (int i = 0; i < _listWeapon.Count; i++)
				{
					if (((_starNum >> _listWeapon.get_Item(i).Item.rare - 2) & 1) == 1)
					{
						list.Add(_listWeapon.get_Item(i));
					}
				}
				return list;
			}
			List<CompWeaponData> list2 = new List<CompWeaponData>();
			for (int j = 0; j < _listWeapon.Count; j++)
			{
				if (((_soulType >> _listWeapon.get_Item(j).Weapon.charType) & 1) == 1)
				{
					list2.Add(_listWeapon.get_Item(j));
				}
			}
			if (_starNum == 0)
			{
				return list2;
			}
			List<CompWeaponData> list3 = new List<CompWeaponData>();
			for (int k = 0; k < list2.Count; k++)
			{
				if (((_starNum >> list2.get_Item(k).Item.rare - 2) & 1) == 1)
				{
					list3.Add(_listWeapon.get_Item(k));
				}
			}
			return list3;
		}
	}

	public bool HideWear { get; set; }

	public bool HideLock { get; set; }

	public byte SoulType => _soulType;

	public SortOrder SortOrder => _sortOrder;

	public SortType SortType => _listSortType.get_Item(0);

	public byte StarNum => _starNum;

	public Buddy CurrentBuddy
	{
		get
		{
			return _currentBuddy;
		}
		set
		{
			_currentBuddy = value;
		}
	}

	public ProtoData_Item SelectEquip
	{
		get
		{
			return _selectEquip;
		}
		set
		{
			_selectEquip = value;
		}
	}

	public void Dispose()
	{
		_listWeapon = null;
		_currentBuddy = null;
	}

	public void Reset()
	{
		HideWear = false;
		HideLock = false;
		_listSortType = new List<SortType> { SortType.Star };
		_sortOrder = SortOrder.Descend;
		GrowupModel growupModel = Singleton<DataModelManager>.Get().ReferModel<GrowupModel>();
		if (growupModel != null)
		{
			_currentBuddy = growupModel.CurrentBuddy;
		}
		WeaponModel weaponModel = Singleton<DataModelManager>.Get().ReferModel<WeaponModel>();
		if (weaponModel != null)
		{
			weaponModel.referModel = ReferModel.Wear;
		}
	}

	public void RefreshItemListData(bool needJudgeLock = false)
	{
		_listWeapon.Clear();
		if (_currentBuddy == null)
		{
			return;
		}
		List<ProtoData_Item> listPlayerItem = Singleton<PlayerManager>.Get().Master.PackageSubSystem.ListPlayerItem;
		CompWeaponData currentWear = new CompWeaponData(null);
		for (int i = 0; i < listPlayerItem.Count; i++)
		{
			if (listPlayerItem.get_Item(i) == null)
			{
				continue;
			}
			GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(listPlayerItem.get_Item(i).cItemId);
			if (data == null || data.itemType != 102)
			{
				continue;
			}
			Character equipOwner = Singleton<EquipManager>.Get().GetEquipOwner(listPlayerItem.get_Item(i).itemId);
			if (equipOwner != null && equipOwner == _currentBuddy.BindChar)
			{
				if (!HideWear)
				{
					currentWear = new CompWeaponData(listPlayerItem.get_Item(i));
				}
			}
			else if (!HideWear || equipOwner == null)
			{
				_listWeapon.Add(new CompWeaponData(listPlayerItem.get_Item(i)));
			}
		}
		HideLock = needJudgeLock;
		if (needJudgeLock)
		{
			List<CompWeaponData> list = new List<CompWeaponData>();
			for (int j = 0; j < _listWeapon.Count; j++)
			{
				CompWeaponData item = _listWeapon.get_Item(j);
				if (item.Proto.locked == 0)
				{
					list.Add(item);
				}
			}
			_listWeapon = new List<CompWeaponData>(list);
		}
		SortList(_listSortType, _sortOrder, currentWear);
		SetDefaultSelect();
	}

	public void RefreshSorter(List<SortType> type, SortOrder order)
	{
		_listSortType = type;
		_sortOrder = order;
		RefreshItemListData();
	}

	public void RefreshSorter(byte soulType, List<SortType> type, SortOrder order, byte starNum)
	{
		_soulType = soulType;
		_listSortType = type;
		_sortOrder = order;
		_starNum = starNum;
		RefreshItemListData();
	}

	private void SortList(List<SortType> sortType, SortOrder sortOrder, CompWeaponData currentWear)
	{
		int order = ((sortOrder == SortOrder.Descend) ? 1 : (-1));
		_listWeapon?.Sort((CompWeaponData x, CompWeaponData y) =>
		{
			for (int i = 0; i < sortType.Count; i++)
			{
				int num = x.GetCompareFactor(sortType.get_Item(i));
				int num2 = y.GetCompareFactor(sortType.get_Item(i));
				if (num == num2)
				{
					num += x.Weapon.ID;
					num2 += y.Weapon.ID;
				}
				if (num != num2)
				{
					return (num2 - num) * order;
				}
			}
			return x.Proto.locked - y.Proto.locked;
		});
		if (currentWear.Valid())
		{
			_listWeapon.Insert(0, currentWear);
		}
	}

	private void SetDefaultSelect()
	{
		_selectEquip = null;
		for (int i = 0; i < _listWeapon.Count; i++)
		{
			if (_listWeapon.get_Item(i).Valid())
			{
				_selectEquip = _listWeapon.get_Item(i).Proto;
				break;
			}
		}
	}
}
