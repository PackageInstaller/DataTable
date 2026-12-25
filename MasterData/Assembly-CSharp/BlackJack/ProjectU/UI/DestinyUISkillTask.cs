using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public sealed class DestinyUISkillTask(string p1) : UITask(p1)
{
	public DesitnyUISkillController m_mainCtrl;

	private UISceneLayer m_charChooseLayer;

	private CharacterChooseUIController m_charChooseUICtrl;

	private EquipSeparatorType m_equipSeparatorType;

	public int m_ChrID;

	public StaticActor m_staticActor;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[2]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "DestinyUI_Skill",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/Fetters_ABS/AstrologyUIPrefab.prefab"
		},
		new LayerDesc
		{
			m_layerName = "DestinySkill_CharacterChooseUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/Fetters_ABS/HeroOverviewUIPrefab.prefab",
			m_isUILayer = true,
			m_isReserve = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[2]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "DestinyUI_Skill",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.DesitnyUISkillController"),
			m_ctrlName = "DesitnyUISkillController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "DestinySkill_CharacterChooseUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CharacterChooseUIController"),
			m_ctrlName = "CharacterChooseUIController"
		}
	};

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		Singleton<EventManager>.Instance._0024Wob<string>(EventID.UITask_OnPause, OnUITaskStopOrPause);
		Singleton<EventManager>.Instance._0024Wob<string>(EventID.UITask_OnStop, OnUITaskStopOrPause);
		AudioPlayUtility.PlayBackGroundMusic("BGM_XingLie_0");
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		InitDataFromIntent(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		Singleton<EventManager>.Instance._0024Wob<string>(EventID.UITask_OnPause, OnUITaskStopOrPause);
		Singleton<EventManager>.Instance._0024Wob<string>(EventID.UITask_OnStop, OnUITaskStopOrPause);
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
		if (m_mainCtrl != null)
		{
			m_mainCtrl.OnInitialized();
			m_mainCtrl.SetButtonClickListener("m_closeButton", OnCloseButtonClick);
			m_mainCtrl.SetButtonClickListener("m_ExplainButton", OnSkillExplainButtonClick);
			m_mainCtrl.SetButtonClickListener("m_btnCenterBigInfo", OnSkillExplainCenterStepButtonClick);
			m_mainCtrl.SetButtonClickListener("m_gongXiuButton", OnGongSuButtonClick);
			m_mainCtrl.SetButtonClickListener("m_huiXiangButton", OnOneGradeCb);
			m_mainCtrl.SetButtonClickListener("m_charSwitchButton", EventOnClickChooseChar);
		}
		m_charChooseLayer = m_layerArray[1] as UISceneLayer;
		m_charChooseUICtrl = m_uiCtrlArray[1] as CharacterChooseUIController;
		m_charChooseUICtrl.SetButtonClickListener("m_closeButton", EventOnClickCloseChooseChar);
		m_charChooseUICtrl.EventOnUpdateViewInListAndDetail += OnCharChange;
		Singleton<EventManager>.Instance._0024Wob<int>(EventID.QuickChgChar, OnCharChange);
		Singleton<EventManager>.Instance._0024xob<int, int>(EventID.CharacterOneClickDestinyOneGrade, OnDestinyGrade);
		Singleton<EventManager>.Instance._0024wob(EventID.Bag_ItemChange, OnBagItemChange);
	}

	protected override void OnStop()
	{
		if (CommonUITask.Instance != null)
		{
			CommonUITask.Instance.UnLockTeamInvite(ETeamInviteLockType.Destiny);
		}
		Singleton<EventManager>.Instance._0024zob<string>(EventID.UITask_OnPause, OnUITaskStopOrPause);
		Singleton<EventManager>.Instance._0024zob<string>(EventID.UITask_OnStop, OnUITaskStopOrPause);
		_ = PlayerContext;
		base.OnStop();
	}

	protected override void OnPause()
	{
		Singleton<EventManager>.Instance._0024zob<string>(EventID.UITask_OnPause, OnUITaskStopOrPause);
		Singleton<EventManager>.Instance._0024zob<string>(EventID.UITask_OnStop, OnUITaskStopOrPause);
		base.OnPause();
	}

	protected override void ClearAllContextAndRes()
	{
		Singleton<EventManager>.Instance._0024zob<int>(EventID.QuickChgChar, OnCharChange);
		Singleton<EventManager>.Instance._0024Zob<int, int>(EventID.CharacterOneClickDestinyOneGrade, OnDestinyGrade);
		Singleton<EventManager>.Instance._0024Yob(EventID.Bag_ItemChange, OnBagItemChange);
		base.ClearAllContextAndRes();
	}

	public void OnUITaskStopOrPause(string p1)
	{
		if (p1 == typeof(ItemGetApproachUITask).Name && State == TaskState.Running && null != m_mainCtrl)
		{
			m_mainCtrl.RefreshUpgradeMat();
		}
	}

	private void OnCharChange(int p1)
	{
		if (State == TaskState.Running)
		{
			m_ChrID = p1;
			(m_currIntent as UIIntentCustom).SetParam("CharID", m_ChrID);
			StartUpdatePipeLine();
		}
	}

	private void OnDestinyGrade(int p1, int p2)
	{
		if (p1 != m_ChrID)
		{
			return;
		}
		ConfigDataCharacterStargazingStepInfo configDataCharacterStargazingStepInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingStepInfo(p2);
		if (configDataCharacterStargazingStepInfo == null)
		{
			Debug.LogError($"[DestinyUISkillTask] OnDestinyGrade: confStepInfo {p2} is null!");
			return;
		}
		Debug.Log($"[DestinyUISkillTask] OnDestinyGrade: {p1}, {p2}, {configDataCharacterStargazingStepInfo.StepType}");
		if (configDataCharacterStargazingStepInfo.StepType == StargazingStepType.StargazingStepType_Normal)
		{
			m_mainCtrl.OnLevelUpAck(0, p1, p2);
		}
		else
		{
			m_mainCtrl.OnCenterStepChange(p2);
		}
	}

	private void OnBagItemChange()
	{
		if (State == TaskState.Running && (bool)m_mainCtrl)
		{
			Debug.Log("[DestinyUISkillTask] OnBagItemChange: RefreshUpgradeMat");
			m_mainCtrl.RefreshUpgradeMat();
		}
	}

	private void AutomationInitUIControllers()
	{
		if (m_uiCtrlArray.Length != 0 && m_mainCtrl == null)
		{
			m_mainCtrl = m_uiCtrlArray[0] as DesitnyUISkillController;
			m_mainCtrl.mBelongTask = this;
		}
	}

	protected override void UpdateView()
	{
		PlayUIProcessSafe(m_mainCtrl.CreateShowUIProcess());
		m_mainCtrl.StartShow(m_ChrID, m_staticActor, m_equipSeparatorType);
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			m_mainCtrl.RefreshUpgradeMat();
			if (m_equipSeparatorType == EquipSeparatorType.EquipSeparatorType_Unknow)
			{
				SwitchToNormalUI();
			}
			else
			{
				SwitchToEquipSeparatorUI();
			}
		}
	}

	private void SwitchToNormalUI()
	{
		m_mainCtrl.m_charSwitchButton.SetActiveSafely(p2: true);
		m_mainCtrl.m_gongXiuButton.SetActiveSafely(p2: true);
		m_mainCtrl.m_btnCenterPanelClose.SetActiveSafely(p2: true);
	}

	private void SwitchToEquipSeparatorUI()
	{
		m_mainCtrl.m_starupgo.SetActiveSafely(p2: false);
		m_mainCtrl.OpenCenterStep();
		m_mainCtrl.m_charSwitchButton.SetActiveSafely(p2: false);
		m_mainCtrl.m_gongXiuButton.SetActiveSafely(p2: false);
		m_mainCtrl.m_btnCenterPanelClose.SetActiveSafely(p2: false);
	}

	private void InitDataFromIntent(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_ChrID = uIIntentCustom.GetStructParam<int>("CharID");
			m_equipSeparatorType = uIIntentCustom.GetStructParam<EquipSeparatorType>("EquipSeparatorType");
			if (m_equipSeparatorType != EquipSeparatorType.EquipSeparatorType_Unknow)
			{
				EquipSeparatorWrapper.EnterEquipSeparator(Name, m_equipSeparatorType);
			}
			m_staticActor = uIIntentCustom.GetClassParam<StaticActor>("StaticActor");
		}
	}

	private void PlayUIProcessSafe(UIProcess p1, Action<UIProcess, bool> p2 = null)
	{
		if (p1 != null)
		{
			PlayUIProcess(p1, p2: true, p2);
		}
	}

	private void OnCloseButtonClick(UIControllerBase p1)
	{
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			CommonUITask.Instance.HideFadeOutLoadingFadeIn();
			Pause();
			UIIntentReturnable uIIntentReturnable = m_currIntent as UIIntentReturnable;
			if (uIIntentReturnable != null && uIIntentReturnable.PrevTaskIntent.TargetTaskName == typeof(DestinyUIAchievementTask).Name && uIIntentReturnable.PrevTaskIntent is UIIntentReturnable uIIntentReturnable2)
			{
				CharacterUIUtility.SetCharIdToPrevIntent(uIIntentReturnable2, m_ChrID);
				if (UIManager.Instance.ReturnUITask(uIIntentReturnable2.PrevTaskIntent) != null)
				{
					return;
				}
			}
			CharacterUIUtility.SetCharIdToPrevIntent(uIIntentReturnable, m_ChrID);
			ReturnPrevUITask();
		}, FadeStyle.Black, -1f, 0f);
	}

	private void OnSkillExplainButtonClick(UIControllerBase p1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_CharacterStargazingLevelUp);
	}

	public void OnSkillExplainCenterStepButtonClick(UIControllerBase p1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_FetterBigStar);
	}

	public void OnGongSuButtonClick(UIControllerBase p1)
	{
		Pause();
		DestinyUIAchievementTask.StartUITask(m_currIntent, m_ChrID);
	}

	private void OnOneGradeCb(UIControllerBase p1)
	{
		IStaticActor staticActor = PlayerContext.GamePlayer._0024snD(m_ChrID);
		IEnumerable<CharacterStargazingStepInfo> source = staticActor._0024cOC();
		IEnumerable<CharacterStargazingStepInfo> source2 = staticActor._0024dOC();
		CharacterStargazingStepInfo characterStargazingStepInfo = source.FirstOrDefault((CharacterStargazingStepInfo characterStargazingStepInfo2) => characterStargazingStepInfo2.StepId == m_mainCtrl.m_stepCfg.ID);
		if (characterStargazingStepInfo == null)
		{
			characterStargazingStepInfo = source2.FirstOrDefault((CharacterStargazingStepInfo characterStargazingStepInfo2) => characterStargazingStepInfo2.StepId == m_mainCtrl.m_stepCfg.ID);
			if (characterStargazingStepInfo == null)
			{
				Debug.LogError("in OnOneGradeCb, get oneGradeCb");
				return;
			}
		}
		DestinyOneGradeUITask.StartUITask(m_ChrID, characterStargazingStepInfo);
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

	public static void StartUITask(UIIntent p1, int p2, Action p3 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(DestinyUISkillTask).Name);
		uIIntentReturnable.SetParam("CharID", p2);
		uIIntentReturnable.SetParam("EquipSeparatorType", EquipSeparatorType.EquipSeparatorType_Unknow);
		UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, p3);
	}

	public static void StartUITask(UIIntent p1, StaticActor p2, EquipSeparatorType p3, Action<bool> p4 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(DestinyUISkillTask).Name);
		uIIntentReturnable.SetParam("CharID", p2._0024IJC());
		uIIntentReturnable.SetParam("StaticActor", p2);
		uIIntentReturnable.SetParam("EquipSeparatorType", p3);
		UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, null, p4);
	}
}
