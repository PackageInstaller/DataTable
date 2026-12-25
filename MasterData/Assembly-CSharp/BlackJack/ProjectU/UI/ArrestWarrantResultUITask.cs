using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class ArrestWarrantResultUITask : UITask
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "ArrestWarrantResultUILayer",
			m_layerResPath = ConstDefine.m_unchartedMoneyResultResPath,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "ArrestWarrantResultUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.ArrestWarrantResultUIController"),
			m_ctrlName = "ArrestWarrantResultUIController"
		}
	};

	private ArrestWarrantResultUIController m_mainCtrl;

	private BattleResultDataCollection m_collection;

	private Action m_actionOnEnd;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static ArrestWarrantResultUITask StartTask(BattleResultDataCollection p1, Action p2)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(ArrestWarrantResultUITask).Name);
		uIIntentCustom.SetParam("Collection", p1);
		uIIntentCustom.SetParam("actionOnEnd", p2);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, p2: true) is ArrestWarrantResultUITask result))
		{
			Debug.LogError("start ArrestWarrantResultUITask error! ");
			return null;
		}
		return result;
	}

	public ArrestWarrantResultUITask(string p1)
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
		m_collection = p1.GetClassParam<BattleResultDataCollection>("Collection");
		m_actionOnEnd = p1.GetClassParam<Action>("actionOnEnd");
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as ArrestWarrantResultUIController;
		if (m_mainCtrl != null)
		{
			ArrestWarrantResultUIController mainCtrl = m_mainCtrl;
			mainCtrl.actionOnCloseStateEnded = (Action)Delegate.Combine(mainCtrl.actionOnCloseStateEnded, new Action(OnCloseStateEnded));
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if (m_mainCtrl != null)
		{
			ArrestWarrantResultUIController mainCtrl = m_mainCtrl;
			mainCtrl.actionOnCloseStateEnded = (Action)Delegate.Remove(mainCtrl.actionOnCloseStateEnded, new Action(OnCloseStateEnded));
		}
		UnregisterListener();
	}

	private void OnCloseStateEnded()
	{
		if (m_actionOnEnd != null)
		{
			m_actionOnEnd();
		}
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
		UIUtility.SetLayerProperty(MainLayer, 100);
	}

	private void RegisterListener()
	{
	}

	private void UnregisterListener()
	{
	}

	protected override void UpdateView()
	{
		m_mainCtrl.UpdateView(m_collection);
	}
}
