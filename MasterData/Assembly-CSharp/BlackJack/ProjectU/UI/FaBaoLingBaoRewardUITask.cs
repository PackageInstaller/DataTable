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

	public static FaBaoLingBaoRewardUITask StartTask(UIIntent _1, List<BagItem> _1, Action _1 = null, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(FaBaoLingBaoRewardUITask).Name);
		uIIntentReturnable.SetParam("rewards", _1);
		uIIntentReturnable.SetParam("closeCallback", _1);
		FaBaoLingBaoRewardUITask faBaoLingBaoRewardUITask = UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) as FaBaoLingBaoRewardUITask;
		if (faBaoLingBaoRewardUITask == null)
		{
			Debug.LogErrorFormat("{0} start failed!", typeof(FaBaoLingBaoRewardUITask).Name);
		}
		return faBaoLingBaoRewardUITask;
	}

	public FaBaoLingBaoRewardUITask(string _1)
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
		return base.OnNewIntent(_1, _1);
	}

	private void AnalyseIntent(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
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
			PlayUIProcess(m_mainCtrl.GetUIProcess(_1: true));
		}
		m_mainCtrl.RefreshView(m_rewards);
	}

	private void OnCloseBtnClick(UIControllerBase _1)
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
