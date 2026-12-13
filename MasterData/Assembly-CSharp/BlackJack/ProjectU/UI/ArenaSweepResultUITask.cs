using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class ArenaSweepResultUITask : UITask
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "ArenaSweepResultUILayer",
			m_layerResPath = ConstDefine.m_arenaResultResPath,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "ArenaSweepResultUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.ArenaSweepResultUIController"),
			m_ctrlName = "ArenaSweepResultUIController"
		}
	};

	private ArenaSweepResultUIController m_mainCtrl;

	private BattleResultDataCollection m_collection;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static ArenaSweepResultUITask StartTask(BattleResultDataCollection _1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(ArenaSweepResultUITask).Name);
		uIIntentCustom.SetParam("collection", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, true) is ArenaSweepResultUITask result))
		{
			Debug.LogError("start ArenaSweepResultUITask error! ");
			return null;
		}
		return result;
	}

	public ArenaSweepResultUITask(string _1)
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
		m_collection = _1.GetClassParam<BattleResultDataCollection>("collection");
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as ArenaSweepResultUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.actionOnCloseBtnClicked = OnCloseBtnClicked;
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.actionOnCloseBtnClicked = null;
		}
		UnregisterListener();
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
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_mainCtrl.PlayShowAndStartProcess();
		}
		m_mainCtrl.UpdateView(m_collection);
	}

	private void OnCloseBtnClicked()
	{
		m_mainCtrl.PlayClose(Pause);
	}
}
