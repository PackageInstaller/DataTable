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

	public static FaBaoChooseHeroUITask StartTask(UIIntent p1, int p2, Action p3 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(FaBaoChooseHeroUITask).Name);
		uIIntentReturnable.SetParam("FaBaoId", p2);
		FaBaoChooseHeroUITask faBaoChooseHeroUITask = UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, p3) as FaBaoChooseHeroUITask;
		if (faBaoChooseHeroUITask == null)
		{
			Debug.LogErrorFormat("{0} start failed!", typeof(FaBaoChooseHeroUITask).Name);
		}
		return faBaoChooseHeroUITask;
	}

	public FaBaoChooseHeroUITask(string p1)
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
			m_mainCtrl.RefreshView(p1: true);
			ExecAfterTicks(() =>
			{
				m_mainCtrl.m_heroListView.enabled = false;
				PlayUIProcess(m_mainCtrl.GetUIProcess(p1: true), p2: true, (UIProcess p1, bool p2) =>
				{
					m_mainCtrl.m_heroListView.enabled = true;
					m_mainCtrl.m_rootCanvasGroup.alpha = 1f;
				});
			}, 1uL);
		}
		else
		{
			m_mainCtrl.RefreshView(p1: false);
		}
	}

	private void OnCloseBtnClick(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.GetUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
			ReturnPrevUITask();
		});
	}

	private void OnExplainBtnClick(UIControllerBase p1)
	{
	}

	private void UpdateData()
	{
	}
}
