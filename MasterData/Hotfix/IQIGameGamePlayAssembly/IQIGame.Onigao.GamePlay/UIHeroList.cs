using System;
using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UIHeroList : UIBaseWindow
{
	protected class UIB_UIHeroList
	{
		public ExButton btn_Recycle { get; protected set; }

		public GameObject topLeftBack { get; protected set; }

		public GameObject toggleFilter { get; protected set; }

		public GameObject empty { get; protected set; }

		public ExText textEmpty { get; protected set; }

		public ExLoopVerticalScrollRect loopScrollRect { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButton>("btn_Recycle", out var value);
			btn_Recycle = value;
			__binding.TryGetVariableValue<GameObject>("topLeftBack", out var value2);
			topLeftBack = value2;
			__binding.TryGetVariableValue<GameObject>("toggleFilter", out var value3);
			toggleFilter = value3;
			__binding.TryGetVariableValue<GameObject>("empty", out var value4);
			empty = value4;
			__binding.TryGetVariableValue<ExText>("textEmpty", out var value5);
			textEmpty = value5;
			__binding.TryGetVariableValue<ExLoopVerticalScrollRect>("loopScrollRect", out var value6);
			loopScrollRect = value6;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIHeroList",
		layer = EUILayer.Normal,
		isFullScreen = true
	};

	private ListScrollAdapter<UIN_HeroListFilter> tabs;

	private LoopScrollAdapter<UIN_HeroListCell> loopCells;

	private int indexSelectedTab = -1;

	private float _initHeroScrollValue;

	private List<HeroData> dataList = new List<HeroData>();

	private int _heroClassTypeCount;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIHeroList ui { get; set; }

	protected override void BeforeInit()
	{
		ui = new UIB_UIHeroList();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		tabs = InitListScroll<UIN_HeroListFilter>(ui.toggleFilter, OnTabChanged);
		tabs.InitSelector(UnitSelectType.ByExToggle, OnTabSelected);
		loopCells = InitLoopScroll<UIN_HeroListCell>(ui.loopScrollRect, OnHeroChanged);
		ui.empty.SetActive(value: false);
		InitChildNode<UIN_TopLeftBack>(ui.topLeftBack, showFollowParent: true);
		_heroClassTypeCount = Enum.GetValues(typeof(HeroClassType)).Length;
	}

	protected override void OnShow(UIBaseData data)
	{
		if (data is UD_HeroList uD_HeroList)
		{
			indexSelectedTab = uD_HeroList.tabIndex;
			_initHeroScrollValue = uD_HeroList.scrollValue;
		}
		ViewTab();
	}

	protected override void OnHide()
	{
	}

	private void ViewTab()
	{
		int num = indexSelectedTab;
		if (num == -1)
		{
			num = 0;
		}
		tabs.RefillCells(_heroClassTypeCount, num);
	}

	private void OnTabChanged(UIN_HeroListFilter item, int index)
	{
		if (index > _heroClassTypeCount)
		{
			item.Hide();
		}
		else
		{
			item.Show(index);
		}
	}

	private void OnTabSelected(int index, UIN_HeroListFilter item, bool isOn)
	{
		if (isOn)
		{
			indexSelectedTab = index;
			ViewRightList(index);
		}
	}

	private void ViewRightList(int index)
	{
		dataList.Clear();
		Singleton<HeroModule>.Instance.GetHeros((HeroClassType)index, dataList);
		dataList.Sort(SortListFunc);
		int count = dataList.Count;
		loopCells.RefillCells(count);
		ui.empty.SetActive(count == 0);
		if (_initHeroScrollValue != -1f)
		{
			loopCells.verticalNormalizedPosition = _initHeroScrollValue;
			_initHeroScrollValue = -1f;
		}
	}

	private int SortListFunc(HeroData a, HeroData b)
	{
		if (a.isGeted != b.isGeted)
		{
			if (!a.isGeted)
			{
				return 1;
			}
			return -1;
		}
		if (a.level != b.level)
		{
			if (a.level <= b.level)
			{
				return 1;
			}
			return -1;
		}
		if (a.exp != b.exp)
		{
			if (a.exp <= b.exp)
			{
				return 1;
			}
			return -1;
		}
		if (a.star != b.star)
		{
			if (a.star <= b.star)
			{
				return 1;
			}
			return -1;
		}
		if (a.cid >= b.cid)
		{
			return 1;
		}
		return -1;
	}

	private void OnHeroChanged(UIN_HeroListCell item, int index)
	{
		HeroData data = dataList.get_Item(index);
		item.Show(data, indexSelectedTab);
	}

	protected override UIBaseData OnGetLeaveData()
	{
		UD_HeroList uD_HeroList = ClassPool<UD_HeroList>.Get();
		uD_HeroList.tabIndex = indexSelectedTab;
		uD_HeroList.scrollValue = loopCells.verticalNormalizedPosition;
		return uD_HeroList;
	}

	protected override void OnDispose()
	{
	}
}
