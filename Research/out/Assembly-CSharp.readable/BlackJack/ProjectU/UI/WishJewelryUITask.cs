using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class WishJewelryUITask(string p1) : UITask(typeof(WishJewelryUITask).Name)
{
	protected enum PipeLineStateMaskType
	{
		ChangePool
	}

	private static string ParamKey_ActivityId = "ActivityId";

	private WishJewelryUIController m_mainCtrl;

	private WishJewelryRewardPreviewPanelUIController m_rewardPreviewPanelCtrl;

	private WishJewelryRewardRecordUIController m_rewardRecordPanelCtrl;

	private int m_activityId;

	private ConfigDataWishJewelryOperationalInfo m_config;

	private int m_poolId;

	private int m_unlockPoolCount;

	private List<int> m_poolIdList = new List<int>();

	private List<int> m_rewardIdList = new List<int>();

	private List<int> m_coreRewardIdList = new List<int>();

	private bool m_isDrawSingle;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[3]
	{
		new LayerDesc
		{
			m_layerName = "WishJewelryUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/TaiXuanLanRuiPrefab_ABS/TaiXuanLanRuiUIPrefab.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "WishJewelryRewardPreviewUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/TaiXuanLanRuiPrefab_ABS/TaiXuanLanRuiRewardPanelUIPrefab.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "WishJewelryRewardRecordUILayer",
			m_layerResPath = ConstDefine.m_activityCatDiceRecordUIResPath,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[3]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "WishJewelryUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.WishJewelryUIController"),
			m_ctrlName = "WishJewelryUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "WishJewelryRewardPreviewUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.WishJewelryRewardPreviewPanelUIController"),
			m_ctrlName = "WishJewelryRewardPreviewPanelUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "WishJewelryRewardRecordUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.WishJewelryRewardRecordUIController"),
			m_ctrlName = "WishJewelryRewardRecordUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static WishJewelryUITask StartUITask(UIIntent p1, int p2 = 0)
	{
		if (!WishJewelryUIUtil.IsFuncOpen(p1: true, p2))
		{
			return null;
		}
		if (p2 == 0)
		{
			p2 = GameStaticVar.gamePlayer._0024zZD(OperationalActivityType.OperationalActivityType_SelectWishJewelry)._0024eke();
		}
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(WishJewelryUITask).Name);
		uIIntentReturnable.SetParam(ParamKey_ActivityId, p2);
		WishJewelryUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable, p2: true) as WishJewelryUITask;
		if (obj == null)
		{
			Debug.LogError("start WishJewelryUITask failed.");
		}
		return obj;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		RegisterNetEvent();
		InitPipeLineCtx(p1);
		if (!CheckActivityCanShow())
		{
			CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
			{
				ReturnPrevUITask();
				CommonUITask.Instance.HideFadeOutLoadingFadeIn();
			}, FadeStyle.Black, 0f);
			return false;
		}
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		if (!CheckActivityCanShow())
		{
			CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
			{
				ReturnPrevUITask();
				CommonUITask.Instance.HideFadeOutLoadingFadeIn();
			}, FadeStyle.Black, 0f);
			return false;
		}
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		return base.OnNewIntent(p1, p2);
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", null);
			m_mainCtrl.SetButtonClickListener("m_descButton", null);
			m_mainCtrl.SetButtonClickListener("m_recordButton", null);
			m_mainCtrl.SetButtonClickListener("m_changeSelectJewelryButton", null);
			m_mainCtrl.SetButtonClickListener("m_selectJewelryButton", null);
			m_mainCtrl.SetButtonClickListener("m_drawOneButton", null);
			m_mainCtrl.SetButtonClickListener("m_drawTenButton", null);
			m_mainCtrl.SetButtonClickListener("m_poolDescButton", null);
			m_mainCtrl.SetButtonClickListener("m_currencyButton", null);
			m_mainCtrl.SetButtonClickListener("m_currencyButton2", null);
			m_mainCtrl.SetButtonClickListener("m_currencyAddButton", null);
			m_mainCtrl.SetButtonClickListener("m_giftStoreButton", null);
			m_mainCtrl.SetButtonClickListener("m_summonGiftButton", null);
			m_mainCtrl.EventOnRewardItemClick -= OnRewardItemClick;
			m_mainCtrl.EventOnPoolTabItemClick -= OnPoolTabItemClick;
		}
		if (m_rewardPreviewPanelCtrl != null)
		{
			m_rewardPreviewPanelCtrl.SetButtonClickListener("m_backButton", null);
			m_rewardPreviewPanelCtrl.SetButtonClickListener("m_backBGButton", null);
			m_rewardPreviewPanelCtrl.EventOnRewardItemClick -= OnRewardItemClick;
		}
		if (m_rewardRecordPanelCtrl != null)
		{
			m_rewardRecordPanelCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_rewardRecordPanelCtrl.SetButtonClickListener("m_backBGButton", OnBackButtonClick);
		}
		UnRegisterNetEvent();
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as WishJewelryUIController;
		}
		if (m_uiCtrlArray.Length > 1)
		{
			m_rewardPreviewPanelCtrl = m_uiCtrlArray[1] as WishJewelryRewardPreviewPanelUIController;
		}
		if (m_uiCtrlArray.Length > 2)
		{
			m_rewardRecordPanelCtrl = m_uiCtrlArray[2] as WishJewelryRewardRecordUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_descButton", OnDescButtonClick);
			m_mainCtrl.SetButtonClickListener("m_recordButton", OnRewardRecordButtonClick);
			m_mainCtrl.SetButtonClickListener("m_changeSelectJewelryButton", OnChangeSelectJewelryButtonClick);
			m_mainCtrl.SetButtonClickListener("m_selectJewelryButton", OnSelectJewelryButtonClick);
			m_mainCtrl.SetButtonClickListener("m_drawOneButton", OnDrawOneButtonClick);
			m_mainCtrl.SetButtonClickListener("m_drawTenButton", OnDrawTenButtonClick);
			m_mainCtrl.SetButtonClickListener("m_poolDescButton", OnPoolDescButtonClick);
			m_mainCtrl.SetButtonClickListener("m_currencyButton", OnCrystalButtonClick);
			m_mainCtrl.SetButtonClickListener("m_currencyButton2", OnCurrencyButtonClick);
			m_mainCtrl.SetButtonClickListener("m_currencyAddButton", OnCrystalAddButtonClick);
			m_mainCtrl.SetButtonClickListener("m_giftStoreButton", OnGiftStoreButtonClick);
			m_mainCtrl.SetButtonClickListener("m_summonGiftButton", OnSummonGiftButtonClick);
			m_mainCtrl.EventOnRewardItemClick += OnRewardItemClick;
			m_mainCtrl.EventOnPoolTabItemClick += OnPoolTabItemClick;
		}
		if (m_rewardPreviewPanelCtrl != null)
		{
			m_rewardPreviewPanelCtrl.SetButtonClickListener("m_backButton", OnPreviewPanelCloseButtonClick);
			m_rewardPreviewPanelCtrl.SetButtonClickListener("m_backBGButton", OnPreviewPanelCloseButtonClick);
			m_rewardPreviewPanelCtrl.EventOnRewardItemClick += OnRewardItemClick;
		}
		if (m_rewardRecordPanelCtrl != null)
		{
			m_rewardRecordPanelCtrl.SetButtonClickListener("m_backButton", OnRecordPanelCloseButtonClick);
			m_rewardRecordPanelCtrl.SetButtonClickListener("m_backBGButton", OnRecordPanelCloseButtonClick);
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_config = GameStaticVar.gamePlayer._0024Iee(m_activityId);
			m_poolIdList.Clear();
			m_poolIdList.AddRange(m_config.PoolIds);
			m_poolId = m_poolIdList.get_Item(0);
			EnablePipelineStateMask(PipeLineStateMaskType.ChangePool);
		}
		if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.ChangePool))
		{
			m_rewardIdList.Clear();
			m_coreRewardIdList.Clear();
			ConfigDataWishJewelryPoolInfo configDataWishJewelryPoolInfo = ConfigDataLoader.Instance.GetConfigDataWishJewelryPoolInfo(m_poolId);
			ConfigDataWishJewelryGroupInfo configDataWishJewelryGroupInfo = ConfigDataLoader.Instance.GetConfigDataWishJewelryGroupInfo(configDataWishJewelryPoolInfo.CoreGroupID);
			m_rewardIdList.AddRange(configDataWishJewelryGroupInfo.Items);
			m_coreRewardIdList.AddRange(configDataWishJewelryGroupInfo.Items);
			m_rewardIdList.Sort(WishJewelryUIUtil.CompareRewardId);
		}
		m_unlockPoolCount = 0;
		foreach (int poolId in m_config.PoolIds)
		{
			if (GameStaticVar.gamePlayer._0024jee(m_activityId, poolId))
			{
				m_unlockPoolCount++;
			}
		}
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_mainCtrl.InitPanel(m_activityId, m_poolIdList);
		}
		m_mainCtrl.UpdatePanel(m_activityId, m_poolId, m_rewardIdList, m_unlockPoolCount, m_config.PoolIds.Count);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
	}

	protected override void PostUpdateView()
	{
		WishJewelryUIUtil.AddPoolIdRead(m_activityId, m_poolId);
	}

	protected override void OnTick()
	{
		base.OnTick();
		if (m_currPipeLineCtx.m_isRuning || !IsUIInputEnable || CheckActivityCanShow())
		{
			return;
		}
		EnableUIInput(p1: false, p2: true);
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			UIManager.Instance.FindUITaskWithName(typeof(WishJewelrySelectUITask).Name)?.Pause();
			EnableUIInput(p1: true, p2: true);
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess p1, bool p2) =>
			{
				ReturnPrevUITask();
				Pause();
				CommonUITask.Instance.HideFadeOutLoadingFadeIn();
			});
		});
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		Debug.Log("WishJewelryUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			ReturnPrevUITask();
			Pause();
		});
	}

	private void OnDescButtonClick(UIControllerBase p1)
	{
		Debug.Log("WishJewelryUITask.OnDescButtonClick");
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_SelectWishJewelry);
	}

	private void OnSelectJewelryButtonClick(UIControllerBase p1)
	{
		Debug.Log("WishJewelryUITask.OnSelectJewelryButtonClick");
		if (!WishJewelryUIUtil.CanSelectJewelry(m_poolId))
		{
			TipWindowUITask.ShowTipWindow(15205, TipWindowUITask.TipType.Normal);
		}
		else
		{
			WishJewelrySelectUITask.StartUITask(m_currIntent, m_poolId, m_activityId);
		}
	}

	private void OnChangeSelectJewelryButtonClick(UIControllerBase p1)
	{
		Debug.Log("WishJewelryUITask.OnChangeSelectJewelryButtonClick");
		if (WishJewelryUIUtil.HasSelectJewelry(m_poolId))
		{
			if (!WishJewelryUIUtil.CanSelectJewelry(m_poolId))
			{
				TipWindowUITask.ShowTipWindow(15205, TipWindowUITask.TipType.Normal);
			}
			else
			{
				WishJewelrySelectUITask.StartUITask(m_currIntent, m_poolId, m_activityId);
			}
		}
	}

	private void OnRewardRecordButtonClick(UIControllerBase p1)
	{
		Debug.Log("WishJewelryUITask.OnRewardRecordButtonClick");
		if (m_layerArray[2] != null && m_layerArray[2].State != SceneLayerBase.LayerState.InStack)
		{
			SceneManager.Instance.PushLayer(m_layerArray[2]);
		}
		m_rewardRecordPanelCtrl.UpdatePanel(m_poolId);
		PlayUIProcess(m_rewardRecordPanelCtrl.GetShowOrCloseUIProcess(p1: true));
	}

	private void OnPoolDescButtonClick(UIControllerBase p1)
	{
		Debug.Log("WishJewelryUITask.OnPoolDescButtonClick");
		if (m_layerArray[1] != null && m_layerArray[1].State != SceneLayerBase.LayerState.InStack)
		{
			SceneManager.Instance.PushLayer(m_layerArray[1]);
		}
		m_rewardPreviewPanelCtrl.UpdatePanel(m_activityId);
		PlayUIProcess(m_rewardPreviewPanelCtrl.GetShowOrCloseUIProcess(p1: true));
	}

	private void OnPoolTabItemClick(int p1)
	{
		Debug.Log("WishJewelryUITask.OnPoolTabItemClick");
		if (GameStaticVar.gamePlayer._0024jee(m_activityId, p1) && p1 != m_poolId)
		{
			EnablePipelineStateMask(PipeLineStateMaskType.ChangePool);
			m_poolId = p1;
			StartUpdatePipeLine();
		}
	}

	private void OnRewardItemClick(GameObject p1, int p2)
	{
		Debug.Log("WishJewelryUITask.OnRewardItemClick");
		ConfigDataWishJewelryItemInfo configDataWishJewelryItemInfo = ConfigDataLoader.Instance.GetConfigDataWishJewelryItemInfo(p2);
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataWishJewelryItemInfo.Items.get_Item(0).ItemId);
		CommonUITask.Instance.ShowItemDescView(configDataItemInfo.ItemType, configDataItemInfo.ID, p1);
	}

	private void OnDrawOneButtonClick(UIControllerBase p1)
	{
		Debug.Log("WishJewelryUITask.OnDrawOneButtonClick");
		m_isDrawSingle = true;
		DrawCard();
	}

	private void OnDrawTenButtonClick(UIControllerBase p1)
	{
		Debug.Log("WishJewelryUITask.OnDrawTenButtonClick");
		m_isDrawSingle = false;
		DrawCard();
	}

	private void OnGiftStoreButtonClick(UIControllerBase p1)
	{
		Debug.Log("WishJewelryUITask.OnGiftStoreButtonClick");
		JumpToGiftStore();
	}

	private void OnSummonGiftButtonClick(UIControllerBase p1)
	{
		Debug.Log("WishJewelryUITask.OnSummonGiftButtonClick");
		ILBSelectWishJewelryOperationalActivityBase activity = WishJewelryUIUtil.GetActivity(m_activityId);
		if (activity == null)
		{
			TipWindowUITask.ShowTipWindow(6907, TipWindowUITask.TipType.Normal);
			return;
		}
		if (!WishJewelryUIUtil.CanClaimGiftItems(m_activityId))
		{
			m_mainCtrl.RefreshSummonGiftGroup(m_activityId);
			return;
		}
		WishJewelryClaimGiftItemsNetTask wishJewelryClaimGiftItemsNetTask = new WishJewelryClaimGiftItemsNetTask(activity._0024Eke());
		wishJewelryClaimGiftItemsNetTask.EventOnStop += (Task task) =>
		{
			if (task is WishJewelryClaimGiftItemsNetTask wishJewelryClaimGiftItemsNetTask2)
			{
				if (wishJewelryClaimGiftItemsNetTask2.IsNetworkError || wishJewelryClaimGiftItemsNetTask2.Result != 0)
				{
					TipWindowUITask.ShowTipWindow(wishJewelryClaimGiftItemsNetTask2.Result, TipWindowUITask.TipType.Normal);
				}
				else
				{
					List<BagItem> list = wishJewelryClaimGiftItemsNetTask2.Rewards ?? new List<BagItem>();
					if (list.Count == 0)
					{
						StartUpdatePipeLine();
					}
					else
					{
						ShowRewardUITask.StartUITask(list, p2: false, () =>
						{
							StartUpdatePipeLine();
						}, p4: true, p5: false);
					}
				}
			}
		};
		wishJewelryClaimGiftItemsNetTask.Start();
	}

	private void OnCrystalButtonClick(UIControllerBase p1)
	{
		Debug.Log("WishJewelryUITask.OnCrystalButtonClick");
		ConfigDataWishJewelryOperationalInfo configDataWishJewelryOperationalInfo = GameStaticVar.gamePlayer._0024Iee(m_activityId);
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataWishJewelryOperationalInfo.SingleExtConsumeItems.get_Item(0).ItemId);
		ItemGetApproachUITask.StartUITask(configDataItemInfo.ItemType, configDataItemInfo.ID, m_currIntent);
	}

	private void OnCurrencyButtonClick(UIControllerBase p1)
	{
		Debug.Log("WishJewelryUITask.OnCurrencyButtonClick");
		ConfigDataWishJewelryPoolInfo configDataWishJewelryPoolInfo = ConfigDataLoader.Instance.GetConfigDataWishJewelryPoolInfo(m_poolId);
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataWishJewelryPoolInfo.SingleConsumeItems.get_Item(0).ItemId);
		ItemGetApproachUITask.StartFromCurrency(configDataItemInfo.ItemType, configDataItemInfo.ID, m_currIntent);
	}

	private void OnCrystalAddButtonClick(UIControllerBase p1)
	{
		Debug.Log("WishJewelryUITask.OnCrystalButtonClick");
		ConfigDataWishJewelryOperationalInfo configDataWishJewelryOperationalInfo = GameStaticVar.gamePlayer._0024Iee(m_activityId);
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataWishJewelryOperationalInfo.SingleExtConsumeItems.get_Item(0).ItemId);
		ItemGetApproachUITask.StartFromCurrency(configDataItemInfo.ItemType, configDataItemInfo.ID, m_currIntent);
	}

	private void OnPreviewPanelCloseButtonClick(UIControllerBase p1)
	{
		Debug.Log("WishJewelryUITask.OnPreviewPanelCloseButtonClick");
		PlayUIProcess(m_rewardPreviewPanelCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			if (m_layerArray[1] != null && m_layerArray[1].State == SceneLayerBase.LayerState.InStack)
			{
				SceneManager.Instance.PopLayer(m_layerArray[1]);
			}
		});
	}

	private void OnRecordPanelCloseButtonClick(UIControllerBase p1)
	{
		Debug.Log("WishJewelryUITask.OnRecordPanelCloseButtonClick");
		PlayUIProcess(m_rewardRecordPanelCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			if (m_layerArray[2] != null && m_layerArray[2].State == SceneLayerBase.LayerState.InStack)
			{
				SceneManager.Instance.PopLayer(m_layerArray[2]);
			}
		});
	}

	private void OnItemChange()
	{
		if (m_mainCtrl != null && State == TaskState.Running && !m_currPipeLineCtx.m_isRuning)
		{
			m_mainCtrl.RefreshCurrency(m_activityId, m_poolId);
		}
	}

	private bool CheckActivityCanShow()
	{
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(m_activityId);
		int num;
		if (activityInfo != null)
		{
			num = (activityInfo._0024kke(GameStaticVar.playerContext.GetCurrServerTime()) ? 1 : 0);
			if (num != 0)
			{
				goto IL_0030;
			}
		}
		else
		{
			num = 0;
		}
		TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_UnchartedActivityEnded);
		goto IL_0030;
		IL_0030:
		return (byte)num != 0;
	}

	private void DoDrawCard()
	{
		WishJewelryPoolInfo poolInfo = WishJewelryUIUtil.GetPoolInfo(m_poolId);
		List<int> selectedItems = new List<int>(poolInfo.SelectedCoreItemIds);
		WishJewelryDrawNetTask wishJewelryDrawNetTask = new WishJewelryDrawNetTask(m_activityId, m_poolId, m_isDrawSingle);
		wishJewelryDrawNetTask.EventOnStop += (Task p1) =>
		{
			WishJewelryDrawNetTask drawTask = p1 as WishJewelryDrawNetTask;
			if (drawTask != null)
			{
				if (drawTask.IsNetworkError || drawTask.Result != 0)
				{
					TipWindowUITask.ShowTipWindow(drawTask.Result, TipWindowUITask.TipType.Normal);
				}
				else
				{
					EnableUIInput(p1: false, p2: false);
					ShowGetAni(m_isDrawSingle ? 1 : 5, selectedItems, drawTask.GotItems, () =>
					{
						EnableUIInput(p1: true, p2: true);
						ShowRewardUITask.StartUITask(drawTask.Rewards, p2: false, () =>
						{
							StartUpdatePipeLine();
						}, p4: true, p5: false);
					});
					m_mainCtrl.RefreshCurrency(m_activityId, m_poolId);
				}
			}
		};
		wishJewelryDrawNetTask.Start();
	}

	private void DrawCard()
	{
		ItemInfo itemInfo = ConfigDataLoader.Instance.GetConfigDataWishJewelryPoolInfo(m_poolId).SingleConsumeItems.get_Item(0);
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(itemInfo.ItemId);
		int p = 0;
		int p2 = 0;
		int p3 = 0;
		List<ItemInfo> selectNeedConsumeItems = WishJewelryUIUtil.GetSelectNeedConsumeItems(m_activityId, m_poolId, m_isDrawSingle, out p2, out p3);
		int num = (m_isDrawSingle ? 1 : 5);
		int extraDrawRemainTime = WishJewelryUIUtil.GetExtraDrawRemainTime(m_activityId);
		if (GameStaticVar.gamePlayer._0024Kee(m_activityId, m_poolId, m_isDrawSingle, out p))
		{
			if (p3 > 0)
			{
				ItemInfo itemInfo2 = selectNeedConsumeItems.Find((ItemInfo itemInfo3) => itemInfo3.ItemId == 2);
				MessageBox.Show(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_WishJewelryBuyDrawItemTip2), configDataItemInfo.ItemName, itemInfo2?.Count ?? 0, p3, extraDrawRemainTime), DoDrawCard, null);
			}
			else
			{
				DoDrawCard();
			}
		}
		else if (p == 15202)
		{
			if (p3 < extraDrawRemainTime && p2 - p3 + extraDrawRemainTime >= num)
			{
				int num2 = num - p2 + p3;
				int num3 = num2 * (GameStaticVar.gamePlayer._0024Iee(m_activityId).SingleExtConsumeItems.Find((ItemInfo itemInfo3) => itemInfo3.ItemId == 2)?.Count ?? 0);
				MessageBox.Show(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_WishJewelryBuyDrawItemLackCrystalTip2), num3, num2, configDataItemInfo.ItemName, extraDrawRemainTime), () =>
				{
					WindowJump.JumpToStore(StoreId.StoreId_Recharge, 0, m_currIntent);
				}, null);
			}
			else
			{
				MessageBox.Show(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_WishJewelryBuyDrawItemFromGiftStoreTip2), configDataItemInfo.ItemName, extraDrawRemainTime), JumpToGiftStore, null);
			}
		}
		else
		{
			TipWindowUITask.ShowTipWindow(p, TipWindowUITask.TipType.Normal);
		}
	}

	private void JumpToGiftStore()
	{
		Debug.Log("WishJewelryUITask.JumpToGiftStore ");
		ConfigDataWishJewelryPoolInfo configDataWishJewelryPoolInfo = ConfigDataLoader.Instance.GetConfigDataWishJewelryPoolInfo(m_poolId);
		ItemInfo drawItemInfo = configDataWishJewelryPoolInfo.SingleConsumeItems.get_Item(0);
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			StoreUITask.StartUITask(StoreId.StoreId_SpGift, -1 * drawItemInfo.ItemId, () =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(StoreUITask));
			}, m_currIntent);
			Pause();
		});
	}

	private void ShowGetAni(int p1, List<int> p2, List<int> p3, Action p4)
	{
		List<WishJewelryRewardItemUIController> rewardList = m_mainCtrl.GetRewardList();
		List<WishJewelryRewardItemUIController> list = new List<WishJewelryRewardItemUIController>();
		foreach (WishJewelryRewardItemUIController item in rewardList)
		{
			if (m_coreRewardIdList.Contains(item.ItemId) && !p2.Contains(item.ItemId))
			{
				list.Add(item);
			}
		}
		if (list.Count == 0)
		{
			p4?.Invoke();
		}
		m_mainCtrl.ShowGetAni(p1, list, p3, p4);
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_activityId = uIIntentCustom.GetStructParam<int>(ParamKey_ActivityId);
		}
	}

	private void RegisterNetEvent()
	{
		Singleton<EventManager>.Instance._0024wob(EventID.Bag_ItemChange, OnItemChange);
	}

	private void UnRegisterNetEvent()
	{
		Singleton<EventManager>.Instance._0024Yob(EventID.Bag_ItemChange, OnItemChange);
	}

	protected bool IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType p1)
	{
		return m_currPipeLineCtx.IsNeedUpdate((int)p1);
	}

	protected void EnablePipelineStateMask(PipeLineStateMaskType p1)
	{
		GetPipeLineCtx().AddUpdateMask((int)p1);
	}
}
