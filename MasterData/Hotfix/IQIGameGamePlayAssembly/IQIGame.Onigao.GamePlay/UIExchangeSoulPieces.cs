using System;
using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.Client;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIExchangeSoulPieces : UIBaseWindow
{
	protected class UIB_UIExchangeSoulPieces
	{
		public ExButtonBack btnClose { get; protected set; }

		public ExImage image_Icon { get; protected set; }

		public ExText text_Titile { get; protected set; }

		public ExButton button_01 { get; protected set; }

		public GameObject mould { get; protected set; }

		public ExImage image_Bg { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButtonBack>("btnClose", out var value);
			btnClose = value;
			__binding.TryGetVariableValue<ExImage>("image_Icon", out var value2);
			image_Icon = value2;
			__binding.TryGetVariableValue<ExText>("text_Titile", out var value3);
			text_Titile = value3;
			__binding.TryGetVariableValue<ExButton>("button_01", out var value4);
			button_01 = value4;
			__binding.TryGetVariableValue<GameObject>("mould", out var value5);
			mould = value5;
			__binding.TryGetVariableValue<ExImage>("image_Bg", out var value6);
			image_Bg = value6;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIExchangeSoulPieces",
		layer = EUILayer.Normal
	};

	private readonly List<ExchangeItemData> _exchangeItems = new List<ExchangeItemData>();

	private readonly Dictionary<int, int> _exchangeRequests = new Dictionary<int, int>();

	private ListScrollAdapter<UIN_ExchangeSoulPieces> _exchangeItemList;

	private int _rewardCid;

	private int _rewardNum;

	private bool _isExchanging;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIExchangeSoulPieces ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIExchangeSoulPieces();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_exchangeItemList = InitListScroll<UIN_ExchangeSoulPieces>(ui.mould, OnExchangeItemChanged);
	}

	protected override void OnShow(UIBaseData data)
	{
		RefreshExchangeData();
	}

	protected override void OnHide()
	{
		if (!_isExchanging)
		{
			ClearExchangeData();
		}
	}

	protected override void AddUGUIListener()
	{
		ui.btnClose.onClick.AddListener(OnBtnClose);
		ui.button_01.onClick.AddListener(OnBtnExchange);
	}

	protected override void AddMsgListeners()
	{
		uiMsgDispatcher.AddListener(MsgEventType.ItemChanged, OnItemChanged);
	}

	protected override void OnDispose()
	{
		_exchangeItemList = null;
		ClearExchangeData();
	}

	private void OnBtnClose()
	{
		Close();
	}

	private void OnBtnExchange()
	{
		if (!_isExchanging)
		{
			RefreshExchangeData();
			if (_exchangeRequests.Count != 0)
			{
				SendExchange().Forget();
			}
		}
	}

	private void OnItemChanged()
	{
		if (!_isExchanging)
		{
			RefreshExchangeData();
		}
	}

	private void OnExchangeItemChanged(UIN_ExchangeSoulPieces item, int index)
	{
		ExchangeItemData exchangeItemData = _exchangeItems.get_Item(index);
		item.Show(exchangeItemData);
	}

	private void RefreshExchangeData()
	{
		ClearExchangeData();
		Singleton<ExchangeModule>.Instance.CheckRecyclelMaterial();
		IReadOnlyList<CfgExchange> dataList = TableCenter.exchange.DataList;
		for (int i = 0; i < dataList.Count; i++)
		{
			CfgExchange cfgExchange = dataList.get_Item(i);
			if (cfgExchange.Type != 5 || !TryGetExchangeItems(cfgExchange, out var costCid, out var costNum, out var rewardCid, out var rewardNum) || !Singleton<ExchangeModule>.Instance.recycleMaterials.Contains(costCid))
			{
				continue;
			}
			int num = Singleton<ItemModule>.Instance.GetNum(costCid) / costNum;
			if (cfgExchange.Limit > 0)
			{
				int value = 0;
				GameDataCenter.PlayerData.exchangeRecords?.TryGetValue(cfgExchange.Id, out value);
				num = Math.Min(num, Math.Max(cfgExchange.Limit - value, 0));
			}
			if (num > 0)
			{
				if (_rewardCid != 0 && _rewardCid != rewardCid)
				{
					LogGame.LogError($"灵迹碎片回收配置奖励不一致，exchangeCid:{cfgExchange.Id}, rewardCid:{rewardCid}, expected:{_rewardCid}");
					continue;
				}
				_rewardCid = rewardCid;
				_rewardNum += num * rewardNum;
				_exchangeItems.Add(ExchangeItemData.Create(costCid, num * costNum));
				_exchangeRequests.Add(cfgExchange.Id, num);
			}
		}
		_exchangeItemList.RefillCells(_exchangeItems.Count);
		RefreshReward();
		ui.button_01.interactable = !_isExchanging && _exchangeRequests.Count > 0;
		if (_exchangeItems.Count == 0 && isActive)
		{
			Close();
		}
	}

	private void RefreshReward()
	{
		if (_rewardCid <= 0)
		{
			ui.text_Titile.text = "0";
			return;
		}
		CfgItem cfgItem = TableCenter.item.Get(_rewardCid);
		if (cfgItem == null)
		{
			LogGame.LogError($"灵迹碎片回收奖励道具配置不存在，itemCid:{_rewardCid}");
			ui.text_Titile.text = "0";
		}
		else
		{
			SetImageSprite(ui.image_Icon, cfgItem.Icon_fullPath);
			SetImageSprite(ui.image_Bg, APICommonItem.GetItemCellQualityIcon(cfgItem.Quality));
			ui.text_Titile.text = _rewardNum.ToString();
		}
	}

	private async UniTaskVoid SendExchange()
	{
		_isExchanging = true;
		ui.button_01.interactable = false;
		Dictionary<int, int> idCounts = new Dictionary<int, int>(_exchangeRequests);
		try
		{
			CNetItem.ExchangeBatchResultData exchangeBatchResultData = await ItemModule.NetCore.CS_exchangeBatch(idCounts);
			if (exchangeBatchResultData.IsSuccess)
			{
				if (exchangeBatchResultData.exchangeRecords != null)
				{
					Singleton<ExchangeModule>.Instance.NotifyExchangeRecords(exchangeBatchResultData.exchangeRecords);
				}
				if (isActive)
				{
					Close();
				}
				NoticeModule.ShowUIItemGet(exchangeBatchResultData.showItems);
			}
		}
		catch (Exception e)
		{
			LogGame.LogException(e);
		}
		finally
		{
			_isExchanging = false;
			if (isActive)
			{
				RefreshExchangeData();
			}
		}
	}

	private void ClearExchangeData()
	{
		_exchangeItems.Clear();
		_exchangeRequests.Clear();
		_rewardCid = 0;
		_rewardNum = 0;
	}

	private static bool TryGetExchangeItems(CfgExchange cfgExchange, out int costCid, out int costNum, out int rewardCid, out int rewardNum)
	{
		costCid = 0;
		costNum = 0;
		rewardCid = 0;
		rewardNum = 0;
		if (cfgExchange.CostItems.Count == 0 || cfgExchange.GetItems.Count == 0 || cfgExchange.CostItems.get_Item(0).Count < 2 || cfgExchange.GetItems.get_Item(0).Count < 2)
		{
			LogGame.LogError($"灵迹碎片回收配置格式错误，exchangeCid:{cfgExchange.Id}");
			return false;
		}
		costCid = cfgExchange.CostItems.get_Item(0).get_Item(0);
		costNum = cfgExchange.CostItems.get_Item(0).get_Item(1);
		rewardCid = cfgExchange.GetItems.get_Item(0).get_Item(0);
		rewardNum = cfgExchange.GetItems.get_Item(0).get_Item(1);
		if (costCid <= 0 || costNum <= 0 || rewardCid <= 0 || rewardNum <= 0)
		{
			LogGame.LogError($"灵迹碎片回收配置数值错误，exchangeCid:{cfgExchange.Id}");
			return false;
		}
		return true;
	}
}
