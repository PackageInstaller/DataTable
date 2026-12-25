using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public sealed class ItemGetApproachUITask(string p1) : UITask(typeof(ItemGetApproachUITask).Name)
{
	public bool ReturnToPrevAfterClose;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "ItemGetApproachUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefab_ABS/ItemGetApproachUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "ItemGetApproachUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.ItemGetApproachUIController"),
			m_ctrlName = "ItemGetApproachUIController"
		}
	};

	private ItemGetApproachUIController m_mainCtrl;

	private const string ParamKeyType = "Type";

	private const string ParamKeyId = "Id";

	private const string ParamKeyCount = "Count";

	private const string ParamKeyOnGotoGetPath = "OnGotoGetPath";

	private bool m_defultNeedCount;

	private ItemGetApproachData m_itemGetApproachData;

	private List<BagItem> m_treasureBoxListContainCurItem;

	private List<BagItem> m_tmpResultList = new List<BagItem>();

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public event Action m_jumpCallBack;

	public static void StartUITask(ItemType p1, int p2, UIIntent p3, int p4 = -1, Action p5 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p3, typeof(ItemGetApproachUITask).Name);
		uIIntentReturnable.SetParam("Type", p1);
		uIIntentReturnable.SetParam("Id", p2);
		uIIntentReturnable.SetParam("Count", p4);
		if (UIManager.Instance.StartUITask(uIIntentReturnable) is ItemGetApproachUITask itemGetApproachUITask)
		{
			itemGetApproachUITask.m_jumpCallBack = p5;
		}
	}

	public static void StartFromCurrency(ItemType p1, int p2, UIIntent p3, Action p4 = null)
	{
		if (p1 == ItemType.ItemType_Currency && p2 == 1)
		{
			if (WindowJump.JumpToStore(StoreId.StoreId_Crystal, 0, p3))
			{
				p4?.Invoke();
			}
		}
		else if (p1 == ItemType.ItemType_Currency && p2 == 2)
		{
			if (WindowJump.JumpToStore(StoreId.StoreId_Recharge, 0, p3))
			{
				p4?.Invoke();
			}
		}
		else
		{
			StartUITask(p1, p2, p3, 0, p4);
		}
	}

	public static void NotEnoughToPay(ItemType p1, CurrencyType p2, UIIntent p3, Action p4 = null)
	{
		if (p2 == CurrencyType.CurrencyType_Crystal || p2 == CurrencyType.CurrencyType_Gold)
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo((int)p2);
			MessageBox.Show(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_NotEnoughToPay), ConfigDataUtils._0024Shb(configDataItemInfo.ItemNameStrKey)), () =>
			{
				StartFromCurrency(p1, (int)p2, p3, p4);
			}, null);
		}
		else
		{
			StartUITask(p1, (int)p2, p3, 0, p4);
		}
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitDataFromUIIntent(p1);
		return base.OnStart(p1, p2);
	}

	protected override void OnStop()
	{
		m_jumpCallBack = null;
		ReturnToPrevAfterClose = false;
		base.OnStop();
	}

	private void InitDataFromUIIntent(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			ItemType structParam = uIIntentCustom.GetStructParam<ItemType>("Type");
			int structParam2 = uIIntentCustom.GetStructParam<int>("Id");
			int structParam3 = uIIntentCustom.GetStructParam<int>("Count");
			m_defultNeedCount = structParam3 < 0;
			structParam3 = ((structParam3 < 0) ? 1 : structParam3);
			m_itemGetApproachData = new ItemGetApproachData(structParam2, structParam, structParam3);
			Debug.Log($"[ItemGetApproachUITask] {m_itemGetApproachData.NeedItemType}, {m_itemGetApproachData.NeedItemId}, {m_itemGetApproachData.NeedCount}");
		}
	}

	protected override void OnPause()
	{
		m_jumpCallBack = null;
		ReturnToPrevAfterClose = false;
		base.OnPause();
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitDataFromUIIntent(p1);
		return base.OnResume(p1, p2);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		m_treasureBoxListContainCurItem = GetTreasureBoxListContainCurItem(m_itemGetApproachData.NeedItemType, m_itemGetApproachData.NeedItemId);
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return true;
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		UIUtility.SetLayerProperty(MainLayer, 100);
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	private void AutomationInitUIControllers()
	{
		m_mainCtrl = m_uiCtrlArray[0] as ItemGetApproachUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnClose += MainUIController_OnCloseCb;
			m_mainCtrl.EventOnGotoButtonClick += MainUIController_OnGotoButtonClick;
			m_mainCtrl.EventOnSweepButtonClick += OnSweepButtonClickCb;
			m_mainCtrl.EventOnUseButtonClick += OnUseButtonClickCb;
			m_mainCtrl.EventOnUseCommonMatClick += OnUserCommonMatClick;
		}
		Singleton<EventManager>.Instance._0024wob(EventID.Bag_ItemChange, OnTreasureBoxUseButtonClick);
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnClose -= MainUIController_OnCloseCb;
			m_mainCtrl.EventOnGotoButtonClick -= MainUIController_OnGotoButtonClick;
			m_mainCtrl.EventOnSweepButtonClick -= OnSweepButtonClickCb;
			m_mainCtrl.EventOnUseButtonClick -= OnUseButtonClickCb;
			m_mainCtrl.EventOnUseCommonMatClick -= OnUserCommonMatClick;
		}
		Singleton<EventManager>.Instance._0024Yob(EventID.Bag_ItemChange, OnTreasureBoxUseButtonClick);
	}

	protected override void UpdateView()
	{
		bool flag = m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine;
		if (flag)
		{
			PlayUIProcess(m_mainCtrl.CreateUIProcess());
		}
		m_mainCtrl.UpdateInfoView(m_itemGetApproachData, m_treasureBoxListContainCurItem, flag);
	}

	protected override void PostUpdateView()
	{
	}

	private void MainUIController_OnCloseCb()
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: false), p2: true, (UIProcess p1, bool p2) =>
		{
			if (ReturnToPrevAfterClose)
			{
				ReturnPrevUITask();
			}
			Pause();
		});
	}

	private void MainUIController_OnGotoButtonClick(GetPathData p1)
	{
		if (m_jumpCallBack != null)
		{
			m_jumpCallBack();
		}
		UIIntentReturnable uIIntentReturnable = m_currIntent as UIIntentReturnable;
		UIIntent uIIntent = uIIntentReturnable?.PrevTaskIntent;
		if (p1.PathType == GetPathType.GetPathType_Store && p1.P1 < 0)
		{
			uIIntent = uIIntentReturnable;
		}
		if (uIIntent != null)
		{
			UIManager.Instance.PauseUITask(uIIntent.TargetTaskName);
		}
		if (ItemApproachExtension.StartUITaskByItemApproachData(p1, uIIntent, m_itemGetApproachData))
		{
			Pause();
		}
	}

	private void OnSweepButtonClickCb(GetPathData p1)
	{
		ItemApproachExtension.StartApproachSweep(p1, m_itemGetApproachData, OnCloseSweepCb);
	}

	private void OnUseButtonClickCb(BagItem p1)
	{
		if (UIUtility.GetItemFunType(p1.m_itemId, p1.m_type) == ItemFunType.ItemFunType_SelfTreasureBox)
		{
			ItemInfo itemInfo = ConfigDataLoader.Instance.GetConfigDataTreasureBoxItemInfo(p1.m_itemId)?.Items.Find((ItemInfo itemInfo2) => itemInfo2.ItemId == m_itemGetApproachData.NeedItemId);
			Action actionOnBagGiftTaskPause = () =>
			{
				if (!m_defultNeedCount && m_itemGetApproachData.NeedCount <= GameStaticVar.gamePlayer._0024tud(m_itemGetApproachData.NeedItemType, m_itemGetApproachData.NeedItemId))
				{
					Pause();
				}
			};
			if (p1.m_count > 1)
			{
				int num = 1;
				if (itemInfo != null)
				{
					int num2 = Mathf.Max(0, m_itemGetApproachData.NeedCount - GameStaticVar.gamePlayer._0024tud(m_itemGetApproachData.NeedItemType, m_itemGetApproachData.NeedItemId));
					num = num2 / itemInfo.Count;
					if (num2 % itemInfo.Count != 0)
					{
						num++;
					}
				}
				CommonSelectItemCountUITask.StartUITask(p1.m_count, (int p2) =>
				{
					BagGiftUITask.StartUITask(p1, null, BagGiftUITask.ItemUseType.Bag, null, 0, p2, m_itemGetApproachData.NeedItemId, actionOnBagGiftTaskPause);
				}, num);
			}
			else
			{
				BagGiftUITask.StartUITask(p1, null, BagGiftUITask.ItemUseType.Bag, null, 0, 1, m_itemGetApproachData.NeedItemId, actionOnBagGiftTaskPause);
			}
		}
		else
		{
			BagSkinGiftUITask.StartUITask(p1);
		}
	}

	private void OnUserCommonMatClick(GetPathData p1)
	{
		int iD = p1.ID;
		ConfigDataExchangeStoreItemInfo configDataExchangeStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataExchangeStoreItemInfo(iD);
		if (configDataExchangeStoreItemInfo == null)
		{
			Debug.LogError("in SetCommonMat , get conf error !");
			return;
		}
		ItemInfo itemInfo = ((configDataExchangeStoreItemInfo.NeedItems.Count > 0) ? configDataExchangeStoreItemInfo.NeedItems.get_Item(0) : null);
		if (itemInfo == null)
		{
			Debug.LogError("in SetCommonMat , get item error !");
			return;
		}
		int num = m_itemGetApproachData.NeedCount - GameStaticVar.gamePlayer._0024tud(m_itemGetApproachData.NeedItemType, m_itemGetApproachData.NeedItemId);
		num = ((num > 0) ? num : m_itemGetApproachData.NeedCount);
		int num2 = GameStaticVar.gamePlayer._0024tud(itemInfo.ItemType, itemInfo.ItemId);
		if (num > num2)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_HomeTip7);
			return;
		}
		ActivityItemExchangeNetTask activityItemExchangeNetTask = new ActivityItemExchangeNetTask(9901, iD, num);
		activityItemExchangeNetTask.EventOnStop += (Task task) =>
		{
			if (task is ActivityItemExchangeNetTask { IsNetworkError: false } activityItemExchangeNetTask2)
			{
				if (activityItemExchangeNetTask2.Result == 0)
				{
					ShowRewardUITask.StartUITask(activityItemExchangeNetTask2.m_bagItems);
					Stop();
					Singleton<EventManager>.Instance._0024bOb(EventID.Bag_ItemChange);
				}
				else
				{
					CommonUtility.ShowErrorCodeStringInfo(activityItemExchangeNetTask2.Result);
				}
			}
		};
		activityItemExchangeNetTask.Start();
	}

	private void OnTreasureBoxUseButtonClick()
	{
		if (State == TaskState.Running)
		{
			StartUpdatePipeLine();
		}
	}

	private void OnCloseSweepCb()
	{
		if (State == TaskState.Running)
		{
			StartUpdatePipeLine();
		}
	}

	private List<BagItem> GetTreasureBoxListContainCurItem(ItemType p1, int p2)
	{
		m_tmpResultList.Clear();
		foreach (BagItem item in m_playerContext.GamePlayer._0024NiD<BagItem>(ItemFunType.ItemFunType_SelfTreasureBox))
		{
			ConfigDataTreasureBoxItemInfo configDataTreasureBoxItemInfo = ConfigDataHelper.ConfigDataLoader.GetConfigDataTreasureBoxItemInfo(item.m_itemId);
			if (configDataTreasureBoxItemInfo == null)
			{
				continue;
			}
			foreach (ItemInfo item2 in configDataTreasureBoxItemInfo.Items)
			{
				if (item2.ItemType == p1 && item2.ItemId == p2)
				{
					m_tmpResultList.Add(item);
				}
			}
		}
		m_tmpResultList.Sort(TreasureBoxListComparer);
		return m_tmpResultList;
	}

	private int TreasureBoxListComparer(BagItem p1, BagItem p2)
	{
		return p1.m_itemId - p2.m_itemId;
	}
}
