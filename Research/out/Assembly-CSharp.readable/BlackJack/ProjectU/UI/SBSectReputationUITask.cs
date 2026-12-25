using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class SBSectReputationUITask(string p1) : UITask(typeof(SBSectReputationUITask).Name)
{
	private SBSectReputationUIController m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "SBSectReputationUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SBVBeastPrefab_ABS/SBVBReputationPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "SBSectReputationUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SBSectReputationUIController"),
			m_ctrlName = "SBSectReputationUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static SBSectReputationUITask StartUITask(UIIntent p1)
	{
		UIIntentReturnable p2 = new UIIntentReturnable(p1, typeof(SBSectReputationUITask).Name);
		return UIManager.Instance.StartUITask(p2, p2: true) as SBSectReputationUITask;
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
		UnRegisterNetEvent();
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as SBSectReputationUIController;
			m_mainCtrl.SetButtonClickListener("m_backBtn", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_hintBtn", OnHintButtonClick);
			m_mainCtrl.EventOnClaimReputationReward = GetReputationLevelReward;
			m_mainCtrl.EventOnClaimMissionReward = GetMissonReward;
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine)
		{
			_ = m_currPipeLineCtx.m_isTaskResume;
		}
	}

	protected override void UpdateView()
	{
		bool flag = m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume;
		SBSectHomeUIUtil.UpdateReputationRedMark();
		SBSectHomeUIUtil.UpdateMissionRedMark();
		m_mainCtrl.UpdatePanelInfo(flag);
		if (flag)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			ReturnPrevUITask();
			Pause();
		});
	}

	private void OnHintButtonClick(UIControllerBase p1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_SelfBuildSectSeasonMission);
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

	private void GetReputationLevelReward()
	{
		SBSectClaimReputationRewardNetWork sBSectClaimReputationRewardNetWork = new SBSectClaimReputationRewardNetWork();
		sBSectClaimReputationRewardNetWork.EventOnStop += (Task p1) =>
		{
			SBSectClaimReputationRewardNetWork sBSectClaimReputationRewardNetWork2 = p1 as SBSectClaimReputationRewardNetWork;
			if (sBSectClaimReputationRewardNetWork2.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(sBSectClaimReputationRewardNetWork2.Result);
			}
			if (sBSectClaimReputationRewardNetWork2.Result == 0 && sBSectClaimReputationRewardNetWork2.Rewards.Count > 0)
			{
				ShowRewardUITask.StartUITask(sBSectClaimReputationRewardNetWork2.Rewards);
			}
			StartUpdatePipeLine();
		};
		sBSectClaimReputationRewardNetWork.Start();
	}

	private void GetMissonReward(int p1)
	{
		CommonActivityAchievementUITask.GetMissionReward(p1, (bool flag) =>
		{
			if (flag)
			{
				SBSectHomeUIUtil.CheckAndPopReputationLevelUpTip();
			}
			StartUpdatePipeLine();
		});
	}
}
