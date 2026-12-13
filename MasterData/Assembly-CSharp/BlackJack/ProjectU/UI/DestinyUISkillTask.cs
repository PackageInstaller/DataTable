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

public sealed class DestinyUISkillTask(string _1) : UITask(_1)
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

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		Singleton<EventManager>.Instance._0024nNb<string>(EventID.UITask_OnPause, OnUITaskStopOrPause);
		Singleton<EventManager>.Instance._0024nNb<string>(EventID.UITask_OnStop, OnUITaskStopOrPause);
		AudioPlayUtility.PlayBackGroundMusic("BGM_XingLie_0");
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		InitDataFromIntent(_1);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		Singleton<EventManager>.Instance._0024nNb<string>(EventID.UITask_OnPause, OnUITaskStopOrPause);
		Singleton<EventManager>.Instance._0024nNb<string>(EventID.UITask_OnStop, OnUITaskStopOrPause);
		AudioPlayUtility.PlayBackGroundMusic("BGM_XingLie_0");
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		InitDataFromIntent(_1);
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		AudioPlayUtility.PlayBackGroundMusic("BGM_XingLie_0");
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		return base.OnNewIntent(_1, _1);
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
		Singleton<EventManager>.Instance._0024nNb<int>(EventID.QuickChgChar, OnCharChange);
		Singleton<EventManager>.Instance._0024NNb<int, int>(EventID.CharacterOneClickDestinyOneGrade, OnDestinyGrade);
		Singleton<EventManager>.Instance._0024MNb(EventID.Bag_ItemChange, OnBagItemChange);
	}

	protected override void OnStop()
	{
		if (CommonUITask.Instance != null)
		{
			CommonUITask.Instance.UnLockTeamInvite(ETeamInviteLockType.Destiny);
		}
		Singleton<EventManager>.Instance._0024PNb<string>(EventID.UITask_OnPause, OnUITaskStopOrPause);
		Singleton<EventManager>.Instance._0024PNb<string>(EventID.UITask_OnStop, OnUITaskStopOrPause);
		_ = PlayerContext;
		base.OnStop();
	}

	protected override void OnPause()
	{
		Singleton<EventManager>.Instance._0024PNb<string>(EventID.UITask_OnPause, OnUITaskStopOrPause);
		Singleton<EventManager>.Instance._0024PNb<string>(EventID.UITask_OnStop, OnUITaskStopOrPause);
		base.OnPause();
	}

	protected override void ClearAllContextAndRes()
	{
		Singleton<EventManager>.Instance._0024PNb<int>(EventID.QuickChgChar, OnCharChange);
		Singleton<EventManager>.Instance._0024qNb<int, int>(EventID.CharacterOneClickDestinyOneGrade, OnDestinyGrade);
		Singleton<EventManager>.Instance._0024pNb(EventID.Bag_ItemChange, OnBagItemChange);
		base.ClearAllContextAndRes();
	}

	public void OnUITaskStopOrPause(string _1)
	{
		if (_1 == typeof(ItemGetApproachUITask).Name && State == TaskState.Running && null != m_mainCtrl)
		{
			m_mainCtrl.RefreshUpgradeMat();
		}
	}

	private void OnCharChange(int _1)
	{
		if (State == TaskState.Running)
		{
			m_ChrID = _1;
			(m_currIntent as UIIntentCustom).SetParam("CharID", m_ChrID);
			StartUpdatePipeLine();
		}
	}

	private void OnDestinyGrade(int _1, int _1)
	{
		if (_1 != m_ChrID)
		{
			return;
		}
		ConfigDataCharacterStargazingStepInfo configDataCharacterStargazingStepInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingStepInfo(_1);
		if (configDataCharacterStargazingStepInfo == null)
		{
			Debug.LogError($"[DestinyUISkillTask] OnDestinyGrade: confStepInfo {_1} is null!");
			return;
		}
		Debug.Log($"[DestinyUISkillTask] OnDestinyGrade: {_1}, {_1}, {configDataCharacterStargazingStepInfo.StepType}");
		if (configDataCharacterStargazingStepInfo.StepType == StargazingStepType.StargazingStepType_Normal)
		{
			m_mainCtrl.OnLevelUpAck(0, _1, _1);
		}
		else
		{
			m_mainCtrl.OnCenterStepChange(_1);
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
		m_mainCtrl.m_charSwitchButton.SetActiveSafely(_1: true);
		m_mainCtrl.m_gongXiuButton.SetActiveSafely(_1: true);
		m_mainCtrl.m_btnCenterPanelClose.SetActiveSafely(_1: true);
	}

	private void SwitchToEquipSeparatorUI()
	{
		m_mainCtrl.m_starupgo.SetActiveSafely(_1: false);
		m_mainCtrl.OpenCenterStep();
		m_mainCtrl.m_charSwitchButton.SetActiveSafely(_1: false);
		m_mainCtrl.m_gongXiuButton.SetActiveSafely(_1: false);
		m_mainCtrl.m_btnCenterPanelClose.SetActiveSafely(_1: false);
	}

	private void InitDataFromIntent(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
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

	private void PlayUIProcessSafe(UIProcess _1, Action<UIProcess, bool> _1 = null)
	{
		if (_1 != null)
		{
			PlayUIProcess(_1, _1: true, _1);
		}
	}

	private void OnCloseButtonClick(UIControllerBase _1)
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

	private void OnSkillExplainButtonClick(UIControllerBase _1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_CharacterStargazingLevelUp);
	}

	public void OnSkillExplainCenterStepButtonClick(UIControllerBase _1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_FetterBigStar);
	}

	public void OnGongSuButtonClick(UIControllerBase _1)
	{
		Pause();
		DestinyUIAchievementTask.StartUITask(m_currIntent, m_ChrID);
	}

	private void OnOneGradeCb(UIControllerBase _1)
	{
		IStaticActor staticActor = PlayerContext.GamePlayer._0024ahD(m_ChrID);
		IEnumerable<CharacterStargazingStepInfo> source = staticActor._0024hjC();
		IEnumerable<CharacterStargazingStepInfo> source2 = staticActor._0024ijC();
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

	private void EventOnClickChooseChar(UIControllerBase _1)
	{
		if (m_charChooseLayer != null && m_charChooseLayer.State != SceneLayerBase.LayerState.InStack)
		{
			SceneManager.Instance.PushLayer(m_charChooseLayer);
		}
		PlayUIProcess(m_charChooseUICtrl.CreateUIProcess(_1: true));
		m_charChooseUICtrl.InitStatus(CharacterChooseUIFilterType.Destiny);
		m_charChooseUICtrl.UpdateView(m_ChrID);
	}

	private void EventOnClickCloseChooseChar(UIControllerBase _1)
	{
		PlayUIProcess(m_charChooseUICtrl.CreateUIProcess(_1: false), _1: true, delegate
		{
			SceneManager.Instance.PopLayer(m_charChooseLayer);
		});
	}

	public static void StartUITask(UIIntent _1, int _1, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(DestinyUISkillTask).Name);
		uIIntentReturnable.SetParam("CharID", _1);
		uIIntentReturnable.SetParam("EquipSeparatorType", EquipSeparatorType.EquipSeparatorType_Unknow);
		UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1);
	}

	public static void StartUITask(UIIntent _1, StaticActor _1, EquipSeparatorType _1, Action<bool> _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(DestinyUISkillTask).Name);
		uIIntentReturnable.SetParam("CharID", _1._0024QeC());
		uIIntentReturnable.SetParam("StaticActor", _1);
		uIIntentReturnable.SetParam("EquipSeparatorType", _1);
		UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, null, _1);
	}
}
