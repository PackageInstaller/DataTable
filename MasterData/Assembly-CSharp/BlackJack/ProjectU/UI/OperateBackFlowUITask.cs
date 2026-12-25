using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class OperateBackFlowUITask(string p1) : UITask(typeof(OperateBackFlowUITask).Name)
{
	private enum ENPipelineMask
	{
		UpdateAll,
		UpateSingle,
		ClickActivity
	}

	private List<ConfigDataBackFlowActivity> m_activityList = new List<ConfigDataBackFlowActivity>();

	private OperateBackFlowUIController m_activityUICtrl;

	private readonly string m_clickActivityInfoKey = "ClickActivityInfo";

	public static readonly string PrefabFolderPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/ReturnPrefab_ABS/";

	protected readonly LayerDesc[] m_layerDescs = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "OperateBackFlowUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/ReturnPrefab_ABS/ReturnUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	protected readonly UIControllerDesc[] m_ctrlDess = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "OperateBackFlowUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.OperateBackFlowUIController"),
			m_ctrlName = "OperateBackFlowUIController"
		}
	};

	private ConfigDataBackFlowActivity m_giftConfig;

	protected override LayerDesc[] LayerDescArray => m_layerDescs;

	protected override UIControllerDesc[] UICtrlDescArray => m_ctrlDess;

	public static void StartTask(UIIntent p1 = null, Action p2 = null)
	{
		UIIntentReturnable p3 = new UIIntentReturnable(p1, typeof(OperateBackFlowUITask).Name);
		UIManager.Instance.StartUITask(p3, p2: true, p3: false, p2);
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitPipeline(p1);
		UIUtility.RefreshUISound();
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeline(p1);
		UIUtility.RefreshUISound();
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		UIUtility.RefreshUISound();
		return base.OnNewIntent(p1, p2);
	}

	protected override void OnPause()
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGiftStoreBuyItemNtf -= PlayerContex_OnGiftStoreBuyNtf;
		}
		Singleton<EventManager>.Instance._0024zob<string>(EventID.UITask_OnPause, OnUITaskStopOrPause);
		base.OnPause();
	}

	protected override void OnStop()
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGiftStoreBuyItemNtf -= PlayerContex_OnGiftStoreBuyNtf;
		}
		Singleton<EventManager>.Instance._0024zob<string>(EventID.UITask_OnPause, OnUITaskStopOrPause);
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_activityUICtrl = m_uiCtrlArray[0] as OperateBackFlowUIController;
		m_activityUICtrl.EventPanelItemClickCb += OnClickActivityItem;
		m_activityUICtrl.EventPanelExplainBtnClickCb += OnClickPanelExplainBtn;
		m_activityUICtrl.EventPanelActivityBtnClickCb += OnClickActivityBtn;
		m_activityUICtrl.EventPanelTaskItemClickCb += OnTaskMissionClick;
		m_activityUICtrl.EventPanelTaskScoreClickCb += OnOnTaskScoreItemClick;
		m_activityUICtrl.SetButtonClickListener("m_backButton", ClosePanel);
	}

	protected override void UpdateView()
	{
		_ = GameManager.Instance.PlayerContext;
		UIIntentCustom uIIntentCustom = m_currIntent as UIIntentCustom;
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_activityUICtrl.SetToShowState();
		}
		if (m_currPipeLineCtx.IsNeedUpdate(0))
		{
			m_activityList.Clear();
			OperateBackFlowUtil.GetValidActivity(ref m_activityList);
			m_activityList.Sort((ConfigDataBackFlowActivity configDataBackFlowActivity3, ConfigDataBackFlowActivity configDataBackFlowActivity2) => (configDataBackFlowActivity2.Order != configDataBackFlowActivity3.Order) ? (configDataBackFlowActivity2.Order - configDataBackFlowActivity3.Order) : (configDataBackFlowActivity2.ID - configDataBackFlowActivity3.ID));
			m_activityUICtrl.UpdateAllInfos(m_activityList);
		}
		if (m_currPipeLineCtx.IsNeedUpdate(2))
		{
			ConfigDataBackFlowActivity configDataBackFlowActivity = uIIntentCustom?.GetClassParam<ConfigDataBackFlowActivity>(m_clickActivityInfoKey);
			OperateBackFlowUtil.SetRedPoint(configDataBackFlowActivity);
			m_activityUICtrl.SelectInfo(configDataBackFlowActivity);
		}
		if (m_currPipeLineCtx.IsNeedUpdate(1))
		{
			ConfigDataBackFlowActivity p = uIIntentCustom?.GetClassParam<ConfigDataBackFlowActivity>(m_clickActivityInfoKey);
			m_activityUICtrl.UpdateInfo(p);
		}
	}

	private void InitPipeline(UIIntent p1)
	{
		UITaskPipeLineCtx pipeLineCtx = GetPipeLineCtx();
		ConfigDataBackFlowActivity configDataBackFlowActivity = ((p1 is UIIntentCustom uIIntentCustom) ? uIIntentCustom.GetClassParam<ConfigDataBackFlowActivity>(m_clickActivityInfoKey) : null);
		Singleton<EventManager>.Instance._0024Wob<string>(EventID.UITask_OnPause, OnUITaskStopOrPause);
		GameDoPay.PDSDKRequestGoodsEX();
		OperateBackFlowUtil.CheckActvityValid();
		if (configDataBackFlowActivity == null)
		{
			pipeLineCtx.SetUpdateMask(new int[1]);
		}
		else
		{
			m_currPipeLineCtx.SetUpdateMask(1);
		}
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGiftStoreBuyItemNtf += PlayerContex_OnGiftStoreBuyNtf;
		}
	}

	private void OnClickActivityBtn(ConfigDataBackFlowActivity p1)
	{
		if (!OperateBackFlowUtil.CheckActvityValid())
		{
			ClosePanel(null);
			return;
		}
		if (m_currIntent is UIIntentCustom uIIntentCustom && p1 != null)
		{
			uIIntentCustom.SetParam(m_clickActivityInfoKey, p1);
		}
		m_currPipeLineCtx.SetUpdateMask(2);
		StartUpdatePipeLine();
	}

	private void OnClickPanelExplainBtn(ConfigDataBackFlowActivity p1)
	{
		if (!OperateBackFlowUtil.CheckActvityValid())
		{
			ClosePanel(null);
		}
	}

	private void ClosePanel(UIControllerBase p1)
	{
		PlayUIProcess(m_activityUICtrl.CreateUIProcess(), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Stop();
			ReturnPrevUITask();
		});
	}

	private void UpdateAll(int p1 = 6908)
	{
		if (!OperateBackFlowUtil.CheckActvityValid())
		{
			ClosePanel(null);
			return;
		}
		if (p1 != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(p1);
		}
		m_currPipeLineCtx.SetUpdateMask(new int[1]);
		StartUpdatePipeLine();
	}

	private void UpdateSingle(ConfigDataBackFlowActivity p1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null }))
		{
			return;
		}
		if (!OperateBackFlowUtil.CheckActvityValid())
		{
			ClosePanel(null);
			return;
		}
		if (p1 == null)
		{
			UpdateAll();
			return;
		}
		if (m_currIntent is UIIntentCustom uIIntentCustom)
		{
			uIIntentCustom.SetParam(m_clickActivityInfoKey, p1);
		}
		m_currPipeLineCtx.SetUpdateMask(1);
		StartUpdatePipeLine();
	}

	private void OnUITaskStopOrPause(string p1)
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine && !m_currPipeLineCtx.m_isTaskResume && State == TaskState.Running && OperateBackFlowUtil.CheckActvityValid(p1: false))
		{
			m_currPipeLineCtx.SetUpdateMask(1);
			StartUpdatePipeLine();
		}
	}

	private void OnClickActivityItem(ConfigDataBackFlowActivity p1, ActivityParam p2)
	{
		if (!OperateBackFlowUtil.CheckActvityValid())
		{
			ClosePanel(null);
			return;
		}
		if (p1 == null)
		{
			UpdateAll();
			return;
		}
		switch (p1.ActivityClientType)
		{
		case BackFlowClientType.BackFlowClientType_Sign:
			GetDailySignReward(p1, p2);
			break;
		case BackFlowClientType.BackFlowClientType_Gift:
			m_giftConfig = p1;
			break;
		}
	}

	private void GetDailySignReward(ConfigDataBackFlowActivity p1, ActivityParam p2)
	{
		BackFlowActivityDailySignGetRewardNetTask backFlowActivityDailySignGetRewardNetTask = new BackFlowActivityDailySignGetRewardNetTask(p1, p2);
		backFlowActivityDailySignGetRewardNetTask.EventOnStop += (Task task) =>
		{
			BackFlowActivityDailySignGetRewardNetTask backFlowActivityDailySignGetRewardNetTask2 = task as BackFlowActivityDailySignGetRewardNetTask;
			if (backFlowActivityDailySignGetRewardNetTask2 != null && backFlowActivityDailySignGetRewardNetTask2.Result == 0)
			{
				ShowRewardUITask.StartUITask(backFlowActivityDailySignGetRewardNetTask2.RewardItems);
			}
			ProcessNetResult(backFlowActivityDailySignGetRewardNetTask2?.Result ?? 0, p1);
		};
		backFlowActivityDailySignGetRewardNetTask.Start();
	}

	private void PlayerContex_OnGiftStoreBuyNtf(string p1)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext)
		{
			GameDoPay.CheckOrderReward(() =>
			{
				ProcessNetResult(0, m_giftConfig);
			});
			ProcessNetResult(0, m_giftConfig);
		}
	}

	private void OnTaskMissionClick(ConfigDataBackFlowActivity p1, int p2)
	{
		if (OperateBackFlowUtil.IsMissionComplete(p2))
		{
			return;
		}
		if (!OperateBackFlowUtil.CanGetMissionReward(p2))
		{
			ConfigDataMissionInfo configDataMissionInfo = ConfigDataLoader.Instance.GetConfigDataMissionInfo(p2);
			if (configDataMissionInfo.CompleteCondList.Count >= 1 && WindowJump.CanJumpToMission(configDataMissionInfo.CompleteCondList.get_Item(0)))
			{
				WindowJump.JumpToMission(configDataMissionInfo.CompleteCondList.get_Item(0), m_currIntent);
			}
			return;
		}
		MissionCompletedConfirmReqNetTask missionCompletedConfirmReqNetTask = new MissionCompletedConfirmReqNetTask(p2);
		missionCompletedConfirmReqNetTask.EventOnStop += (Task task) =>
		{
			MissionCompletedConfirmReqNetTask missionCompletedConfirmReqNetTask2 = task as MissionCompletedConfirmReqNetTask;
			if (missionCompletedConfirmReqNetTask2 != null && missionCompletedConfirmReqNetTask2.Result == 0)
			{
				ShowRewardUITask.StartUITask(missionCompletedConfirmReqNetTask2.Rewards);
			}
			ProcessNetResult(missionCompletedConfirmReqNetTask2?.Result ?? 0, p1);
		};
		missionCompletedConfirmReqNetTask.Start();
	}

	private void OnOnTaskScoreItemClick(ConfigDataBackFlowActivity p1, int p2)
	{
		if (!OperateBackFlowUtil.CanGetScoreReward(p2))
		{
			return;
		}
		ConfigDataBackFlowMissionRewardInfo rewardInfo = OperateBackFlowUtil.GetRewardInfo(p1.BackFlowID);
		if (rewardInfo == null)
		{
			return;
		}
		int num = rewardInfo.BackFlowPoints.IndexOf(p2);
		if (num < 0)
		{
			Debug.LogError($"backflow OnOnTaskScoreItemClick score={p2},rewardid={rewardInfo.ID}");
			return;
		}
		BackFlowActivityMissionScoreGetRewardNetTask backFlowActivityMissionScoreGetRewardNetTask = new BackFlowActivityMissionScoreGetRewardNetTask(num + 1);
		backFlowActivityMissionScoreGetRewardNetTask.EventOnStop += (Task task) =>
		{
			BackFlowActivityMissionScoreGetRewardNetTask backFlowActivityMissionScoreGetRewardNetTask2 = task as BackFlowActivityMissionScoreGetRewardNetTask;
			if (backFlowActivityMissionScoreGetRewardNetTask2 != null && backFlowActivityMissionScoreGetRewardNetTask2.Result == 0)
			{
				ShowRewardUITask.StartUITask(backFlowActivityMissionScoreGetRewardNetTask2.RewardItems);
			}
			ProcessNetResult(backFlowActivityMissionScoreGetRewardNetTask2?.Result ?? 0, p1);
		};
		backFlowActivityMissionScoreGetRewardNetTask.Start();
	}

	private void ProcessNetResult(int p1, ConfigDataBackFlowActivity p2, bool p3 = true)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null }) || State != TaskState.Running)
		{
			return;
		}
		if (p1 == 6906)
		{
			UpdateAll(p3 ? 6908 : 0);
			return;
		}
		if ((p1 != 0) & p3)
		{
			CommonUtility.ShowErroCodesStringInfoAndSpecial(p1);
		}
		UpdateSingle(p2);
	}
}
