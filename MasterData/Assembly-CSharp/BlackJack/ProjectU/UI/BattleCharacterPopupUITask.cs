using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class BattleCharacterPopupUITask(string _1) : UITask(typeof(BattleCharacterPopupUITask).Name)
{
	private BattleCharacterPopupUIController m_mainCtrl;

	private const string ParamKeyPopupId = "ParamKeyPopupId";

	private const string ParamKeyOnEndAction = "ParamKeyOnEndAction";

	private int m_popupId;

	private Action m_onEdnAction;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "BattleActorPopupUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/BattleHeroUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "BattleActorPopupUI",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BattleCharacterPopupUIController"),
			m_ctrlName = "BattleCharacterPopupUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartUITask(int _1, Action _1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(BattleCharacterPopupUITask).Name);
		uIIntentCustom.SetParam("ParamKeyPopupId", _1);
		uIIntentCustom.SetParam("ParamKeyOnEndAction", _1);
		UIManager.Instance.StartUITask(uIIntentCustom, true);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as BattleCharacterPopupUIController;
		m_mainCtrl.SetButtonClickListener("m_closeButton", OnClickClose);
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
		UIUtility.SetLayerProperty(MainLayer, 100);
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.CreateUIProcess(_1: true));
		}
		m_mainCtrl.UpdateView(m_popupId);
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitFromIntent(_1);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitFromIntent(_1);
		return base.OnResume(_1, _1);
	}

	protected override void OnStop()
	{
		base.OnStop();
		InvokeOnEndAction();
	}

	private void InitFromIntent(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			InvokeOnEndAction();
			m_popupId = uIIntentCustom.GetStructParam<int>("ParamKeyPopupId");
			m_onEdnAction = uIIntentCustom.GetClassParam<Action>("ParamKeyOnEndAction");
		}
	}

	private void InvokeOnEndAction()
	{
		if (m_onEdnAction != null)
		{
			Action onEdnAction = m_onEdnAction;
			m_onEdnAction = null;
			onEdnAction();
		}
	}

	private void OnClickClose(UIControllerBase _1)
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(_1: false), _1: true, delegate
		{
			Stop();
		});
	}
}
