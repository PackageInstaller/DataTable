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
using UnityEngine;

namespace GameLogic.Model;

public class SuitUpgradeModel : IDataModel
{
	private static readonly int QUICK_FILTER_START_STAR = 2;

	private int _page;

	private bool _hideWear = true;

	private SuitUpgradeFilterData _upgradeFilterData;

	private SuitUpgradeFilterData _mergeFilterData;

	private int _filterStar = QUICK_FILTER_START_STAR;

	private List<SortType> _listSortType;

	private SortOrder _sortOrder;

	private CompSuitData _currentSuit;

	private CompSuitData _mergeSuit;

	private List<VecLongInt> _listSelectItem = new List<VecLongInt>();

	private List<IDynamicData> _listSuit = new List<IDynamicData>();

	private IDynamicData _select;

	private List<VecLongInt> _confirmedSelect = new List<VecLongInt>();

	private CompSuitData _confirmedMerge = CompSuitData.Default;

	public int CurrentPage
	{
		get
		{
			return _page;
		}
		set
		{
			_page = value;
			if (_page == 0)
			{
				_mergeSuit = CompSuitData.Default;
			}
			else
			{
				_listSelectItem.Clear();
			}
		}
	}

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

	public SuitUpgradeFilterData UpgradeFilterData => _upgradeFilterData;

	public SuitUpgradeFilterData MergeFilterData => _mergeFilterData;

	public CompSuitData CurrentSuit => _currentSuit;

	public CompSuitData MergeSuit => _mergeSuit;

	public List<IDynamicData> SuitList => _listSuit;

	public List<VecLongInt> SelectItemList => _listSelectItem;

	public VectItemInt Coin { get; set; }

	public int OneKeyFilter
	{
		get
		{
			return _filterStar;
		}
		set
		{
			_filterStar = QUICK_FILTER_START_STAR + value;
		}
	}

	public List<SortType> ListSortType => _listSortType;

	public SortOrder SortOrder => _sortOrder;

	public IDynamicData Select => _select;

	public List<VecLongInt> ConfirmedSelect => _confirmedSelect;

	public CompSuitData ConfirmedMerge => _confirmedMerge;

	public void UpdateCurrentSuit(long itemId)
	{
		ProtoData_Item item = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItem(itemId);
		_currentSuit = new CompSuitData(item);
	}

	public void RefreshSorter(List<SortType> type, SortOrder order)
	{
		_listSortType = type;
		_sortOrder = order;
		SortSuitList();
	}

	public void SetMergeSuit(CompSuitData compSuit)
	{
		_mergeSuit = compSuit;
	}

	public void ConfirmMerge()
	{
		_confirmedMerge = _mergeSuit;
	}

	public void ResetMerge()
	{
		_mergeSuit = _confirmedMerge;
	}

	public void SetSelect(IDynamicData comSuit)
	{
		_select = comSuit;
	}

	public void ReviewSelect()
	{
		if (_confirmedSelect == null)
		{
			return;
		}
		for (int i = 0; i < _confirmedSelect.Count; i++)
		{
			if (_confirmedSelect.get_Item(i).x > 0 && _confirmedSelect.get_Item(i).y > 0)
			{
				ProtoData_Item item = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItem(_confirmedSelect.get_Item(i).x);
				if (item == null || item.locked == 1)
				{
					_confirmedSelect.get_Item(i).y = 0;
				}
			}
		}
	}

	public void ReviewMerge()
	{
		if (_confirmedMerge.Valid() && _confirmedMerge.Proto.locked == 1)
		{
			_confirmedMerge = CompSuitData.Default;
		}
	}

	public void ConfirmSelect()
	{
		_confirmedSelect.Clear();
		for (int i = 0; i < _listSelectItem.Count; i++)
		{
			if (_listSelectItem.get_Item(i).x > 0 && _listSelectItem.get_Item(i).y > 0 && Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItem(_listSelectItem.get_Item(i).x) != null)
			{
				_confirmedSelect.Add(new VecLongInt(_listSelectItem.get_Item(i).x, _listSelectItem.get_Item(i).y));
			}
		}
	}

	public void ResetSelect()
	{
		_listSelectItem.Clear();
		for (int i = 0; i < _confirmedSelect.Count; i++)
		{
			if (_confirmedSelect.get_Item(i).x > 0 && _confirmedSelect.get_Item(i).y > 0 && Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItem(_confirmedSelect.get_Item(i).x) != null)
			{
				_listSelectItem.Add(new VecLongInt(_confirmedSelect.get_Item(i).x, _confirmedSelect.get_Item(i).y));
			}
		}
	}

	public void ClearCache()
	{
		_confirmedSelect.Clear();
		_listSelectItem.Clear();
		_confirmedMerge = CompSuitData.Default;
		_mergeSuit = CompSuitData.Default;
	}

	public void ClearCacheOne(long itemId)
	{
		for (int num = _confirmedSelect.Count - 1; num >= 0; num--)
		{
			if (_confirmedSelect.get_Item(num).x == itemId)
			{
				_confirmedSelect.RemoveAt(num);
			}
		}
		for (int num2 = _listSelectItem.Count - 1; num2 >= 0; num2--)
		{
			if (_listSelectItem.get_Item(num2).x == itemId)
			{
				_listSelectItem.RemoveAt(num2);
			}
		}
		_confirmedMerge = CompSuitData.Default;
		_mergeSuit = CompSuitData.Default;
	}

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
		if (flag)
		{
			return;
		}
		if (_listSelectItem.Count < UI_SuitUpgrade.SUIT_UPGRADE_SELECT_MAX)
		{
			ProtoData_Item item2 = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItem(itemId);
			if (item2 != null && item2.itemNum >= num)
			{
				_listSelectItem.Add(new VecLongInt(itemId, num));
			}
		}
		else
		{
			CommonUI.ShowFloatText(Localization.Get("UI_SuitUpgrade_SelectReachMax"));
		}
	}

	public void AddRange(List<VecLongInt> listItem)
	{
		_listSelectItem.Clear();
		if (listItem == null)
		{
			return;
		}
		for (int i = 0; i < listItem.Count; i++)
		{
			if (_listSelectItem.Count >= UI_SuitUpgrade.SUIT_UPGRADE_SELECT_MAX)
			{
				break;
			}
			if (listItem.get_Item(i).y > 0)
			{
				ProtoData_Item item = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItem(listItem.get_Item(i).x);
				if (item != null)
				{
					listItem.get_Item(i).y = Mathf.Min(listItem.get_Item(i).y, item.itemNum);
					_listSelectItem.Add(new VecLongInt(listItem.get_Item(i).x, listItem.get_Item(i).y));
				}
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

	public void ReduceItem(long itemId)
	{
		for (int i = 0; i < _listSelectItem.Count; i++)
		{
			if (_listSelectItem.get_Item(i).x == itemId)
			{
				_listSelectItem.get_Item(i).y = 0;
				_listSelectItem.RemoveAt(i);
				break;
			}
		}
	}

	public bool IsMax(long itemId)
	{
		bool result = false;
		for (int i = 0; i < _listSelectItem.Count; i++)
		{
			if (_listSelectItem.get_Item(i).x == itemId)
			{
				ProtoData_Item item = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItem(itemId);
				if (item != null && item.itemNum <= _listSelectItem.get_Item(i).y)
				{
					result = true;
				}
				break;
			}
		}
		return result;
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

	public int GetConfirmedItemCount()
	{
		int num = 0;
		for (int i = 0; i < _confirmedSelect.Count; i++)
		{
			if (_confirmedSelect.get_Item(i).x > 0 && _confirmedSelect.get_Item(i).y > 0)
			{
				num += _confirmedSelect.get_Item(i).y;
			}
		}
		return num;
	}

	public IDynamicData GetDataByIndex(int index)
	{
		IDynamicData result = null;
		if (index >= 0 && index < _listSuit.Count)
		{
			result = _listSuit.get_Item(index);
		}
		return result;
	}

	public void UpdateSuitDataList()
	{
		_listSuit.Clear();
		if (_page == 0)
		{
			Dictionary<FiltType, List<int>> filters = _upgradeFilterData.Filters;
			bool flag = false;
			foreach (List<int> value in filters.Values)
			{
				if (value != null && value.Count > 0)
				{
					flag = true;
					break;
				}
			}
			List<ProtoData_Item> itemOfType = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemOfType(103, 24);
			for (int i = 0; i < itemOfType.Count; i++)
			{
				if (itemOfType.get_Item(i) == null || (_currentSuit.Proto != null && itemOfType.get_Item(i).itemId == _currentSuit.Proto.itemId))
				{
					continue;
				}
				GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(itemOfType.get_Item(i).cItemId);
				if (data == null)
				{
					continue;
				}
				if (data.itemType == 103)
				{
					GameData_EquipSuit equipSuit = DataMisc.GetEquipSuit(itemOfType.get_Item(i).cItemId);
					if ((!filters.ContainsKey(FiltType.Suit) || filters.get_Item(FiltType.Suit).Count <= 0 || filters.get_Item(FiltType.Suit).Contains(equipSuit.groupId)) && (!filters.ContainsKey(FiltType.Seat) || filters.get_Item(FiltType.Seat).Count <= 0 || filters.get_Item(FiltType.Seat).Contains(equipSuit.seat)) && (!filters.ContainsKey(FiltType.Star) || filters.get_Item(FiltType.Star).Count <= 0 || filters.get_Item(FiltType.Star).Contains(data.rare)))
					{
						Character equipOwner = Singleton<EquipManager>.Get().GetEquipOwner(itemOfType.get_Item(i).itemId);
						if (!HideWear || !(equipOwner != null))
						{
							_listSuit.Add(new CompSuitData(itemOfType.get_Item(i)));
						}
					}
				}
				else if (!flag)
				{
					_listSuit.Add(new CompItemData(itemOfType.get_Item(i)));
				}
			}
		}
		else
		{
			Dictionary<FiltType, List<int>> filters2 = _mergeFilterData.Filters;
			List<VecInt2> suitExtraAttribute = Singleton<EquipManager>.Get().GetSuitExtraAttribute(_currentSuit.Proto.entrys);
			List<ProtoData_Item> itemOfType2 = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemOfType(103);
			for (int j = 0; j < itemOfType2.Count; j++)
			{
				GameData_EquipSuit equipSuit2 = DataMisc.GetEquipSuit(itemOfType2.get_Item(j).cItemId);
				GameData_Item data2 = Singleton<DataHub>.Get().GetData<GameData_Item>(itemOfType2.get_Item(j).cItemId);
				GameData_EquipSuitLevel level = null;
				if (equipSuit2 != null && data2 != null)
				{
					level = DataMisc.GetEquipSuitLevelData(data2.rare, itemOfType2.get_Item(j).level);
				}
				bool flag2 = false;
				if (_currentSuit.Proto.itemId == itemOfType2.get_Item(j).itemId || _currentSuit.Item.rare != data2.rare || _currentSuit.Suit.seat != equipSuit2.seat || (filters2.ContainsKey(FiltType.Suit) && filters2.get_Item(FiltType.Suit).Count > 0 && !filters2.get_Item(FiltType.Suit).Contains(equipSuit2.groupId)))
				{
					continue;
				}
				if (suitExtraAttribute != null)
				{
					ProtoData_SuitEntry[] entrys = itemOfType2.get_Item(j).entrys;
					for (int k = 0; k < suitExtraAttribute.Count; k++)
					{
						for (int l = 0; l < entrys.Length; l++)
						{
							GameData_EquipEntry equipSuitEntryData = DataMisc.GetEquipSuitEntryData(entrys[l].id);
							if (equipSuitEntryData == null || suitExtraAttribute.get_Item(k).x == equipSuitEntryData.attrType)
							{
								flag2 = true;
								break;
							}
						}
						if (flag2)
						{
							break;
						}
					}
				}
				if (flag2)
				{
					continue;
				}
				Character equipOwner2 = Singleton<EquipManager>.Get().GetEquipOwner(itemOfType2.get_Item(j).itemId);
				if (!HideWear || !(equipOwner2 != null))
				{
					GameData_EquipSuitGroup gameData_EquipSuitGroup = null;
					if (equipSuit2 != null)
					{
						gameData_EquipSuitGroup = DataMisc.GetEquipSuitGroupData(equipSuit2.groupId);
					}
					_listSuit.Add(new CompSuitData(itemOfType2.get_Item(j), data2, equipSuit2, gameData_EquipSuitGroup, level));
				}
			}
		}
		SortSuitList();
	}

	private void SortSuitList()
	{
		int order = ((_sortOrder == SortOrder.Descend) ? 1 : (-1));
		_listSuit?.Sort((IDynamicData x, IDynamicData y) =>
		{
			DyncDataType dataType = x.GetDataType();
			DyncDataType dataType2 = y.GetDataType();
			if (dataType != dataType2)
			{
				return dataType - dataType2;
			}
			if (dataType2 == DyncDataType.Suit)
			{
				CompSuitData compSuitData = (CompSuitData)(object)x;
				CompSuitData compSuitData2 = (CompSuitData)(object)y;
				for (int i = 0; i < _listSortType.Count; i++)
				{
					int compareFactor = compSuitData.GetCompareFactor(_listSortType.get_Item(i));
					int compareFactor2 = compSuitData2.GetCompareFactor(_listSortType.get_Item(i));
					if (compareFactor != compareFactor2)
					{
						return (compareFactor2 - compareFactor) * order;
					}
				}
				if (compSuitData.Proto.locked != compSuitData2.Proto.locked)
				{
					return compSuitData.Proto.locked - compSuitData2.Proto.locked;
				}
				if (compSuitData.Proto.cItemId != compSuitData2.Proto.cItemId)
				{
					return compSuitData.Proto.cItemId - compSuitData2.Proto.cItemId;
				}
				return (int)(compSuitData.Proto.itemId - compSuitData2.Proto.itemId);
			}
			CompItemData compItemData = (CompItemData)(object)x;
			return ((CompItemData)(object)y).Item.rare - compItemData.Item.rare;
		});
	}

	public void Reset()
	{
		_listSortType = new List<SortType>
		{
			SortType.Level,
			SortType.Star
		};
		_sortOrder = SortOrder.Ascend;
		if (_upgradeFilterData == null)
		{
			_upgradeFilterData = new SuitUpgradeFilterData(new SortType[4]
			{
				SortType.Level,
				SortType.Seat,
				SortType.Star,
				SortType.Power
			}, new FiltType[3]
			{
				FiltType.Suit,
				FiltType.Seat,
				FiltType.Star
			}, () =>
			{
				SortSuitList();
				Singleton<SignalManager>.Get().Find<Signal_Flush_SuitUpgradeSelect_UpdateItemList>()?.Invoke();
			}, () =>
			{
				UpdateSuitDataList();
				Singleton<SignalManager>.Get().Find<Signal_Flush_SuitUpgradeSelect_UpdateItemList>()?.Invoke();
			});
		}
		if (_mergeFilterData == null)
		{
			_mergeFilterData = new SuitUpgradeFilterData(new SortType[4]
			{
				SortType.Level,
				SortType.Seat,
				SortType.Star,
				SortType.Power
			}, new FiltType[1] { FiltType.Suit }, () =>
			{
				SortSuitList();
				Singleton<SignalManager>.Get().Find<Signal_Flush_SuitMergeSelect_UpdateItemList>()?.Invoke();
			}, () =>
			{
				UpdateSuitDataList();
				Singleton<SignalManager>.Get().Find<Signal_Flush_SuitMergeSelect_UpdateItemList>()?.Invoke();
			});
		}
		_listSelectItem.Clear();
		Coin = VectItemInt.zero;
		_page = 0;
		_select = CompSuitData.Default;
		_confirmedSelect.Clear();
		OneKeyFilter = 0;
		_upgradeFilterData.Reset();
	}

	public void Dispose()
	{
		_listSortType.Clear();
		_listSortType = null;
		_listSelectItem.Clear();
		_listSelectItem = null;
		_listSuit.Clear();
		_listSuit = null;
		_confirmedSelect.Clear();
		_confirmedSelect = null;
		_upgradeFilterData.Dispose();
	}
}
