using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class RotaryTableUITask : UITask
{
	private List<string> m_resList;

	private PlayerCurrencyUIController m_mainUICurrencyCtrl;

	private PlayerCurrencyUIController m_exchangeUICurrencyCtrl;

	private RotaryTableMainUIController m_mainCtrl;

	private RotaryTableTicketExchangeUIController m_exchangeCtrl;

	private RotaryTableRewardRecordUIController m_recordCtrl;

	private int m_prevBagSoulCount;

	private LayerDesc[] m_layerDescArray = new LayerDesc[3]
	{
		new LayerDesc
		{
			m_layerName = "RotaryTableUILayer",
			m_layerResPath = ConstDefine.m_activityCatDiceUIResPath,
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "RotaryTableTicketExchangeUILayer",
			m_layerResPath = ConstDefine.m_activityCatDiceExchangeUIResPath,
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "RotaryTableRewardRecordUILayer",
			m_layerResPath = ConstDefine.m_activityCatDiceRecordUIResPath,
			m_isUILayer = true
		}
	};

	private UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[5]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "RotaryTableUILayer",
			m_attachPath = "./",
			m_ctrlName = "RotaryTableMainUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.RotaryTableMainUIController")
		},
		new UIControllerDesc
		{
			m_attachLayerName = "RotaryTableUILayer",
			m_attachPath = "./PlayerCurrency",
			m_ctrlName = "PlayerCurrencyUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.PlayerCurrencyUIController")
		},
		new UIControllerDesc
		{
			m_attachLayerName = "RotaryTableTicketExchangeUILayer",
			m_attachPath = "./",
			m_ctrlName = "RotaryTableTicketExchangeUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.RotaryTableTicketExchangeUIController")
		},
		new UIControllerDesc
		{
			m_attachLayerName = "RotaryTableTicketExchangeUILayer",
			m_attachPath = "./PlayerCurrency",
			m_ctrlName = "PlayerCurrencyUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.PlayerCurrencyUIController")
		},
		new UIControllerDesc
		{
			m_attachLayerName = "RotaryTableRewardRecordUILayer",
			m_attachPath = "./",
			m_ctrlName = "RotaryTableRewardRecordUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.RotaryTableRewardRecordUIController")
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static RotaryTableUITask StartTask(UIIntent p1, Action p2 = null, Action<bool> p3 = null)
	{
		UIIntentReturnable p4 = new UIIntentReturnable(p1, typeof(RotaryTableUITask).Name);
		RotaryTableUITask rotaryTableUITask = UIManager.Instance.StartUITask(p4, p2: true, p3: false, p2, p3) as RotaryTableUITask;
		if (rotaryTableUITask == null)
		{
			Debug.LogErrorFormat("{0} start failed!", typeof(RotaryTableUITask).Name);
		}
		return rotaryTableUITask;
	}

	public RotaryTableUITask(string p1)
		: base(p1)
	{
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		AnalyseIntent(p1);
		HandleUIAudio();
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		AnalyseIntent(p1);
		HandleUIAudio();
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		AnalyseIntent(p1);
		HandleUIAudio();
		return base.OnNewIntent(p1, p2);
	}

	private void AnalyseIntent(UIIntent p1)
	{
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return true;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		if (m_resList == null)
		{
			m_resList = new List<string>();
			CollectSprite(m_resList, "Assets/GameProject/RuntimeAssets/Spine/LittleGameSpine/maozhuanpan_ABS/shaizi/shaizi_Graphic_Prefab.prefab");
			CollectSprite(m_resList, "Assets/GameProject/RuntimeAssets/Spine/LittleGameSpine/maozhuanpan_ABS/mao/mao_Graphic_Prefab.prefab");
		}
		return m_resList;
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
		for (int i = 0; i < m_layerArray.Length; i++)
		{
			UIUtility.SetLayerProperty(m_layerArray[i], 100);
		}
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AddUIEventListener();
	}

	protected override void ClearAllContextAndRes()
	{
		m_resList = null;
		RemoveUIEventListener();
		base.ClearAllContextAndRes();
	}

	protected override void RegisterPlayerContextEvents()
	{
		base.RegisterPlayerContextEvents();
		AddLogicEventListener();
	}

	protected override void UnregisterPlayerContextEvents()
	{
		RemoveLogicEventListener();
		base.UnregisterPlayerContextEvents();
	}

	private void AddUIEventListener()
	{
		m_mainCtrl = m_uiCtrlArray[0] as RotaryTableMainUIController;
		if ((bool)m_mainCtrl)
		{
			m_mainCtrl.SetButtonClickListener("m_closeBtn", OnCloseBtnClick);
			m_mainCtrl.SetButtonClickListener("m_explainBtn", OnExplainBtnClick);
			m_mainCtrl.SetButtonClickListener("m_recordBtn", OnOpenRewardRecordBtnClick);
			m_mainCtrl.SetButtonClickListener("m_exchangeBtn", OnOpenExchangeBtnClick);
			m_mainCtrl.EventOnCurrencyChange = UpdatePlayerCurrency;
			m_mainCtrl.ActionOnRewardPanelClose = OnRewardPanelClose;
		}
		m_mainUICurrencyCtrl = m_uiCtrlArray[1] as PlayerCurrencyUIController;
		if ((bool)m_mainUICurrencyCtrl)
		{
			m_mainUICurrencyCtrl.InitCurrencyInfo(ShowCurrencyType.Crystal, ShowCurrencyType.CatDice);
			m_mainUICurrencyCtrl.m_belongTask = this;
		}
		m_exchangeCtrl = m_uiCtrlArray[2] as RotaryTableTicketExchangeUIController;
		if ((bool)m_exchangeCtrl)
		{
			m_exchangeCtrl.SetButtonClickListener("m_closeBtn", OnCloseExchangeBtnClick);
			m_exchangeCtrl.SetButtonClickListener("m_blackBGBtn", OnCloseExchangeBtnClick);
			m_exchangeCtrl.EventOnCurrencyChange = UpdatePlayerCurrency;
		}
		m_exchangeUICurrencyCtrl = m_uiCtrlArray[3] as PlayerCurrencyUIController;
		if ((bool)m_exchangeUICurrencyCtrl)
		{
			m_exchangeUICurrencyCtrl.InitCurrencyInfo(ShowCurrencyType.CatDice);
			m_exchangeUICurrencyCtrl.m_belongTask = this;
		}
		m_recordCtrl = m_uiCtrlArray[4] as RotaryTableRewardRecordUIController;
		if ((bool)m_recordCtrl)
		{
			m_recordCtrl.SetButtonClickListener("m_closeBtn", OnCloseRewardRecordBtnClick);
			m_recordCtrl.SetButtonClickListener("m_blackBGBtn", OnCloseRewardRecordBtnClick);
		}
	}

	private void RemoveUIEventListener()
	{
		if ((bool)m_mainCtrl)
		{
			m_mainCtrl.EventOnCurrencyChange = null;
		}
		if ((bool)m_exchangeCtrl)
		{
			m_exchangeCtrl.EventOnCurrencyChange = null;
		}
	}

	private void AddLogicEventListener()
	{
	}

	private void RemoveLogicEventListener()
	{
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		UpdateData();
	}

	protected override void UpdateView()
	{
		UpdatePlayerCurrency();
		m_mainCtrl.RefreshView();
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetUIProcess(p1: true));
			m_mainCtrl.SetRewardGroupShow(p1: false, p2: true);
		}
	}

	private void OnCloseBtnClick(UIControllerBase p1)
	{
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			CommonUITask.Instance.HideFadeOutLoadingFadeIn();
			Pause();
			ReturnPrevUITask();
		});
	}

	private void OnExplainBtnClick(UIControllerBase p1)
	{
		FunctionDescUITask.StartTask(ConfigDataLoader.Instance.GetConfigDataOperationalActivityDescription(RotaryTableUtils.GetActivityId()));
	}

	public void OnOpenExchangeBtnClick(UIControllerBase p1)
	{
		SceneManager.Instance.PushLayer(m_layerArray[1]);
		PlayUIProcess(m_exchangeCtrl.GetUIProcess(p1: true));
		m_exchangeCtrl.RefreshView();
	}

	private void OnCloseExchangeBtnClick(UIControllerBase p1)
	{
		SceneManager.Instance.PopLayer(m_layerArray[1]);
	}

	private void OnOpenRewardRecordBtnClick(UIControllerBase p1)
	{
		SceneManager.Instance.PushLayer(m_layerArray[2]);
		PlayUIProcess(m_recordCtrl.GetUIProcess(p1: true));
		m_recordCtrl.RefreshView();
	}

	private void OnCloseRewardRecordBtnClick(UIControllerBase p1)
	{
		PlayUIProcess(m_recordCtrl.GetUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			SceneManager.Instance.PopLayer(m_layerArray[2]);
		});
	}

	private void UpdatePlayerCurrency()
	{
		m_mainUICurrencyCtrl.UpdatePlayerResource();
		m_exchangeUICurrencyCtrl.UpdatePlayerResource();
	}

	private void OnRewardPanelClose()
	{
		int num = GameStaticVar.gamePlayer._0024niD<SoulItemInfo>().Count();
		if (num > m_prevBagSoulCount)
		{
			BagUtilty.TryShowBagSoulFullWarning(CurrentIntent);
		}
		m_prevBagSoulCount = num;
	}

	private void UpdateData()
	{
		m_prevBagSoulCount = GameStaticVar.gamePlayer._0024niD<SoulItemInfo>().Count();
	}

	private void HandleUIAudio()
	{
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.PlayBackGroundMusic("BGM_Market_0");
	}
}
