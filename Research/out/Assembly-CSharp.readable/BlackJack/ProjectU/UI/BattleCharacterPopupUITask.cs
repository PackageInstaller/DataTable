using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class BattleCharacterPopupUITask(string p1) : UITask(typeof(BattleCharacterPopupUITask).Name)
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

	public static void StartUITask(int p1, Action p2)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(BattleCharacterPopupUITask).Name);
		uIIntentCustom.SetParam("ParamKeyPopupId", p1);
		uIIntentCustom.SetParam("ParamKeyOnEndAction", p2);
		UIManager.Instance.StartUITask(uIIntentCustom, p2: true);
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
			PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: true));
		}
		m_mainCtrl.UpdateView(m_popupId);
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitFromIntent(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitFromIntent(p1);
		return base.OnResume(p1, p2);
	}

	protected override void OnStop()
	{
		base.OnStop();
		InvokeOnEndAction();
	}

	private void InitFromIntent(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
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

	private void OnClickClose(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Stop();
		});
	}
}
