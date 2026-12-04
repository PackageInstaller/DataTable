using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.Logic;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UICommonRewardPreview : UIBaseWindow
{
	protected class UIB_UICommonRewardPreview
	{
		public ExButton button_CloseBg { get; protected set; }

		public GameObject commonItem { get; protected set; }

		public ExButton button_Close { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButton>("button_CloseBg", out var value);
			button_CloseBg = value;
			__binding.TryGetVariableValue<GameObject>("commonItem", out var value2);
			commonItem = value2;
			__binding.TryGetVariableValue<ExButton>("button_Close", out var value3);
			button_Close = value3;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UICommonRewardPreview",
		layer = EUILayer.Normal
	};

	private List<RawItemData> _showItems;

	private ListScrollAdapter<UIN_OneItem> itemList;

	private const int REWARD_ITEM_PAIR_SIZE = 2;

	public override IUICreateConfig createConfig => _createConfig;

	private UD_UICommonRewardPreview _uD_Data => _data as UD_UICommonRewardPreview;

	protected UIB_UICommonRewardPreview ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UICommonRewardPreview();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		itemList = InitListScroll<UIN_OneItem>(ui.commonItem, OnLoopItemChanged);
	}

	protected override void OnShow(UIBaseData data)
	{
		IReadOnlyList<int> rewardList = _uD_Data.rewardList;
		if (_showItems == null)
		{
			_showItems = ListPool<RawItemData>.Get();
		}
		_showItems.Clear();
		for (int i = 0; i < rewardList.Count; i += 2)
		{
			int cid = rewardList.get_Item(i);
			int num = rewardList.get_Item(i + 1);
			RawItemData item = new RawItemData(cid, num);
			_showItems.Add(item);
		}
		itemList.RefillCells(_showItems.Count);
	}

	protected override void OnHide()
	{
	}

	protected override UIBaseData OnGetLeaveData()
	{
		return UD_UICommonRewardPreview.Create(_uD_Data.rewardList);
	}

	protected override void AddUGUIListener()
	{
		ui.button_Close.onClick.AddListener(OnCloseBtnClick);
		ui.button_CloseBg.onClick.AddListener(OnCloseBtnClick);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
		if (_showItems != null)
		{
			ListPool<RawItemData>.Put(_showItems);
			_showItems = null;
		}
		itemList = null;
	}

	private void OnLoopItemChanged(UIN_OneItem cell, int index)
	{
		RawItemData rawItemData = _showItems.get_Item(index);
		cell.Show(rawItemData.cid, rawItemData.num);
	}

	private void OnCloseBtnClick()
	{
		Close();
	}
}
