using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class WishJewelrySelectUITask(string p1) : UITask(typeof(WishJewelrySelectUITask).Name)
{
	private static string ParamKey_PoolId = "PoolId";

	private static string ParamKey_ActivityId = "activityId";

	private WishJewelrySelectUIController m_mainCtrl;

	private int m_selectRewardId;

	private int m_poolId;

	private int m_activityId;

	private List<int> m_rewardIdList = new List<int>();

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "WishJewelrySelectUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/TaiXuanLanRuiPrefab_ABS/TaiXuanLanRuiSelectUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "WishJewelrySelectUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.WishJewelrySelectUIController"),
			m_ctrlName = "WishJewelrySelectUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static WishJewelrySelectUITask StartUITask(UIIntent p1, int p2, int p3)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(WishJewelrySelectUITask).Name);
		uIIntentReturnable.SetParam(ParamKey_PoolId, p2);
		uIIntentReturnable.SetParam(ParamKey_ActivityId, p3);
		WishJewelrySelectUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable, p2: true) as WishJewelrySelectUITask;
		if (obj == null)
		{
			Debug.LogError("start WishJewelrySelectUITask failed.");
		}
		return obj;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		RegisterNetEvent();
		InitPipeLineCtx(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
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
			m_mainCtrl.SetButtonClickListener("m_confirmButton", null);
			m_mainCtrl.EventOnRewardItemClick -= OnRewardItemClick;
		}
		UnRegisterNetEvent();
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as WishJewelrySelectUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_confirmButton", OnConfirmButtonClick);
			m_mainCtrl.EventOnRewardItemClick += OnRewardItemClick;
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine && !m_currPipeLineCtx.m_isTaskResume)
		{
			return;
		}
		WishJewelryPoolInfo poolInfo = WishJewelryUIUtil.GetPoolInfo(m_poolId);
		m_selectRewardId = poolInfo.CurTrackItemId;
		m_rewardIdList.Clear();
		foreach (int item in ConfigDataLoader.Instance.GetConfigDataWishJewelryGroupInfo(poolInfo.Config.CoreGroupID).Items)
		{
			if (!poolInfo.SelectedCoreItemIds.Contains(item))
			{
				m_rewardIdList.Add(item);
			}
		}
		m_rewardIdList.Sort(WishJewelryUIUtil.CompareRewardId);
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_mainCtrl.InitPanel(m_poolId, m_rewardIdList);
		}
		m_mainCtrl.UpdatePanel(m_selectRewardId, m_poolId);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		Debug.Log("WishJewelrySelectUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			ReturnPrevUITask();
			Pause();
		});
	}

	private void OnConfirmButtonClick(UIControllerBase p1)
	{
		Debug.Log("WishJewelrySelectUITask.OnConfirmButtonClick");
		WishJewelrySetTrackItemNetTask wishJewelrySetTrackItemNetTask = new WishJewelrySetTrackItemNetTask(m_activityId, m_poolId, m_selectRewardId);
		wishJewelrySetTrackItemNetTask.EventOnStop += (Task task) =>
		{
			if (task is WishJewelrySetTrackItemNetTask wishJewelrySetTrackItemNetTask2)
			{
				if (wishJewelrySetTrackItemNetTask2.IsNetworkError)
				{
					TipWindowUITask.ShowTipWindow(wishJewelrySetTrackItemNetTask2.Result, TipWindowUITask.TipType.Normal);
				}
				else
				{
					OnBackButtonClick(null);
				}
			}
		};
		wishJewelrySetTrackItemNetTask.Start();
	}

	private void OnRewardItemClick(GameObject p1, int p2)
	{
		Debug.Log("WishJewelrySelectUITask.OnRewardItemClick");
		if (m_selectRewardId != p2)
		{
			m_selectRewardId = p2;
			StartUpdatePipeLine();
		}
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_poolId = uIIntentCustom.GetStructParam<int>(ParamKey_PoolId);
			m_activityId = uIIntentCustom.GetStructParam<int>(ParamKey_ActivityId);
		}
	}

	private void RegisterNetEvent()
	{
	}

	private void UnRegisterNetEvent()
	{
	}
}
