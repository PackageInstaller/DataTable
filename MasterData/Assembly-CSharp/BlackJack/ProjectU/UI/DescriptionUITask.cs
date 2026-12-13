using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.WorldMap;

namespace BlackJack.ProjectU.UI;

public sealed class DescriptionUITask(string _1) : UITask(typeof(DescriptionUITask).Name)
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "DescriptionUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefab_ABS/DescUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "DescriptionUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.DescriptionUICtrl"),
			m_ctrlName = "DescriptionUICtrl"
		}
	};

	private DescriptionUICtrl m_mainCtrl;

	public List<string> ShowDesc { get; set; }

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static DescriptionUITask StartTask(UIIntent _1, List<string> _1, Action _1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom("DescriptionUITask");
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, _1: true, _1: false, _1) is DescriptionUITask descriptionUITask))
		{
			Debug.LogError("start DescriptionUITask error! ");
			return null;
		}
		descriptionUITask.ShowDesc = _1;
		return descriptionUITask;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		return base.OnStart(_1, _1);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		return base.OnResume(_1, _1);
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
		return true;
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

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
	}

	private void AutomationInitUIControllers()
	{
		m_mainCtrl = m_uiCtrlArray[0] as DescriptionUICtrl;
		if ((bool)m_mainCtrl)
		{
			m_mainCtrl.SetButtonClickListener("m_btnBack", OnQuitBtnCb);
		}
	}

	protected override void UpdateView()
	{
		PlayUIProcessSafe(m_mainCtrl.CreateShowUIProcess());
		m_mainCtrl.ShowDesc(ShowDesc);
	}

	protected override void PostUpdateView()
	{
	}

	private void OnQuitBtnCb(UIControllerBase _1)
	{
		Pause();
		ReturnPrevUITask();
		MonoSingleton<WorldMapCameraManager>.Instance.WorldMapCamera.MainCamera.enabled = true;
	}

	private void PlayUIProcessSafe(UIProcess _1, Action<UIProcess, bool> _1 = null)
	{
		if (_1 != null)
		{
			PlayUIProcess(_1, _1: true, _1);
		}
	}
}
