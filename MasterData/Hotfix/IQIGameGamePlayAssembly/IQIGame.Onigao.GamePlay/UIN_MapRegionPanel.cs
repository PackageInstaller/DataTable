using System;
using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_MapRegionPanel : UIBaseNode
{
	protected class UIB_UIN_MapRegionPanel
	{
		public GameObject regionCategory { get; protected set; }

		public GameObject regionItem { get; protected set; }

		public ExButton btnWorldPanel { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("regionCategory", out var value);
			regionCategory = value;
			__binding.TryGetVariableValue<GameObject>("regionItem", out var value2);
			regionItem = value2;
			__binding.TryGetVariableValue<ExButton>("btnWorldPanel", out var value3);
			btnWorldPanel = value3;
		}
	}

	private ListScrollAdapter<UIN_MapRegionCategory> _regionCategoryList;

	private UIItemPool<UIN_MapRegionItem> _regionItemPool;

	private int _defaultSelectRegionCid;

	private List<RegionCategory> _regionCategoryDataList = new List<RegionCategory>();

	private UIN_MapRegionItem _selectedRegionItem;

	private Dictionary<int, HashSet<int>> _regionQuestMap = new Dictionary<int, HashSet<int>>();

	private Stack<HashSet<int>> _hashSetPool = new Stack<HashSet<int>>();

	private Dictionary<int, bool> _regionCategoryIsOn;

	protected UIB_UIN_MapRegionPanel ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	public event Action<int> onRegionItemSelected;

	public event Action onClickBtnWorldPanel;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_MapRegionPanel();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_regionCategoryList = InitListScroll<UIN_MapRegionCategory>(ui.regionCategory, OnRegionCategoryRefresh);
		_regionItemPool = new UIItemPool<UIN_MapRegionItem>(ui.regionItem);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
		ClearRegionQuestCache();
		_regionCategoryDataList.Clear();
		_regionCategoryIsOn = null;
	}

	protected override void AddUGUIListener()
	{
		ui.btnWorldPanel.onClick.AddListener(OnClickBtnWorldPanel);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
		_regionItemPool.Dispose();
		onRegionItemSelected = null;
		onClickBtnWorldPanel = null;
		_selectedRegionItem = null;
	}

	public void Show(IReadOnlyList<RegionCategory> regionCategories, int selectedRegionCid, Dictionary<int, bool> regionCategoryIsOn)
	{
		Show();
		_regionCategoryIsOn = regionCategoryIsOn;
		foreach (RegionCategory regionCategory in regionCategories)
		{
			_regionCategoryDataList.Add(regionCategory);
		}
		ClearRegionQuestCache();
		foreach (int key in GameDataCenter.PlayerData.quest.currentQuests.keys)
		{
			CfgQuest cfgQuest = TableCenter.quest.Get(key);
			if (cfgQuest.TargetRegion > 0)
			{
				if (!_regionQuestMap.TryGetValue(cfgQuest.TargetRegion, out var value))
				{
					value = GetHashSetFromPool();
					_regionQuestMap.Add(cfgQuest.TargetRegion, value);
				}
				int item = key;
				if (TableCenter.quest.child2ParentMap.TryGetValue(key, out var value2))
				{
					item = value2;
				}
				value.Add(item);
			}
		}
		_defaultSelectRegionCid = regionCategories.get_Item(0).regions.get_Item(0).Id;
		bool flag = false;
		foreach (RegionCategory regionCategory2 in regionCategories)
		{
			foreach (CfgRegionInstance region in regionCategory2.regions)
			{
				if (region.Id == selectedRegionCid)
				{
					_defaultSelectRegionCid = region.Id;
					flag = true;
					break;
				}
			}
			if (flag)
			{
				break;
			}
		}
		_regionCategoryList.RefillCells(regionCategories.Count);
	}

	private HashSet<int> GetHashSetFromPool()
	{
		if (_hashSetPool.Count > 0)
		{
			return _hashSetPool.Pop();
		}
		return new HashSet<int>();
	}

	private void PutHashSet(HashSet<int> set)
	{
		set.Clear();
		_hashSetPool.Push(set);
	}

	private void ClearRegionQuestCache()
	{
		foreach (KeyValuePair<int, HashSet<int>> item in _regionQuestMap)
		{
			PutHashSet(item.Value);
		}
		_regionQuestMap.Clear();
	}

	private void OnRegionCategoryRefresh(UIN_MapRegionCategory cell, int index)
	{
		cell.Show(_regionCategoryDataList.get_Item(index), _regionItemPool, _defaultSelectRegionCid, _regionQuestMap, OnRegionItemSelected, _regionCategoryIsOn);
	}

	private void OnRegionItemSelected(UIN_MapRegionItem regionItem)
	{
		if (_selectedRegionItem != null && _selectedRegionItem != regionItem)
		{
			_selectedRegionItem.isOn = false;
		}
		_selectedRegionItem = regionItem;
		onRegionItemSelected(regionItem.regionCid);
	}

	private void OnClickBtnWorldPanel()
	{
		onClickBtnWorldPanel?.Invoke();
	}
}
