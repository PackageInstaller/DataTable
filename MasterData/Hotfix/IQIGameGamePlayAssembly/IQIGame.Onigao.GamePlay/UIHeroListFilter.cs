using System;
using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIHeroListFilter : UIInteractTaskWindow<HeroFilterData>
{
	protected class UIB_UIHeroListFilter
	{
		public ExButton btnClose { get; protected set; }

		public GameObject classItem { get; protected set; }

		public GameObject elementItem { get; protected set; }

		public ExButtonBack btnCancel { get; protected set; }

		public ExButton btnConfirm { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButton>("btnClose", out var value);
			btnClose = value;
			__binding.TryGetVariableValue<GameObject>("classItem", out var value2);
			classItem = value2;
			__binding.TryGetVariableValue<GameObject>("elementItem", out var value3);
			elementItem = value3;
			__binding.TryGetVariableValue<ExButtonBack>("btnCancel", out var value4);
			btnCancel = value4;
			__binding.TryGetVariableValue<ExButton>("btnConfirm", out var value5);
			btnConfirm = value5;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIHeroListFilter",
		layer = EUILayer.Normal
	};

	private ListScrollAdapter<UIN_CommonBaseToggle> _classList;

	private ListScrollAdapter<UIN_CommonBaseToggle> _elementList;

	private List<HeroClassType> _heroClassTypes;

	private List<HeroElementType> _heroElementTypes;

	private List<string> _heroClassNames;

	private List<string> _heroElementNames;

	private HeroFilterData _filterData;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIHeroListFilter ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIHeroListFilter();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_classList = InitListScroll<UIN_CommonBaseToggle>(ui.classItem, OnUpdateClassList);
		_classList.InitSelectDispatcher(OnClassOptionSelected);
		_elementList = InitListScroll<UIN_CommonBaseToggle>(ui.elementItem, OnUpdateElementList);
		_elementList.InitSelectDispatcher(OnElementOptionSelected);
		HeroClassType[] array = (HeroClassType[])Enum.GetValues(typeof(HeroClassType));
		HeroElementType[] array2 = (HeroElementType[])Enum.GetValues(typeof(HeroElementType));
		_heroClassTypes = new List<HeroClassType>(array.Length - 1);
		_heroClassNames = new List<string>(array.Length - 1);
		for (int i = 1; i < array.Length; i++)
		{
			_heroClassTypes.Add(array[i]);
			_heroClassNames.Add(APIUIHeroList.GetHeroClassName(array[i]));
		}
		_heroElementTypes = new List<HeroElementType>(array.Length - 1);
		_heroElementNames = new List<string>(array.Length - 1);
		for (int j = 1; j < array2.Length; j++)
		{
			_heroElementTypes.Add(array2[j]);
			_heroElementNames.Add(APIUIHeroList.GetHeroElementName(array2[j]));
		}
	}

	protected override void OnShow(UIBaseData data)
	{
		if (!(data is UD_HeroListFilter uD_HeroListFilter))
		{
			LogGame.LogError("UIHeroListFilter参数不能为空");
			return;
		}
		_filterData = uD_HeroListFilter.filterData?.CloneFromPool() ?? ClassPool<HeroFilterData>.Get();
		_classList.RefillCells(_heroClassTypes.Count, -1);
		_elementList.RefillCells(_heroElementTypes.Count, -1);
		for (int i = 0; i < _heroClassTypes.Count; i++)
		{
			HeroClassType item = _heroClassTypes.get_Item(i);
			_classList.SetSelected(i, _filterData.classTypes.Contains(item), needNotify: false);
		}
		for (int j = 0; j < _heroElementTypes.Count; j++)
		{
			HeroElementType item2 = _heroElementTypes.get_Item(j);
			_elementList.SetSelected(j, _filterData.elementTypes.Contains(item2), needNotify: false);
		}
	}

	protected override void OnHide()
	{
		ClearFilterData();
	}

	protected override void AddUGUIListener()
	{
		ui.btnClose.onClick.AddListener(Close);
		ui.btnCancel.onClick.AddListener(Close);
		ui.btnConfirm.onClick.AddListener(OnClickBtnConfirm);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	private void OnUpdateClassList(UIN_CommonBaseToggle cell, int index)
	{
		cell.SetText(_heroClassNames.get_Item(index));
	}

	private void OnUpdateElementList(UIN_CommonBaseToggle cell, int index)
	{
		cell.SetText(_heroElementNames.get_Item(index));
	}

	private void OnClassOptionSelected(int index, UIN_CommonBaseToggle toggle, bool isOn)
	{
		if (isOn)
		{
			_filterData.classTypes.Add(_heroClassTypes.get_Item(index));
		}
		else
		{
			_filterData.classTypes.Remove(_heroClassTypes.get_Item(index));
		}
	}

	private void OnElementOptionSelected(int index, UIN_CommonBaseToggle toggle, bool isOn)
	{
		if (isOn)
		{
			_filterData.elementTypes.Add(_heroElementTypes.get_Item(index));
		}
		else
		{
			_filterData.elementTypes.Remove(_heroElementTypes.get_Item(index));
		}
	}

	private void OnClickBtnConfirm()
	{
		CallTaskComplete(isOK: true, _filterData.CloneFromPool());
		ClearFilterData();
	}

	private void ClearFilterData()
	{
		if (_filterData != null)
		{
			ClassPool<HeroFilterData>.Put(_filterData);
			_filterData = null;
		}
	}
}
