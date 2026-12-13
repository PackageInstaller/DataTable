using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;

namespace BlackJack.ProjectU.UI;

public class BattlePassPurchaseUITask(string _1) : UITask(_1)
{
	private bool m_isBattlePassBuyGiftNtf;

	private bool m_isGiftStoreBuyItemNtf;

	private BattlePassPurchaseUIController m_mainCtrl;

	private int m_battlePassId;

	private ConfigDataBattlePassInfo m_battlePassInfo;

	private ConfigDataBattlePassActivationShowInfo m_normalActivation;

	private ConfigDataBattlePassActivationShowInfo m_premiumActivation;

	private int m_normalGiftId;

	private int m_premiumGiftId;

	private const string ParamKey_BattlePassId = "BattlePassId";

	private const string ParamKey_EventOnActionBought = "EventOnActionBought";

	private HashSet<string> m_openedUITasks = new HashSet<string>();

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "BattlePassPurchaseUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePassPrefab_ABS/BattlePassRewardUIPrefab02.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "BattlePassPurchaseUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BattlePassPurchaseUIController"),
			m_ctrlName = "BattlePassPurchaseUIController"
		}
	};

	public static string TaskName = "BattlePassPurchaseUITask";

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	private event Action EventOnActionBought;

	public static void ClearAllSpine()
	{
		if (UIManager.Instance.FindUITaskWithName(TaskName) is BattlePassPurchaseUITask battlePassPurchaseUITask && battlePassPurchaseUITask.m_mainCtrl != null && battlePassPurchaseUITask.m_mainCtrl.m_heroWrap != null)
		{
			battlePassPurchaseUITask.m_mainCtrl.m_heroWrap.ClearCachedRes();
			MonoSingleton<CharacterPrefabPoolManager>.Instance.CleanUnusedPool(CharResType.Spine, _1: true);
		}
	}

	public static void StartUITask(UIIntent _1, int _1, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, TaskName);
		uIIntentReturnable.SetParam("BattlePassId", _1);
		uIIntentReturnable.SetParam("EventOnActionBought", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable) is BattlePassPurchaseUITask))
		{
			Debug.LogError("BattlePassPurchaseUITask.StartUITask start fail");
		}
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		RegisterEvent();
		return base.OnStart(_1, _1);
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", null);
			m_mainCtrl.EventOnBattlePassItemPurchaseButtonClick -= OnBattlePassItemPurchaseButtonClick;
		}
		UnRegisterEvent();
		ClearAllSpine();
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnResume(_1, _1);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as BattlePassPurchaseUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.EventOnBattlePassItemPurchaseButtonClick += OnBattlePassItemPurchaseButtonClick;
		}
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return false;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		return new List<string>();
	}

	protected override bool IsNeedUpdateDataCache()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine)
		{
			return m_currPipeLineCtx.m_isTaskResume;
		}
		return true;
	}

	protected override void UpdateDataCache()
	{
		ConfigDataBattlePassInfo configDataBattlePassInfo = ConfigDataLoader.Instance.GetConfigDataBattlePassInfo(m_battlePassId);
		bool flag = BattlePassUtil.IsNormalActivationBought(m_battlePassId);
		m_normalActivation = ConfigDataLoader.Instance.GetConfigDataBattlePassActivationShowInfo(configDataBattlePassInfo.NormalActivationShowID);
		m_premiumActivation = (flag ? ConfigDataLoader.Instance.GetConfigDataBattlePassActivationShowInfo(configDataBattlePassInfo.DiffencePriceActivitionShowID) : ConfigDataLoader.Instance.GetConfigDataBattlePassActivationShowInfo(configDataBattlePassInfo.AdvanceActivationShowID));
		m_normalGiftId = configDataBattlePassInfo.NormalActivation;
		m_premiumGiftId = (flag ? configDataBattlePassInfo.DiffencePriceActivition : configDataBattlePassInfo.AdvanceActivition);
		m_battlePassInfo = configDataBattlePassInfo;
	}

	protected override void UpdateView()
	{
		m_mainCtrl.UpdatePanel(m_battlePassId, m_battlePassInfo, m_normalGiftId, m_premiumGiftId, m_normalActivation, m_premiumActivation);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_openedUITasks.Clear();
			PlayUIProcess(m_mainCtrl.GetShowOrHideUIProcess(_1: true, m_battlePassInfo), _1: true, delegate
			{
				m_mainCtrl.PlayVoice();
			});
		}
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_battlePassId = uIIntentCustom.GetStructParam<int>("BattlePassId");
			EventOnActionBought = uIIntentCustom.GetClassParam<Action>("EventOnActionBought");
		}
		m_isBattlePassBuyGiftNtf = false;
		m_isGiftStoreBuyItemNtf = false;
	}

	private void RegisterEvent()
	{
		m_playerContext.EventOnBattlePassBuyGiftNtf += OnBattlePassBuyGiftNtf;
		m_playerContext.EventOnGiftStoreBuyItemNtf += OnGiftStoreBuyItemNtf;
		Singleton<EventManager>.Instance._0024QNb<string>(EventID.UITask_OnStart, OnUITaskStartOrResume);
		Singleton<EventManager>.Instance._0024QNb<string>(EventID.UITask_OnResume, OnUITaskStartOrResume);
		Singleton<EventManager>.Instance._0024QNb<string>(EventID.UITask_OnPause, OnUITaskPauseOrStop);
		Singleton<EventManager>.Instance._0024QNb<string>(EventID.UITask_OnStop, OnUITaskPauseOrStop);
	}

	private void UnRegisterEvent()
	{
		m_playerContext.EventOnBattlePassBuyGiftNtf -= OnBattlePassBuyGiftNtf;
		m_playerContext.EventOnGiftStoreBuyItemNtf -= OnGiftStoreBuyItemNtf;
		Singleton<EventManager>.Instance._0024tNb<string>(EventID.UITask_OnStart, OnUITaskStartOrResume);
		Singleton<EventManager>.Instance._0024tNb<string>(EventID.UITask_OnResume, OnUITaskStartOrResume);
		Singleton<EventManager>.Instance._0024tNb<string>(EventID.UITask_OnPause, OnUITaskPauseOrStop);
		Singleton<EventManager>.Instance._0024tNb<string>(EventID.UITask_OnStop, OnUITaskPauseOrStop);
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		PlayUIProcess(m_mainCtrl.GetShowOrHideUIProcess(_1: false, m_battlePassInfo), _1: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				m_mainCtrl.StopVoice();
				Pause();
			}
		});
	}

	private void OnBattlePassItemPurchaseButtonClick(UIControllerBase _1)
	{
		Debug.Log("BattlePassPurchaseUITask.OnBattlePassItemPurchaseButtonClick");
		BattlePassPurchaseItemUIController battlePassPurchaseItemUIController = _1 as BattlePassPurchaseItemUIController;
		if (!(battlePassPurchaseItemUIController == null) && battlePassPurchaseItemUIController.GiftConfig != null && (BattlePassUtil.HasAdvanceActivation() || m_battlePassInfo.NormalActivation == battlePassPurchaseItemUIController.GiftConfig.ID) && GameDoPay.GiftStoreBuyReq(battlePassPurchaseItemUIController.GiftConfig, 1))
		{
			Debug.Log("BattlePassPurchaseUITask.OnBattlePassItemPurchaseButtonClick success");
		}
	}

	private void OnUITaskStartOrResume(string _1)
	{
		if (State == TaskState.Running && !(_1 == TaskName) && !(null == m_mainCtrl))
		{
			if (!m_openedUITasks.Contains(_1))
			{
				m_openedUITasks.Add(_1);
			}
			m_mainCtrl.SetSpineSwitchStop(true, false);
		}
	}

	private void OnUITaskPauseOrStop(string _1)
	{
		if (State == TaskState.Running && !(_1 == TaskName) && !(null == m_mainCtrl))
		{
			if (m_openedUITasks.Contains(_1))
			{
				m_openedUITasks.Remove(_1);
			}
			if (m_openedUITasks.Count == 0)
			{
				m_mainCtrl.SetSpineSwitchStop(false, true);
			}
		}
	}

	private void OnBattlePassBuyGiftNtf(int _1, bool _1, List<BagItem> _1)
	{
		if (_1 != null && _1.Count > 0)
		{
			ShowRewardUITask.StartUITask(_1, _1: false, () =>
			{
				m_isBattlePassBuyGiftNtf = true;
				OnNtfAchieve();
			});
		}
		else
		{
			PlayUIProcess(m_mainCtrl.GetShowActiveProcess(), _1: true, delegate
			{
				m_isBattlePassBuyGiftNtf = true;
				OnNtfAchieve();
			});
		}
	}

	private void OnGiftStoreBuyItemNtf(string _1)
	{
		m_mainCtrl.RefreshBattlePassItem();
		m_isGiftStoreBuyItemNtf = true;
		OnNtfAchieve();
	}

	private void OnNtfAchieve()
	{
		if (TaskState.Running != State || !m_isBattlePassBuyGiftNtf || !m_isGiftStoreBuyItemNtf)
		{
			return;
		}
		PlayUIProcess(m_mainCtrl.GetShowOrHideUIProcess(_1: false, m_battlePassInfo), _1: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				m_mainCtrl.StopVoice();
				Pause();
			}
		});
		if (EventOnActionBought != null)
		{
			EventOnActionBought();
		}
	}
}
