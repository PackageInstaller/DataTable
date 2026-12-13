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

public sealed class ItemGetApproachUITask(string _1) : UITask(typeof(ItemGetApproachUITask).Name)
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

	public static void StartUITask(ItemType _1, int _1, UIIntent _1, int _1 = -1, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(ItemGetApproachUITask).Name);
		uIIntentReturnable.SetParam("Type", _1);
		uIIntentReturnable.SetParam("Id", _1);
		uIIntentReturnable.SetParam("Count", _1);
		if (UIManager.Instance.StartUITask(uIIntentReturnable) is ItemGetApproachUITask itemGetApproachUITask)
		{
			itemGetApproachUITask.m_jumpCallBack = _1;
		}
	}

	public static void StartFromCurrency(ItemType _1, int _1, UIIntent _1, Action _1 = null)
	{
		if (_1 == ItemType.ItemType_Currency && _1 == 1)
		{
			if (WindowJump.JumpToStore(StoreId.StoreId_Crystal, 0, _1))
			{
				_1?.Invoke();
			}
		}
		else if (_1 == ItemType.ItemType_Currency && _1 == 2)
		{
			if (WindowJump.JumpToStore(StoreId.StoreId_Recharge, 0, _1))
			{
				_1?.Invoke();
			}
		}
		else
		{
			StartUITask(_1, _1, _1, 0, _1);
		}
	}

	public static void NotEnoughToPay(ItemType _1, CurrencyType _1, UIIntent _1, Action _1 = null)
	{
		if (_1 == CurrencyType.CurrencyType_Crystal || _1 == CurrencyType.CurrencyType_Gold)
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo((int)_1);
			MessageBox.Show(string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_NotEnoughToPay), ConfigDataUtils._0024kGb(configDataItemInfo.ItemNameStrKey)), () =>
			{
				StartFromCurrency(_1, (int)_1, _1, _1);
			}, null);
		}
		else
		{
			StartUITask(_1, (int)_1, _1, 0, _1);
		}
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitDataFromUIIntent(_1);
		return base.OnStart(_1, _1);
	}

	protected override void OnStop()
	{
		m_jumpCallBack = null;
		ReturnToPrevAfterClose = false;
		base.OnStop();
	}

	private void InitDataFromUIIntent(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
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

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitDataFromUIIntent(_1);
		return base.OnResume(_1, _1);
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
		Singleton<EventManager>.Instance._0024MNb(EventID.Bag_ItemChange, OnTreasureBoxUseButtonClick);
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
		Singleton<EventManager>.Instance._0024pNb(EventID.Bag_ItemChange, OnTreasureBoxUseButtonClick);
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
		PlayUIProcess(m_mainCtrl.CreateUIProcess(_1: false), _1: true, delegate
		{
			if (ReturnToPrevAfterClose)
			{
				ReturnPrevUITask();
			}
			Pause();
		});
	}

	private void MainUIController_OnGotoButtonClick(GetPathData _1)
	{
		if (m_jumpCallBack != null)
		{
			m_jumpCallBack();
		}
		UIIntentReturnable uIIntentReturnable = m_currIntent as UIIntentReturnable;
		UIIntent uIIntent = uIIntentReturnable?.PrevTaskIntent;
		if (_1.PathType == GetPathType.GetPathType_Store && _1.P1 < 0)
		{
			uIIntent = uIIntentReturnable;
		}
		if (uIIntent != null)
		{
			UIManager.Instance.PauseUITask(uIIntent.TargetTaskName);
		}
		if (ItemApproachExtension.StartUITaskByItemApproachData(_1, uIIntent, m_itemGetApproachData))
		{
			Pause();
		}
	}

	private void OnSweepButtonClickCb(GetPathData _1)
	{
		ItemApproachExtension.StartApproachSweep(_1, m_itemGetApproachData, OnCloseSweepCb);
	}

	private void OnUseButtonClickCb(BagItem _1)
	{
		if (UIUtility.GetItemFunType(_1.m_itemId, _1.m_type) == ItemFunType.ItemFunType_SelfTreasureBox)
		{
			ItemInfo itemInfo = ConfigDataLoader.Instance.GetConfigDataTreasureBoxItemInfo(_1.m_itemId)?.Items.Find((ItemInfo itemInfo2) => itemInfo2.ItemId == m_itemGetApproachData.NeedItemId);
			Action actionOnBagGiftTaskPause = () =>
			{
				if (!m_defultNeedCount && m_itemGetApproachData.NeedCount <= GameStaticVar.gamePlayer._0024nOd(m_itemGetApproachData.NeedItemType, m_itemGetApproachData.NeedItemId))
				{
					Pause();
				}
			};
			if (_1.m_count > 1)
			{
				int num = 1;
				if (itemInfo != null)
				{
					int num2 = Mathf.Max(0, m_itemGetApproachData.NeedCount - GameStaticVar.gamePlayer._0024nOd(m_itemGetApproachData.NeedItemType, m_itemGetApproachData.NeedItemId));
					num = num2 / itemInfo.Count;
					if (num2 % itemInfo.Count != 0)
					{
						num++;
					}
				}
				CommonSelectItemCountUITask.StartUITask(_1.m_count, (int num3) =>
				{
					BagGiftUITask.StartUITask(_1, null, BagGiftUITask.ItemUseType.Bag, null, 0, num3, m_itemGetApproachData.NeedItemId, actionOnBagGiftTaskPause);
				}, num);
			}
			else
			{
				BagGiftUITask.StartUITask(_1, null, BagGiftUITask.ItemUseType.Bag, null, 0, 1, m_itemGetApproachData.NeedItemId, actionOnBagGiftTaskPause);
			}
		}
		else
		{
			BagSkinGiftUITask.StartUITask(_1);
		}
	}

	private void OnUserCommonMatClick(GetPathData _1)
	{
		int iD = _1.ID;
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
		int num = m_itemGetApproachData.NeedCount - GameStaticVar.gamePlayer._0024nOd(m_itemGetApproachData.NeedItemType, m_itemGetApproachData.NeedItemId);
		num = ((num > 0) ? num : m_itemGetApproachData.NeedCount);
		int num2 = GameStaticVar.gamePlayer._0024nOd(itemInfo.ItemType, itemInfo.ItemId);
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
					Singleton<EventManager>.Instance._0024RNb(EventID.Bag_ItemChange);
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

	private List<BagItem> GetTreasureBoxListContainCurItem(ItemType _1, int _1)
	{
		m_tmpResultList.Clear();
		foreach (BagItem item in m_playerContext.GamePlayer._0024ncD<BagItem>(ItemFunType.ItemFunType_SelfTreasureBox))
		{
			ConfigDataTreasureBoxItemInfo configDataTreasureBoxItemInfo = ConfigDataHelper.ConfigDataLoader.GetConfigDataTreasureBoxItemInfo(item.m_itemId);
			if (configDataTreasureBoxItemInfo == null)
			{
				continue;
			}
			foreach (ItemInfo item2 in configDataTreasureBoxItemInfo.Items)
			{
				if (item2.ItemType == _1 && item2.ItemId == _1)
				{
					m_tmpResultList.Add(item);
				}
			}
		}
		m_tmpResultList.Sort(TreasureBoxListComparer);
		return m_tmpResultList;
	}

	private int TreasureBoxListComparer(BagItem _1, BagItem _1)
	{
		return _1.m_itemId - _1.m_itemId;
	}
}
