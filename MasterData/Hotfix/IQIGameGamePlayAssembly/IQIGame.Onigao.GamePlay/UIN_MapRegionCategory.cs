using System;
using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_MapRegionCategory : UIBaseNode
{
	protected class UIB_UIN_MapRegionCategory
	{
		public ExText textCategoryName { get; protected set; }

		public GameObject tags { get; protected set; }

		public ExToggle toggle { get; protected set; }

		public RectTransform regionItemRoot { get; protected set; }

		public ExImage categoryIcon { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExText>("textCategoryName", out var value);
			textCategoryName = value;
			__binding.TryGetVariableValue<GameObject>("tags", out var value2);
			tags = value2;
			__binding.TryGetVariableValue<ExToggle>("toggle", out var value3);
			toggle = value3;
			__binding.TryGetVariableValue<RectTransform>("regionItemRoot", out var value4);
			regionItemRoot = value4;
			__binding.TryGetVariableValue<ExImage>("categoryIcon", out var value5);
			categoryIcon = value5;
		}
	}

	private UIItemPool<UIN_MapRegionItem> _regionItemPool;

	private Action<UIN_MapRegionItem> _onRegionItemSelected;

	private Dictionary<int, bool> _regionCategoryIsOn;

	private int _categoryCid;

	private List<UIN_MapRegionItem> activeRegionItems = new List<UIN_MapRegionItem>();

	private UIN_MapRegionTagGroup _tagGroup;

	protected UIB_UIN_MapRegionCategory ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_MapRegionCategory();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_tagGroup = InitChildNode<UIN_MapRegionTagGroup>(ui.tags);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
		HideAllRegion();
		_regionItemPool = null;
		_regionCategoryIsOn = null;
	}

	protected override void AddUGUIListener()
	{
		ui.toggle.onValueChanged.AddListener(OnToggleValueChanged);
	}

	private void OnToggleValueChanged(bool isOn)
	{
		_regionCategoryIsOn.set_Item(_categoryCid, isOn);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
		_onRegionItemSelected = null;
	}

	public void Show(RegionCategory category, UIItemPool<UIN_MapRegionItem> regionItemPool, int defaultSelectRegionCid, Dictionary<int, HashSet<int>> regionQuestMap, Action<UIN_MapRegionItem> onRegionItemSelected, Dictionary<int, bool> regionCategoryIsOn)
	{
		_regionItemPool = regionItemPool;
		_onRegionItemSelected = onRegionItemSelected;
		_regionCategoryIsOn = regionCategoryIsOn;
		_categoryCid = category.categoryCid;
		CfgRegionCategory cfgRegionCategory = TableCenter.regionCategory.Get(category.categoryCid);
		ui.textCategoryName.text = cfgRegionCategory.WorldArea;
		SetImageSprite(ui.categoryIcon, cfgRegionCategory.Icon_fullPath);
		HideAllRegion();
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		for (int i = 0; i < category.regions.Count; i++)
		{
			CfgRegionInstance cfgRegion = category.regions.get_Item(i);
			UIN_MapRegionItem one = _regionItemPool.GetOne();
			one.transform.SetParent(ui.regionItemRoot, worldPositionStays: false);
			one.onSelected += OnItemSelected;
			one.Show(cfgRegion, defaultSelectRegionCid, regionQuestMap);
			activeRegionItems.Add(one);
			flag = flag || one.isPlayerIn;
			flag2 = flag2 || one.hasMainQuest;
			flag3 = flag3 || one.hasSideQuest;
		}
		_tagGroup.Show(flag, flag2, flag3);
		if (!_regionCategoryIsOn.TryGetValue(category.categoryCid, out var value))
		{
			value = true;
		}
		ui.toggle.SetIsOnWithoutNotify(value);
	}

	private void OnItemSelected(UIN_MapRegionItem regionItem)
	{
		_onRegionItemSelected?.Invoke(regionItem);
	}

	private void HideAllRegion()
	{
		foreach (UIN_MapRegionItem activeRegionItem in activeRegionItems)
		{
			activeRegionItem.transform.SetParent(ManagerCenter.UI.commonPoolRoot, worldPositionStays: false);
			_regionItemPool.HideOne(activeRegionItem);
		}
		activeRegionItems.Clear();
	}
}
