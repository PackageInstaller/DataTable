using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class TianDiJourneyTrophyUITask : UITask
{
	private TianDiJourneyTrophyUIController m_mainCtrl;

	private List<MissionType> m_sendMsgMissionTypes = new List<MissionType>();

	private List<BagItem> m_rewards = new List<BagItem>();

	private static readonly List<MissionType> m_missionTypeList = new List<MissionType>
	{
		MissionType.MissionType_Grow,
		MissionType.MissionType_GrowOverview,
		MissionType.MissionType_Campaign,
		MissionType.MissionType_CampaignOverview,
		MissionType.MissionType_Arena,
		MissionType.MissionType_ArenaOverview,
		MissionType.MissionType_Collection,
		MissionType.MissionType_CollectionOverview,
		MissionType.MissionType_Activity,
		MissionType.MissionType_ActivityOverview
	};

	private readonly LayerDesc[] m_layers = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "TianDiJourneyTrophyUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BadgePrefab_ABS/BadgeListUIPrefab.prefab"
		}
	};

	private readonly UIControllerDesc[] m_controllers = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "TianDiJourneyTrophyUILayer",
			m_attachPath = "./",
			m_ctrlName = "TianDiJourneyTrophyUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.TianDiJourneyTrophyUIController")
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layers;

	protected override UIControllerDesc[] UICtrlDescArray => m_controllers;

	public static bool CanOpen(bool _1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return false;
		}
		int _2 = 0;
		if (!projectUPlayerContext.GamePlayer._0024bUD(GameFunctionType.GameFunctionType_TiandiJourneyMilestone, out _2))
		{
			if (_1)
			{
				CommonUtility.ShowErroCodesStringInfoAndSpecial(_2);
			}
			return false;
		}
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_TiandiJourney, _1))
		{
			return false;
		}
		return true;
	}

	public static bool HaveRedMark()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null }))
		{
			return false;
		}
		bool flag = false;
		if (CanOpen(_1: false))
		{
			foreach (MissionType missionType in m_missionTypeList)
			{
				if (IsMissionWaitForComplete(missionType))
				{
					flag = true;
					break;
				}
			}
		}
		Singleton<RedPointSystem>.Instance._0024Qpb(RedPointSystem.E_UIList.E_MAIN_TIANDIJOURNEY_TROPHY, flag ? 1 : 0);
		return flag;
	}

	public static void StartTask(UIIntent _1, Action _1 = null)
	{
		if (CanOpen(_1: true))
		{
			UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(TianDiJourneyTrophyUITask).Name);
			UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1);
		}
	}

	public TianDiJourneyTrophyUITask(string _1)
		: base("TianDiJourneyTrophyUITask")
	{
	}

	public static ConfigDataBadgeTypeInfo GetTrophyConfigInfo()
	{
		return ConfigDataLoader.Instance.GetAllConfigDataBadgeTypeInfo().get_Item(1);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as TianDiJourneyTrophyUIController;
		m_mainCtrl.SetButtonClickListener("m_backBtn", OnBackBtnClick);
		m_mainCtrl.SetButtonClickListener("m_explainBtn", OnExplainBtnClick);
		m_mainCtrl.SetButtonClickListener("m_travelBtn", OnTianDiJourneyBtnClick);
	}

	protected override void UpdateView()
	{
		bool flag = m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine;
		if (flag)
		{
			PlayUIProcess(m_mainCtrl.CreateEffect("Show"));
			SendMissionCompleteMsg();
		}
		m_mainCtrl.UpdateView(flag);
	}

	private void SendMissionCompleteMsg()
	{
		m_sendMsgMissionTypes.Clear();
		m_rewards.Clear();
		foreach (MissionType missionType in m_missionTypeList)
		{
			if (IsMissionWaitForComplete(missionType))
			{
				m_sendMsgMissionTypes.Add(missionType);
			}
		}
		if (m_sendMsgMissionTypes.Count > 0)
		{
			SendMissionTypeCompleteMsg(m_sendMsgMissionTypes.get_Item(0));
		}
	}

	private void OnMissionTypeConfirmAck(Task _1)
	{
		MissionCompletedAllConfirmReqNetTask missionCompletedAllConfirmReqNetTask = _1 as MissionCompletedAllConfirmReqNetTask;
		m_sendMsgMissionTypes.Remove(missionCompletedAllConfirmReqNetTask.MissionType);
		if (missionCompletedAllConfirmReqNetTask.Result == 0)
		{
			foreach (BagItem reward in missionCompletedAllConfirmReqNetTask.Rewards)
			{
				if (reward.ItemConfig.FunType != ItemFunType.ItemFunType_AddPrize)
				{
					m_rewards.Add(reward);
				}
			}
		}
		else
		{
			CommonUtility.ShowErrorCodeStringInfo(missionCompletedAllConfirmReqNetTask.Result);
		}
		if (m_sendMsgMissionTypes.Count == 0)
		{
			OnAllMissionTypeConfirm();
		}
		else
		{
			SendMissionTypeCompleteMsg(m_sendMsgMissionTypes.get_Item(0));
		}
	}

	private void SendMissionTypeCompleteMsg(MissionType _1)
	{
		MissionCompletedAllConfirmReqNetTask missionCompletedAllConfirmReqNetTask = new MissionCompletedAllConfirmReqNetTask(_1);
		missionCompletedAllConfirmReqNetTask.EventOnStop += OnMissionTypeConfirmAck;
		missionCompletedAllConfirmReqNetTask.Start();
	}

	private void SendUpdateBusinessCardMsg()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return;
		}
		BusinessCardGetNetTask netTask = new BusinessCardGetNetTask(projectUPlayerContext.GamePlayer._0024ojD());
		netTask.EventOnStop += (Task task) =>
		{
			if ((task as BusinessCardGetNetTask).Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(netTask.Result);
			}
			StartUpdatePipeLine();
		};
		netTask.Start();
	}

	private void OnAllMissionTypeConfirm()
	{
		if (m_rewards.Count > 0)
		{
			ShowRewardUITask.StartUITask(m_rewards);
		}
		HaveRedMark();
		StartUpdatePipeLine();
		SendUpdateBusinessCardMsg();
	}

	private static bool IsMissionWaitForComplete(MissionType _1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return false;
		}
		foreach (ILBGamePlayerProcessingMissionBase item in projectUPlayerContext.GamePlayer._0024KxD())
		{
			if (item._0024RHe().MissionType == _1 && item._0024tHe())
			{
				return true;
			}
		}
		return false;
	}

	private void OnBackBtnClick(UIControllerBase _1)
	{
		ReturnPrevUITask();
		Pause();
	}

	private void OnExplainBtnClick(UIControllerBase _1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_TiandiJourneyMilestone);
	}

	private void OnTianDiJourneyBtnClick(UIControllerBase _1)
	{
		TianDiJourneyUITask.StartTask(m_currIntent, () =>
		{
			Pause();
			UIManager.Instance.FindUITaskWithName(typeof(TianDiJourneyUITask).Name)?.ReturnFromRedirectPipLineOnLoadAllResCompleted();
		});
	}
}
