using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIGachaPoolPanel : UIBaseWindow
{
	protected class UIB_UIGachaPoolPanel
	{
		public ExButton button_Close { get; protected set; }

		public GameObject gridRewardLv1 { get; protected set; }

		public GameObject gridRewardLv2 { get; protected set; }

		public GameObject gridRewardLv3 { get; protected set; }

		public GameObject gridRewardLv4 { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButton>("button_Close", out var value);
			button_Close = value;
			__binding.TryGetVariableValue<GameObject>("gridRewardLv1", out var value2);
			gridRewardLv1 = value2;
			__binding.TryGetVariableValue<GameObject>("gridRewardLv2", out var value3);
			gridRewardLv2 = value3;
			__binding.TryGetVariableValue<GameObject>("gridRewardLv3", out var value4);
			gridRewardLv3 = value4;
			__binding.TryGetVariableValue<GameObject>("gridRewardLv4", out var value5);
			gridRewardLv4 = value5;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIGachaPoolPanel",
		parentPath = "Activity",
		layer = EUILayer.Normal
	};

	public override IUICreateConfig createConfig => _createConfig;

	private Dictionary<int, ListScrollAdapter<UIN_GachaPoolPanelItem>> _tabs { get; set; }

	private Dictionary<int, List<int>> _gaChatPoolRewards { get; set; }

	private UD_GachaPoolPanel _uD_GachaPool => _data as UD_GachaPoolPanel;

	protected UIB_UIGachaPoolPanel ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIGachaPoolPanel();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_tabs = new Dictionary<int, ListScrollAdapter<UIN_GachaPoolPanelItem>>();
		_tabs.Add(1, InitListScroll<UIN_GachaPoolPanelItem>(ui.gridRewardLv1, OnTabChangedLv1));
		_tabs.Add(2, InitListScroll<UIN_GachaPoolPanelItem>(ui.gridRewardLv2, OnTabChangedLv2));
		_tabs.Add(3, InitListScroll<UIN_GachaPoolPanelItem>(ui.gridRewardLv3, OnTabChangedLv3));
		_tabs.Add(4, InitListScroll<UIN_GachaPoolPanelItem>(ui.gridRewardLv4, OnTabChangedLv4));
	}

	protected override void OnShow(UIBaseData data)
	{
		Refresh();
	}

	protected override void OnHide()
	{
	}

	protected override UIBaseData OnGetLeaveData()
	{
		return null;
	}

	protected override void AddUGUIListener()
	{
		ui.button_Close.onClick.AddListener(OnBtnCloseClick);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
		_tabs.Clear();
		ReleaseGachaPoolRewards();
	}

	public void Refresh()
	{
		RefreshGachaPoolRewards();
		foreach (int key in _gaChatPoolRewards.Keys)
		{
			int count = _gaChatPoolRewards.get_Item(key).Count;
			if (_tabs.TryGetValue(key, out var value))
			{
				value.RefillCells(count);
			}
		}
	}

	private void RefreshGachaPoolRewards()
	{
		ReleaseGachaPoolRewards();
		_gaChatPoolRewards = DictionaryPool<int, List<int>>.Get();
		if (_uD_GachaPool == null || _uD_GachaPool.gachaPoolEventCid <= 0)
		{
			return;
		}
		CfgGachaPoolEvent cfgGachaPoolEvent = TableCenter.gachaPoolEvent.Get(_uD_GachaPool.gachaPoolEventCid);
		for (int i = 0; i < cfgGachaPoolEvent.Rewards.Count; i++)
		{
			int num = cfgGachaPoolEvent.Rewards.get_Item(i);
			CfgGachaPoolReward cfgGachaPoolReward = TableCenter.gachaPoolReward.Get(num);
			if (_gaChatPoolRewards.TryGetValue(cfgGachaPoolReward.Rare, out var value))
			{
				value.Add(num);
				continue;
			}
			_gaChatPoolRewards.Add(cfgGachaPoolReward.Rare, ListPool<int>.Get());
			_gaChatPoolRewards.get_Item(cfgGachaPoolReward.Rare).Add(num);
		}
	}

	private void ReleaseGachaPoolRewards()
	{
		if (_gaChatPoolRewards == null)
		{
			return;
		}
		foreach (List<int> value in _gaChatPoolRewards.Values)
		{
			ListPool<int>.Put(value);
		}
		DictionaryPool<int, List<int>>.Put(_gaChatPoolRewards);
		_gaChatPoolRewards = null;
	}

	private void OnTabChangedLv1(UIN_GachaPoolPanelItem cell, int index)
	{
		int gachaPoolRewardId = _gaChatPoolRewards.get_Item(1).get_Item(index);
		cell.Show(gachaPoolRewardId);
	}

	private void OnTabChangedLv2(UIN_GachaPoolPanelItem cell, int index)
	{
		int gachaPoolRewardId = _gaChatPoolRewards.get_Item(2).get_Item(index);
		cell.Show(gachaPoolRewardId);
	}

	private void OnTabChangedLv3(UIN_GachaPoolPanelItem cell, int index)
	{
		int gachaPoolRewardId = _gaChatPoolRewards.get_Item(3).get_Item(index);
		cell.Show(gachaPoolRewardId);
	}

	private void OnTabChangedLv4(UIN_GachaPoolPanelItem cell, int index)
	{
		int gachaPoolRewardId = _gaChatPoolRewards.get_Item(4).get_Item(index);
		cell.Show(gachaPoolRewardId);
	}

	private void OnBtnCloseClick()
	{
		Close();
	}
}
