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

	public static PeakArenaModeSelectUITask StartTask(Action p1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom("PeakArenaModeSelectUITask");
		uIIntentCustom.SetParam("p0", p1);
		return UIManager.Instance.StartUITask(uIIntentCustom) as PeakArenaModeSelectUITask;
	}

	public PeakArenaModeSelectUITask(string p1)
		: base("PeakArenaModeSelectUITask")
	{
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		AnalyzeIntent(p1 as UIIntentCustom);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		AnalyzeIntent(p1 as UIIntentCustom);
		return base.OnResume(p1, p2);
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
			m_mainCtrl.SetToggleValueChangedListener("m_toggle", (UIControllerBase p1, bool p2) =>
			{
				OnToggleClick(p2);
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
		PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: true));
		m_mainCtrl.m_toggle.isOn = LocalUserConfig.Instance.Data.PeakArenaMultiSelectOpen;
	}

	private void AnalyzeIntent(UIIntentCustom p1)
	{
		ActionOnSelectEnd = p1.GetClassParam<Action>("p0");
		p1.RemoveParam("p0");
	}

	private void OnToggleClick(bool p1)
	{
		LocalUserConfig.Instance.Data.PeakArenaMultiSelectOpen = p1;
		LocalUserConfig.Instance.Save();
	}

	private void OnCloseClick(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}
}
