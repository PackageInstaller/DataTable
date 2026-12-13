using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class RiftReviewMissionUITask(string _1) : UITask("RiftReviewMissionUITask")
{
	private RiftReviewMissionUIController m_mainUICtrl;

	private MissionType m_missionType;

	private List<ConfigDataMissionInfo> m_missionList = new List<ConfigDataMissionInfo>();

	private Action m_onClose;

	private bool m_showOnceTaskButton;

	private int m_waiting4ConfirmMissionCount;

	public const string TaskName = "RiftReviewMissionUITask";

	public const string ParamKey4MissionType = "MissionType";

	public const string ParamKey4OnClose = "OnClose";

	public const string ParamKey4ShowOnceTakeButton = "ShowOnceTaskButton";

	protected override LayerDesc[] LayerDescArray => new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "RiftReviewMissionUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/TheShadowPrefab_ABS/TheShadowChallengeTaskUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	protected override UIControllerDesc[] UICtrlDescArray => new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_ctrlName = "RiftReviewMissionUIController",
			m_attachLayerName = "RiftReviewMissionUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.RiftReviewMissionUIController")
		}
	};

	public static RiftReviewMissionUITask StartUITask(MissionType _1, UIIntent _1 = null, Action _1 = null, Action<bool> _1 = null, Action _1 = null, bool _1 = false)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom("RiftReviewMissionUITask");
		uIIntentCustom.SetParam("MissionType", _1);
		uIIntentCustom.SetParam("OnClose", _1);
		uIIntentCustom.SetParam("ShowOnceTaskButton", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, true) is RiftReviewMissionUITask result))
		{
			Debug.LogError("start RiftReviewMissionUITask failure");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnStart(_1, _1);
	}

	protected override void OnPause()
	{
		UnRegisterEvent();
		base.OnPause();
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		RegisterEvent();
		return base.OnResume(_1, _1);
	}

	protected override void OnStop()
	{
		UnRegisterEvent();
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainUICtrl = m_uiCtrlArray[0] as RiftReviewMissionUIController;
			RegisterEvent();
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		m_missionList.Clear();
		m_waiting4ConfirmMissionCount = 0;
		foreach (ILBGamePlayerProcessingMissionBase item in GameStaticVar.gamePlayer._0024TRD(m_missionType))
		{
			ConfigDataMissionInfo configDataMissionInfo = item._0024FBe();
			MissionStateEnum missionStateEnum = ((!item._0024hBe()) ? MissionStateEnum.IsProcessing : MissionStateEnum.CompletedWaitConfirm);
			if (missionStateEnum == MissionStateEnum.CompletedWaitConfirm)
			{
				m_waiting4ConfirmMissionCount++;
			}
			m_missionList.Add(new ConfigDataMissionInfo(configDataMissionInfo)
			{
				m_missionState = missionStateEnum,
				m_currentProgress = item._0024HBe(),
				m_maxProgress = item._0024iBe()
			});
		}
		List<ConfigDataMissionInfo> receivedMissionInfosByType = CommonLogicUtil.GetReceivedMissionInfosByType(GameStaticVar.gamePlayer._0024uRD(), m_missionType);
		m_missionList.AddRange(receivedMissionInfosByType);
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainUICtrl.CreateUIProcess());
		}
		m_mainUICtrl.UpdateView(m_missionList, m_missionType);
		if (m_showOnceTaskButton && m_waiting4ConfirmMissionCount > 0)
		{
			m_mainUICtrl.ShowOnceTakeButton();
		}
		else
		{
			m_mainUICtrl.ShowOnceTakeButton(_1: false);
		}
		RiftReviewUtils.UpdateRedPoint();
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_missionType = uIIntentCustom.GetStructParam<MissionType>("MissionType");
			m_onClose = uIIntentCustom.GetClassParam<Action>("OnClose");
			m_showOnceTaskButton = uIIntentCustom.GetStructParam<bool>("ShowOnceTaskButton");
		}
	}

	private void RegisterEvent()
	{
		if (m_mainUICtrl != null)
		{
			m_mainUICtrl.SetButtonClickListener("m_closeButton", OnCloseBtnClicked);
			m_mainUICtrl.SetButtonClickListener("m_onceTakeButton", OnOnceTaskButtonClick);
			m_mainUICtrl.EventOnRewardBtnClicked += OnRewardBtnClicked;
		}
	}

	private void UnRegisterEvent()
	{
		if (m_mainUICtrl != null)
		{
			m_mainUICtrl.SetButtonClickListener("m_closeButton", null);
			m_mainUICtrl.SetButtonClickListener("m_onceTakeButton", null);
			m_mainUICtrl.EventOnRewardBtnClicked -= OnRewardBtnClicked;
		}
	}

	private void OnCloseBtnClicked(UIControllerBase _1)
	{
		PlayUIProcess(m_mainUICtrl.CreateUIProcess(_1: false), _1: true, delegate
		{
			Action onClose = m_onClose;
			if (onClose != null)
			{
				onClose();
				m_onClose = null;
			}
			Pause();
		});
	}

	private void OnRewardBtnClicked(int _1)
	{
		MissionCompletedConfirmReqNetTask missionCompletedConfirmReqNetTask = new MissionCompletedConfirmReqNetTask(_1);
		missionCompletedConfirmReqNetTask.EventOnStop += (Task task) =>
		{
			if (!(task is MissionCompletedConfirmReqNetTask missionCompletedConfirmReqNetTask2))
			{
				Debug.LogError("RiftReviewMissionUITask :: mission completed request equals to null");
			}
			else if (missionCompletedConfirmReqNetTask2.IsNetworkError)
			{
				Debug.LogError("RiftReviewMissionUITask :: mission completed request.IsNetworkError");
			}
			else if (missionCompletedConfirmReqNetTask2.Result == 0)
			{
				StartUpdatePipeLine();
				ShowRewardUITask.StartUITask(missionCompletedConfirmReqNetTask2.Rewards);
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(missionCompletedConfirmReqNetTask2.Result);
			}
		};
		missionCompletedConfirmReqNetTask.Start();
	}

	private void OnOnceTaskButtonClick(UIControllerBase _1)
	{
		MissionCompletedAllConfirmReqNetTask missionCompletedAllConfirmReqNetTask = new MissionCompletedAllConfirmReqNetTask((_1 as RiftReviewMissionUIController).MissionType);
		missionCompletedAllConfirmReqNetTask.EventOnStop += OnMissionCompletedAllConfirmAck;
		missionCompletedAllConfirmReqNetTask.Start();
	}

	private void OnMissionCompletedAllConfirmAck(Task _1)
	{
		if (!(_1 is MissionCompletedAllConfirmReqNetTask missionCompletedAllConfirmReqNetTask))
		{
			Debug.LogError("MissionCompletedAllConfirmReqNetTask == null");
			return;
		}
		if (missionCompletedAllConfirmReqNetTask.IsNetworkError)
		{
			Debug.LogError("MissionCompletedAllConfirmReqNetTask.IsNetworkError");
			return;
		}
		List<BagItem> list = new List<BagItem>();
		if (missionCompletedAllConfirmReqNetTask.Result == 0)
		{
			foreach (BagItem reward in missionCompletedAllConfirmReqNetTask.Rewards)
			{
				list.Add(UIUtility.ConvertBagItemToRewardItem(reward, RewardItemWithTagUIController.ERewardState.None));
			}
			if (GameStaticVar.gamePlayer._0024KeD())
			{
				foreach (BagItem noviceSpeedReward in missionCompletedAllConfirmReqNetTask.NoviceSpeedRewards)
				{
					list.Add(UIUtility.ConvertBagItemToRewardItem(noviceSpeedReward, RewardItemWithTagUIController.ERewardState.ExtraReward));
				}
			}
		}
		StartUpdatePipeLine();
		ShowRewardUITask.StartUITask(list);
	}
}
