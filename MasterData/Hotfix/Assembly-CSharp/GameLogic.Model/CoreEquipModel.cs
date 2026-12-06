using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;

namespace GameLogic.Model;

public class CoreEquipModel : IDataModel
{
	private Buddy _currentBuddy;

	private CompWeaponData _currSelectCore;

	private CoreEquipData _filterData;

	private List<CompWeaponData> _coreDataList = new List<CompWeaponData>();

	public CoreEquipData FilterData => _filterData;

	public List<CompWeaponData> CoreDataList => _coreDataList;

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

	public CompWeaponData CurrSelectCore
	{
		get
		{
			return _currSelectCore;
		}
		set
		{
			_currSelectCore = value;
		}
	}

	public void Dispose()
	{
		_currentBuddy = null;
		_currSelectCore.Dispose();
		_filterData.Dispose();
	}

	public void Reset()
	{
		GrowupModel growupModel = Singleton<DataModelManager>.Get().ReferModel<GrowupModel>();
		if (growupModel != null)
		{
			_currentBuddy = growupModel.CurrentBuddy;
		}
		_coreDataList.Clear();
		if (_filterData == null)
		{
			_filterData = new CoreEquipData(new SortType[2]
			{
				SortType.Level,
				SortType.Star
			}, new FiltType[2]
			{
				FiltType.Trait,
				FiltType.Star
			}, () =>
			{
				SortData();
				Singleton<SignalManager>.Get().Find<Signal_Flush_EquipCore_UpdateCoreList>()?.Invoke(CoreDataList);
			}, () =>
			{
				UpdateCoreDataList();
				SetDefaultSelect();
				Singleton<SignalManager>.Get().Find<Signal_Flush_EquipCore_SelectCore>()?.Invoke(CurrSelectCore);
				Singleton<SignalManager>.Get().Find<Signal_Flush_EquipCore_UpdateCoreList>()?.Invoke(CoreDataList);
			});
		}
		_filterData.Reset();
	}

	public void UpdateCurrBuddy(Buddy buddy)
	{
		_currentBuddy = buddy;
	}

	public void UpdateCoreDataList()
	{
		FiltData();
		SortData();
	}

	public void FiltData()
	{
		Dictionary<FiltType, List<int>> filters = _filterData.Filters;
		_coreDataList.Clear();
		List<CompWeaponData> allCoreDataList = GLMisc.GetAllCoreDataList();
		for (int i = 0; i < allCoreDataList.Count; i++)
		{
			CompWeaponData item = allCoreDataList.get_Item(i);
			if (item.Valid() && (!filters.ContainsKey(FiltType.Trait) || filters.get_Item(FiltType.Trait).Count <= 0 || filters.get_Item(FiltType.Trait).Contains(item.Weapon.charType)))
			{
				int rare = item.Item.rare;
				if ((!filters.ContainsKey(FiltType.Star) || filters.get_Item(FiltType.Star).Count <= 0 || filters.get_Item(FiltType.Star).Contains(rare)) && (!_filterData.HideSpecialSuit || !(item.Wear != null) || !(item.Wear != CurrentBuddy.BindChar)))
				{
					_coreDataList.Add(item);
				}
			}
		}
	}

	public void SortData()
	{
		int order = ((_filterData.Order != SortOrder.Descend) ? 1 : (-1));
		int buddyAttack = CurrentBuddy.Trait;
		_coreDataList?.Sort((CompWeaponData x, CompWeaponData y) =>
		{
			int num4 = ((buddyAttack == x.Weapon.charType) ? 1000 : 0);
			int num5 = ((buddyAttack == y.Weapon.charType) ? 1000 : 0);
			if (num4 != num5)
			{
				return num5 - num4;
			}
			int num6 = 0;
			int compareFactor = GetCompareFactor(x, _filterData.Types);
			int compareFactor2 = GetCompareFactor(y, _filterData.Types);
			return (compareFactor != compareFactor2) ? (order * (compareFactor - compareFactor2)) : (order * (int)(x.Proto.itemId - y.Proto.itemId));
		});
		long num = _currentBuddy.EquipWear[EnumEquipSlot.Core];
		int num2 = -1;
		for (int num3 = 0; num3 < _coreDataList.Count; num3++)
		{
			if (_coreDataList.get_Item(num3).Proto.itemId == num)
			{
				num2 = num3;
				break;
			}
		}
		if (num2 != -1)
		{
			CompWeaponData item = _coreDataList.get_Item(num2);
			_coreDataList.RemoveAt(num2);
			_coreDataList.Insert(0, item);
		}
	}

	public void SetDefaultSelect()
	{
		long num = _currentBuddy.EquipWear[EnumEquipSlot.Core];
		if (_coreDataList.Count <= 0)
		{
			return;
		}
		int num2 = -1;
		int num3 = -1;
		for (int i = 0; i < _coreDataList.Count; i++)
		{
			long itemId = _coreDataList.get_Item(i).Proto.itemId;
			if (num == itemId)
			{
				num3 = i;
				break;
			}
			if (num2 != -1 && _coreDataList.get_Item(i).Wear != null)
			{
				num2 = i;
			}
		}
		int index = 0;
		if (num2 != -1)
		{
			index = num2;
		}
		if (num3 != -1)
		{
			index = num3;
		}
		_currSelectCore = _coreDataList.get_Item(index);
	}

	private int GetCompareFactor(CompWeaponData compWeapon, List<SortType> sortTypes)
	{
		int num = 0;
		int trait = CurrentBuddy.Trait;
		if (compWeapon.Weapon.charType == trait)
		{
			num += 10000000;
		}
		for (int i = 0; i < sortTypes.Count; i++)
		{
			int num2 = compWeapon.GetCompareFactor(sortTypes.get_Item(i));
			if (i == 0)
			{
				num2 *= 10000;
			}
			num += num2;
		}
		return num;
	}
}
