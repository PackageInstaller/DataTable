using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public sealed class HeroPieceExchangeUITask(string _1) : UITask(_1)
{
	private bool m_recycleMode;

	public HeroPieceExchangeUICtrl m_mainCtrl;

	private HeroPieceRecycleCurrencyUICtrl m_recycleCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[2]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "HeroPieceExchangeUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/StorePrefab_ABS/HeroPieceExchageUIPrefab.prefab"
		},
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "HeroPieceRecycleUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/StorePrefab_ABS/HeroPieceExchageUIPrefab.prefab"
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[2]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "HeroPieceExchangeUI",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.HeroPieceExchangeUICtrl"),
			m_ctrlName = "HeroPieceExchangeUICtrl"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "HeroPieceRecycleUI",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.HeroPieceRecycleCurrencyUICtrl"),
			m_ctrlName = "HeroPieceRecycleCurrencyUICtrl"
		}
	};

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static HeroPieceExchangeUITask StartUITask(bool _1 = false, Action _1 = null, UIIntent _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, "HeroPieceExchangeUITask");
		uIIntentReturnable.SetParam("recycleMode", _1);
		return UIManager.Instance.StartUITask(uIIntentReturnable, _1: false, _1: false, _1) as HeroPieceExchangeUITask;
	}

	private void ExtractParam(UIIntentCustom _1)
	{
		if (_1 != null)
		{
			m_recycleMode = _1.GetStructParam<bool>("recycleMode");
		}
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		ExtractParam(_1 as UIIntentCustom);
		RegisterEvent();
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		ExtractParam(_1 as UIIntentCustom);
		RegisterEvent();
		return base.OnResume(_1, _1);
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
		return new List<string>();
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		UIUtility.SetLayerProperty(MainLayer, 100);
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	protected override void RegisterPlayerContextEvents()
	{
		PlayerContext.EventOnPlayerInfoInitEnd -= PlayerContext_OnPlayerInfoInitEnd;
		PlayerContext.EventOnPlayerInfoInitEnd += PlayerContext_OnPlayerInfoInitEnd;
		base.RegisterPlayerContextEvents();
	}

	protected override void UnregisterPlayerContextEvents()
	{
		PlayerContext.EventOnPlayerInfoInitEnd -= PlayerContext_OnPlayerInfoInitEnd;
		base.UnregisterPlayerContextEvents();
	}

	public void RegisterEvent()
	{
	}

	public void UnRegisterEvent()
	{
	}

	protected override void OnPause()
	{
		base.OnPause();
		UnRegisterEvent();
	}

	protected override void OnStop()
	{
		base.OnStop();
		UnRegisterEvent();
	}

	private void AutomationInitUIControllers()
	{
		m_mainCtrl = m_uiCtrlArray[0] as HeroPieceExchangeUICtrl;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_btnClose", OnCloseButtonClick);
			m_mainCtrl.SetButtonClickListener("m_btnBack", OnCloseButtonClick);
			m_mainCtrl.SetButtonClickListener("m_btnExplain", OnShowExplain);
			m_mainCtrl.ActionOnItemLongClick = OnItemLongClick;
		}
		m_recycleCtrl = m_uiCtrlArray[1] as HeroPieceRecycleCurrencyUICtrl;
		if (m_recycleCtrl != null)
		{
			m_recycleCtrl.SetButtonClickListener("m_btnClose", OnRecycleCloseButtonClick);
			m_recycleCtrl.SetButtonClickListener("m_btnBack", OnRecycleCloseButtonClick);
			m_recycleCtrl.SetButtonClickListener("m_btnExplain", OnShowRecycleExplain);
		}
	}

	protected override void UpdateView()
	{
		if (m_recycleMode)
		{
			ShowOrHideLayer(_1: false, m_layerArray[0]);
			ShowOrHideLayer(_1: true, m_layerArray[1]);
			m_recycleCtrl.ShowUI();
		}
		else
		{
			ShowOrHideLayer(_1: false, m_layerArray[1]);
			ShowOrHideLayer(_1: true, m_layerArray[0]);
			m_mainCtrl.ShowUI();
		}
	}

	private void PlayerContext_HeroPieceExchange()
	{
		if (State == TaskState.Running)
		{
			UpdateView();
		}
	}

	private void OnCloseButtonClick(UIControllerBase _1)
	{
		m_mainCtrl.CloseUI(Stop);
	}

	private void OnRecycleCloseButtonClick(UIControllerBase _1)
	{
		m_recycleCtrl.CloseUI(Stop);
	}

	private void OnShowRecycleExplain(UIControllerBase _1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_DustOfTimeShop);
	}

	private void OnShowExplain(UIControllerBase _1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_RecycleCharacterFragments);
	}

	private void PlayerContext_OnPlayerInfoInitEnd()
	{
		if (State == TaskState.Running)
		{
			UpdateView();
		}
	}

	private void OnItemLongClick(HeroPieceItemUICtrl _1)
	{
		int pieceId = _1.miPieceID;
		bool newLockState = !_1.mIsLocked;
		new HeroPieceLockNetTask(pieceId, newLockState).Send((HeroPieceLockNetTask heroPieceLockNetTask) =>
		{
			if (heroPieceLockNetTask.Result == 0)
			{
				m_mainCtrl.UpdatePieceLockState(pieceId, newLockState, _1);
			}
		});
	}
}
