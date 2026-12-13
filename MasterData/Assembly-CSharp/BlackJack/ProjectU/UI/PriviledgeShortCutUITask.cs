using System;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class PriviledgeShortCutUITask(string _1) : UITask(typeof(PriviledgeShortCutUITask).Name)
{
	private static string ParamStoreItemOnBuy = "StoreItemOnBuy";

	public PriviledgeShortCutUIControl m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "PriviledgeBuyUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefab_ABS/PriviledgeListUIPrefab.prefab"
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "PriviledgeBuyUI",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.PriviledgeShortCutUIControl"),
			m_ctrlName = "PriviledgeShortCutUIControl"
		}
	};

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static PriviledgeShortCutUITask StartTask()
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(PriviledgeShortCutUITask).Name);
		return UIManager.Instance.StartUITask(uIIntentCustom) as PriviledgeShortCutUITask;
	}

	protected override void UpdateView()
	{
		m_mainCtrl.Show();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as PriviledgeShortCutUIControl;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.OnBuyConfirm = OnBuyRet;
			m_mainCtrl.SetButtonClickListener("m_closeButton", OnCloseUI);
		}
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		RegisterEvent();
		return base.OnResume(_1, _1);
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		RegisterEvent();
		return base.OnStart(_1, _1);
	}

	protected override void OnStop()
	{
		UnRegisterEvent();
		base.OnStop();
	}

	protected override void OnPause()
	{
		UnRegisterEvent();
		base.OnPause();
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
	}

	public void RegisterEvent()
	{
		PlayerContext.EventOnGiftStoreBuyItemNtf -= PlayerContex_OnGiftStoreBuyNtf;
		PlayerContext.EventOnGiftStoreBuyItemNtf += PlayerContex_OnGiftStoreBuyNtf;
	}

	public void UnRegisterEvent()
	{
		PlayerContext.EventOnGiftStoreBuyItemNtf -= PlayerContex_OnGiftStoreBuyNtf;
	}

	private void PlayerContex_OnGiftStoreBuyNtf(string _1)
	{
		GameDoPay.CheckOrderReward(() =>
		{
			if (State == TaskState.Running)
			{
				m_mainCtrl.Refresh();
			}
		});
		if (State == TaskState.Running)
		{
			m_mainCtrl.Refresh();
		}
	}

	public void OnCloseUI(UIControllerBase _1)
	{
		m_mainCtrl.OnClose(Pause);
		if (WorldMapUITask.Instance != null && WorldMapUITask.Instance.State == TaskState.Running)
		{
			WorldMapUITask.Instance.m_mapCtrl.UpdatePriviledgeBtnState();
		}
	}

	public bool OnBuyRet(ConfigDataGiftStoreItemInfo _1)
	{
		if (Math.Abs(_1.Price) > 0.0001)
		{
			GameDoPay.GiftStoreBuyReq(_1, 1);
		}
		else
		{
			ConfigDataMonthCardInfo monthCardConfig = ConfigDataLoader.Instance.GetConfigDataMonthCardInfo(_1.GiftParams1);
			ItemInfo itemInfo = monthCardConfig.NeedItems.First();
			int _2 = int.MinValue;
			if (GameStaticVar.gamePlayer._0024VTD(_1.ID, out _2))
			{
				MessageBox.Show(string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_MonthCardBuyTip), itemInfo?.Count ?? 0, monthCardConfig.Name), () =>
				{
					GiftStoreItemExchangeNetTask giftStoreItemExchangeNetTask = new GiftStoreItemExchangeNetTask(_1.ID);
					giftStoreItemExchangeNetTask.EventOnStop += (Task task) =>
					{
						if (task is GiftStoreItemExchangeNetTask { Result: 0 } giftStoreItemExchangeNetTask2)
						{
							if (giftStoreItemExchangeNetTask2.RewardList != null && giftStoreItemExchangeNetTask2.RewardList.Count > 0)
							{
								ShowRewardUITask.StartUITask(giftStoreItemExchangeNetTask2.RewardList);
							}
							TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_MonthCardGetTip), monthCardConfig.Name));
							m_mainCtrl.Refresh();
						}
					};
					giftStoreItemExchangeNetTask.Start();
				}, null);
			}
			else if (_2 == 5002)
			{
				ItemGetApproachUITask.NotEnoughToPay(ItemType.ItemType_Currency, (CurrencyType)itemInfo.ItemId, m_currIntent, Pause);
			}
		}
		return true;
	}
}
