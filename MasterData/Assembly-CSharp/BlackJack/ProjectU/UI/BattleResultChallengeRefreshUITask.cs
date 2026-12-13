using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class BattleResultChallengeRefreshUITask : UITask
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "BattleResultChallengeRefreshUILayer",
			m_layerResPath = ConstDefine.m_battleResultChallengeRefreshResPath,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "BattleResultChallengeRefreshUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BattleResultChallengeRefreshUIController"),
			m_ctrlName = "BattleResultChallengeRefreshUIController"
		}
	};

	private BattleResultChallengeRefreshUIController m_mainCtrl;

	private BattleResultDataCollection m_collection;

	private int m_levelId;

	private Action<bool> m_actionOnEnd;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static BattleResultChallengeRefreshUITask StartTask(BattleResultDataCollection _1, int _1, Action<bool> _1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(BattleResultChallengeRefreshUITask).Name);
		uIIntentCustom.SetParam("levelId", _1);
		uIIntentCustom.SetParam("collection", _1);
		uIIntentCustom.SetParam("actionOnEnd", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, true) is BattleResultChallengeRefreshUITask result))
		{
			Debug.LogError("start BattleResultChallengeRefreshUITask error! ");
			return null;
		}
		return result;
	}

	public BattleResultChallengeRefreshUITask(string _1)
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
		m_levelId = _1.GetStructParam<int>("levelId");
		m_collection = _1.GetClassParam<BattleResultDataCollection>("collection");
		m_actionOnEnd = _1.GetClassParam<Action<bool>>("actionOnEnd");
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as BattleResultChallengeRefreshUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.actionOnChangeBtnClicked = OnChangeBtnClicked;
			m_mainCtrl.actionOnCancelBtnClicked = OnCancelBtnClicked;
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.actionOnChangeBtnClicked = null;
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
			m_mainCtrl.PlayShow();
		}
		m_mainCtrl.UpdateView(m_collection, m_levelId);
	}

	private void OnChangeBtnClicked()
	{
		m_mainCtrl.PlayClose(() =>
		{
			Stop();
			HandleEnd(_1: true);
		});
	}

	private void OnCancelBtnClicked()
	{
		m_mainCtrl.PlayClose(() =>
		{
			Stop();
			HandleEnd(_1: false);
		});
	}

	private void HandleEnd(bool _1)
	{
		if (m_actionOnEnd != null)
		{
			m_actionOnEnd(_1);
		}
	}
}
