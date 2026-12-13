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

public class TravelMissionUITask(string _1) : UITask(typeof(TravelMissionUITask).Name)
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

	public static bool IsOpen(bool _1 = false)
	{
		bool result = true;
		if (!GameStaticVar.gamePlayer._0024lpD(GameFunctionType.GameFunctionType_SouShenActiveTask, out var _))
		{
			if (_1)
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_SouShenActiveTask);
			}
			result = false;
		}
		if (OperateActivityUIUtil.GetActivityInfo(OperationalActivityType.OperationalActivityType_SouShenActiveTask) == null)
		{
			if (_1)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ActivityNotOpen);
			}
			result = false;
		}
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_SouShenActiveTask, _1))
		{
			result = false;
		}
		return result;
	}

	public static void UpdateRedPoint()
	{
		if (OperateActivityUIUtil.GetActivityInfo(OperationalActivityType.OperationalActivityType_SouShenActiveTask) == null)
		{
			Singleton<RedPointSystem>.Instance._0024npb(RedPointSystem.E_UIList.E_MAIN_SOUSHEN_GuildHall_TravelMission, 0);
			return;
		}
		int  = 0;
		bool flag = GameStaticVar.gamePlayer._0024RzD(out );
		bool flag2 = false;
		if (!GameStaticVar.gamePlayer._0024xWd())
		{
			foreach (ILBGamePlayerProcessingMissionBase item in GameStaticVar.gamePlayer._0024TRD(MissionType.MissionType_SouShenActiveTask))
			{
				if (item._0024hBe())
				{
					flag2 = true;
					break;
				}
			}
		}
		Singleton<RedPointSystem>.Instance._0024npb(RedPointSystem.E_UIList.E_MAIN_SOUSHEN_GuildHall_TravelMission, (flag2 | flag) ? 1 : 0);
	}

	public static TravelMissionUITask StartUITask(UIIntent _1)
	{
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(OperationalActivityType.OperationalActivityType_SouShenActiveTask);
		if (activityInfo == null)
		{
			return null;
		}
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(TravelMissionUITask).Name);
		uIIntentReturnable.SetParam(ParamKey_ActivityInfo, activityInfo);
		TravelMissionUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable, true) as TravelMissionUITask;
		if (obj == null)
		{
			Debug.LogError("start TravelMissionUITask failed.");
		}
		return obj;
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
		m_gotScore = GameStaticVar.gamePlayer._0024yWd();
		m_curScore = GameStaticVar.gamePlayer._0024XWd();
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
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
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
				m_mainCtrl.UpdateTime(m_activityInfo._0024gCe());
			}
		}
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		Debug.Log("TravelMissionUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, delegate
		{
			ReturnPrevUITask();
			Pause();
		});
	}

	private void OnDescButtonClick(UIControllerBase _1)
	{
		Debug.Log("TravelMissionUITask.OnDescButtonClick");
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_SouShenTravelMission);
	}

	private void OnQuickEnterClick(UIControllerBase _1)
	{
		Debug.Log("TravelMissionUITask.OnQuickEnterClick");
		QuickEnterUITask.SetBelongUITask(this);
	}

	private void OnGetRewardButtonClick(UIControllerBase _1)
	{
		Debug.Log("TravelMissionUITask.OnGetRewardButtonClick");
		if (m_activityInfo._0024iCe(GameStaticVar.playerContext.GetCurrServerTime()))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_UnchartedActivityEnded);
		}
		else
		{
			if (GameStaticVar.gamePlayer._0024xWd())
			{
				return;
			}
			TravelMissionItemUIController itemCtrl = _1 as TravelMissionItemUIController;
			if (itemCtrl == null)
			{
				return;
			}
			MissionCompletedConfirmReqNetTask netTask = new MissionCompletedConfirmReqNetTask(itemCtrl.MissionId);
			netTask.EventOnStop += delegate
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
						m_mainCtrl.PlayGetEffect(_1, () =>
						{
							StartUpdatePipeLine();
						});
						Singleton<EventManager>.Instance._0024RNb(EventID.Bag_ItemChange);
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

	private void OnMissionItemGoToButtonClickCallBack(int _1)
	{
		Debug.Log("TravelMissionUITask.OnMissionItemGoToButtonClickCallBack");
		if (m_activityInfo._0024iCe(GameStaticVar.playerContext.GetCurrServerTime()))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_UnchartedActivityEnded);
			return;
		}
		ConfigDataMissionInfo configDataMissionInfo = ConfigDataLoader.Instance.GetConfigDataMissionInfo(_1);
		if (configDataMissionInfo != null && configDataMissionInfo.GoToFunction != GameFunctionType.GameFunctionType_DailyMission && configDataMissionInfo.GoToFunction != GameFunctionType.GameFunctionType_None && WindowJump.CanOpenJumpFunction(configDataMissionInfo.GoToFunction, 0, 0, _1: true))
		{
			UIIntentReturnable prevIntent = m_currIntent as UIIntentReturnable;
			WindowJumpIntent windowJumpIntent = new WindowJumpIntent
			{
				m_prevIntent = prevIntent
			};
			WindowJump.JumpTo(configDataMissionInfo.GoToFunction, windowJumpIntent, _1: true, Pause);
		}
	}

	private void OnActiveTaskItemClick(int _1, GameObject _1)
	{
		Debug.Log("TravelMissionUITask.OnActiveTaskItemClick");
		if (m_activityInfo._0024iCe(GameStaticVar.playerContext.GetCurrServerTime()))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_UnchartedActivityEnded);
			return;
		}
		ConfigDataSouShenActiveTaskRewardInfo configDataSouShenActiveTaskRewardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenActiveTaskRewardInfo(_1);
		if (configDataSouShenActiveTaskRewardInfo == null)
		{
			return;
		}
		int _2 = 0;
		if (!GameStaticVar.gamePlayer._0024RzD(out _2))
		{
			ConfigDataItemInfo configDataItemInfo = ((configDataSouShenActiveTaskRewardInfo.Rewards.Count > 0) ? ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataSouShenActiveTaskRewardInfo.Rewards.get_Item(0).ItemId) : null);
			if (configDataItemInfo != null)
			{
				CommonUITask.Instance.ShowItemDescView(configDataItemInfo.ItemType, configDataItemInfo.ID, _1);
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

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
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
