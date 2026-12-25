using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public sealed class DestinyUIAchievementTask(string p1) : UITask(p1)
{
	private List<BagItem> m_items = new List<BagItem>();

	public DesitnyUIAchievementController m_mainCtrl;

	public int m_ChrID;

	public DestinyRecycleUIController m_recycleCtrl;

	private UISceneLayer m_charChooseLayer;

	private CharacterChooseUIController m_charChooseUICtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[2]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "DestinyUI_Achievement",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/Fetters_ABS/TianHunUIPrefab.prefab"
		},
		new LayerDesc
		{
			m_layerName = "DestinyAchievement_CharacterChooseUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/Fetters_ABS/HeroOverviewUIPrefab.prefab",
			m_isUILayer = true,
			m_isReserve = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[3]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "DestinyUI_Achievement",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.DesitnyUIAchievementController"),
			m_ctrlName = "DesitnyUIAchievementController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "DestinyUI_Achievement",
			m_attachPath = "./TianHunChangePanel",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.DestinyRecycleUIController"),
			m_ctrlName = "DestinyRecycleUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "DestinyAchievement_CharacterChooseUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CharacterChooseUIController"),
			m_ctrlName = "CharacterChooseUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartUITask(UIIntent p1, int p2, Action p3 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(DestinyUIAchievementTask).Name);
		uIIntentReturnable.SetParam("CharID", p2);
		UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, p3);
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		AudioPlayUtility.PlayBackGroundMusic("BGM_XingLie_0");
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		InitDataFromIntent(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		AudioPlayUtility.PlayBackGroundMusic("BGM_XingLie_0");
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		InitDataFromIntent(p1);
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		AudioPlayUtility.PlayBackGroundMusic("BGM_XingLie_0");
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		return base.OnNewIntent(p1, p2);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return false;
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return true;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		return null;
	}

	protected override void OnLoadAllResCompleted()
	{
		base.OnLoadAllResCompleted();
		CommonUITask.Instance.HideFadeOutLoadingFadeIn();
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	protected override void OnStop()
	{
		if (CommonUITask.Instance != null)
		{
			CommonUITask.Instance.UnLockTeamInvite(ETeamInviteLockType.Destiny);
		}
		Singleton<EventManager>.Instance._0024zob<string>(EventID.UITask_OnPause, OnUITaskStopOrPause);
		Singleton<EventManager>.Instance._0024zob<string>(EventID.UITask_OnStop, OnUITaskStopOrPause);
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
		Singleton<EventManager>.Instance._0024zob<string>(EventID.UITask_OnPause, OnUITaskStopOrPause);
		Singleton<EventManager>.Instance._0024zob<string>(EventID.UITask_OnStop, OnUITaskStopOrPause);
	}

	public void OnUITaskStopOrPause(string p1)
	{
		if (p1 == typeof(ItemGetApproachUITask).Name)
		{
			_ = State;
			_ = 1;
		}
	}

	private void AutomationInitUIControllers()
	{
		if (m_uiCtrlArray.Length != 0 && m_mainCtrl == null)
		{
			m_mainCtrl = m_uiCtrlArray[0] as DesitnyUIAchievementController;
			m_mainCtrl.OnInitialize();
			m_mainCtrl.SetButtonClickListener("m_closeButton", OnAchieveReturnToMainClick);
			m_mainCtrl.SetButtonClickListener("m_toastroButton", OnToAstro);
			m_mainCtrl.SetButtonClickListener("m_ExplainButton", OnExplainButtonClick);
			m_mainCtrl.SetButtonClickListener("m_mainButton", OnQuickCb);
			m_mainCtrl.SetButtonClickListener("m_transformButton", OnTransformCb);
			m_mainCtrl.SetButtonClickListener("m_charSwitchButton", EventOnClickChooseChar);
			m_mainCtrl.OnGoto = OnGoToFootPrint;
			m_mainCtrl.OnItemApproach = OnOpenItemGetPathTask;
			m_mainCtrl.SetBelongTask(this);
		}
		m_recycleCtrl = m_uiCtrlArray[1] as DestinyRecycleUIController;
		if (m_recycleCtrl != null)
		{
			m_recycleCtrl.SetButtonClickListener("m_confirmButton", OnConfirmCb);
		}
		m_charChooseLayer = m_layerArray[1] as UISceneLayer;
		m_charChooseUICtrl = m_uiCtrlArray[2] as CharacterChooseUIController;
		m_charChooseUICtrl.SetButtonClickListener("m_closeButton", EventOnClickCloseChooseChar);
		m_charChooseUICtrl.EventOnUpdateViewInListAndDetail += EventOnCharChange;
	}

	private void OnGoToFootPrint(ConfigDataCharacterAchievementInfo p1)
	{
	}

	private void OnOpenItemGetPathTask(ItemType p1, int p2)
	{
		ItemGetApproachUITask.StartUITask(p1, p2, m_currIntent);
	}

	private void OnAchieveReturnToMainClick(UIControllerBase p1)
	{
		Pause();
		if (m_currIntent is UIIntentReturnable uIIntentReturnable && uIIntentReturnable.PrevTaskIntent.TargetTaskName == typeof(DestinyUISkillTask).Name && uIIntentReturnable.PrevTaskIntent is UIIntentReturnable uIIntentReturnable2)
		{
			CharacterUIUtility.SetCharIdToPrevIntent(uIIntentReturnable2, m_ChrID);
			if (UIManager.Instance.ReturnUITask(uIIntentReturnable2.PrevTaskIntent) != null)
			{
				return;
			}
		}
		CharacterUIUtility.SetCharIdToPrevIntent(m_currIntent, m_ChrID);
		ReturnPrevUITask();
	}

	private void OnToAstro(UIControllerBase p1)
	{
		int p2 = 0;
		if (!m_playerContext.GamePlayer._0024dVD(GameFunctionType.GameFunctionType_CharacterStargazingLevelUp, out p2))
		{
			CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_CharacterStargazingLevelUp);
			return;
		}
		m_playerContext.GamePlayer._0024ZaD(GameFunctionType.GameFunctionType_CharacterStarUp, m_ChrID);
		Pause();
		DestinyUISkillTask.StartUITask(m_currIntent, m_ChrID);
	}

	private void OnExplainButtonClick(UIControllerBase p1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_CharacterStargazingUnlock);
	}

	private void OnQuickCb(UIControllerBase p1)
	{
		QuickEnterUITask.SetBelongUITask(this);
	}

	private void OnTransformCb(UIControllerBase p1)
	{
		ShowRecycleReward();
	}

	public void ShowRecycleReward()
	{
		IStaticActor staticActor = m_playerContext.GamePlayer._0024snD(m_ChrID);
		if (!staticActor._0024amd(out var p))
		{
			CommonUtility.ShowErrorCodeStringInfo(p);
			return;
		}
		int itemId = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_RecycleCharacterFootprintGetItemId);
		int itemNum = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_RecycleCharacterFootprintGetItemCount);
		itemNum = staticActor._0024NLd();
		m_items.Clear();
		RecycleCharacterFootprintNetTask recycleCharacterFootprintNetTask = new RecycleCharacterFootprintNetTask(m_ChrID);
		recycleCharacterFootprintNetTask.EventOnStop += (Task task) =>
		{
			if (task is RecycleCharacterFootprintNetTask { IsNetworkError: false } recycleCharacterFootprintNetTask2)
			{
				if (recycleCharacterFootprintNetTask2.Result == 0)
				{
					m_recycleCtrl.UpdatePanel(itemId, itemNum);
					m_items = recycleCharacterFootprintNetTask2.m_items;
				}
				else
				{
					CommonUtility.ShowErrorCodeStringInfo(recycleCharacterFootprintNetTask2.Result);
				}
			}
			else
			{
				Debug.LogError("DestinyOneGradeNetTask is null or error !");
			}
		};
		recycleCharacterFootprintNetTask.Start();
	}

	private void OnConfirmCb(UIControllerBase p1)
	{
		if (m_items != null && m_items.Count > 0)
		{
			ShowRewardUITask.StartUITask(m_items);
		}
		m_recycleCtrl.Hide();
		StartUpdatePipeLine();
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			PlayUIProcessSafe(m_mainCtrl.CreateShowUIProcess());
		}
		m_mainCtrl.ShowCharacterAchievement(m_ChrID);
	}

	private void InitDataFromIntent(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_ChrID = uIIntentCustom.GetStructParam<int>("CharID");
		}
	}

	private void PlayUIProcessSafe(UIProcess p1, Action<UIProcess, bool> p2 = null)
	{
		if (p1 != null)
		{
			PlayUIProcess(p1, p2: true, p2);
		}
	}

	private void EventOnClickChooseChar(UIControllerBase p1)
	{
		if (m_charChooseLayer != null && m_charChooseLayer.State != SceneLayerBase.LayerState.InStack)
		{
			SceneManager.Instance.PushLayer(m_charChooseLayer);
		}
		PlayUIProcess(m_charChooseUICtrl.CreateUIProcess(p1: true));
		m_charChooseUICtrl.InitStatus(CharacterChooseUIFilterType.Destiny);
		m_charChooseUICtrl.UpdateView(m_ChrID);
	}

	private void EventOnClickCloseChooseChar(UIControllerBase p1)
	{
		PlayUIProcess(m_charChooseUICtrl.CreateUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			SceneManager.Instance.PopLayer(m_charChooseLayer);
		});
	}

	private void EventOnCharChange(int p1)
	{
		if (State == TaskState.Running)
		{
			m_ChrID = p1;
			(m_currIntent as UIIntentCustom).SetParam("CharID", p1);
			StartUpdatePipeLine();
		}
	}
}
