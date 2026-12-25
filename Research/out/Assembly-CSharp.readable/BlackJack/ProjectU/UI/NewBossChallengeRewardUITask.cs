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

public class NewBossChallengeRewardUITask(string p1) : UITask(p1)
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

	public static void StartTask(UIIntent p1, Action<bool> p2 = null, Action<bool> p3 = null)
	{
		int num = GameStaticVar.gamePlayer._0024yUd();
		if (num != 0)
		{
			UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(NewBossChallengeRewardUITask).Name);
			uIIntentReturnable.SetParam("EntryId", num);
			UIManager.Instance.StartUITaskWithPrepare(uIIntentReturnable, p2, p3: true, p3);
		}
	}

	public override void PrepareForStartOrResume(UIIntent p1, Action<bool> p2)
	{
		if (p1 is UIIntentCustom && p2 != null)
		{
			CommonActivityRankUITask.SendRankingListReq(RankingListType.RankingListType_BossChallengeExTotalScore, GameStaticVar.gamePlayer._0024yUd(), p2);
		}
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnResume(p1, p2);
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
			string p = RankingListHelper._0024Elb(RankingListType.RankingListType_BossChallengeExTotalScore, m_playerContext.GamePlayer._0024yUd());
			m_rankingListInfo = m_playerContext.GamePlayer._0024NaD(p);
		}
		if ((!IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.ChangeMode) && !IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.RefreshView)) || !(m_currMode == "ServerRewardMode"))
		{
			return;
		}
		m_processingMissions.Clear();
		m_completedMissionList.Clear();
		List<ILBGamePlayerProcessingMissionBase> p2 = new List<ILBGamePlayerProcessingMissionBase>();
		List<ConfigDataMissionInfo> p3 = new List<ConfigDataMissionInfo>();
		CommonActivityAchievementUITask.GetMissionList(MissionType.MissionType_GlobalBossChallengeEx, ref p2, ref p3);
		ConfigDataBossChallengeExEntryInfo configDataBossChallengeExEntryInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeExEntryInfo(m_entryId);
		foreach (ILBGamePlayerProcessingMissionBase item in p2)
		{
			if (configDataBossChallengeExEntryInfo.MissionList.Contains(item._0024Hje()))
			{
				m_processingMissions.Add(item);
			}
		}
		foreach (ConfigDataMissionInfo item2 in p3)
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
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
	}

	private void OnBackCb(UIControllerBase p1)
	{
		Debug.Log("NewBossChallengeRewardUITask.OnBackCb");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			ReturnPrevUITask();
			Pause();
		});
	}

	private void OnServerRewardPanelTabClick(UIControllerBase p1)
	{
		Debug.Log("NewBossChallengeRewardUITask.OnServerRewardPanelTabClick");
		SwitchMode("ServerRewardMode");
	}

	private void OnRankRewardPanelTabClick(UIControllerBase p1)
	{
		Debug.Log("NewBossChallengeRewardUITask.OnRankRewardPanelTabClick");
		SwitchMode("RankRewardMode");
	}

	private void OnGetServerMissionRewardButtonClick(int p1)
	{
		Debug.Log("NewBossChallengeRewardUITask.OnGetServerMissionRewardButtonClick");
		ILBGamePlayerProcessingMissionBase p2 = m_playerContext.GamePlayer._0024oyD(p1);
		if (m_playerContext.GamePlayer._0024pYD(p2))
		{
			MessageBox.Show(ConfigDataUtils._0024thb(StringTableId.StringTableId_DailyMissionGetReward_ArrestWarrantTicketFullTip), () =>
			{
				MissionCompletedConfirmReqNetTask missionCompletedConfirmReqNetTask2 = new MissionCompletedConfirmReqNetTask(p1);
				missionCompletedConfirmReqNetTask2.EventOnStop += OnMissionCompletedConfirmAck;
				missionCompletedConfirmReqNetTask2.Start();
			}, null);
		}
		else
		{
			MissionCompletedConfirmReqNetTask missionCompletedConfirmReqNetTask = new MissionCompletedConfirmReqNetTask(p1);
			missionCompletedConfirmReqNetTask.EventOnStop += OnMissionCompletedConfirmAck;
			missionCompletedConfirmReqNetTask.Start();
		}
	}

	private void OnMissionCompletedConfirmAck(Task p1)
	{
		if (!(p1 is MissionCompletedConfirmReqNetTask missionCompletedConfirmReqNetTask))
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
			else if (GameStaticVar.gamePlayer._0024pYD(missionCompletedConfirmReqNetTask.MissionInfo))
			{
				CommonLogicUtil.ConvertDropIdToBagItemBase(m_playerContext.GamePlayer._0024UYD(missionCompletedConfirmReqNetTask.MissionInfo._0024Hje()), out var p2);
				ShowRewardUITask.StartUITask(p2);
			}
			EnablePipelineStateMask(PipeLineStateMaskType.RefreshView);
			StartUpdatePipeLine();
		}
		else
		{
			CommonUtility.ShowErrorCodeStringInfo(missionCompletedConfirmReqNetTask.Result);
		}
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_entryId = uIIntentCustom.GetStructParam<int>("EntryId");
		}
		m_currMode = "ServerRewardMode";
		EnablePipelineStateMask(PipeLineStateMaskType.ChangeMode);
	}

	private void SwitchMode(string p1, bool p2 = false)
	{
		if (!(m_currMode == p1) || p2)
		{
			EnablePipelineStateMask(PipeLineStateMaskType.ChangeMode);
			m_currMode = p1;
			StartUpdatePipeLine();
		}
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
