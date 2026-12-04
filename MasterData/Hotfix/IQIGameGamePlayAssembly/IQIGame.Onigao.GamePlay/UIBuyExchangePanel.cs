using System;
using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIBuyExchangePanel : UIBaseWindow
{
	protected class UIB_UIBuyExchangePanel
	{
		public ExButton button_Close { get; protected set; }

		public ExButton button_Close02 { get; protected set; }

		public ExText text_NowNum { get; protected set; }

		public ExText text_NextNum { get; protected set; }

		public GameObject buyExchange { get; protected set; }

		public GameObject next { get; protected set; }

		public ExToggleGroup buyExchangeGroup { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButton>("button_Close", out var value);
			button_Close = value;
			__binding.TryGetVariableValue<ExButton>("button_Close02", out var value2);
			button_Close02 = value2;
			__binding.TryGetVariableValue<ExText>("text_NowNum", out var value3);
			text_NowNum = value3;
			__binding.TryGetVariableValue<ExText>("text_NextNum", out var value4);
			text_NextNum = value4;
			__binding.TryGetVariableValue<GameObject>("buyExchange", out var value5);
			buyExchange = value5;
			__binding.TryGetVariableValue<GameObject>("next", out var value6);
			next = value6;
			__binding.TryGetVariableValue<ExToggleGroup>("buyExchangeGroup", out var value7);
			buyExchangeGroup = value7;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIBuyExchangePanel",
		layer = EUILayer.Normal,
		blurType = UIBlurType.All
	};

	private List<BuyExchangeData> _buyExchangeDatas = new List<BuyExchangeData>();

	private PrearrangedListAdapter<UIN_BuyExchangeToggle> _buyExchangeToggles;

	private int _selectIndex;

	private int _selectedUseCount = 1;

	private int _configItemCid;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIBuyExchangePanel ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIBuyExchangePanel();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_buyExchangeToggles = InitPrearrangedList<UIN_BuyExchangeToggle>(ui.buyExchange, OnBuyExChangeToggle);
		_buyExchangeToggles.InitSelector(new UIListSelector<UIN_BuyExchangeToggle>.SelectorData
		{
			selectedType = UnitSelectType.ByExToggle,
			maxSelectCount = 1,
			onValueChanged = OnBuyChangeSelected,
			callCheckCanSelect = CheckPetIsCanSelected
		});
	}

	protected override void OnShow(UIBaseData data)
	{
		_buyExchangeDatas.Clear();
		UD_BuyExchangePanel uD_BuyExchangePanel = data as UD_BuyExchangePanel;
		_configItemCid = uD_BuyExchangePanel.cid;
		BuyExchangeData buyExchangeData = BuyExchangeData.Create(BuyExchangeConstant.BuyExchangeType.ByExchange, uD_BuyExchangePanel.cid);
		BuyExchangeData buyExchangeData2 = BuyExchangeData.Create(BuyExchangeConstant.BuyExchangeType.UseItem, 1001);
		BuyExchangeData buyExchangeData3 = BuyExchangeData.Create(BuyExchangeConstant.BuyExchangeType.UseItem, 1002);
		_buyExchangeDatas.AddRange(new BuyExchangeData[3] { buyExchangeData, buyExchangeData2, buyExchangeData3 });
		ShowDefault();
	}

	protected override void OnHide()
	{
	}

	protected override UIBaseData OnGetLeaveData()
	{
		return UD_BuyExchangePanel.NewFromPool().Sync(_configItemCid);
	}

	protected override void AddUGUIListener()
	{
		ui.button_Close.onClick.AddListener(OnCloseBtnClick);
		ui.button_Close02.onClick.AddListener(OnCloseBtnClick);
	}

	protected override void AddMsgListeners()
	{
		uiMsgDispatcher.AddListener<ItemData, ItemChangeType>(MsgEventType.OneItemChanged, OnItemChanged);
		uiMsgDispatcher.AddListener(MsgEventType.UpdateExChangeEvent, RefreshCurrentEnergy);
	}

	protected override void OnDispose()
	{
	}

	private void OnCloseBtnClick()
	{
		Close();
	}

	private void RefreshUI()
	{
		_buyExchangeToggles.RefillCells(_buyExchangeDatas.Count, _selectIndex);
		ui.buyExchangeGroup.SetAllTogglesOff();
		RefreshCurrentEnergy();
	}

	private void ShowDefault()
	{
		_selectIndex = -1;
		_selectedUseCount = 1;
		RefreshUI();
	}

	private void OnItemChanged(ItemData itemData, ItemChangeType changeType)
	{
		if (itemData.cid == 4)
		{
			RefreshCurrentEnergy();
		}
	}

	private void OnBuyExChangeToggle(UIN_BuyExchangeToggle item, int index)
	{
		BuyExchangeData buyExchangeData = _buyExchangeDatas.get_Item(index);
		if (buyExchangeData.buyExchangeType == BuyExchangeConstant.BuyExchangeType.UseItem)
		{
			item.Show(buyExchangeData, ShowDefault, OnUseItemCallBack);
		}
		else
		{
			item.Show(buyExchangeData, ShowDefault);
		}
	}

	private void OnUseItemCallBack(int count)
	{
		_selectedUseCount = count;
		RefreshCurrentEnergy();
	}

	private void OnBuyChangeSelected(int index, UIN_BuyExchangeToggle item, bool isOn)
	{
		if (isOn)
		{
			item.SetUseItemDefault();
			_selectIndex = index;
			_selectedUseCount = 1;
			RefreshCurrentEnergy();
		}
	}

	private void RefreshCurrentEnergy()
	{
		int num = Singleton<ItemModule>.Instance.GetNum(4);
		ui.text_NowNum.text = num.ToString();
		if (_selectIndex == -1)
		{
			ui.next.SetActive(value: false);
			return;
		}
		ui.next.SetActive(value: true);
		BuyExchangeData buyExchangeData = _buyExchangeDatas.get_Item(_selectIndex);
		int val = num;
		if (buyExchangeData.TryGetAddEnergy(out var rewardID, out var rewardNum) && rewardID == 4)
		{
			val = num + rewardNum * _selectedUseCount;
		}
		int maxNum = TableCenter.item.Get(4).MaxNum;
		val = Math.Min(val, maxNum);
		ui.text_NextNum.text = val.ToString();
	}

	private bool CheckPetIsCanSelected(int index)
	{
		if (index < 0 || index >= _buyExchangeDatas.Count)
		{
			return false;
		}
		BuyExchangeData buyExchangeData = _buyExchangeDatas.get_Item(index);
		if (buyExchangeData.buyExchangeType == BuyExchangeConstant.BuyExchangeType.ByExchange)
		{
			return Singleton<ExchangeModule>.Instance.GetExchangeInfo(buyExchangeData.targetID).CanExchangeAndShowNotice();
		}
		if (buyExchangeData.buyExchangeType == BuyExchangeConstant.BuyExchangeType.UseItem && Singleton<ItemModule>.Instance.GetNum(buyExchangeData.targetID) <= 0)
		{
			CfgItem cfgItem = TableCenter.item.Get(buyExchangeData.targetID);
			NoticeModule.ShowNoticeNoCall(20010, cfgItem.Name);
			return false;
		}
		return true;
	}
}
