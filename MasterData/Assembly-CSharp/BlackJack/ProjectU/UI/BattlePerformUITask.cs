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

namespace BlackJack.ProjectU.UI;

public class BattlePerformUITask(string _1) : UITaskBase(_1)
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
		Singleton<EventManager>.Instance._0024qNb(EventID.Battle_ShowSkipCutSceneButton, OnShowSkipCutSceneButton);
		Singleton<EventManager>.Instance._0024qNb(EventID.Battle_HideSkipCutSceneButton, OnHideSkipCutSceneButton);
		Singleton<EventManager>.Instance._0024QNb<bool>(EventID.CombatFlow_OnCombatBegin, EventOnCombatBegin);
		Singleton<EventManager>.Instance._0024rNb<List<int>, bool>(EventID.CombatFlow_OnCombatEnd, EventOnCombatEnd);
		Singleton<EventManager>.Instance._0024QNb<EBattleStateType>(EventID.BattleStateTypeChange, EventOnBattleStateTypeChange);
		Singleton<EventManager>.Instance._0024QNb<BattleResultDataCollection>(EventID.BattleMessage_BattleEnded, EventOnBattleEnded);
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
		Singleton<EventManager>.Instance._0024SNb(EventID.Battle_ShowSkipCutSceneButton, OnShowSkipCutSceneButton);
		Singleton<EventManager>.Instance._0024SNb(EventID.Battle_HideSkipCutSceneButton, OnHideSkipCutSceneButton);
		Singleton<EventManager>.Instance._0024tNb<bool>(EventID.CombatFlow_OnCombatBegin, EventOnCombatBegin);
		Singleton<EventManager>.Instance._0024TNb<List<int>, bool>(EventID.CombatFlow_OnCombatEnd, EventOnCombatEnd);
		Singleton<EventManager>.Instance._0024tNb<EBattleStateType>(EventID.BattleStateTypeChange, EventOnBattleStateTypeChange);
		Singleton<EventManager>.Instance._0024tNb<BattleResultDataCollection>(EventID.BattleMessage_BattleEnded, EventOnBattleEnded);
	}

	protected override void UpdateView()
	{
	}

	public static void StopUITask()
	{
		AudioPlayUtility.SetMuteState(false, false, false, false);
		UIManager.Instance.StopUITask(typeof(BattlePerformUITask).Name);
		Instance = null;
	}

	public static void StartUITask(Action<bool> _1)
	{
		Instance = UIManager.Instance.StartUITask(new UIIntent(typeof(BattlePerformUITask).Name), _1: false, _1: false, null, _1) as BattlePerformUITask;
	}

	public void ShowOrHideActorSignState(bool _1, BattleActorInfo _1 = null, List<BattleGridInfo4Select> _1 = null, int _1 = -1)
	{
		if ((bool)m_mainCtrl)
		{
			m_mainCtrl.ShowOrHideActorSignState(_1, _1, _1, _1);
		}
	}

	public void ShowOrHideSceneBloodWithBattleEvent(bool _1, List<int> _1 = null)
	{
		m_mainCtrl.ShowOrHideSceneBloodWithBattleEvent(_1, _1);
	}

	public void ShowAnnounce(int _1, EAnnounceType _1, int _1, int _1, Action _1 = null)
	{
		m_mainCtrl.ShowAnnounce(_1, _1, _1, _1, _1);
	}

	public void ScreenFade(int _1, bool _1, bool _1 = true, Action _1 = null)
	{
		if (_1)
		{
			if (m_screenBlackUILayer.State != SceneLayerBase.LayerState.InStack)
			{
				UIUtility.SetLayerProperty(m_screenBlackUILayer, (!_1) ? 1 : 200);
				SceneManager.Instance.PushLayer(m_screenBlackUILayer);
			}
			m_screenFadeUICtrl.FadeIn(_1, _1);
			AudioPlayUtility.SetMuteState(false, false, false, false);
			return;
		}
		AudioPlayUtility.SetMuteState(false, false, false, false);
		if (m_screenBlackUILayer.State == SceneLayerBase.LayerState.InStack)
		{
			m_screenFadeUICtrl.FadeOut(_1, () =>
			{
				if (_1 != null)
				{
					_1();
				}
				SceneManager.Instance.PopLayer(m_screenBlackUILayer);
			});
		}
		else if (_1 != null)
		{
			_1();
		}
	}

	public void PullSkillScreen(int _1, EAnnounceType _1, int _1, ProcessType _1, Action _1 = null)
	{
		m_skillFullScreenAnnounceUICtrl.DisplaySkillPullScreen(_1, _1, _1, _1, _1);
	}

	public void PlayScreenEffect(int _1, bool _1)
	{
		m_mainCtrl.PlayScreenEffect(_1, _1);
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
			ProcessClip processClip = Singleton<ClassPoolManager>.Instance.Fetch<SkipCutSceneProcessClip>();
			processHandlerState.StartProcessClip(processClip);
		}
	}

	private void EventOnCombatBegin(bool _1)
	{
		m_cutSceneSkipUICtrl.ShowOrHideSkipButton(_1: false);
		m_mainCtrl.ShowOrHideScreenEffect(_1: false);
	}

	private void EventOnCombatEnd(List<int> _1, bool _1)
	{
		m_cutSceneSkipUICtrl.ShowOrHideSkipButton(_1: true);
		m_mainCtrl.ShowOrHideScreenEffect(_1: true);
	}

	private void EventOnBattleStateTypeChange(EBattleStateType _1)
	{
		m_mainCtrl.PlayScreenEffect(0);
		FreeInStackLayer();
	}

	private void EventOnBattleEnded(BattleResultDataCollection _1)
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
