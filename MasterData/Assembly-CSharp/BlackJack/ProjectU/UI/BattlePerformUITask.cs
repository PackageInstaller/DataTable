using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class BattlePerformUITask(string p1) : UITaskBase(p1)
{
	private BattlePerformUIController m_mainCtrl;

	private UISceneLayer m_screenBlackUILayer;

	private ScreenFadeUIController m_screenFadeUICtrl;

	private UISceneLayer m_skillFullScreenAnnounceUILayer;

	private SkillFullScreenAnnounceUIController m_skillFullScreenAnnounceUICtrl;

	private UISceneLayer m_cutSceneSkipLayer;

	private CutSceneSkipUIController m_cutSceneSkipUICtrl;

	private readonly LayerDesc[] m_layerDescs = new LayerDesc[4]
	{
		new LayerDesc
		{
			m_layerName = "BattlePerformUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/BattlePerformUIPrefab.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "ScreenFadeUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/ScreenFadeUIPrefab.prefab"
		},
		new LayerDesc
		{
			m_layerName = "SkillFullScreenUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/SkillFullScreenUIPrefab.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "CutSceneSkipUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/CutSceneSkipUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiController = new UIControllerDesc[4]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "BattlePerformUI",
			m_attachPath = "./",
			m_ctrlName = "BattlePerformUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BattlePerformUIController")
		},
		new UIControllerDesc
		{
			m_attachLayerName = "ScreenFadeUI",
			m_attachPath = "./",
			m_ctrlName = "ScreenFadeUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.ScreenFadeUIController")
		},
		new UIControllerDesc
		{
			m_attachLayerName = "SkillFullScreenUI",
			m_attachPath = "./",
			m_ctrlName = "SkillFullScreenAnnounceUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SkillFullScreenAnnounceUIController")
		},
		new UIControllerDesc
		{
			m_attachLayerName = "CutSceneSkipUI",
			m_attachPath = "./",
			m_ctrlName = "CutSceneSkipUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CutSceneSkipUIController")
		}
	};

	public Transform ScreenEffectRoot => m_mainCtrl.ScreenEffectRoot;

	public static bool HasInstance => Instance != null;

	public static BattlePerformUITask Instance { get; private set; }

	protected override LayerDesc[] LayerDescArray => m_layerDescs;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiController;

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0 && m_mainCtrl == null)
		{
			m_mainCtrl = m_uiCtrlArray[0] as BattlePerformUIController;
		}
		if (m_uiCtrlArray.Length > 1 && m_screenFadeUICtrl == null)
		{
			m_screenFadeUICtrl = m_uiCtrlArray[1] as ScreenFadeUIController;
		}
		if (m_uiCtrlArray.Length > 2 && m_skillFullScreenAnnounceUICtrl == null)
		{
			m_skillFullScreenAnnounceUICtrl = m_uiCtrlArray[2] as SkillFullScreenAnnounceUIController;
		}
		if (m_uiCtrlArray.Length > 3 && m_cutSceneSkipUICtrl == null)
		{
			m_cutSceneSkipUICtrl = m_uiCtrlArray[3] as CutSceneSkipUIController;
		}
		if (m_cutSceneSkipUICtrl != null)
		{
			m_cutSceneSkipUICtrl.RegisterEvent(OnSkipButtonClicked);
		}
		Singleton<EventManager>.Instance._0024wob(EventID.Battle_ShowSkipCutSceneButton, OnShowSkipCutSceneButton);
		Singleton<EventManager>.Instance._0024wob(EventID.Battle_HideSkipCutSceneButton, OnHideSkipCutSceneButton);
		Singleton<EventManager>.Instance._0024Wob<bool>(EventID.CombatFlow_OnCombatBegin, EventOnCombatBegin);
		Singleton<EventManager>.Instance._0024xob<List<int>, bool>(EventID.CombatFlow_OnCombatEnd, EventOnCombatEnd);
		Singleton<EventManager>.Instance._0024Wob<EBattleStateType>(EventID.BattleStateTypeChange, EventOnBattleStateTypeChange);
		Singleton<EventManager>.Instance._0024Wob<BattleResultDataCollection>(EventID.BattleMessage_BattleEnded, EventOnBattleEnded);
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		if (m_layerArray.Length > 3)
		{
			m_screenBlackUILayer = m_layerArray[1] as UISceneLayer;
			m_skillFullScreenAnnounceUILayer = m_layerArray[2] as UISceneLayer;
			m_cutSceneSkipLayer = m_layerArray[3] as UISceneLayer;
			UIUtility.SetLayerProperty(MainLayer, 1);
			UIUtility.SetLayerProperty(m_screenBlackUILayer, 150);
			UIUtility.SetLayerProperty(m_skillFullScreenAnnounceUILayer, 100);
			UIUtility.SetLayerProperty(m_cutSceneSkipLayer, 99);
			if (MainLayer != null && MainLayer.State != SceneLayerBase.LayerState.InStack)
			{
				SceneManager.Instance.PushLayer(MainLayer);
			}
			if (m_skillFullScreenAnnounceUILayer != null && m_skillFullScreenAnnounceUILayer.State != SceneLayerBase.LayerState.InStack)
			{
				SceneManager.Instance.PushLayer(m_skillFullScreenAnnounceUILayer);
			}
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if (m_cutSceneSkipUICtrl != null)
		{
			m_cutSceneSkipUICtrl.UnRegisterEvent();
		}
		Singleton<EventManager>.Instance._0024Yob(EventID.Battle_ShowSkipCutSceneButton, OnShowSkipCutSceneButton);
		Singleton<EventManager>.Instance._0024Yob(EventID.Battle_HideSkipCutSceneButton, OnHideSkipCutSceneButton);
		Singleton<EventManager>.Instance._0024zob<bool>(EventID.CombatFlow_OnCombatBegin, EventOnCombatBegin);
		Singleton<EventManager>.Instance._0024Zob<List<int>, bool>(EventID.CombatFlow_OnCombatEnd, EventOnCombatEnd);
		Singleton<EventManager>.Instance._0024zob<EBattleStateType>(EventID.BattleStateTypeChange, EventOnBattleStateTypeChange);
		Singleton<EventManager>.Instance._0024zob<BattleResultDataCollection>(EventID.BattleMessage_BattleEnded, EventOnBattleEnded);
	}

	protected override void UpdateView()
	{
	}

	public static void StopUITask()
	{
		AudioPlayUtility.SetMuteState(p1: false, p2: false, p3: false, p4: false);
		UIManager.Instance.StopUITask(typeof(BattlePerformUITask).Name);
		Instance = null;
	}

	public static void StartUITask(Action<bool> p1)
	{
		Instance = UIManager.Instance.StartUITask(new UIIntent(typeof(BattlePerformUITask).Name), p2: false, p3: false, null, p1) as BattlePerformUITask;
	}

	public void ShowOrHideActorSignState(bool p1, BattleActorInfo p2 = null, List<BattleGridInfo4Select> p3 = null, int p4 = -1)
	{
		if ((bool)m_mainCtrl)
		{
			m_mainCtrl.ShowOrHideActorSignState(p1, p2, p3, p4);
		}
	}

	public void ShowOrHideSceneBloodWithBattleEvent(bool p1, List<int> p2 = null)
	{
		m_mainCtrl.ShowOrHideSceneBloodWithBattleEvent(p1, p2);
	}

	public void ShowAnnounce(int p1, EAnnounceType p2, int p3, int p4, Action p5 = null)
	{
		m_mainCtrl.ShowAnnounce(p1, p2, p3, p4, p5);
	}

	public void ScreenFade(int p1, bool p2, bool p3 = true, Action p4 = null)
	{
		if (p2)
		{
			if (m_screenBlackUILayer.State != SceneLayerBase.LayerState.InStack)
			{
				UIUtility.SetLayerProperty(m_screenBlackUILayer, (!p3) ? 1 : 200);
				SceneManager.Instance.PushLayer(m_screenBlackUILayer);
			}
			m_screenFadeUICtrl.FadeIn(p1, p4);
			AudioPlayUtility.SetMuteState(p1: false, p2: false, p3: false, p4: false);
			return;
		}
		AudioPlayUtility.SetMuteState(p1: false, p2: false, p3: false, p4: false);
		if (m_screenBlackUILayer.State == SceneLayerBase.LayerState.InStack)
		{
			m_screenFadeUICtrl.FadeOut(p1, () =>
			{
				if (p4 != null)
				{
					p4();
				}
				SceneManager.Instance.PopLayer(m_screenBlackUILayer);
			});
		}
		else if (p4 != null)
		{
			p4();
		}
	}

	public void PullSkillScreen(int p1, EAnnounceType p2, int p3, ProcessType p4, Action p5 = null)
	{
		m_skillFullScreenAnnounceUICtrl.DisplaySkillPullScreen(p1, p2, p3, p4, p5);
	}

	public void PlayScreenEffect(int p1, bool p2)
	{
		m_mainCtrl.PlayScreenEffect(p1, p2);
	}

	private void OnShowSkipCutSceneButton()
	{
		if (m_cutSceneSkipLayer.State != SceneLayerBase.LayerState.InStack)
		{
			SceneManager.Instance.PushLayer(m_cutSceneSkipLayer);
		}
	}

	private void OnHideSkipCutSceneButton()
	{
		if (m_cutSceneSkipLayer.State == SceneLayerBase.LayerState.InStack)
		{
			SceneManager.Instance.PopLayer(m_cutSceneSkipLayer);
		}
	}

	private void OnSkipButtonClicked()
	{
		OnHideSkipCutSceneButton();
		if (Singleton<BattleManager>.Instance.curBattleState is ProcessHandlerState processHandlerState)
		{
			processHandlerState.TryClearClip();
			ProcessClip p = Singleton<ClassPoolManager>.Instance.Fetch<SkipCutSceneProcessClip>();
			processHandlerState.StartProcessClip(p);
		}
	}

	private void EventOnCombatBegin(bool p1)
	{
		m_cutSceneSkipUICtrl.ShowOrHideSkipButton(p1: false);
		m_mainCtrl.ShowOrHideScreenEffect(p1: false);
	}

	private void EventOnCombatEnd(List<int> p1, bool p2)
	{
		m_cutSceneSkipUICtrl.ShowOrHideSkipButton(p1: true);
		m_mainCtrl.ShowOrHideScreenEffect(p1: true);
	}

	private void EventOnBattleStateTypeChange(EBattleStateType p1)
	{
		m_mainCtrl.PlayScreenEffect(0);
		FreeInStackLayer();
	}

	private void EventOnBattleEnded(BattleResultDataCollection p1)
	{
		FreeInStackLayer();
		GuildFetterDetailUITask.StopUITask();
		GuildFetterGroupUITask.StopUITask();
	}

	private void FreeInStackLayer()
	{
		if (m_screenBlackUILayer.State == SceneLayerBase.LayerState.InStack)
		{
			SceneManager.Instance.PopLayer(m_screenBlackUILayer);
		}
	}
}
