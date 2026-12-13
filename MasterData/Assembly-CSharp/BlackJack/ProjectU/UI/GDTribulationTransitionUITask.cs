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

	public static void StartTransitionPipeline(UIIntent _1, Type _1, Action _1, Func<Action, UITaskBase> _1, Action _1 = null)
	{
		if (_1 == null || _1 == null || _1 == null)
		{
			_1?.Invoke();
			return;
		}
		GDTribulationTransitionUITask transitionTask = null;
		transitionTask = StartUITask(_1, (bool flag) =>
		{
			if (!flag)
			{
				_1?.Invoke();
			}
			else
			{
				_1();
				if (_1(() =>
				{
					UIUtility.UITaskLoadAllResCompleted(_1);
					(transitionTask ?? FindRunningTransitionTask())?.ClosePanel();
				}) == null)
				{
					(transitionTask ?? FindRunningTransitionTask())?.Pause();
					_1?.Invoke();
				}
			}
		});
		if (transitionTask == null)
		{
			_1?.Invoke();
		}
	}

	private static GDTribulationTransitionUITask StartUITask(UIIntent _1, Action<bool> _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(GDTribulationTransitionUITask).Name);
		return UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, null, _1) as GDTribulationTransitionUITask;
	}

	private static GDTribulationTransitionUITask FindRunningTransitionTask()
	{
		return UIManager.Instance.FindUITaskWithName(typeof(GDTribulationTransitionUITask).Name) as GDTribulationTransitionUITask;
	}

	public GDTribulationTransitionUITask(string _1)
		: base(typeof(GDTribulationTransitionUITask).Name)
	{
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		m_isClosing = false;
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		m_isClosing = false;
		return base.OnResume(_1, _1);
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
			PlayUIProcess(m_mainCtrl.CreateShowPanelState(_1: true));
		}
	}

	private void ClosePanel()
	{
		if (!m_isClosing)
		{
			m_isClosing = true;
			PlayUIProcess(m_mainCtrl.CreateShowPanelState(_1: false), _1: true, delegate
			{
				Pause();
			});
		}
	}
}
