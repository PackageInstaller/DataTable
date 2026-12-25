using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public sealed class ActivityCampMemoryUITask(string p1) : UITask(typeof(ActivityCampMemoryUITask).Name)
{
	private ActivityCampMemoryUIController m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "ActivityCampMemoryUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/PreHeatPrefab_ABS/XiMengRenShengUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "ActivityCampMemoryUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.ActivityCampMemoryUIController"),
			m_ctrlName = "ActivityCampMemoryUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static ActivityCampMemoryUITask StartUITask(UIIntent p1, Action p2 = null)
	{
		UIIntentReturnable p3 = new UIIntentReturnable(p1, typeof(ActivityCampMemoryUITask).Name);
		if (!(UIManager.Instance.StartUITask(p3, p2: true, p3: false, p2) is ActivityCampMemoryUITask result))
		{
			Debug.LogError("start ActivityCampMemoryUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		HandleUIAudio();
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
		HandleUIAudio();
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		HandleUIAudio();
		return base.OnNewIntent(p1, p2);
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
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as ActivityCampMemoryUIController;
			if (m_mainCtrl != null)
			{
				m_mainCtrl.SetButtonClickListener("m_blackBGButton", OnCloseCb);
			}
		}
	}

	private void OnCloseCb(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Stop();
		});
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: true));
		}
		m_mainCtrl.ShowView();
	}

	protected override void PostUpdateView()
	{
	}

	private void HandleUIAudio()
	{
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_RenShengRuXi");
	}
}
