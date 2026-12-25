using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class FaBaoLingBaoRewardUITask : UITask
{
	private const string s_keyRewards = "rewards";

	private const string s_keyCloseCallback = "closeCallback";

	private List<BagItem> m_rewards;

	private Action m_callbackOnClose;

	private FaBaoLingBaoRewardUIController m_mainCtrl;

	private LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "FaBaoLingBaoRewardUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/MagicWeaponPrefab_ABS/MagicRewardUIPrefab.Prefab",
			m_isUILayer = true
		}
	};

	private UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "FaBaoLingBaoRewardUI",
			m_attachPath = "./",
			m_ctrlName = "FaBaoLingBaoRewardUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.FaBaoLingBaoRewardUIController")
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static FaBaoLingBaoRewardUITask StartTask(UIIntent p1, List<BagItem> p2, Action p3 = null, Action p4 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(FaBaoLingBaoRewardUITask).Name);
		uIIntentReturnable.SetParam("rewards", p2);
		uIIntentReturnable.SetParam("closeCallback", p3);
		FaBaoLingBaoRewardUITask faBaoLingBaoRewardUITask = UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, p4) as FaBaoLingBaoRewardUITask;
		if (faBaoLingBaoRewardUITask == null)
		{
			Debug.LogErrorFormat("{0} start failed!", typeof(FaBaoLingBaoRewardUITask).Name);
		}
		return faBaoLingBaoRewardUITask;
	}

	public FaBaoLingBaoRewardUITask(string p1)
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
		return base.OnNewIntent(p1, p2);
	}

	private void AnalyseIntent(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_rewards = uIIntentCustom.GetClassParam<List<BagItem>>("rewards");
			m_callbackOnClose = uIIntentCustom.GetClassParam<Action>("closeCallback");
			uIIntentCustom.RemoveParam("rewards");
			uIIntentCustom.RemoveParam("closeCallback");
		}
		else
		{
			m_rewards = null;
			m_callbackOnClose = null;
		}
	}

	private void HandleUIAudio()
	{
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return true;
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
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
	}

	protected override void UnregisterPlayerContextEvents()
	{
		base.UnregisterPlayerContextEvents();
	}

	private void AddUIEventListener()
	{
		m_mainCtrl = m_uiCtrlArray[0] as FaBaoLingBaoRewardUIController;
		if ((bool)m_mainCtrl)
		{
			m_mainCtrl.SetButtonClickListener("m_closeBtn", OnCloseBtnClick);
		}
	}

	private void RemoveUIEventListener()
	{
		_ = (bool)m_mainCtrl;
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetUIProcess(p1: true));
		}
		m_mainCtrl.RefreshView(m_rewards);
	}

	private void OnCloseBtnClick(UIControllerBase p1)
	{
		Pause();
		ReturnPrevUITask();
		if (m_callbackOnClose != null)
		{
			Action callbackOnClose = m_callbackOnClose;
			m_callbackOnClose = null;
			callbackOnClose();
		}
	}
}
