using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class NewFuncTipUITask : UITask
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "NewFuncTipUILayer",
			m_layerResPath = ConstDefine.m_newFuncUIResPath,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "NewFuncTipUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.NewFuncTipUIController"),
			m_ctrlName = "NewFuncTipUIController"
		}
	};

	private NewFuncTipUIController m_mainCtrl;

	private GameFunctionType m_gameFuncType;

	private Action m_actionOnEnd;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static NewFuncTipUITask StartTask(GameFunctionType p1, Action p2)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(NewFuncTipUITask).Name);
		uIIntentCustom.SetParam("gameFuncType", p1);
		uIIntentCustom.SetParam("actionOnEnd", p2);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, p2: true) is NewFuncTipUITask result))
		{
			Debug.LogError("start NewFuncTipUITask error! ");
			return null;
		}
		return result;
	}

	public NewFuncTipUITask(string p1)
		: base(p1)
	{
		RegisterListener();
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		AnalyzeIntent(p1 as UIIntentCustom);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		AnalyzeIntent(p1 as UIIntentCustom);
		return base.OnResume(p1, p2);
	}

	private void AnalyzeIntent(UIIntentCustom p1)
	{
		m_gameFuncType = p1.GetStructParam<GameFunctionType>("gameFuncType");
		m_actionOnEnd = p1.GetClassParam<Action>("actionOnEnd");
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as NewFuncTipUIController;
		if (m_mainCtrl != null)
		{
			NewFuncTipUIController mainCtrl = m_mainCtrl;
			mainCtrl.actionOnShowEnd = (Action)Delegate.Combine(mainCtrl.actionOnShowEnd, new Action(OnShowEnd));
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if (m_mainCtrl != null)
		{
			NewFuncTipUIController mainCtrl = m_mainCtrl;
			mainCtrl.actionOnShowEnd = (Action)Delegate.Remove(mainCtrl.actionOnShowEnd, new Action(OnShowEnd));
		}
		UnregisterListener();
	}

	private void RegisterListener()
	{
	}

	private void UnregisterListener()
	{
	}

	private void OnShowEnd()
	{
		if (m_actionOnEnd != null)
		{
			Action actionOnEnd = m_actionOnEnd;
			m_actionOnEnd = null;
			actionOnEnd();
		}
		Pause();
		Singleton<EventManager>.Instance._0024BOb(EventID.FuncOpenShowEnd, m_gameFuncType);
	}

	protected override void UpdateView()
	{
		m_mainCtrl.UpdateView(m_gameFuncType);
	}
}
