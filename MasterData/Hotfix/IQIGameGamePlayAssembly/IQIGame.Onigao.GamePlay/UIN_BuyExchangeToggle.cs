using System;
using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.Client;
using NetProtocol.POD;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_BuyExchangeToggle : UIBaseNode
{
	protected class UIB_UIN_BuyExchangeToggle
	{
		public ExButton button { get; protected set; }

		public GameObject commonItem { get; protected set; }

		public ExText textItemName { get; protected set; }

		public ExText text { get; protected set; }

		public ExButton button_Add { get; protected set; }

		public ExText text_Cost { get; protected set; }

		public ExText textCount { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButton>("button", out var value);
			button = value;
			__binding.TryGetVariableValue<GameObject>("commonItem", out var value2);
			commonItem = value2;
			__binding.TryGetVariableValue<ExText>("textItemName", out var value3);
			textItemName = value3;
			__binding.TryGetVariableValue<ExText>("text", out var value4);
			text = value4;
			__binding.TryGetVariableValue<ExButton>("button_Add", out var value5);
			button_Add = value5;
			__binding.TryGetVariableValue<ExText>("text_Cost", out var value6);
			text_Cost = value6;
			__binding.TryGetVariableValue<ExText>("textCount", out var value7);
			textCount = value7;
		}
	}

	private BuyExchangeData _buyExchangeData;

	private UIN_OneItem _uiItem;

	private int _useNum = 1;

	private int _haveNum;

	private int _useLimitNum;

	private Action<int> _onUseItemNumChange;

	private Action _onExchangeResult;

	protected UIB_UIN_BuyExchangeToggle ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_BuyExchangeToggle();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_uiItem = InitChildNode<UIN_OneItem>(ui.commonItem, showFollowParent: true);
	}

	protected override void OnShow()
	{
		RefreshUI();
	}

	protected override void OnHide()
	{
		_onUseItemNumChange = null;
		_onExchangeResult = null;
	}

	protected override void AddUGUIListener()
	{
		ui.button.onClick.AddListener(OnClickButton);
		ui.button_Add.onClick.AddListener(OnClickAddButton);
	}

	protected override void AddMsgListeners()
	{
		uiMsgDispatcher.AddListener(MsgEventType.UpdateExChangeEvent, OnExchangeRecordsChanged);
	}

	protected override void OnDispose()
	{
	}

	public void Show(BuyExchangeData buyExchangeData, Action onExchangeResult, Action<int> onUseItemNumChange = null)
	{
		_buyExchangeData = buyExchangeData;
		_onExchangeResult = onExchangeResult;
		_onUseItemNumChange = onUseItemNumChange;
		SetUseItemDefault();
		Show();
	}

	public void SetUseItemDefault()
	{
		if (_buyExchangeData.buyExchangeType == BuyExchangeConstant.BuyExchangeType.UseItem)
		{
			_useNum = 1;
			_haveNum = Singleton<ItemModule>.Instance.GetNum(_buyExchangeData.targetID);
			CfgItem cfgItem = TableCenter.item.Get(_buyExchangeData.targetID);
			_useLimitNum = cfgItem.BatchUseLimit;
			RefreshUseItem();
		}
	}

	private void RefreshUI()
	{
		if (_buyExchangeData.buyExchangeType == BuyExchangeConstant.BuyExchangeType.ByExchange)
		{
			RefreshExchange();
		}
		else if (_buyExchangeData.buyExchangeType == BuyExchangeConstant.BuyExchangeType.UseItem)
		{
			RefreshUseItem();
		}
	}

	private void OnExchangeRecordsChanged()
	{
		if (_buyExchangeData != null && _buyExchangeData.buyExchangeType == BuyExchangeConstant.BuyExchangeType.ByExchange)
		{
			RefreshExchange();
		}
	}

	private void RefreshExchange()
	{
		ExchangeStruct exchangeInfo = Singleton<ExchangeModule>.Instance.GetExchangeInfo(_buyExchangeData.targetID);
		IReadOnlyList<int> cost = exchangeInfo.GetCost();
		int num = cost.get_Item(0);
		int cost2 = cost.get_Item(1);
		int num2 = Singleton<ItemModule>.Instance.GetNum(num);
		_uiItem.Show(num, 0);
		ui.textCount.text = APIUIBuyExchangePanel.ExchangeCost(num2, cost2);
		ui.text.text = APIUIBuyExchangePanel.ExchangeCount(exchangeInfo.haveExchangCount, exchangeInfo.cfg.Limit);
		ui.textItemName.text = TableCenter.item.Get(cost.get_Item(0)).Name;
	}

	private void RefreshUseItem()
	{
		CfgItem cfgItem = TableCenter.item.Get(_buyExchangeData.targetID);
		_uiItem.Show(_buyExchangeData.targetID, _haveNum);
		ui.text_Cost.text = _useNum.ToString();
		ui.textCount.text = _haveNum.ToString();
		ui.text.text = APIUIBuyExchangePanel.RemainingItemsCount(_haveNum);
		ui.textItemName.text = cfgItem.Name;
	}

	private void OnClickAddButton()
	{
		if (_buyExchangeData.buyExchangeType == BuyExchangeConstant.BuyExchangeType.UseItem && _haveNum > _useNum && _useNum < _useLimitNum)
		{
			_useNum++;
			RefreshUseItem();
			_onUseItemNumChange?.Invoke(_useNum);
		}
	}

	private void OnClickButton()
	{
		if (_buyExchangeData.buyExchangeType == BuyExchangeConstant.BuyExchangeType.ByExchange)
		{
			if (!Singleton<ExchangeModule>.Instance.GetExchangeInfo(_buyExchangeData.targetID).CanExchangeAndShowNotice())
			{
				return;
			}
			Singleton<ItemModule>.Instance.GetNum(4);
			if (_buyExchangeData.IsReachStoragelimit(1))
			{
				NoticeModule.ShowNotice(20133, () =>
				{
					ExchangeItem(_buyExchangeData.targetID, 1).Forget();
				});
			}
			else
			{
				ExchangeItem(_buyExchangeData.targetID, 1).Forget();
			}
		}
		else
		{
			if (_buyExchangeData.buyExchangeType != BuyExchangeConstant.BuyExchangeType.UseItem)
			{
				return;
			}
			if (Singleton<ItemModule>.Instance.GetNum(_buyExchangeData.targetID) < _useNum)
			{
				CfgItem cfgItem = TableCenter.item.Get(_buyExchangeData.targetID);
				NoticeModule.ShowNoticeNoCall(20010, cfgItem.Name);
				return;
			}
			ItemData item = Singleton<ItemModule>.Instance.GetItemOneByCid(_buyExchangeData.targetID);
			if (item == null)
			{
				return;
			}
			if (_buyExchangeData.IsReachStoragelimit(_useNum))
			{
				NoticeModule.ShowNotice(20133, () =>
				{
					SendChooseGift(item, _useNum).Forget();
				});
			}
			else
			{
				SendChooseGift(item, _useNum).Forget();
			}
		}
	}

	private async UniTaskVoid ExchangeItem(int cid, int count)
	{
		CNetItem.ExchangeResultData exchangeResultData = await ItemModule.NetCore.CS_exchange(cid, count);
		if (exchangeResultData.IsSuccess)
		{
			GameDataCenter.PlayerData.exchangeRecords = exchangeResultData.exchangeRecords;
			NoticeModule.ShowUIItemGet(exchangeResultData.showItems);
			_onExchangeResult?.Invoke();
		}
	}

	private async UniTaskVoid SendChooseGift(ItemData itemData, int useNum)
	{
		ItemUseResult itemUseResult = await Singleton<ItemModule>.Instance.UseItemAsync(new UseItemRequestPOD
		{
			itemId = itemData.id,
			itemCid = itemData.cid,
			num = useNum
		});
		if (itemUseResult.IsSuccess)
		{
			Singleton<ItemModule>.Instance.UpItemCdInfo(itemUseResult.Response.result.itemCdInfo);
			NoticeModule.ShowUIItemGet(itemUseResult.Response.result.addItems);
			_onExchangeResult?.Invoke();
		}
	}
}
