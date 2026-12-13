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

	public static BattleWinUITask StartTask(Action _1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(BattleWinUITask).Name);
		uIIntentCustom.SetParam("actionOnEnd", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, true) is BattleWinUITask result))
		{
			Debug.LogError("start BattleWinUITask error! ");
			return null;
		}
		return result;
	}

	public BattleWinUITask(string _1)
		: base(_1)
	{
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
		m_actionOnEnd = _1.GetClassParam<Action>("actionOnEnd");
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

	private void OnMainCtrlEnd(IBattleResultProcess _1)
	{
		Stop();
		if (m_actionOnEnd != null)
		{
			m_actionOnEnd();
		}
	}
}
