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

	public static ArrestWarrantResultUITask StartTask(BattleResultDataCollection _1, Action _1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(ArrestWarrantResultUITask).Name);
		uIIntentCustom.SetParam("Collection", _1);
		uIIntentCustom.SetParam("actionOnEnd", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, true) is ArrestWarrantResultUITask result))
		{
			Debug.LogError("start ArrestWarrantResultUITask error! ");
			return null;
		}
		return result;
	}

	public ArrestWarrantResultUITask(string _1)
		: base(_1)
	{
		RegisterListener();
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		AnalyzeIntent(_1 as UIIntentCustom);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		AnalyzeIntent(_1 as UIIntentCustom);
		return base.OnResume(_1, _1);
	}

	private void AnalyzeIntent(UIIntentCustom _1)
	{
		m_collection = _1.GetClassParam<BattleResultDataCollection>("Collection");
		m_actionOnEnd = _1.GetClassParam<Action>("actionOnEnd");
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
