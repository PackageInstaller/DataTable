using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class SBSectReputationUITask(string _1) : UITask(typeof(SBSectReputationUITask).Name)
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

	public static SBSectReputationUITask StartUITask(UIIntent _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(SBSectReputationUITask).Name);
		return UIManager.Instance.StartUITask(uIIntentReturnable, true) as SBSectReputationUITask;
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
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, delegate
		{
			ReturnPrevUITask();
			Pause();
		});
	}

	private void OnHintButtonClick(UIControllerBase _1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_SelfBuildSectSeasonMission);
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		_ = _1 is UIIntentCustom;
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
		sBSectClaimReputationRewardNetWork.EventOnStop += (Task task) =>
		{
			SBSectClaimReputationRewardNetWork sBSectClaimReputationRewardNetWork2 = task as SBSectClaimReputationRewardNetWork;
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

	private void GetMissonReward(int _1)
	{
		CommonActivityAchievementUITask.GetMissionReward(_1, (bool flag) =>
		{
			if (flag)
			{
				SBSectHomeUIUtil.CheckAndPopReputationLevelUpTip();
			}
			StartUpdatePipeLine();
		});
	}
}
