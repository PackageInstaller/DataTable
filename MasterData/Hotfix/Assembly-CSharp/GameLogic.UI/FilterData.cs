using System;
using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.PlayerModule;

namespace GameLogic.UI;

public abstract class FilterData
{
	protected SortOrder _order;

	protected List<SortType> _listType = new List<SortType>();

	protected Dictionary<FiltType, List<int>> _dictFilter = new Dictionary<FiltType, List<int>>();

	public bool _hideSpecialSuit;

	public bool _showSpecialTips;

	public string _specialTips = string.Empty;

	private int _starCount;

	private Action _actionSort;

	private Action _actionFilt;

	public SortOrder Order => _order;

	public SortType CurrentType
	{
		get
		{
			if (_listType == null || _listType.Count <= 0)
			{
				return SortType.None;
			}
			return _listType.get_Item(0);
		}
	}

	public List<SortType> Types => _listType;

	public Dictionary<FiltType, List<int>> Filters => _dictFilter;

	public bool HideSpecialSuit => _hideSpecialSuit;

	public int StarCount => _starCount;

	protected abstract void ResetData();

	public FilterData(SortType[] arrType, FiltType[] arrFilter, Action actionSort, Action actionFilt)
	{
		if (arrType != null)
		{
			_listType.Clear();
			for (int i = 0; i < arrType.Length; i++)
			{
				_listType.Add(arrType[i]);
			}
		}
		if (arrFilter != null)
		{
			for (int j = 0; j < arrFilter.Length; j++)
			{
				if (_dictFilter.ContainsKey(arrFilter[j]))
				{
					if (_dictFilter.get_Item(arrFilter[j]) == null)
					{
						_dictFilter.set_Item(arrFilter[j], new List<int>());
					}
					else
					{
						_dictFilter.Clear();
					}
				}
				else
				{
					_dictFilter.Add(arrFilter[j], new List<int>());
				}
			}
		}
		_actionFilt = actionFilt;
		_actionSort = actionSort;
		SetStarCount(0);
	}

	public void Reset()
	{
		ResetData();
		Singleton<SignalManager>.Get().Find<Signal_Flush_PopFilter_RefreshSortData>()?.Invoke(CurrentType, _order);
		Singleton<SignalManager>.Get().Find<Signal_Flush_PopFilter_RefreshFiltData>()?.Invoke(_dictFilter);
	}

	public void SetType(SortType type)
	{
		if (CurrentType != type)
		{
			for (int i = 0; i < _listType.Count; i++)
			{
				if (_listType.get_Item(i) == type)
				{
					_listType.RemoveAt(i);
					_listType.Insert(0, type);
					break;
				}
			}
		}
		Singleton<SignalManager>.Get().Find<Signal_Flush_PopFilter_RefreshSortData>()?.Invoke(CurrentType, _order);
		_actionSort?.Invoke();
	}

	public void SetSortAndOrder(SortType type, SortOrder order)
	{
		_order = order;
		if (CurrentType != type)
		{
			for (int i = 0; i < _listType.Count; i++)
			{
				if (_listType.get_Item(i) == type)
				{
					_listType.RemoveAt(i);
					_listType.Insert(0, type);
					break;
				}
			}
		}
		Singleton<SignalManager>.Get().Find<Signal_Flush_PopFilter_RefreshSortData>()?.Invoke(CurrentType, _order);
		_actionSort?.Invoke();
	}

	public void SetFilterAll(FiltType filt)
	{
		_dictFilter.get_Item(filt).Clear();
		Singleton<SignalManager>.Get().Find<Signal_Flush_PopFilter_RefreshFiltData>()?.Invoke(_dictFilter);
	}

	public void SetFilter(FiltType filt, List<int> uids)
	{
		if (_dictFilter == null || !_dictFilter.ContainsKey(filt))
		{
			return;
		}
		List<int> list = _dictFilter.get_Item(filt);
		if (list == null)
		{
			_dictFilter.set_Item(filt, new List<int>());
			if (uids != null)
			{
				for (int i = 0; i < uids.Count; i++)
				{
					_dictFilter.get_Item(filt).Add(uids.get_Item(i));
				}
			}
		}
		else
		{
			for (int j = 0; j < uids.Count; j++)
			{
				if (list.Contains(uids.get_Item(j)))
				{
					list.Remove(uids.get_Item(j));
				}
				else
				{
					list.Add(uids.get_Item(j));
				}
			}
		}
		Singleton<SignalManager>.Get().Find<Signal_Flush_PopFilter_RefreshFiltData>()?.Invoke(_dictFilter);
	}

	public void SetFilter(Dictionary<FiltType, List<int>> filter_paste)
	{
		foreach (KeyValuePair<FiltType, List<int>> item in _dictFilter)
		{
			item.Value.Clear();
			item.Value.AddRange(filter_paste.get_Item(item.Key));
		}
		Singleton<SignalManager>.Get().Find<Signal_Flush_PopFilter_RefreshFiltData>()?.Invoke(_dictFilter);
	}

	public void SetFilter(FiltType filt, int uid, bool single = false)
	{
		if (_dictFilter == null || !_dictFilter.ContainsKey(filt))
		{
			return;
		}
		List<int> list = _dictFilter.get_Item(filt);
		if (list == null)
		{
			_dictFilter.set_Item(filt, new List<int>());
			_dictFilter.get_Item(filt).Add(uid);
		}
		else
		{
			if (single)
			{
				list.Clear();
			}
			if (list.Contains(uid))
			{
				list.Remove(uid);
			}
			else
			{
				list.Add(uid);
			}
		}
		Singleton<SignalManager>.Get().Find<Signal_Flush_PopFilter_RefreshFiltData>()?.Invoke(_dictFilter);
	}

	public void SetHidelSpecial(bool isShowSpecialTips = false, bool init = false, string tipStr = "")
	{
		_showSpecialTips = isShowSpecialTips;
		_hideSpecialSuit = init;
		_specialTips = tipStr;
	}

	public void SetHidelSpecial()
	{
		_hideSpecialSuit = !_hideSpecialSuit;
		Singleton<SignalManager>.Get().Find<Signal_Flush_PopFilter_RefreshFiltData>()?.Invoke(_dictFilter);
	}

	public void SetHidelSpecial(bool hide)
	{
		_hideSpecialSuit = hide;
		Singleton<SignalManager>.Get().Find<Signal_Flush_PopFilter_RefreshFiltData>()?.Invoke(_dictFilter);
	}

	public void SetStarCount(int count)
	{
		if (count == 0)
		{
			_starCount = GlobalConfig.ITEM_RARITY_MAX - 2;
		}
		else
		{
			_starCount = count;
		}
	}

	public void ActionFiltEvent()
	{
		_actionFilt?.Invoke();
	}

	public virtual void Dispose()
	{
		foreach (List<int> value in _dictFilter.Values)
		{
			value.Clear();
		}
		_dictFilter.Clear();
		_dictFilter = null;
		_listType.Clear();
		_listType = null;
		_actionFilt = null;
		_actionSort = null;
	}
}
