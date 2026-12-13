using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class PeakArenaModeSelectUITask : UITask
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "PeakArenaModeSelectUITaskLayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/TopArenaPrefab_ABS/MatchPatternPanel.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "PeakArenaModeSelectUITaskLayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.PeakArenaModeSelectUICtrl"),
			m_ctrlName = "PeakArenaModeSelectUICtrl"
		}
	};

	private PeakArenaModeSelectUICtrl m_mainCtrl;

	private Action ActionOnSelectEnd;

	private const string m_actionParamKey = "p0";

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static PeakArenaModeSelectUITask StartTask(Action _1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom("PeakArenaModeSelectUITask");
		uIIntentCustom.SetParam("p0", _1);
		return UIManager.Instance.StartUITask(uIIntentCustom) as PeakArenaModeSelectUITask;
	}

	public PeakArenaModeSelectUITask(string _1)
		: base("PeakArenaModeSelectUITask")
	{
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		AnalyzeIntent(_1 as UIIntentCustom);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		AnalyzeIntent(_1 as UIIntentCustom);
		return base.OnResume(_1, _1);
	}

	protected override void OnPause()
	{
		base.OnPause();
		if (ActionOnSelectEnd != null)
		{
			ActionOnSelectEnd();
		}
		ActionOnSelectEnd = null;
	}

	protected override void OnStop()
	{
		base.OnStop();
		if (ActionOnSelectEnd != null)
		{
			ActionOnSelectEnd();
		}
		ActionOnSelectEnd = null;
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as PeakArenaModeSelectUICtrl;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetToggleValueChangedListener("m_toggle", (UIControllerBase uIControllerBase, bool flag) =>
			{
				OnToggleClick(flag);
			});
			m_mainCtrl.SetButtonClickListener("m_closeButton", OnCloseClick);
			m_mainCtrl.SetButtonClickListener("m_blackBGButton", OnCloseClick);
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
	}

	protected override void UpdateView()
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(_1: true));
		m_mainCtrl.m_toggle.isOn = LocalUserConfig.Instance.Data.PeakArenaMultiSelectOpen;
	}

	private void AnalyzeIntent(UIIntentCustom _1)
	{
		ActionOnSelectEnd = _1.GetClassParam<Action>("p0");
		_1.RemoveParam("p0");
	}

	private void OnToggleClick(bool _1)
	{
		LocalUserConfig.Instance.Data.PeakArenaMultiSelectOpen = _1;
		LocalUserConfig.Instance.Save();
	}

	private void OnCloseClick(UIControllerBase _1)
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(_1: false), _1: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}
}
