using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class WishJewelrySelectUITask(string _1) : UITask(typeof(WishJewelrySelectUITask).Name)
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

	public static WishJewelrySelectUITask StartUITask(UIIntent _1, int _1, int _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(WishJewelrySelectUITask).Name);
		uIIntentReturnable.SetParam(ParamKey_PoolId, _1);
		uIIntentReturnable.SetParam(ParamKey_ActivityId, _1);
		WishJewelrySelectUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable, true) as WishJewelrySelectUITask;
		if (obj == null)
		{
			Debug.LogError("start WishJewelrySelectUITask failed.");
		}
		return obj;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		RegisterNetEvent();
		InitPipeLineCtx(_1);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		return base.OnNewIntent(_1, _1);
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
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		Debug.Log("WishJewelrySelectUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, delegate
		{
			ReturnPrevUITask();
			Pause();
		});
	}

	private void OnConfirmButtonClick(UIControllerBase _1)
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

	private void OnRewardItemClick(GameObject _1, int _1)
	{
		Debug.Log("WishJewelrySelectUITask.OnRewardItemClick");
		if (m_selectRewardId != _1)
		{
			m_selectRewardId = _1;
			StartUpdatePipeLine();
		}
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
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
