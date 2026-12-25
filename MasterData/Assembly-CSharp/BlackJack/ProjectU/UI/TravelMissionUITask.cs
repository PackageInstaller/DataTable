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
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class TravelMissionUITask(string p1) : UITask(typeof(TravelMissionUITask).Name)
{
	private static string ParamKey_ActivityInfo = "ActivityInfo";

	private TravelMissionUIController m_mainCtrl;

	private ILBOperationalActivityBase m_activityInfo;

	private int m_gotScore;

	private int m_curScore;

	private float m_tickCounter;

	private List<ILBGamePlayerProcessingMissionBase> m_processingMissions = new List<ILBGamePlayerProcessingMissionBase>();

	private List<ConfigDataMissionInfo> m_completedMissionList = new List<ConfigDataMissionInfo>();

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "TravelMissionUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SearchGodPrefab_ABS/SearchGodMonsterTravelUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "TravelMissionUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.TravelMissionUIController"),
			m_ctrlName = "TravelMissionUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static bool IsOpen(bool p1 = false)
	{
		bool result = true;
		if (!GameStaticVar.gamePlayer._0024dVD(GameFunctionType.GameFunctionType_SouShenActiveTask, out var _))
		{
			if (p1)
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_SouShenActiveTask);
			}
			result = false;
		}
		if (OperateActivityUIUtil.GetActivityInfo(OperationalActivityType.OperationalActivityType_SouShenActiveTask) == null)
		{
			if (p1)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ActivityNotOpen);
			}
			result = false;
		}
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_SouShenActiveTask, p1))
		{
			result = false;
		}
		return result;
	}

	public static void UpdateRedPoint()
	{
		if (OperateActivityUIUtil.GetActivityInfo(OperationalActivityType.OperationalActivityType_SouShenActiveTask) == null)
		{
			Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_SOUSHEN_GuildHall_TravelMission, 0);
			return;
		}
		int p = 0;
		bool flag = GameStaticVar.gamePlayer._0024yFe(out p);
		bool flag2 = false;
		if (!GameStaticVar.gamePlayer._0024jCD())
		{
			foreach (ILBGamePlayerProcessingMissionBase item in GameStaticVar.gamePlayer._0024nyD(MissionType.MissionType_SouShenActiveTask))
			{
				if (item._0024ije())
				{
					flag2 = true;
					break;
				}
			}
		}
		Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_SOUSHEN_GuildHall_TravelMission, (flag2 | flag) ? 1 : 0);
	}

	public static TravelMissionUITask StartUITask(UIIntent p1)
	{
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(OperationalActivityType.OperationalActivityType_SouShenActiveTask);
		if (activityInfo == null)
		{
			return null;
		}
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(TravelMissionUITask).Name);
		uIIntentReturnable.SetParam(ParamKey_ActivityInfo, activityInfo);
		TravelMissionUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable, p2: true) as TravelMissionUITask;
		if (obj == null)
		{
			Debug.LogError("start TravelMissionUITask failed.");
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
			m_mainCtrl.SetButtonClickListener("m_quickMenuBtn", null);
			m_mainCtrl.EventOnActiveItemButtonClick -= OnActiveTaskItemClick;
			m_mainCtrl.EventOnMissionGetRewardButtonClick -= OnGetRewardButtonClick;
			m_mainCtrl.EventOnMissionGotoButtonClick -= OnMissionItemGoToButtonClickCallBack;
		}
		UnRegisterNetEvent();
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as TravelMissionUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_descButton", OnDescButtonClick);
			m_mainCtrl.SetButtonClickListener("m_quickMenuBtn", OnQuickEnterClick);
			m_mainCtrl.EventOnActiveItemButtonClick += OnActiveTaskItemClick;
			m_mainCtrl.EventOnMissionGetRewardButtonClick += OnGetRewardButtonClick;
			m_mainCtrl.EventOnMissionGotoButtonClick += OnMissionItemGoToButtonClickCallBack;
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		m_tickCounter = 0f;
		m_gotScore = GameStaticVar.gamePlayer._0024kCD();
		m_curScore = GameStaticVar.gamePlayer._0024JCD();
		CommonActivityAchievementUITask.GetMissionList(MissionType.MissionType_SouShenActiveTask, ref m_processingMissions, ref m_completedMissionList);
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_mainCtrl.InitActiveTask();
		}
		m_mainCtrl.UpdateActiveTask(m_gotScore, m_curScore);
		m_mainCtrl.UpdateMissionList(m_processingMissions, m_completedMissionList, m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
	}

	protected override void OnTick()
	{
		base.OnTick();
		m_tickCounter -= Time.deltaTime;
		if (m_tickCounter < 0f)
		{
			m_tickCounter = 1f;
			if (m_mainCtrl != null)
			{
				m_mainCtrl.UpdateTime(m_activityInfo._0024hke());
			}
		}
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		Debug.Log("TravelMissionUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			ReturnPrevUITask();
			Pause();
		});
	}

	private void OnDescButtonClick(UIControllerBase p1)
	{
		Debug.Log("TravelMissionUITask.OnDescButtonClick");
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_SouShenTravelMission);
	}

	private void OnQuickEnterClick(UIControllerBase p1)
	{
		Debug.Log("TravelMissionUITask.OnQuickEnterClick");
		QuickEnterUITask.SetBelongUITask(this);
	}

	private void OnGetRewardButtonClick(UIControllerBase p1)
	{
		Debug.Log("TravelMissionUITask.OnGetRewardButtonClick");
		if (m_activityInfo._0024jke(GameStaticVar.playerContext.GetCurrServerTime()))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_UnchartedActivityEnded);
		}
		else
		{
			if (GameStaticVar.gamePlayer._0024jCD())
			{
				return;
			}
			TravelMissionItemUIController itemCtrl = p1 as TravelMissionItemUIController;
			if (itemCtrl == null)
			{
				return;
			}
			MissionCompletedConfirmReqNetTask netTask = new MissionCompletedConfirmReqNetTask(itemCtrl.MissionId);
			netTask.EventOnStop += (Task task) =>
			{
				if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null })
				{
					MissionCompletedConfirmReqNetTask missionCompletedConfirmReqNetTask = netTask;
					if (missionCompletedConfirmReqNetTask == null)
					{
						Debug.LogError("MissionCompletedConfirmReqNetTask == null");
					}
					else if (missionCompletedConfirmReqNetTask.IsNetworkError)
					{
						Debug.LogError("MissionCompletedConfirmReqNetTask.IsNetworkError");
					}
					else if (missionCompletedConfirmReqNetTask.Result == 0)
					{
						itemCtrl.UpdateItem(itemCtrl.MissionInfo);
						m_mainCtrl.PlayGetEffect(p1, () =>
						{
							StartUpdatePipeLine();
						});
						Singleton<EventManager>.Instance._0024bOb(EventID.Bag_ItemChange);
					}
					else
					{
						CommonUtility.ShowErrorCodeStringInfo(missionCompletedConfirmReqNetTask.Result);
					}
				}
			};
			netTask.Start();
		}
	}

	private void OnMissionItemGoToButtonClickCallBack(int p1)
	{
		Debug.Log("TravelMissionUITask.OnMissionItemGoToButtonClickCallBack");
		if (m_activityInfo._0024jke(GameStaticVar.playerContext.GetCurrServerTime()))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_UnchartedActivityEnded);
			return;
		}
		ConfigDataMissionInfo configDataMissionInfo = ConfigDataLoader.Instance.GetConfigDataMissionInfo(p1);
		if (configDataMissionInfo != null && configDataMissionInfo.GoToFunction != GameFunctionType.GameFunctionType_DailyMission && configDataMissionInfo.GoToFunction != GameFunctionType.GameFunctionType_None && WindowJump.CanOpenJumpFunction(configDataMissionInfo.GoToFunction, 0, 0, p4: true))
		{
			UIIntentReturnable prevIntent = m_currIntent as UIIntentReturnable;
			WindowJumpIntent p2 = new WindowJumpIntent
			{
				m_prevIntent = prevIntent
			};
			WindowJump.JumpTo(configDataMissionInfo.GoToFunction, p2, p3: true, Pause);
		}
	}

	private void OnActiveTaskItemClick(int p1, GameObject p2)
	{
		Debug.Log("TravelMissionUITask.OnActiveTaskItemClick");
		if (m_activityInfo._0024jke(GameStaticVar.playerContext.GetCurrServerTime()))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_UnchartedActivityEnded);
			return;
		}
		ConfigDataSouShenActiveTaskRewardInfo configDataSouShenActiveTaskRewardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenActiveTaskRewardInfo(p1);
		if (configDataSouShenActiveTaskRewardInfo == null)
		{
			return;
		}
		int p3 = 0;
		if (!GameStaticVar.gamePlayer._0024yFe(out p3))
		{
			ConfigDataItemInfo configDataItemInfo = ((configDataSouShenActiveTaskRewardInfo.Rewards.Count > 0) ? ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataSouShenActiveTaskRewardInfo.Rewards.get_Item(0).ItemId) : null);
			if (configDataItemInfo != null)
			{
				CommonUITask.Instance.ShowItemDescView(configDataItemInfo.ItemType, configDataItemInfo.ID, p2);
			}
			return;
		}
		SouShenActiveTaskGetRewardNetTask souShenActiveTaskGetRewardNetTask = new SouShenActiveTaskGetRewardNetTask();
		souShenActiveTaskGetRewardNetTask.EventOnStop += (Task task) =>
		{
			if (task is SouShenActiveTaskGetRewardNetTask souShenActiveTaskGetRewardNetTask2)
			{
				if (souShenActiveTaskGetRewardNetTask2.IsNetworkError)
				{
					Debug.LogError("SouShenActiveTaskGetRewardNetTask.IsNetworkError");
				}
				else if (souShenActiveTaskGetRewardNetTask2.Result == 0)
				{
					ShowRewardUITask.StartUITask(souShenActiveTaskGetRewardNetTask2.Rewards);
					StartUpdatePipeLine();
				}
			}
		};
		souShenActiveTaskGetRewardNetTask.Start();
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_activityInfo = uIIntentCustom.GetClassParam<ILBOperationalActivityBase>(ParamKey_ActivityInfo);
		}
	}

	private void RegisterNetEvent()
	{
	}

	private void UnRegisterNetEvent()
	{
	}
}
