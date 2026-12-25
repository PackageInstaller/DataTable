using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class FengShenTrainUpgradeUITask(string p1) : UITask(p1)
{
	private FengShenTrainUpgradeUIController m_mainCtrl;

	private FengshenTrainUpgradeResultUIController m_resultCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[2]
	{
		new LayerDesc
		{
			m_layerName = "FengShenTrainUpgradeUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/FengShenPrefab_ABS/FengShenArmouryPanel.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "FengShenTrainUpgradeResultUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/FengShenPrefab_ABS/FengShenLevelUpUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[2]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "FengShenTrainUpgradeUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.FengShenTrainUpgradeUIController"),
			m_ctrlName = "FengShenTrainUpgradeUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "FengShenTrainUpgradeResultUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.FengshenTrainUpgradeResultUIController"),
			m_ctrlName = "FengshenTrainUpgradeResultUIController"
		}
	};

	private FengShenRoundInfo m_roundInfo;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartUITask(UIIntent p1, Action<bool> p2 = null)
	{
		if (FengShenGameUtil.CanOpen())
		{
			UIIntentReturnable p3 = new UIIntentReturnable(p1, typeof(FengShenTrainUpgradeUITask).Name);
			UIManager.Instance.StartUITask(p3, p2: true, p3: false, null, p2);
		}
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		RegisterNetEvent();
		InitPipeLineCtx(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		RegisterNetEvent();
		InitPipeLineCtx(p1);
		return base.OnResume(p1, p2);
	}

	protected override void OnStop()
	{
		UnRegisterNetEvent();
		base.OnStop();
	}

	protected override void OnPause()
	{
		UnRegisterNetEvent();
		base.OnPause();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as FengShenTrainUpgradeUIController;
		m_resultCtrl = m_uiCtrlArray[1] as FengshenTrainUpgradeResultUIController;
		m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
		m_mainCtrl.SetButtonClickListener("m_closeButton", OnBackButtonClick);
		m_mainCtrl.OnLevelUpClick += OnLevelUpButtonClick;
		m_resultCtrl.SetButtonClickListener("m_backButton", OnResultBackButtonClick);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_roundInfo = GameStaticVar.gamePlayer._0024lxd();
		}
	}

	protected override void UpdateView()
	{
		m_mainCtrl.UpdatePanel(m_roundInfo.TrainingInfo, m_roundInfo.Gold);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		ReturnPrevUITask();
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
		});
	}

	private void OnResultBackButtonClick(UIControllerBase p1)
	{
		PlayUIProcess(m_resultCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			StartUpdatePipeLine();
			SceneManager.Instance.PopLayer(m_layerArray[1]);
		});
	}

	private void OnLevelUpButtonClick(int p1)
	{
		if (!FengShenGameUtil.CanOpen())
		{
			return;
		}
		ConfigDataFengShenTrainingInstructionInfo instructionInfo = ConfigDataLoader.Instance.GetConfigDataFengShenTrainingInstructionInfo(p1);
		if (instructionInfo == null || m_roundInfo.Gold < instructionInfo.UpgradeCostGold)
		{
			return;
		}
		FengShenTrainingInstructionUpgradeNetTask fengShenTrainingInstructionUpgradeNetTask = new FengShenTrainingInstructionUpgradeNetTask(p1);
		fengShenTrainingInstructionUpgradeNetTask.EventOnStop += (Task task) =>
		{
			FengShenTrainingInstructionUpgradeNetTask fengShenTrainingInstructionUpgradeNetTask2 = task as FengShenTrainingInstructionUpgradeNetTask;
			if (fengShenTrainingInstructionUpgradeNetTask2.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(fengShenTrainingInstructionUpgradeNetTask2.Result);
				StartUpdatePipeLine();
			}
			else
			{
				SceneManager.Instance.PushLayer(m_layerArray[1]);
				m_resultCtrl.UpdatePanel(p1, instructionInfo.NextLevel);
				PlayUIProcess(m_resultCtrl.GetShowOrCloseUIProcess(p1: true));
			}
		};
		fengShenTrainingInstructionUpgradeNetTask.Start();
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		_ = p1 is UIIntentCustom;
	}

	private void RegisterNetEvent()
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnPlayerInfoInitEnd += OnPlayerInfoInitEnd;
		}
	}

	private void UnRegisterNetEvent()
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnPlayerInfoInitEnd -= OnPlayerInfoInitEnd;
		}
	}

	private void OnPlayerInfoInitEnd()
	{
		StartUpdatePipeLine();
	}
}
