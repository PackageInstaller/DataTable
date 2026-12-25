using System;
using System.Collections;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public sealed class DestinyUITask(string p1) : UITask(p1)
{
	public enum eUIPanelState
	{
		MainPanel,
		FetterPanel
	}

	private int m_achShowChrId;

	public eUIPanelState m_curState;

	private int m_curGroup;

	public DesitnyUIMainPanelController m_mainCtrl;

	public DestinyUIHeroFettersController m_heroFetterCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[2]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "DestinyUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/Fetters_ABS/FettersUIPrefab.prefab"
		},
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "HeroFettersUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/Fetters_ABS/HeroFettersUIPrefab.prefab"
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[2]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "DestinyUI",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.DesitnyUIMainPanelController"),
			m_ctrlName = "DesitnyUIMainPanelController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "HeroFettersUI",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.DestinyUIHeroFettersController"),
			m_ctrlName = "DestinyUIHeroFettersController"
		}
	};

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartUITask(UIIntent p1, Action p2 = null, eUIPanelState p3 = eUIPanelState.MainPanel, int p4 = 0)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(DestinyUITask).Name);
		uIIntentReturnable.SetParam("eUIPanelState", p3);
		uIIntentReturnable.SetParam("CharId", p4);
		uIIntentReturnable.SetParam("GroupId", 0);
		uIIntentReturnable.SetParam("ActorSign", 0);
		UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, p2);
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		if (CommonUITask.Instance != null)
		{
			CommonUITask.Instance.LockTeamInvite(ETeamInviteLockType.Destiny);
		}
		Singleton<EventManager>.Instance._0024Wob<string>(EventID.UITask_OnPause, OnUITaskStopOrPause);
		Singleton<EventManager>.Instance._0024Wob<string>(EventID.UITask_OnStop, OnUITaskStopOrPause);
		InitPipeLineCtx(p1);
		AudioPlayUtility.PlayBackGroundMusic("BGM_XingLie_0");
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		if (CommonUITask.Instance != null)
		{
			CommonUITask.Instance.LockTeamInvite(ETeamInviteLockType.Destiny);
		}
		Singleton<EventManager>.Instance._0024Wob<string>(EventID.UITask_OnPause, OnUITaskStopOrPause);
		Singleton<EventManager>.Instance._0024Wob<string>(EventID.UITask_OnStop, OnUITaskStopOrPause);
		InitPipeLineCtx(p1);
		AudioPlayUtility.PlayBackGroundMusic("BGM_XingLie_0");
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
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
		List<string> list = new List<string>();
		foreach (CharInstanceInfo ownedCharacter in PlayerContext.GetOwnedCharacters())
		{
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(ownedCharacter.m_charId);
			if (configDataCharacterInfo != null)
			{
				list.Add(UIUtility.GetPlayerSmallHeadIconImageName(configDataCharacterInfo.ID));
			}
		}
		return list;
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
			m_mainCtrl.SetButtonClickListener("m_closeButton", OnCloseButtonClick);
			m_mainCtrl.SetButtonClickListener("m_ExplainButton", OnMainExplainButtonClick);
			m_mainCtrl.SetButtonClickListener("m_fetterButton", OnFetterClick);
			m_mainCtrl.SetButtonClickListener("m_mainButton", OnQuickCb);
			m_mainCtrl.OnSelectChar = ShowCharDestiny;
		}
		if (m_heroFetterCtrl != null)
		{
			m_heroFetterCtrl.SetButtonClickListener("m_backbtn", OnReturnFetterToMainClick);
		}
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
		_ = PlayerContext;
		if ((bool)m_mainCtrl)
		{
			m_mainCtrl.EventOnGroupChange -= OnGroupIdChange;
		}
	}

	protected override void OnPause()
	{
		base.OnPause();
		if (CommonUITask.Instance != null)
		{
			CommonUITask.Instance.UnLockTeamInvite(ETeamInviteLockType.Destiny);
		}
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
			m_mainCtrl = m_uiCtrlArray[0] as DesitnyUIMainPanelController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnGroupChange += OnGroupIdChange;
		}
		m_heroFetterCtrl = m_uiCtrlArray[1] as DestinyUIHeroFettersController;
	}

	private IEnumerator WaitFrameToProcess(Action p1)
	{
		CommonUITask.Instance.m_mainCtrl.ShowFade(p1: true);
		yield return 1;
		CommonUITask.Instance.m_mainCtrl.ShowFade(p1: false);
		p1();
	}

	protected override void UpdateView()
	{
		if (m_curState == eUIPanelState.MainPanel)
		{
			if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
			{
				UIIntentCustom uIIntentCustom = m_currIntent as UIIntentCustom;
				m_mainCtrl.UpdateHeroList(m_curGroup, (ActorSign)uIIntentCustom.GetStructParam<int>("ActorSign"));
			}
			else
			{
				m_mainCtrl.UpdateHeroList(-1, m_mainCtrl.m_chrSignFilter);
			}
			if (m_layerArray[0].State != SceneLayerBase.LayerState.InStack)
			{
				SceneManager.Instance.PushLayer(m_layerArray[0]);
			}
			if (m_layerArray[1].State == SceneLayerBase.LayerState.InStack)
			{
				SceneManager.Instance.PopLayer(m_layerArray[1]);
			}
			if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
			{
				m_corutineHelper.StartCorutine(WaitFrameToProcess(() =>
				{
					m_mainCtrl.ShowGroup(p1: false);
					PlayUIProcessSafe(m_mainCtrl.CreateShowUIProcess(), (UIProcess p1, bool p2) =>
					{
						m_mainCtrl.ShowGroup(p1: false);
					});
				}));
			}
			else
			{
				m_mainCtrl.SetActiveSafely(p2: true);
			}
		}
		else if (m_curState == eUIPanelState.FetterPanel)
		{
			if (m_layerArray[0].State == SceneLayerBase.LayerState.InStack)
			{
				SceneManager.Instance.PopLayer(m_layerArray[0]);
			}
			if (m_layerArray[1].State != SceneLayerBase.LayerState.InStack)
			{
				SceneManager.Instance.PushLayer(m_layerArray[1]);
			}
			m_heroFetterCtrl.Show();
		}
	}

	private void PlayUIProcessSafe(UIProcess p1, Action<UIProcess, bool> p2 = null)
	{
		if (p1 != null)
		{
			PlayUIProcess(p1, p2: true, p2);
		}
	}

	private void ShowCharDestiny(int p1)
	{
		if (m_currIntent is UIIntentCustom uIIntentCustom)
		{
			uIIntentCustom.SetParam("GroupId", m_curGroup);
			uIIntentCustom.SetParam("ActorSign", m_mainCtrl.m_chrSignFilter);
		}
		Pause();
		DestinyUIAchievementTask.StartUITask(m_currIntent, p1);
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_curState = uIIntentCustom.GetStructParam<eUIPanelState>("eUIPanelState");
			int structParam = uIIntentCustom.GetStructParam<int>("CharId");
			if (structParam != 0)
			{
				m_achShowChrId = structParam;
			}
			m_curGroup = uIIntentCustom.GetStructParam<int>("GroupId");
		}
	}

	private void SaveLineCtx()
	{
		if (m_currIntent is UIIntentCustom uIIntentCustom)
		{
			uIIntentCustom.SetParam("eUIPanelState", m_curState);
			uIIntentCustom.SetParam("ChrId", m_achShowChrId);
		}
	}

	private void OnGroupIdChange(int p1)
	{
		m_curGroup = p1;
	}

	private void OnCloseButtonClick(UIControllerBase p1)
	{
		CommonUITask.Instance.HideFadeOutLoadingFadeIn();
		Stop();
		ReturnPrevUITask();
		CommonUtility.FireWorldMapEnterEnd(m_currIntent);
	}

	private void OnAchieveReturnToMainClick(UIControllerBase p1)
	{
		m_curState = eUIPanelState.MainPanel;
		StartUpdatePipeLine();
	}

	private void OnReturnSkillToMainClick(UIControllerBase p1)
	{
	}

	private void OnReturnFetterToMainClick(UIControllerBase p1)
	{
		m_curState = eUIPanelState.MainPanel;
		m_heroFetterCtrl.Hide();
		StartUpdatePipeLine();
	}

	private void OnExplainButtonClick(UIControllerBase p1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_CharacterStargazingUnlock);
	}

	private void OnMainExplainButtonClick(UIControllerBase p1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_CharacterStargazingUI);
	}

	private void OnFetterClick(UIControllerBase p1)
	{
		int p2 = 0;
		if (!m_playerContext.GamePlayer._0024dVD(GameFunctionType.GameFunctionType_CharacterStarGroup, out p2))
		{
			CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_CharacterStarGroup);
			return;
		}
		m_curState = eUIPanelState.FetterPanel;
		PlayUIProcessSafe(m_mainCtrl.CreateHideUIProcess(), (UIProcess uIProcess, bool flag) =>
		{
			StartUpdatePipeLine();
		});
	}

	private void OnSkillExplainButtonClick(UIControllerBase p1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_CharacterStargazingLevelUp);
	}

	public void OnSkillExplainCenterStepButtonClick(UIControllerBase p1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_FetterBigStar);
	}

	private void OnToFootPrint(UIControllerBase p1)
	{
	}

	private void OnToAstro(UIControllerBase p1)
	{
	}

	private void OnGoToFootPrint(ConfigDataCharacterAchievementInfo p1)
	{
	}

	private void OnQuickCb(UIControllerBase p1)
	{
		QuickEnterUITask.SetBelongUITask(this);
	}
}
