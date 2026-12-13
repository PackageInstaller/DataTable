using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public class FaBaoChooseHeroUITask : UITask
{
	private const string s_keyFaBaoId = "FaBaoId";

	private int m_fabaoId;

	private FaBaoChooseHeroUIController m_mainCtrl;

	private LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "FaBaoChooseHeroUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/MagicWeaponPrefab_ABS/MagicReplacePrefab.Prefab",
			m_isUILayer = true
		}
	};

	private UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "FaBaoChooseHeroUI",
			m_attachPath = "./",
			m_ctrlName = "FaBaoChooseHeroUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.FaBaoChooseHeroUIController")
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static FaBaoChooseHeroUITask StartTask(UIIntent _1, int _1, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(FaBaoChooseHeroUITask).Name);
		uIIntentReturnable.SetParam("FaBaoId", _1);
		FaBaoChooseHeroUITask faBaoChooseHeroUITask = UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) as FaBaoChooseHeroUITask;
		if (faBaoChooseHeroUITask == null)
		{
			Debug.LogErrorFormat("{0} start failed!", typeof(FaBaoChooseHeroUITask).Name);
		}
		return faBaoChooseHeroUITask;
	}

	public FaBaoChooseHeroUITask(string _1)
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
			m_fabaoId = uIIntentCustom.GetStructParam<int>("FaBaoId");
		}
		else
		{
			m_fabaoId = 0;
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
		m_mainCtrl = m_uiCtrlArray[0] as FaBaoChooseHeroUIController;
		if ((bool)m_mainCtrl)
		{
			m_mainCtrl.SetButtonClickListener("m_closeBtn", OnCloseBtnClick);
			m_mainCtrl.EventOnClose += OnCloseBtnClick;
		}
	}

	private void RemoveUIEventListener()
	{
		if ((bool)m_mainCtrl)
		{
			m_mainCtrl.EventOnClose -= OnCloseBtnClick;
		}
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
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_mainCtrl.m_rootCanvasGroup.alpha = 0f;
			m_mainCtrl.RefreshView(_1: true);
			ExecAfterTicks(() =>
			{
				m_mainCtrl.m_heroListView.enabled = false;
				PlayUIProcess(m_mainCtrl.GetUIProcess(_1: true), _1: true, delegate
				{
					m_mainCtrl.m_heroListView.enabled = true;
					m_mainCtrl.m_rootCanvasGroup.alpha = 1f;
				});
			}, 1uL);
		}
		else
		{
			m_mainCtrl.RefreshView(_1: false);
		}
	}

	private void OnCloseBtnClick(UIControllerBase _1)
	{
		PlayUIProcess(m_mainCtrl.GetUIProcess(_1: false), _1: true, delegate
		{
			Pause();
			ReturnPrevUITask();
		});
	}

	private void OnExplainBtnClick(UIControllerBase _1)
	{
	}

	private void UpdateData()
	{
	}
}
