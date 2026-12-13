using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public sealed class FlowerPoolTipUITask(string _1) : UITask(typeof(FlowerPoolTipUITask).Name)
{
	private FlowerPoolTipUIController m_mainCtrl;

	private int m_nodeId;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "FlowerPoolTipUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/Home_ABS/FPTipUIPanel.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "FlowerPoolTipUI",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.FlowerPoolTipUIController"),
			m_ctrlName = "FlowerPoolTipUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static FlowerPoolTipUITask StartUITask(int _1, UIIntent _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(FlowerPoolTipUITask).Name);
		uIIntentReturnable.SetParam("NodeId", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, true) is FlowerPoolTipUITask result))
		{
			Debug.LogError("start FlowerPoolUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitIntent(_1 as UIIntentCustom);
		return base.OnStart(_1, _1);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitIntent(_1 as UIIntentCustom);
		return base.OnResume(_1, _1);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return false;
	}

	protected override void UpdateDataCache()
	{
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return false;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		return null;
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	protected override void OnTick()
	{
		base.OnTick();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.ShowTick();
		}
	}

	private void AutomationInitUIControllers()
	{
		m_mainCtrl = m_uiCtrlArray[0] as FlowerPoolTipUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_bGBlackImage", OnBack);
			m_mainCtrl.SetButtonClickListener("m_confirmButton", OnConfirmCb);
			m_mainCtrl.SetButtonClickListener("m_recommendButtonBig", OnGiveUpCb);
			m_mainCtrl.EventWeaponShowMat += ItemOnPathCb;
		}
		m_playerContext.EventOnUnlockFlowerPoolNodeCompleteNtf += PlayerContextOnEventOnUnlockFlowerPoolNodeCompleteNtf;
	}

	protected override void ClearAllContextAndRes()
	{
		m_mainCtrl.EventWeaponShowMat -= ItemOnPathCb;
		m_playerContext.EventOnUnlockFlowerPoolNodeCompleteNtf -= PlayerContextOnEventOnUnlockFlowerPoolNodeCompleteNtf;
		base.ClearAllContextAndRes();
	}

	private void PlayerContextOnEventOnUnlockFlowerPoolNodeCompleteNtf()
	{
		if (State == TaskState.Running)
		{
			StartUpdatePipeLine();
		}
	}

	private void OnBack(UIControllerBase _1)
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(_1: false), _1: true, delegate
		{
			Stop();
		});
	}

	private void OnConfirmCb(UIControllerBase _1)
	{
		if (!m_playerContext.GamePlayer._0024awD(m_nodeId, out var _2))
		{
			if (_2 == 10721)
			{
				ShowLackItem();
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(_2);
			}
			return;
		}
		FlowerPoolNodeUnlockNetTask flowerPoolNodeUnlockNetTask = new FlowerPoolNodeUnlockNetTask(m_nodeId);
		flowerPoolNodeUnlockNetTask.EventOnStop += (Task task) =>
		{
			FlowerPoolNodeUnlockNetTask flowerPoolNodeUnlockNetTask2 = task as FlowerPoolNodeUnlockNetTask;
			if (flowerPoolNodeUnlockNetTask2.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(flowerPoolNodeUnlockNetTask2.Result);
			}
			else
			{
				StartUpdatePipeLine();
				Singleton<EventManager>.Instance._0024sNb(EventID.HomeFlower_NodeStateChg, m_nodeId);
			}
		};
		flowerPoolNodeUnlockNetTask.Start();
	}

	private void OnGiveUpCb(UIControllerBase _1)
	{
		string text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_HomeTip13);
		if (IsReturnToLimit())
		{
			text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_HomeTip12);
		}
		MessageBox.Show(text, StartGiveUpFlowerPoolNodeNetTask, null);
	}

	private bool IsReturnToLimit()
	{
		ConfigDataFlowerPoolNodeInfo configDataFlowerPoolNodeInfo = ConfigDataLoader.Instance.GetConfigDataFlowerPoolNodeInfo(m_nodeId);
		bool isTolimit = false;
		configDataFlowerPoolNodeInfo.Materials.ForEach((ItemInfo itemInfo) =>
		{
			BagItem bagItem = m_playerContext.GamePlayer._0024KcD<BagItem>(itemInfo.ItemType, itemInfo.ItemId);
			int num = m_playerContext.GamePlayer._0024iCD(itemInfo.ItemType, itemInfo.ItemId);
			if (bagItem != null && num - (bagItem.m_count + itemInfo.Count) < 0)
			{
				isTolimit = true;
			}
		});
		return isTolimit;
	}

	private void StartGiveUpFlowerPoolNodeNetTask()
	{
		SendCancelUnlockFlowerPoolNodeReq sendCancelUnlockFlowerPoolNodeReq = new SendCancelUnlockFlowerPoolNodeReq(m_nodeId);
		sendCancelUnlockFlowerPoolNodeReq.EventOnStop += (Task task) =>
		{
			SendCancelUnlockFlowerPoolNodeReq sendCancelUnlockFlowerPoolNodeReq2 = task as SendCancelUnlockFlowerPoolNodeReq;
			if (sendCancelUnlockFlowerPoolNodeReq2.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(sendCancelUnlockFlowerPoolNodeReq2.Result);
			}
			else
			{
				StartUpdatePipeLine();
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_HomeTip3);
				Singleton<EventManager>.Instance._0024sNb(EventID.HomeFlower_NodeStateChg, m_nodeId);
			}
		};
		sendCancelUnlockFlowerPoolNodeReq.Start();
	}

	private void ItemOnPathCb(ItemType _1, int _1, int _1)
	{
		UIIntent uIIntent = ((m_currIntent is UIIntentReturnable uIIntentReturnable) ? uIIntentReturnable.PrevTaskIntent : null);
		ItemGetApproachUITask.StartUITask(_1, _1, uIIntent, _1, OnPathGotoCb);
	}

	private void OnPathGotoCb()
	{
		Stop();
		UIIntent uIIntent = ((m_currIntent is UIIntentReturnable uIIntentReturnable) ? uIIntentReturnable.PrevTaskIntent : null);
		if (uIIntent != null)
		{
			UIUtility.StopUITask(uIIntent.TargetTaskName);
		}
	}

	public bool ShowLackItem()
	{
		ConfigDataFlowerPoolNodeInfo configDataFlowerPoolNodeInfo = ConfigDataLoader.Instance.GetConfigDataFlowerPoolNodeInfo(m_nodeId);
		if (configDataFlowerPoolNodeInfo == null)
		{
			Debug.LogError("in ShowMat, mat is null !");
			return false;
		}
		foreach (ItemInfo material in configDataFlowerPoolNodeInfo.Materials)
		{
			if (m_playerContext.GamePlayer._0024MOd(material.ItemId, material.ItemType) < material.Count)
			{
				ItemOnPathCb(material.ItemType, material.ItemId, material.Count);
				return true;
			}
		}
		return false;
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			PlayUIProcess(m_mainCtrl.CreateUIProcess());
		}
		m_mainCtrl.UpdateView(m_nodeId);
	}

	protected override void PostUpdateView()
	{
	}

	private void InitIntent(UIIntentCustom _1)
	{
		if (_1 != null)
		{
			m_nodeId = _1.GetStructParam<int>("NodeId");
		}
	}
}
