using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class HuanShouHangUpUITask(string p1) : UITask(typeof(HuanShouHangUpUITask).Name)
{
	protected enum PipeLineStateMaskType
	{
		ShowRewardPreviewPanel,
		RefreshRewardPreviewPanel,
		GetReward
	}

	private int m_rewardPreviewPanelSelectId;

	private List<int> m_resourcePointIdList = new List<int>();

	private List<int> m_composeIdList = new List<int>();

	private HuanShouHangUpUIController m_mainCtrl;

	private HuanShouHangUpRewardPreviewUIController m_rewardPreviewPanelCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[2]
	{
		new LayerDesc
		{
			m_layerName = "HuanShouHangUpUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/HuanShouPrefab_ABS/HuanShouPrayUIPrefab.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "HuanShouHangUpRewardPreviewUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/HuanShouPrefab_ABS/HuanShouPrayPanel.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[2]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "HuanShouHangUpUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.HuanShouHangUpUIController"),
			m_ctrlName = "HuanShouHangUpUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "HuanShouHangUpRewardPreviewUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.HuanShouHangUpRewardPreviewUIController"),
			m_ctrlName = "HuanShouHangUpRewardPreviewUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static HuanShouHangUpUITask StartUITask(UIIntent p1, Action p2 = null)
	{
		int p3 = 0;
		if (!GameStaticVar.gamePlayer._0024dVD(GameFunctionType.GameFunctionType_SelfBuildSectHuanShou, out p3))
		{
			CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_SelfBuildSectHuanShou);
			return null;
		}
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_HuanShouHangUp, p2: false))
		{
			return null;
		}
		UIIntentReturnable p4 = new UIIntentReturnable(p1, typeof(HuanShouHangUpUITask).Name);
		HuanShouHangUpUITask obj = UIManager.Instance.StartUITask(p4, p2: true, p3: false, p2) as HuanShouHangUpUITask;
		if (obj == null)
		{
			Debug.LogError("start HuanShouHangUpUITask failed.");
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
			m_mainCtrl.SetButtonClickListener("m_descButton", null);
			m_mainCtrl.SetButtonClickListener("m_wishButton", null);
			m_mainCtrl.SetButtonClickListener("m_rewardPreviewButton", null);
			m_mainCtrl.SetButtonClickListener("m_crystalFragmentButton", null);
			m_mainCtrl.EventOnResourcePointItemClick -= OnResourcePointClick;
			m_mainCtrl.EventOnComposeRewardItemClick -= OnComposeRewardItemClick;
		}
		if (m_rewardPreviewPanelCtrl != null)
		{
			m_rewardPreviewPanelCtrl.SetButtonClickListener("m_backButton", null);
			m_rewardPreviewPanelCtrl.SetButtonClickListener("m_backBGButton", null);
			m_rewardPreviewPanelCtrl.EventOnTabClick -= OnRewardPreviewPanelTabClick;
		}
		UnRegisterNetEvent();
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as HuanShouHangUpUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_descButton", OnDescButtonClick);
			m_mainCtrl.SetButtonClickListener("m_wishButton", OnWishButtonClick);
			m_mainCtrl.SetButtonClickListener("m_crystalFragmentButton", OnCrystalFragmentItemClick);
			m_mainCtrl.SetButtonClickListener("m_rewardPreviewButton", OnShowRewardPreviewButtonClick);
			m_mainCtrl.EventOnResourcePointItemClick += OnResourcePointClick;
			m_mainCtrl.EventOnComposeRewardItemClick += OnComposeRewardItemClick;
		}
		if (m_uiCtrlArray.Length > 1)
		{
			m_rewardPreviewPanelCtrl = m_uiCtrlArray[1] as HuanShouHangUpRewardPreviewUIController;
		}
		if (m_rewardPreviewPanelCtrl != null)
		{
			m_rewardPreviewPanelCtrl.SetButtonClickListener("m_backButton", OnCloseRewardPreviewButtonClick);
			m_rewardPreviewPanelCtrl.SetButtonClickListener("m_backBGButton", OnCloseRewardPreviewButtonClick);
			m_rewardPreviewPanelCtrl.EventOnTabClick += OnRewardPreviewPanelTabClick;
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
			m_resourcePointIdList.Clear();
			int curSeasonID = SBSectHomeUIUtil.GetCurSeasonID();
			foreach (ConfigDataSBSectHuanShouResourcePointInfo value in ConfigDataLoader.Instance.GetAllConfigDataSBSectHuanShouResourcePointInfo().Values)
			{
				if (value.SeasonId == curSeasonID)
				{
					m_resourcePointIdList.Add(value.ID);
				}
			}
			m_composeIdList.Clear();
			m_composeIdList.AddRange(ConfigDataLoader.Instance.GetAllConfigDataSBSectHuanShouCrystalComposeInfo().Keys);
			m_composeIdList.Sort();
		}
		if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.ShowRewardPreviewPanel))
		{
			m_rewardPreviewPanelSelectId = (m_resourcePointIdList.Any() ? m_resourcePointIdList.First() : 0);
		}
	}

	protected override void UpdateView()
	{
		m_mainCtrl.UpdatePanel(m_resourcePointIdList, m_composeIdList, IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.GetReward));
		if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.ShowRewardPreviewPanel) || IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.RefreshRewardPreviewPanel))
		{
			m_rewardPreviewPanelCtrl.UpdatePanel(m_resourcePointIdList, m_rewardPreviewPanelSelectId);
		}
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
		if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.ShowRewardPreviewPanel))
		{
			PlayUIProcess(m_rewardPreviewPanelCtrl.GetShowOrCloseUIProcess(p1: true));
		}
	}

	protected override void UpdateViewEnd()
	{
		base.UpdateViewEnd();
		HuanShouHangUpUtil.SetHuanShouHangUpEnterSeasonRedPoint(SBSectHomeUIUtil.GetCurSeasonID());
	}

	protected override void OnTick()
	{
		base.OnTick();
		if (m_mainCtrl != null && State == TaskState.Running && !m_currPipeLineCtx.m_isRuning)
		{
			m_mainCtrl.OnTick();
		}
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		Debug.Log("HuanShouHangUpUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			ReturnPrevUITask();
			Pause();
		});
	}

	private void OnResourcePointClick(int p1)
	{
		Debug.Log("HuanShouHangUpUITask.OnResourcePointClick");
		if (GameStaticVar.gamePlayer._0024mee(p1) <= 0)
		{
			return;
		}
		int fragmentItemId = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_SBSectHuanShouCrystalFragId);
		ConfigDataItemInfo fragmentItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(fragmentItemId);
		int preFragmentCount = ((fragmentItemInfo != null) ? GameStaticVar.gamePlayer._0024Sud(fragmentItemInfo.ID, fragmentItemInfo.ItemType) : 0);
		HuanShouTakeResourcePointNetTask huanShouTakeResourcePointNetTask = new HuanShouTakeResourcePointNetTask();
		huanShouTakeResourcePointNetTask.EventOnStop += (Task task) =>
		{
			if (task is HuanShouTakeResourcePointNetTask { Result: 0 } huanShouTakeResourcePointNetTask2)
			{
				ShowRewardUITask.StartUITask(huanShouTakeResourcePointNetTask2.ItemList);
				int num = ((fragmentItemInfo != null) ? GameStaticVar.gamePlayer._0024Sud(fragmentItemInfo.ID, fragmentItemInfo.ItemType) : 0);
				int fragmentCount = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouCrystalComposeInfo(m_composeIdList.Last()).FragmentCount;
				if (preFragmentCount < fragmentCount && num >= fragmentCount)
				{
					foreach (BagItem item in huanShouTakeResourcePointNetTask2.ItemList)
					{
						if (item.m_itemId == fragmentItemId)
						{
							EnablePipelineStateMask(PipeLineStateMaskType.GetReward);
							break;
						}
					}
				}
				StartUpdatePipeLine();
			}
		};
		huanShouTakeResourcePointNetTask.Start();
	}

	private void OnDescButtonClick(UIControllerBase p1)
	{
		Debug.Log("HuanShouHangUpUITask.OnDescButtonClick");
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_SelfBuildSectHuanShouHangUp);
	}

	private void OnWishButtonClick(UIControllerBase p1)
	{
		Debug.Log("HuanShouHangUpUITask.OnWishButtonClick");
	}

	private void OnShowRewardPreviewButtonClick(UIControllerBase p1)
	{
		Debug.Log("HuanShouHangUpUITask.OnRewardPreviewButtonClick");
		if (m_layerArray[1].State == SceneLayerBase.LayerState.Unused)
		{
			SceneManager.Instance.PushLayer(m_layerArray[1]);
		}
		EnablePipelineStateMask(PipeLineStateMaskType.ShowRewardPreviewPanel);
		StartUpdatePipeLine();
	}

	private void OnRewardPreviewPanelTabClick(int p1)
	{
		Debug.Log("HuanShouHangUpUITask.OnRewardPreviewPanelTabClick");
		if (m_resourcePointIdList.Contains(p1) && m_rewardPreviewPanelSelectId != p1)
		{
			m_rewardPreviewPanelSelectId = p1;
			EnablePipelineStateMask(PipeLineStateMaskType.RefreshRewardPreviewPanel);
			StartUpdatePipeLine();
		}
	}

	private void OnCloseRewardPreviewButtonClick(UIControllerBase p1)
	{
		PlayUIProcess(m_rewardPreviewPanelCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			if (m_layerArray[1].State == SceneLayerBase.LayerState.InStack)
			{
				SceneManager.Instance.PopLayer(m_layerArray[1]);
			}
		});
	}

	private void OnComposeRewardItemClick(int p1, GameObject p2)
	{
		Debug.Log("HuanShouHangUpUITask.OnComposeRewardItemClick");
		ConfigDataSBSectHuanShouCrystalComposeInfo configDataSBSectHuanShouCrystalComposeInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouCrystalComposeInfo(p1);
		int num = m_composeIdList.IndexOf(p1) + 1;
		if (num <= 0 || configDataSBSectHuanShouCrystalComposeInfo == null)
		{
			return;
		}
		if (GameStaticVar.gamePlayer._0024BEe(num, out var _))
		{
			HuanShouCrystalComposeNetTask huanShouCrystalComposeNetTask = new HuanShouCrystalComposeNetTask(num);
			huanShouCrystalComposeNetTask.EventOnStop += (Task task) =>
			{
				if (task is HuanShouCrystalComposeNetTask { Result: 0 } huanShouCrystalComposeNetTask2)
				{
					ShowRewardUITask.StartUITask(huanShouCrystalComposeNetTask2.ItemList);
					StartUpdatePipeLine();
				}
			};
			huanShouCrystalComposeNetTask.Start();
		}
		else
		{
			CommonLogicUtil.ConvertDropIdToBagItemBase(configDataSBSectHuanShouCrystalComposeInfo.RewardDropId, out var p4);
			PreviewRewardUITask.StartUITask(m_currIntent, p4);
		}
	}

	private void OnCrystalFragmentItemClick(UIControllerBase p1)
	{
		Debug.Log("HuanShouHangUpUITask.OnCrystalFragmentItemClick");
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_SBSectHuanShouCrystalFragId));
		if (configDataItemInfo != null)
		{
			ItemGetApproachUITask.StartUITask(configDataItemInfo.ItemType, configDataItemInfo.ID, m_currIntent);
		}
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		_ = p1 is UIIntentCustom;
	}

	private void RegisterNetEvent()
	{
	}

	private void UnRegisterNetEvent()
	{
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
