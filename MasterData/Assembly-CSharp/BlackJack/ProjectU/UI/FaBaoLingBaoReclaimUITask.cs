using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class FaBaoLingBaoReclaimUITask : UITask
{
	private const string s_keyFromItems = "FromItems";

	private const string s_keyToItems = "ToItems";

	private List<BagItem> m_changeFromItems;

	private List<BagItem> m_changeToItems;

	private FaBaoLingBaoReclaimUIController m_mainCtrl;

	private LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "FaBaoLingBaoReclaimUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/MagicWeaponPrefab_ABS/MagicItemTipUIPrefab.Prefab",
			m_isUILayer = true
		}
	};

	private UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "FaBaoLingBaoReclaimUI",
			m_attachPath = "./",
			m_ctrlName = "FaBaoLingBaoReclaimUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.FaBaoLingBaoReclaimUIController")
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static FaBaoLingBaoReclaimUITask StartTask(List<BagItem> _1, List<BagItem> _1, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(null, typeof(FaBaoLingBaoReclaimUITask).Name);
		uIIntentReturnable.SetParam("FromItems", _1);
		uIIntentReturnable.SetParam("ToItems", _1);
		FaBaoLingBaoReclaimUITask faBaoLingBaoReclaimUITask = UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) as FaBaoLingBaoReclaimUITask;
		if (faBaoLingBaoReclaimUITask == null)
		{
			Debug.LogErrorFormat("{0} start failed!", typeof(FaBaoLingBaoReclaimUITask).Name);
		}
		return faBaoLingBaoReclaimUITask;
	}

	public FaBaoLingBaoReclaimUITask(string _1)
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
			m_changeFromItems = uIIntentCustom.GetClassParam<List<BagItem>>("FromItems");
			m_changeToItems = uIIntentCustom.GetClassParam<List<BagItem>>("ToItems");
			uIIntentCustom.RemoveParam("FromItems");
			uIIntentCustom.RemoveParam("ToItems");
		}
		else
		{
			m_changeFromItems = null;
			m_changeToItems = null;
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
		m_mainCtrl = m_uiCtrlArray[0] as FaBaoLingBaoReclaimUIController;
		if ((bool)m_mainCtrl)
		{
			m_mainCtrl.SetButtonClickListener("m_confirmBtn", OnConfirmBtnClick);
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
		m_mainCtrl.RefreshView(m_changeFromItems);
	}

	private void OnConfirmBtnClick(UIControllerBase _1)
	{
		PlayUIProcess(m_mainCtrl.GetUIProcess(_1: false), _1: true, delegate
		{
			Pause();
		});
		ShowRewardUITask.StartUITask(m_changeToItems);
	}
}
