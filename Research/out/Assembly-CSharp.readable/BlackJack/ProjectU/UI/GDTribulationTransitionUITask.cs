using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class GDTribulationTransitionUITask : UITask
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "GDTribulationTransitionLayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/ShenMoJieQiPrefab_ABS/S5/S5ChangeScreenUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "GDTribulationTransitionLayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.GDTribulationTransitionUIController"),
			m_ctrlName = "GDTribulationTransitionUIController"
		}
	};

	private GDTribulationTransitionUIController m_mainCtrl;

	private bool m_isClosing;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartTransitionPipeline(UIIntent p1, Type p2, Action p3, Func<Action, UITaskBase> p4, Action p5 = null)
	{
		if (p2 == null || p3 == null || p4 == null)
		{
			p5?.Invoke();
			return;
		}
		GDTribulationTransitionUITask transitionTask = null;
		transitionTask = StartUITask(p1, (bool flag) =>
		{
			if (!flag)
			{
				p5?.Invoke();
			}
			else
			{
				p3();
				if (p4(() =>
				{
					UIUtility.UITaskLoadAllResCompleted(p2);
					(transitionTask ?? FindRunningTransitionTask())?.ClosePanel();
				}) == null)
				{
					(transitionTask ?? FindRunningTransitionTask())?.Pause();
					p5?.Invoke();
				}
			}
		});
		if (transitionTask == null)
		{
			p5?.Invoke();
		}
	}

	private static GDTribulationTransitionUITask StartUITask(UIIntent p1, Action<bool> p2)
	{
		UIIntentReturnable p3 = new UIIntentReturnable(p1, typeof(GDTribulationTransitionUITask).Name);
		return UIManager.Instance.StartUITask(p3, p2: true, p3: false, null, p2) as GDTribulationTransitionUITask;
	}

	private static GDTribulationTransitionUITask FindRunningTransitionTask()
	{
		return UIManager.Instance.FindUITaskWithName(typeof(GDTribulationTransitionUITask).Name) as GDTribulationTransitionUITask;
	}

	public GDTribulationTransitionUITask(string p1)
		: base(typeof(GDTribulationTransitionUITask).Name)
	{
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		m_isClosing = false;
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		m_isClosing = false;
		return base.OnResume(p1, p2);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as GDTribulationTransitionUIController;
		}
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.CreateShowPanelState(p1: true));
		}
	}

	private void ClosePanel()
	{
		if (!m_isClosing)
		{
			m_isClosing = true;
			PlayUIProcess(m_mainCtrl.CreateShowPanelState(p1: false), p2: true, (UIProcess p1, bool p2) =>
			{
				Pause();
			});
		}
	}
}
