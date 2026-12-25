using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public sealed class FlowerPoolTipUITask(string p1) : UITask(typeof(FlowerPoolTipUITask).Name)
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

	public static FlowerPoolTipUITask StartUITask(int p1, UIIntent p2)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p2, typeof(FlowerPoolTipUITask).Name);
		uIIntentReturnable.SetParam("NodeId", p1);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, p2: true) is FlowerPoolTipUITask result))
		{
			Debug.LogError("start FlowerPoolUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitIntent(p1 as UIIntentCustom);
		return base.OnStart(p1, p2);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitIntent(p1 as UIIntentCustom);
		return base.OnResume(p1, p2);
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

	private void OnBack(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Stop();
		});
	}

	private void OnConfirmCb(UIControllerBase p1)
	{
		if (!m_playerContext.GamePlayer._0024Tce(m_nodeId, out var p2))
		{
			if (p2 == 10721)
			{
				ShowLackItem();
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(p2);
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
				Singleton<EventManager>.Instance._0024BOb(EventID.HomeFlower_NodeStateChg, m_nodeId);
			}
		};
		flowerPoolNodeUnlockNetTask.Start();
	}

	private void OnGiveUpCb(UIControllerBase p1)
	{
		string p2 = ConfigDataUtils._0024thb(StringTableId.StringTableId_HomeTip13);
		if (IsReturnToLimit())
		{
			p2 = ConfigDataUtils._0024thb(StringTableId.StringTableId_HomeTip12);
		}
		MessageBox.Show(p2, StartGiveUpFlowerPoolNodeNetTask, null);
	}

	private bool IsReturnToLimit()
	{
		ConfigDataFlowerPoolNodeInfo configDataFlowerPoolNodeInfo = ConfigDataLoader.Instance.GetConfigDataFlowerPoolNodeInfo(m_nodeId);
		bool isTolimit = false;
		configDataFlowerPoolNodeInfo.Materials.ForEach((ItemInfo p1) =>
		{
			BagItem bagItem = m_playerContext.GamePlayer._0024liD<BagItem>(p1.ItemType, p1.ItemId);
			int num = m_playerContext.GamePlayer._0024IID(p1.ItemType, p1.ItemId);
			if (bagItem != null && num - (bagItem.m_count + p1.Count) < 0)
			{
				isTolimit = true;
			}
		});
		return isTolimit;
	}

	private void StartGiveUpFlowerPoolNodeNetTask()
	{
		SendCancelUnlockFlowerPoolNodeReq sendCancelUnlockFlowerPoolNodeReq = new SendCancelUnlockFlowerPoolNodeReq(m_nodeId);
		sendCancelUnlockFlowerPoolNodeReq.EventOnStop += (Task p1) =>
		{
			SendCancelUnlockFlowerPoolNodeReq sendCancelUnlockFlowerPoolNodeReq2 = p1 as SendCancelUnlockFlowerPoolNodeReq;
			if (sendCancelUnlockFlowerPoolNodeReq2.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(sendCancelUnlockFlowerPoolNodeReq2.Result);
			}
			else
			{
				StartUpdatePipeLine();
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_HomeTip3);
				Singleton<EventManager>.Instance._0024BOb(EventID.HomeFlower_NodeStateChg, m_nodeId);
			}
		};
		sendCancelUnlockFlowerPoolNodeReq.Start();
	}

	private void ItemOnPathCb(ItemType p1, int p2, int p3)
	{
		UIIntent p4 = ((m_currIntent is UIIntentReturnable uIIntentReturnable) ? uIIntentReturnable.PrevTaskIntent : null);
		ItemGetApproachUITask.StartUITask(p1, p2, p4, p3, OnPathGotoCb);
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
			if (m_playerContext.GamePlayer._0024Sud(material.ItemId, material.ItemType) < material.Count)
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

	private void InitIntent(UIIntentCustom p1)
	{
		if (p1 != null)
		{
			m_nodeId = p1.GetStructParam<int>("NodeId");
		}
	}
}
