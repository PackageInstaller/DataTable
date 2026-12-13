using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public sealed class GmUITask(string _1) : UITask(_1)
{
	private GmUIController m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "GmUILayer",
			m_layerResPath = ConstDefine.m_gmUIResPath,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "GmUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.GmUIController"),
			m_ctrlName = "GmUIController"
		}
	};

	private ProjectUPlayerContext PlayerCtx => GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
		UIUtility.SetLayerProperty(MainLayer, 100);
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		RegisterEvents();
		return base.OnStart(_1, _1);
	}

	protected override void OnPause()
	{
		UnRegisterEvents();
		base.OnPause();
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		RegisterEvents();
		return base.OnResume(_1, _1);
	}

	protected override void OnStop()
	{
		UnRegisterEvents();
		base.OnStop();
	}

	private void AutomationInitUIControllers()
	{
		if (m_uiCtrlDescArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as GmUIController;
			if (m_mainCtrl != null)
			{
				m_mainCtrl.SetButtonClickListener("m_quitBtn", OnBackButtonClick);
				m_mainCtrl.SetButtonClickListener("m_levelButton", OnShowLevel);
			}
		}
	}

	protected override void UpdateView()
	{
		m_mainCtrl.UpdateView();
	}

	private void RegisterEvents()
	{
		PlayerCtx.EventOnOutputBagItem += EventOnOutputBagItem;
		PlayerCtx.EventOnSelectCardStatistics += EventOnSelectCardStatistics;
	}

	private void UnRegisterEvents()
	{
		PlayerCtx.EventOnOutputBagItem -= EventOnOutputBagItem;
		PlayerCtx.EventOnSelectCardStatistics -= EventOnSelectCardStatistics;
	}

	private void EventOnOutputBagItem(List<BagItem> _1)
	{
		m_mainCtrl.ShowOutputBagItem(_1);
	}

	private void EventOnSelectCardStatistics(Dictionary<int, SelectedPoolStatistics> _1, List<SelectedCardUnit> _1)
	{
		m_mainCtrl.ShowSelectCardStatisticsInfo(_1, _1);
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			CommonUITask.Instance.HideFadeOutLoadingFadeIn();
			GmUIController_OnReturn();
		}, FadeStyle.Black, -1f, 0f);
	}

	private void OnShowLevel(UIControllerBase _1)
	{
		LevelUITask.StartLevelUITask();
	}

	private void GmUIController_OnReturn()
	{
		Pause();
		ReturnPrevUITask();
	}

	public static GmUITask StartTask()
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(GmUITask).Name);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom) is GmUITask result))
		{
			Debug.LogError("start GmUITask error");
			return null;
		}
		return result;
	}
}
