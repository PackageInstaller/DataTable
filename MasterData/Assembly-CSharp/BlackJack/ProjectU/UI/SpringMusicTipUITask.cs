using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class SpringMusicTipUITask(string p1) : UITask(typeof(SpringMusicTipUITask).Name)
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "SpringMusicTipUILayer",
			m_layerResPath = ConstDefine.m_springMusicTipUIResPath,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "SpringMusicTipUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SpringMusicTipUIController"),
			m_ctrlName = "SpringMusicTipUIController"
		}
	};

	private SpringMusicTipUIController m_uiCtrl;

	private SpringMusicTipUIParam m_data;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static SpringMusicTipUITask StartTask(SpringMusicTipUIParam p1, Action<bool> p2 = null)
	{
		string name = typeof(SpringMusicTipUITask).Name;
		UIIntentCustom uIIntentCustom = new UIIntentCustom(name);
		uIIntentCustom.SetParam("data", p1);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, p2: true, p3: false, null, p2) is SpringMusicTipUITask result))
		{
			Debug.LogError("start " + name + " error!");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitData(p1);
		return base.OnStart(p1, p2);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitData(p1);
		return base.OnResume(p1, p2);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return false;
	}

	protected override void UpdateDataCache()
	{
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return false;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		return null;
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	private void AutomationInitUIControllers()
	{
		m_uiCtrl = m_uiCtrlArray[0] as SpringMusicTipUIController;
		if ((bool)m_uiCtrl)
		{
			m_uiCtrl.SetButtonClickListener("m_continueButton", OnContinueButtonClick);
			m_uiCtrl.SetButtonClickListener("m_retryButton", OnRetryButtonClick);
			m_uiCtrl.SetButtonClickListener("m_quitButton", OnQuitButtonClick);
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			PlayUIProcess(m_uiCtrl.CreateShowUIProcess());
		}
	}

	protected override void PostUpdateView()
	{
	}

	private void OnContinueButtonClick(UIControllerBase p1)
	{
		PlayUIProcess(m_uiCtrl.CreateHideUIProcess(), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Stop();
			if (m_data != null && m_data.OnContinue != null)
			{
				m_data.OnContinue();
			}
		});
	}

	private void OnRetryButtonClick(UIControllerBase p1)
	{
		PlayUIProcess(m_uiCtrl.CreateHideUIProcess(), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Stop();
			if (m_data != null && m_data.OnRetry != null)
			{
				m_data.OnRetry();
			}
		});
	}

	private void OnQuitButtonClick(UIControllerBase p1)
	{
		PlayUIProcess(m_uiCtrl.CreateHideUIProcess(), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Stop();
			if (m_data != null && m_data.OnQuit != null)
			{
				m_data.OnQuit();
			}
		});
	}

	private void InitData(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_data = uIIntentCustom.GetClassParam<SpringMusicTipUIParam>("data");
		}
	}
}
