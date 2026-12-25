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

	public static PeakArenaVersusUITask StartTask(PeakArenaPlayerSimpleInfo p1, PeakArenaPlayerSimpleInfo p2, string p3, Action p4)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(PeakArenaVersusUITask).Name);
		uIIntentCustom.SetParam("Player_1", p1);
		uIIntentCustom.SetParam("Player_2", p2);
		uIIntentCustom.SetParam("FirstHandUserId", p3);
		uIIntentCustom.SetParam("FinishCallback", p4);
		PeakArenaVersusUITask peakArenaVersusUITask = UIManager.Instance.StartUITask(uIIntentCustom, p2: true) as PeakArenaVersusUITask;
		if (peakArenaVersusUITask == null)
		{
			Debug.LogErrorFormat("{0} start failed!", typeof(PeakArenaVersusUITask).Name);
		}
		return peakArenaVersusUITask;
	}

	public PeakArenaVersusUITask(string p1)
		: base(p1)
	{
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		AnalyseIntent(p1);
		HandleUIAudio();
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		AnalyseIntent(p1);
		HandleUIAudio();
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		AnalyseIntent(p1);
		HandleUIAudio();
		return base.OnNewIntent(p1, p2);
	}

	private void AnalyseIntent(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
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
		m_mainCtrl.ShowView(m_player1, m_player2, m_firstHandUserId, (bool p1) =>
		{
			m_mainCtrl.CloseView(OnShowFinish);
		});
	}

	private void OnShowFinish(bool p1)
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
