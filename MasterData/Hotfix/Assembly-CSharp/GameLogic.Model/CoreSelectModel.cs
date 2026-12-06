using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using HttpProto;

namespace GameLogic.Model;

public class CoreSelectModel : IDataModel
{
	private CoreEquipData _filterData;

	private ProtoData_Item _currSelectItem;

	private CompWeaponData _currSelectCore;

	private List<ProtoData_Item> _selectList = new List<ProtoData_Item>();

	private CoreStrengthPage _currPage;

	private List<ProtoData_Item> _allItemList = new List<ProtoData_Item>();

	private int _maxSelectCount = 5;

	public CoreEquipData FilterData => _filterData;

	public List<ProtoData_Item> AllItemList => _allItemList;

	public int MaxSelectCount => _maxSelectCount;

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

	public List<ProtoData_Item> SelectItemList
	{
		get
		{
			return _selectList;
		}
		set
		{
			_selectList = value;
		}
	}

	public CoreStrengthPage CurrStrengthPage
	{
		get
		{
			return _currPage;
		}
		set
		{
			_currPage = value;
		}
	}

	public ProtoData_Item CurrSelectItem
	{
		get
		{
			return _currSelectItem;
		}
		set
		{
			_currSelectItem = value;
		}
	}

	public void Dispose()
	{
		_currSelectCore.Dispose();
		_selectList.Clear();
		_filterData.Dispose();
		_currPage = CoreStrengthPage.Upgrade;
		_allItemList.Clear();
		_maxSelectCount = 5;
	}

	public void Reset()
	{
		_maxSelectCount = 5;
		_currSelectCore = new CompWeaponData(null);
		_selectList.Clear();
		_allItemList.Clear();
		_currSelectItem = null;
		_currPage = CoreStrengthPage.Upgrade;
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
				Singleton<SignalManager>.Get().Find<Signal_Flush_SelectCore_UpdateItemList>()?.Invoke(_allItemList, _selectList);
			}, () =>
			{
				UpdateCoreDataList();
				Singleton<SignalManager>.Get().Find<Signal_Flush_SelectCore_UpdateItemList>()?.Invoke(_allItemList, _selectList);
			});
		}
		_filterData.Reset();
	}

	public void UpdataMaxSelectCount(int maxCount)
	{
		_maxSelectCount = maxCount;
	}

	public void UpdateCurrentCore(CompWeaponData coreData)
	{
		_currSelectCore = coreData;
	}

	public bool AddSelectItem(ProtoData_Item selectItem)
	{
		if (_selectList.Contains(selectItem))
		{
			if (_currSelectItem != selectItem)
			{
				_currSelectItem = selectItem;
				if (_currSelectItem.selectNum < _currSelectItem.itemNum)
				{
					_currSelectItem.selectNum++;
					return true;
				}
			}
			else if (_currSelectItem.selectNum < _currSelectItem.itemNum)
			{
				_currSelectItem.selectNum++;
				return true;
			}
		}
		else
		{
			if (GetSelectCount(_selectList) < MaxSelectCount)
			{
				if (selectItem.locked == 1)
				{
					_currSelectItem = selectItem;
					CommonUI.ShowFloatText(GLMisc.StringText("CS_AutoExportText_1008"));
				}
				else
				{
					_selectList.Add(selectItem);
					_currSelectItem = selectItem;
					_currSelectItem.selectNum = 1;
				}
				return true;
			}
			CommonUI.ShowFloatText(GLMisc.StringText("UI_CoreText22"));
		}
		return false;
	}

	private int GetSelectCount(List<ProtoData_Item> selectList)
	{
		if (_currPage == CoreStrengthPage.Awaken)
		{
			int num = 0;
			for (int i = 0; i < selectList.Count; i++)
			{
				num += selectList.get_Item(i).awake + 1;
			}
			return num;
		}
		return selectList.Count;
	}

	public bool ReduceSelectItem(ProtoData_Item selectItem)
	{
		if (_currSelectItem.selectNum > 1)
		{
			_currSelectItem.selectNum--;
			return true;
		}
		if (_selectList.Contains(selectItem))
		{
			selectItem.selectNum = 0;
			_selectList.Remove(selectItem);
			return true;
		}
		return false;
	}

	public void UpdateCoreDataList()
	{
		FiltData();
		SortData();
	}

	public void FiltData()
	{
		Dictionary<FiltType, List<int>> filters = _filterData.Filters;
		_allItemList.Clear();
		List<ProtoData_Item> listPlayerItem = Singleton<PlayerManager>.Get().Master.PackageSubSystem.ListPlayerItem;
		for (int i = 0; i < listPlayerItem.Count; i++)
		{
			ProtoData_Item protoData_Item = listPlayerItem.get_Item(i);
			if (protoData_Item == null || protoData_Item == _currSelectCore.Proto)
			{
				continue;
			}
			int itemType = protoData_Item.Csv.itemType;
			if (_currPage == CoreStrengthPage.Upgrade)
			{
				if (itemType != 102 && itemType != 23)
				{
					continue;
				}
			}
			else if (itemType != 102 || protoData_Item.cItemId != _currSelectCore.Proto.cItemId)
			{
				continue;
			}
			if (itemType == 102)
			{
				GameData_Equip equipDataOfItemCsvId = DataMisc.GetEquipDataOfItemCsvId(protoData_Item.cItemId);
				if (equipDataOfItemCsvId == null || (filters.ContainsKey(FiltType.Trait) && filters.get_Item(FiltType.Trait).Count > 0 && !filters.get_Item(FiltType.Trait).Contains(equipDataOfItemCsvId.charType)))
				{
					continue;
				}
				int rare = protoData_Item.Csv.rare;
				if ((filters.ContainsKey(FiltType.Star) && filters.get_Item(FiltType.Star).Count > 0 && !filters.get_Item(FiltType.Star).Contains(rare)) || (_filterData.HideSpecialSuit && Singleton<EquipManager>.Get().GetEquipOwner(protoData_Item.itemId) != null))
				{
					continue;
				}
			}
			_allItemList.Add(protoData_Item);
		}
	}

	public void SortData()
	{
		int order = ((_filterData.Order != SortOrder.Descend) ? 1 : (-1));
		List<ProtoData_Item> list = new List<ProtoData_Item>();
		List<ProtoData_Item> list2 = new List<ProtoData_Item>();
		for (int i = 0; i < _allItemList.Count; i++)
		{
			if (_allItemList.get_Item(i).Csv.itemType == 23)
			{
				list.Add(_allItemList.get_Item(i));
			}
			else
			{
				list2.Add(_allItemList.get_Item(i));
			}
		}
		list2?.Sort((ProtoData_Item x, ProtoData_Item y) =>
		{
			int num = 0;
			_filterData.Types.get_Item(0);
			int compareFactor = GetCompareFactor(_filterData.Types, x);
			int compareFactor2 = GetCompareFactor(_filterData.Types, y);
			return (compareFactor != compareFactor2) ? (order * (compareFactor - compareFactor2)) : (order * (int)(x.itemId - y.itemId));
		});
		list2.InsertRange(0, list);
		_allItemList = list2;
	}

	private int GetCompareFactor(List<SortType> sortTypes, ProtoData_Item _proto)
	{
		int num = 0;
		for (int i = 0; i < sortTypes.Count; i++)
		{
			int num2 = GetCompareFactor(sortTypes.get_Item(i), _proto);
			if (i == 0)
			{
				num2 *= 10000;
			}
			num += num2;
		}
		return num;
	}

	public int GetCompareFactor(SortType type, ProtoData_Item _proto)
	{
		int result = 0;
		if (_proto == null)
		{
			return result;
		}
		switch (type)
		{
		case SortType.Level:
			result = _proto.level;
			break;
		case SortType.Star:
			result = _proto.Csv.rare;
			break;
		}
		return result;
	}
}
