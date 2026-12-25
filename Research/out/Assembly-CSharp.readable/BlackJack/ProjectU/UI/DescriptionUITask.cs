using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.WorldMap;

namespace BlackJack.ProjectU.UI;

public sealed class DescriptionUITask(string p1) : UITask(typeof(DescriptionUITask).Name)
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

	public static DescriptionUITask StartTask(UIIntent p1, List<string> p2, Action p3)
	{
		UIIntentCustom p4 = new UIIntentCustom("DescriptionUITask");
		if (!(UIManager.Instance.StartUITask(p4, p2: true, p3: false, p3) is DescriptionUITask descriptionUITask))
		{
			Debug.LogError("start DescriptionUITask error! ");
			return null;
		}
		descriptionUITask.ShowDesc = p2;
		return descriptionUITask;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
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

	private void OnQuitBtnCb(UIControllerBase p1)
	{
		Pause();
		ReturnPrevUITask();
		MonoSingleton<WorldMapCameraManager>.Instance.WorldMapCamera.MainCamera.enabled = true;
	}

	private void PlayUIProcessSafe(UIProcess p1, Action<UIProcess, bool> p2 = null)
	{
		if (p1 != null)
		{
			PlayUIProcess(p1, p2: true, p2);
		}
	}
}
