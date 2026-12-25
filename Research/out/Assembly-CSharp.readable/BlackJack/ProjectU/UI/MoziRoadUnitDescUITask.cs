using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class MoziRoadUnitDescUITask(string p1) : UITask(p1)
{
	private const string s_unitTypeParamKey = "MoziUnitType";

	private const string s_unitIdParamKey = "MoziUnitId";

	private MoziBossUnitType m_unitType;

	private int m_unitId;

	private MoziRoadUnitDescUIController m_mainCtrl;

	private readonly LayerDesc[][] m_layerDescs = new LayerDesc[4][]
	{
		new LayerDesc[1]
		{
			new LayerDesc
			{
				m_layerName = "MoziRoadUnitDescUILayer",
				m_layerResPath = ConstDefine.m_moziRoadUnitDescResPath,
				m_isUILayer = true
			}
		},
		new LayerDesc[1]
		{
			new LayerDesc
			{
				m_layerName = "MoziRoadUnitDescUILayer",
				m_layerResPath = ConstDefine.m_xuanHaiYaoUnitDescResPath,
				m_isUILayer = true
			}
		},
		new LayerDesc[1]
		{
			new LayerDesc
			{
				m_layerName = "MoziRoadUnitDescUILayer",
				m_layerResPath = ConstDefine.m_tianJingShaUnitDescResPath,
				m_isUILayer = true
			}
		},
		new LayerDesc[1]
		{
			new LayerDesc
			{
				m_layerName = "MoziRoadUnitDescUILayer",
				m_layerResPath = ConstDefine.m_tianJingShaUnitDescResPath,
				m_isUILayer = true
			}
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "MoziRoadUnitDescUILayer",
			m_attachPath = "./",
			m_ctrlName = "MoziRoadUnitDescUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.MoziRoadUnitDescUIController")
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescs[(int)(MoziRoadUITask.m_type - 1)];

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static MoziRoadUnitDescUITask StartTask(MoziBossUnitType p1, int p2)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(MoziRoadUnitDescUITask).Name);
		uIIntentCustom.SetParam("MoziUnitType", p1);
		uIIntentCustom.SetParam("MoziUnitId", p2);
		MoziRoadUnitDescUITask moziRoadUnitDescUITask = UIManager.Instance.StartUITask(uIIntentCustom) as MoziRoadUnitDescUITask;
		if (moziRoadUnitDescUITask == null)
		{
			Debug.LogErrorFormat("{0} start failed!", typeof(MoziRoadUnitDescUITask).Name);
		}
		return moziRoadUnitDescUITask;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		AnalyseParam(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		AnalyseParam(p1);
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		AnalyseParam(p1);
		return base.OnNewIntent(p1, p2);
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
		UIUtility.SetLayerProperty(MainLayer, 100);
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

	private void AnalyseParam(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_unitType = uIIntentCustom.GetStructParam<MoziBossUnitType>("MoziUnitType");
			m_unitId = uIIntentCustom.GetStructParam<int>("MoziUnitId");
		}
	}

	private void AddUIEventListener()
	{
		m_mainCtrl = m_uiCtrlArray[0] as MoziRoadUnitDescUIController;
		if ((bool)m_mainCtrl)
		{
			m_mainCtrl.SetButtonClickListener("m_blackBGBtn", OnCloseBtnClick);
		}
	}

	private void RemoveUIEventListener()
	{
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetUIProcess(p1: true));
		}
		m_mainCtrl.UpdateView(m_unitType, m_unitId);
	}

	private void OnCloseBtnClick(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.GetUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
		});
	}
}
