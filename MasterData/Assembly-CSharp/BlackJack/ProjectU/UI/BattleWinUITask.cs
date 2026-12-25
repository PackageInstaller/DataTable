using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class BattleWinUITask : UITask
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "BattleWinUILayer",
			m_layerResPath = ConstDefine.m_battleWinResPath,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "BattleWinUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BattleWinUIController"),
			m_ctrlName = "BattleWinUIController"
		}
	};

	private BattleWinUIController m_mainCtrl;

	private Action m_actionOnEnd;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static BattleWinUITask StartTask(Action p1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(BattleWinUITask).Name);
		uIIntentCustom.SetParam("actionOnEnd", p1);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, p2: true) is BattleWinUITask result))
		{
			Debug.LogError("start BattleWinUITask error! ");
			return null;
		}
		return result;
	}

	public BattleWinUITask(string p1)
		: base(p1)
	{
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
		m_actionOnEnd = p1.GetClassParam<Action>("actionOnEnd");
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as BattleWinUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.actionOnEnd = OnMainCtrlEnd;
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.actionOnEnd = null;
		}
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
		UIUtility.SetLayerProperty(MainLayer, 100);
	}

	protected override void UpdateView()
	{
		m_mainCtrl.StartProcess();
	}

	private void OnMainCtrlEnd(IBattleResultProcess p1)
	{
		Stop();
		if (m_actionOnEnd != null)
		{
			m_actionOnEnd();
		}
	}
}
