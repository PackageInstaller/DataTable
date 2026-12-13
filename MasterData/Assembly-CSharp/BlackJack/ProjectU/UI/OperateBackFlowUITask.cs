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

public class OperateBackFlowUITask(string _1) : UITask(typeof(OperateBackFlowUITask).Name)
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

	public static void StartTask(UIIntent _1 = null, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(OperateBackFlowUITask).Name);
		UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1);
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitPipeline(_1);
		UIUtility.RefreshUISound();
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeline(_1);
		UIUtility.RefreshUISound();
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		UIUtility.RefreshUISound();
		return base.OnNewIntent(_1, _1);
	}

	protected override void OnPause()
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGiftStoreBuyItemNtf -= PlayerContex_OnGiftStoreBuyNtf;
		}
		Singleton<EventManager>.Instance._0024PNb<string>(EventID.UITask_OnPause, OnUITaskStopOrPause);
		base.OnPause();
	}

	protected override void OnStop()
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGiftStoreBuyItemNtf -= PlayerContex_OnGiftStoreBuyNtf;
		}
		Singleton<EventManager>.Instance._0024PNb<string>(EventID.UITask_OnPause, OnUITaskStopOrPause);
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
			m_activityList.Sort((ConfigDataBackFlowActivity configDataBackFlowActivity4, ConfigDataBackFlowActivity configDataBackFlowActivity3) => (configDataBackFlowActivity3.Order != configDataBackFlowActivity4.Order) ? (configDataBackFlowActivity3.Order - configDataBackFlowActivity4.Order) : (configDataBackFlowActivity3.ID - configDataBackFlowActivity4.ID));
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
			ConfigDataBackFlowActivity configDataBackFlowActivity2 = uIIntentCustom?.GetClassParam<ConfigDataBackFlowActivity>(m_clickActivityInfoKey);
			m_activityUICtrl.UpdateInfo(configDataBackFlowActivity2);
		}
	}

	private void InitPipeline(UIIntent _1)
	{
		UITaskPipeLineCtx pipeLineCtx = GetPipeLineCtx();
		ConfigDataBackFlowActivity configDataBackFlowActivity = ((_1 is UIIntentCustom uIIntentCustom) ? uIIntentCustom.GetClassParam<ConfigDataBackFlowActivity>(m_clickActivityInfoKey) : null);
		Singleton<EventManager>.Instance._0024nNb<string>(EventID.UITask_OnPause, OnUITaskStopOrPause);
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

	private void OnClickActivityBtn(ConfigDataBackFlowActivity _1)
	{
		if (!OperateBackFlowUtil.CheckActvityValid())
		{
			ClosePanel(null);
			return;
		}
		if (m_currIntent is UIIntentCustom uIIntentCustom && _1 != null)
		{
			uIIntentCustom.SetParam(m_clickActivityInfoKey, _1);
		}
		m_currPipeLineCtx.SetUpdateMask(2);
		StartUpdatePipeLine();
	}

	private void OnClickPanelExplainBtn(ConfigDataBackFlowActivity _1)
	{
		if (!OperateBackFlowUtil.CheckActvityValid())
		{
			ClosePanel(null);
		}
	}

	private void ClosePanel(UIControllerBase _1)
	{
		PlayUIProcess(m_activityUICtrl.CreateUIProcess(), _1: true, delegate
		{
			Stop();
			ReturnPrevUITask();
		});
	}

	private void UpdateAll(int _1 = 6908)
	{
		if (!OperateBackFlowUtil.CheckActvityValid())
		{
			ClosePanel(null);
			return;
		}
		if (_1 != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(_1);
		}
		m_currPipeLineCtx.SetUpdateMask(new int[1]);
		StartUpdatePipeLine();
	}

	private void UpdateSingle(ConfigDataBackFlowActivity _1)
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
		if (_1 == null)
		{
			UpdateAll();
			return;
		}
		if (m_currIntent is UIIntentCustom uIIntentCustom)
		{
			uIIntentCustom.SetParam(m_clickActivityInfoKey, _1);
		}
		m_currPipeLineCtx.SetUpdateMask(1);
		StartUpdatePipeLine();
	}

	private void OnUITaskStopOrPause(string _1)
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine && !m_currPipeLineCtx.m_isTaskResume && State == TaskState.Running && OperateBackFlowUtil.CheckActvityValid(_1: false))
		{
			m_currPipeLineCtx.SetUpdateMask(1);
			StartUpdatePipeLine();
		}
	}

	private void OnClickActivityItem(ConfigDataBackFlowActivity _1, ActivityParam _1)
	{
		if (!OperateBackFlowUtil.CheckActvityValid())
		{
			ClosePanel(null);
			return;
		}
		if (_1 == null)
		{
			UpdateAll();
			return;
		}
		switch (_1.ActivityClientType)
		{
		case BackFlowClientType.BackFlowClientType_Sign:
			GetDailySignReward(_1, _1);
			break;
		case BackFlowClientType.BackFlowClientType_Gift:
			m_giftConfig = _1;
			break;
		}
	}

	private void GetDailySignReward(ConfigDataBackFlowActivity _1, ActivityParam _1)
	{
		BackFlowActivityDailySignGetRewardNetTask backFlowActivityDailySignGetRewardNetTask = new BackFlowActivityDailySignGetRewardNetTask(_1, _1);
		backFlowActivityDailySignGetRewardNetTask.EventOnStop += (Task task) =>
		{
			BackFlowActivityDailySignGetRewardNetTask backFlowActivityDailySignGetRewardNetTask2 = task as BackFlowActivityDailySignGetRewardNetTask;
			if (backFlowActivityDailySignGetRewardNetTask2 != null && backFlowActivityDailySignGetRewardNetTask2.Result == 0)
			{
				ShowRewardUITask.StartUITask(backFlowActivityDailySignGetRewardNetTask2.RewardItems);
			}
			ProcessNetResult(backFlowActivityDailySignGetRewardNetTask2?.Result ?? 0, _1);
		};
		backFlowActivityDailySignGetRewardNetTask.Start();
	}

	private void PlayerContex_OnGiftStoreBuyNtf(string _1)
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

	private void OnTaskMissionClick(ConfigDataBackFlowActivity _1, int _1)
	{
		if (OperateBackFlowUtil.IsMissionComplete(_1))
		{
			return;
		}
		if (!OperateBackFlowUtil.CanGetMissionReward(_1))
		{
			ConfigDataMissionInfo configDataMissionInfo = ConfigDataLoader.Instance.GetConfigDataMissionInfo(_1);
			if (configDataMissionInfo.CompleteCondList.Count >= 1 && WindowJump.CanJumpToMission(configDataMissionInfo.CompleteCondList.get_Item(0)))
			{
				WindowJump.JumpToMission(configDataMissionInfo.CompleteCondList.get_Item(0), m_currIntent);
			}
			return;
		}
		MissionCompletedConfirmReqNetTask missionCompletedConfirmReqNetTask = new MissionCompletedConfirmReqNetTask(_1);
		missionCompletedConfirmReqNetTask.EventOnStop += (Task task) =>
		{
			MissionCompletedConfirmReqNetTask missionCompletedConfirmReqNetTask2 = task as MissionCompletedConfirmReqNetTask;
			if (missionCompletedConfirmReqNetTask2 != null && missionCompletedConfirmReqNetTask2.Result == 0)
			{
				ShowRewardUITask.StartUITask(missionCompletedConfirmReqNetTask2.Rewards);
			}
			ProcessNetResult(missionCompletedConfirmReqNetTask2?.Result ?? 0, _1);
		};
		missionCompletedConfirmReqNetTask.Start();
	}

	private void OnOnTaskScoreItemClick(ConfigDataBackFlowActivity _1, int _1)
	{
		if (!OperateBackFlowUtil.CanGetScoreReward(_1))
		{
			return;
		}
		ConfigDataBackFlowMissionRewardInfo rewardInfo = OperateBackFlowUtil.GetRewardInfo(_1.BackFlowID);
		if (rewardInfo == null)
		{
			return;
		}
		int num = rewardInfo.BackFlowPoints.IndexOf(_1);
		if (num < 0)
		{
			Debug.LogError($"backflow OnOnTaskScoreItemClick score={_1},rewardid={rewardInfo.ID}");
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
			ProcessNetResult(backFlowActivityMissionScoreGetRewardNetTask2?.Result ?? 0, _1);
		};
		backFlowActivityMissionScoreGetRewardNetTask.Start();
	}

	private void ProcessNetResult(int _1, ConfigDataBackFlowActivity _1, bool _1 = true)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null }) || State != TaskState.Running)
		{
			return;
		}
		if (_1 == 6906)
		{
			UpdateAll(_1 ? 6908 : 0);
			return;
		}
		if ((_1 != 0) & _1)
		{
			CommonUtility.ShowErroCodesStringInfoAndSpecial(_1);
		}
		UpdateSingle(_1);
	}
}
