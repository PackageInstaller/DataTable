using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class PeakArenaVersusUITask : UITask
{
	private Action m_finishCallback;

	private string m_firstHandUserId;

	private PeakArenaPlayerSimpleInfo m_player1;

	private PeakArenaPlayerSimpleInfo m_player2;

	private PeakArenaVersusUIController m_mainCtrl;

	private LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "PeakArenaVersusUILayer",
			m_layerResPath = ConstDefine.m_topArenaLoadingUIResPath
		}
	};

	private UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "PeakArenaVersusUILayer",
			m_attachPath = "./",
			m_ctrlName = "PeakArenaVersusUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.PeakArenaVersusUIController")
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static PeakArenaVersusUITask StartTask(PeakArenaPlayerSimpleInfo _1, PeakArenaPlayerSimpleInfo _1, string _1, Action _1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(PeakArenaVersusUITask).Name);
		uIIntentCustom.SetParam("Player_1", _1);
		uIIntentCustom.SetParam("Player_2", _1);
		uIIntentCustom.SetParam("FirstHandUserId", _1);
		uIIntentCustom.SetParam("FinishCallback", _1);
		PeakArenaVersusUITask peakArenaVersusUITask = UIManager.Instance.StartUITask(uIIntentCustom, true) as PeakArenaVersusUITask;
		if (peakArenaVersusUITask == null)
		{
			Debug.LogErrorFormat("{0} start failed!", typeof(PeakArenaVersusUITask).Name);
		}
		return peakArenaVersusUITask;
	}

	public PeakArenaVersusUITask(string _1)
		: base(_1)
	{
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		AnalyseIntent(_1);
		HandleUIAudio();
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		AnalyseIntent(_1);
		HandleUIAudio();
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		AnalyseIntent(_1);
		HandleUIAudio();
		return base.OnNewIntent(_1, _1);
	}

	private void AnalyseIntent(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_player1 = uIIntentCustom.GetClassParam<PeakArenaPlayerSimpleInfo>("Player_1");
			m_player2 = uIIntentCustom.GetClassParam<PeakArenaPlayerSimpleInfo>("Player_2");
			m_firstHandUserId = uIIntentCustom.GetClassParam<string>("FirstHandUserId");
			m_finishCallback = uIIntentCustom.GetClassParam<Action>("FinishCallback");
		}
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return true;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		m_assets.Clear();
		if (m_player1 != null)
		{
			m_assets.Add(UIUtility.GetSpinePathByHeadIcon(m_player1.HeadIcon, m_player1.BattleShowIcon));
		}
		if (m_player2 != null)
		{
			m_assets.Add(UIUtility.GetSpinePathByHeadIcon(m_player2.HeadIcon, m_player2.BattleShowIcon));
		}
		return m_assets;
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
		for (int i = 0; i < m_layerArray.Length; i++)
		{
			UIUtility.SetLayerProperty(m_layerArray[i], 100);
		}
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AddUIEventListener();
	}

	protected override void ClearAllContextAndRes()
	{
		RemoveUIEventListener();
		base.ClearAllContextAndRes();
	}

	protected override void RegisterPlayerContextEvents()
	{
		base.RegisterPlayerContextEvents();
		AddLogicEventListener();
	}

	protected override void UnregisterPlayerContextEvents()
	{
		RemoveLogicEventListener();
		base.UnregisterPlayerContextEvents();
	}

	private void AddUIEventListener()
	{
		m_mainCtrl = m_uiCtrlArray[0] as PeakArenaVersusUIController;
	}

	private void RemoveUIEventListener()
	{
	}

	private void AddLogicEventListener()
	{
	}

	private void RemoveLogicEventListener()
	{
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		UpdateData();
	}

	protected override void UpdateView()
	{
		m_mainCtrl.ShowView(m_player1, m_player2, m_firstHandUserId, delegate
		{
			m_mainCtrl.CloseView(OnShowFinish);
		});
	}

	private void OnShowFinish(bool _1)
	{
		Pause();
		if (m_finishCallback != null)
		{
			m_finishCallback();
		}
	}

	private void HandleUIAudio()
	{
	}

	private void UpdateData()
	{
	}
}
