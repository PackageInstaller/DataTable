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

public class NewBossChallengeRewardUITask(string _1) : UITask(_1)
{
	protected enum PipeLineStateMaskType
	{
		ChangeMode,
		RefreshView
	}

	private int m_entryId;

	private List<int> m_rankRewardIdList = new List<int>();

	private RankingListInfo m_rankingListInfo;

	private NewBossChallengeRewardUIController m_mainCtrl;

	private List<ILBGamePlayerProcessingMissionBase> m_processingMissions = new List<ILBGamePlayerProcessingMissionBase>();

	private List<ConfigDataMissionInfo> m_completedMissionList = new List<ConfigDataMissionInfo>();

	private NewBossChallengeServerRewardUIController m_serverRewardCtrl;

	private NewBossChallengeRankRewardUIController m_rankRewardCtrl;

	private const string m_serverRewardMode = "ServerRewardMode";

	private const string m_rankRewardMode = "RankRewardMode";

	private const string ParamKey_EntryId = "EntryId";

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "NewBossChallengeRewardUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BossChallengePrefab_ABS/BosschallengeRewardPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[3]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "NewBossChallengeRewardUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.NewBossChallengeRewardUIController"),
			m_ctrlName = "NewBossChallengeRewardUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "NewBossChallengeRewardUILayer",
			m_attachPath = "./PanelGroup/ServerRewardPanel",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.NewBossChallengeServerRewardUIController"),
			m_ctrlName = "NewBossChallengeServerRewardUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "NewBossChallengeRewardUILayer",
			m_attachPath = "./PanelGroup/RankRewardPanel",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.NewBossChallengeRankRewardUIController"),
			m_ctrlName = "NewBossChallengeRankRewardUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartTask(UIIntent _1, Action<bool> _1 = null, Action<bool> _1 = null)
	{
		int num = GameStaticVar.gamePlayer._0024spd();
		if (num != 0)
		{
			UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(NewBossChallengeRewardUITask).Name);
			uIIntentReturnable.SetParam("EntryId", num);
			UIManager.Instance.StartUITaskWithPrepare(uIIntentReturnable, _1, _1: true, _1);
		}
	}

	public override void PrepareForStartOrResume(UIIntent _1, Action<bool> _1)
	{
		if (_1 is UIIntentCustom && _1 != null)
		{
			CommonActivityRankUITask.SendRankingListReq(RankingListType.RankingListType_BossChallengeExTotalScore, GameStaticVar.gamePlayer._0024spd(), _1);
		}
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnResume(_1, _1);
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_closeButton", null);
			m_mainCtrl.SetButtonClickListener("m_blackBGButton", null);
			m_mainCtrl.SetButtonClickListener("m_servrRewardLight", null);
			m_mainCtrl.SetButtonClickListener("m_rankRewardLight", null);
		}
		if (m_serverRewardCtrl != null)
		{
			m_serverRewardCtrl.EventOnGetRewardButtonClick -= OnGetServerMissionRewardButtonClick;
		}
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as NewBossChallengeRewardUIController;
		}
		if (m_uiCtrlArray.Length != 0)
		{
			m_serverRewardCtrl = m_uiCtrlArray[1] as NewBossChallengeServerRewardUIController;
		}
		if (m_uiCtrlArray.Length > 1)
		{
			m_rankRewardCtrl = m_uiCtrlArray[2] as NewBossChallengeRankRewardUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_closeButton", OnBackCb);
			m_mainCtrl.SetButtonClickListener("m_blackBGButton", OnBackCb);
			m_mainCtrl.SetButtonClickListener("m_servrRewardLight", OnServerRewardPanelTabClick);
			m_mainCtrl.SetButtonClickListener("m_rankRewardLight", OnRankRewardPanelTabClick);
		}
		if (m_serverRewardCtrl != null)
		{
			m_serverRewardCtrl.EventOnGetRewardButtonClick += OnGetServerMissionRewardButtonClick;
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
			foreach (ConfigDataBossChallengeExRankRewardInfo value in ConfigDataLoader.Instance.GetAllConfigDataBossChallengeExRankRewardInfo().Values)
			{
				if (value.EntryId == m_entryId)
				{
					m_rankRewardIdList.Add(value.ID);
				}
			}
			string text = RankingListHelper._0024vkb(RankingListType.RankingListType_BossChallengeExTotalScore, m_playerContext.GamePlayer._0024spd());
			m_rankingListInfo = m_playerContext.GamePlayer._0024BUd(text);
		}
		if ((!IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.ChangeMode) && !IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.RefreshView)) || !(m_currMode == "ServerRewardMode"))
		{
			return;
		}
		m_processingMissions.Clear();
		m_completedMissionList.Clear();
		List<ILBGamePlayerProcessingMissionBase>  = new List<ILBGamePlayerProcessingMissionBase>();
		List<ConfigDataMissionInfo> _2 = new List<ConfigDataMissionInfo>();
		CommonActivityAchievementUITask.GetMissionList(MissionType.MissionType_GlobalBossChallengeEx, ref , ref _2);
		ConfigDataBossChallengeExEntryInfo configDataBossChallengeExEntryInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeExEntryInfo(m_entryId);
		foreach (ILBGamePlayerProcessingMissionBase item in )
		{
			if (configDataBossChallengeExEntryInfo.MissionList.Contains(item._0024GBe()))
			{
				m_processingMissions.Add(item);
			}
		}
		foreach (ConfigDataMissionInfo item2 in _2)
		{
			if (configDataBossChallengeExEntryInfo.MissionList.Contains(item2.ID))
			{
				m_completedMissionList.Add(item2);
			}
		}
	}

	protected override void UpdateView()
	{
		if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.ChangeMode))
		{
			m_mainCtrl.UpdatePanel(m_entryId, "ServerRewardMode" == m_currMode);
		}
		NewBossChallengeUtils.UpdateRedPoint();
		switch (m_currMode)
		{
		case "ServerRewardMode":
			m_serverRewardCtrl.UpdatePanel(m_processingMissions, m_completedMissionList);
			break;
		case "RankRewardMode":
			m_rankRewardCtrl.UpdatePanel(m_rankRewardIdList, m_rankingListInfo);
			break;
		}
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
		}
	}

	private void OnBackCb(UIControllerBase _1)
	{
		Debug.Log("NewBossChallengeRewardUITask.OnBackCb");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, delegate
		{
			ReturnPrevUITask();
			Pause();
		});
	}

	private void OnServerRewardPanelTabClick(UIControllerBase _1)
	{
		Debug.Log("NewBossChallengeRewardUITask.OnServerRewardPanelTabClick");
		SwitchMode("ServerRewardMode");
	}

	private void OnRankRewardPanelTabClick(UIControllerBase _1)
	{
		Debug.Log("NewBossChallengeRewardUITask.OnRankRewardPanelTabClick");
		SwitchMode("RankRewardMode");
	}

	private void OnGetServerMissionRewardButtonClick(int _1)
	{
		Debug.Log("NewBossChallengeRewardUITask.OnGetServerMissionRewardButtonClick");
		ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = m_playerContext.GamePlayer._0024URD(_1);
		if (m_playerContext.GamePlayer._0024VsD(iLBGamePlayerProcessingMissionBase))
		{
			MessageBox.Show(ConfigDataUtils._0024KGb(StringTableId.StringTableId_DailyMissionGetReward_ArrestWarrantTicketFullTip), () =>
			{
				MissionCompletedConfirmReqNetTask missionCompletedConfirmReqNetTask2 = new MissionCompletedConfirmReqNetTask(_1);
				missionCompletedConfirmReqNetTask2.EventOnStop += OnMissionCompletedConfirmAck;
				missionCompletedConfirmReqNetTask2.Start();
			}, null);
		}
		else
		{
			MissionCompletedConfirmReqNetTask missionCompletedConfirmReqNetTask = new MissionCompletedConfirmReqNetTask(_1);
			missionCompletedConfirmReqNetTask.EventOnStop += OnMissionCompletedConfirmAck;
			missionCompletedConfirmReqNetTask.Start();
		}
	}

	private void OnMissionCompletedConfirmAck(Task _1)
	{
		if (!(_1 is MissionCompletedConfirmReqNetTask missionCompletedConfirmReqNetTask))
		{
			Debug.LogError("MissionCompletedConfirmReqNetTask == null");
		}
		else if (missionCompletedConfirmReqNetTask.IsNetworkError)
		{
			Debug.LogError("MissionCompletedConfirmReqNetTask.IsNetworkError");
		}
		else if (missionCompletedConfirmReqNetTask.Result == 0)
		{
			if (missionCompletedConfirmReqNetTask.Rewards.Count > 0)
			{
				ShowRewardUITask.StartUITask(missionCompletedConfirmReqNetTask.Rewards);
			}
			else if (GameStaticVar.gamePlayer._0024VsD(missionCompletedConfirmReqNetTask.MissionInfo))
			{
				CommonLogicUtil.ConvertDropIdToBagItemBase(m_playerContext.GamePlayer._0024bSD(missionCompletedConfirmReqNetTask.MissionInfo._0024GBe()), out var _2);
				ShowRewardUITask.StartUITask(_2);
			}
			EnablePipelineStateMask(PipeLineStateMaskType.RefreshView);
			StartUpdatePipeLine();
		}
		else
		{
			CommonUtility.ShowErrorCodeStringInfo(missionCompletedConfirmReqNetTask.Result);
		}
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_entryId = uIIntentCustom.GetStructParam<int>("EntryId");
		}
		m_currMode = "ServerRewardMode";
		EnablePipelineStateMask(PipeLineStateMaskType.ChangeMode);
	}

	private void SwitchMode(string _1, bool _1 = false)
	{
		if (!(m_currMode == _1) || _1)
		{
			EnablePipelineStateMask(PipeLineStateMaskType.ChangeMode);
			m_currMode = _1;
			StartUpdatePipeLine();
		}
	}

	protected bool IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType _1)
	{
		return m_currPipeLineCtx.IsNeedUpdate((int)_1);
	}

	protected void EnablePipelineStateMask(PipeLineStateMaskType _1)
	{
		GetPipeLineCtx().AddUpdateMask((int)_1);
	}
}
